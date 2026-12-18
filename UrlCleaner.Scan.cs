using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Channels;

namespace UrlCleaner;

/// <summary>
/// Directory scan for *.url files.
///
/// Threading model:
///   * Producer (thread pool): enumerates directories and parses .url files in parallel,
///     applies include/exclude filters and checks local icon files, then posts results to a channel.
///   * Consumer (UI thread): drains the channel in batches, adds ListView rows with AddRange and
///     resolves local icons (ImageList is UI-thread only, and cached per extension/path).
///   * Remote icons: downloaded asynchronously (throttled, one download per distinct url) and
///     applied to every row that uses them as they arrive, without blocking the scan.
/// </summary>
public partial class UrlCleaner {

	/// <summary>Parsed .url file. Created on a worker thread.</summary>
	private sealed record UrlFileInfo(string Dir, string Name, DateTime LastWrite, string Url, string IconFile, bool IconFileExists);

	private const int ScanBatchSize = 500;
	private const string DefaultIconName = "foo.html";

	// Remote icon url -> pending/complete image index (UI thread only, reset per scan).
	private readonly Dictionary<string, Task<int>> m_iconDownloads = new(StringComparer.OrdinalIgnoreCase);

	private static Regex[] BuildRegex(FilterUI.CheckedValue[] filters) =>
		[.. filters.Where(f => f.enable && !string.IsNullOrEmpty(f.value)).Select(f => new Regex(f.value, RegexOptions.CultureInvariant))];

	private async void scanBtn_Click(object sender, EventArgs e) {
		Regex[] include, exclude;
		try {
			include = BuildRegex(m_includeFilters);
			exclude = BuildRegex(m_excludeFilters);
		} catch (ArgumentException ex) {
			statusTx.Text = "Invalid filter pattern: " + ex.Message;
			return;
		}

		if (!TryBeginOperation(out CancellationToken ct))
			return;

		Stopwatch scanTime = Stopwatch.StartNew();
		ClearListForScan();
		CancellationToken iconCt = m_iconCts.Token;
		urlListView.ListViewItemSorter = null;     // keep row indices stable while adding
		Cursor = Cursors.WaitCursor;
		progressBar.Visible = true;
		progressBar.Value = 0;
		progressBar.Style = ProgressBarStyle.Marquee;
		progressBar.MarqueeAnimationSpeed = 100;
		verifyAbortGrp.Visible = true;      // enable abort button.
		scanBtn.Enabled = false;
		m_goodCnt = m_badCnt = 0;

		string[] dirs = pathTx.Text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var channel = Channel.CreateUnbounded<UrlFileInfo>(new UnboundedChannelOptions { SingleReader = true });
		Task producer = Task.Run(() => ProduceUrlFiles(dirs, include, exclude, channel.Writer, ct), ct);
		string endStatus = null;

		try {
			var batch = new List<UrlFileInfo>(ScanBatchSize);
			while (await channel.Reader.WaitToReadAsync(ct)) {
				while (batch.Count < ScanBatchSize && channel.Reader.TryRead(out UrlFileInfo info))
					batch.Add(info);
				AddScanBatch(batch, iconCt);
				batch.Clear();
			}
			await producer;
		} catch (OperationCanceledException) {
			endStatus = "Scan Aborted";
		} catch (Exception ex) {
			endStatus = ex.Message;
		}

		int count = urlListView.Items.Count;
		Text = Application.ProductName;
		statusTx.Text = endStatus ?? $"{count:#,##0} URL's found in {scanTime.Elapsed.TotalSeconds:0.0} seconds";
		verifyAbortGrp.Visible = count != 0;
		scanBtn.Enabled = true;
		progressBar.Visible = false;
		Cursor = Cursors.Default;

		// Default order Dir + Name (the parallel scan returns rows in arbitrary order).
		var sorter = new ListViewColumnSorter(ListViewColumnSorter.SortDataType.eAlpha);
		urlListView.ListViewItemSorter = sorter;
		ApplySort(sorter, colnDir, SortOrder.Ascending, colnName, SortOrder.Ascending);

		// Remote icons keep arriving in the background (Abort or a new scan cancels them).
		EndOperation();
	}

	/// <summary>Worker thread: enumerate and parse .url files in parallel.</summary>
	private static void ProduceUrlFiles(string[] dirs, Regex[] include, Regex[] exclude,
		ChannelWriter<UrlFileInfo> writer, CancellationToken ct) {
		Exception error = null;
		try {
			var options = new EnumerationOptions {
				RecurseSubdirectories = true,
				IgnoreInaccessible = true,
				// Old scan included hidden/system files; skip junctions to avoid cycles.
				AttributesToSkip = FileAttributes.ReparsePoint,
				MatchType = MatchType.Simple,
			};

			IEnumerable<string> files = dirs
				.Where(Directory.Exists)
				.SelectMany(dir => Directory.EnumerateFiles(dir, "*.url", options));

			Parallel.ForEach(files,
				new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = Environment.ProcessorCount },
				path => {
					UrlFileInfo info = ReadUrlFile(path, include, exclude);
					if (info != null)
						writer.TryWrite(info);
				});
		} catch (Exception ex) {
			error = ex;
		} finally {
			writer.TryComplete(error);
		}
	}

	/// <summary>Worker thread: parse one .url file, return null if filtered out or unreadable.</summary>
	private static UrlFileInfo ReadUrlFile(string path, Regex[] include, Regex[] exclude) {
		try {
			var iniFile = new IniFile(path);
			string urlStr = iniFile.Read("InternetShortcut", "URL");
			if (urlStr.Length == 0
				|| (include.Length != 0 && !include.Any(r => r.IsMatch(urlStr)))
				|| exclude.Any(r => r.IsMatch(urlStr)))
				return null;

			string iconFile = iniFile.Read("InternetShortcut", "IconFile");
			bool iconExists = iconFile.Length != 0 && !WebImage.IsWebUrl(iconFile) && File.Exists(iconFile);
			var fileInfo = new FileInfo(path);
			return new UrlFileInfo(fileInfo.DirectoryName, fileInfo.Name, fileInfo.LastWriteTime, urlStr, iconFile, iconExists);
		} catch (Exception ex) {
			System.Diagnostics.Debug.WriteLine($"Failed to read {path}: {ex.Message}");
			return null;
		}
	}

	/// <summary>UI thread: add a batch of rows and resolve their icons.</summary>
	private void AddScanBatch(List<UrlFileInfo> batch, CancellationToken iconCt) {
		if (batch.Count == 0)
			return;

		var items = new ListViewItem[batch.Count];
		for (int idx = 0; idx < batch.Count; idx++) {
			UrlFileInfo info = batch[idx];
			string[] cells = new string[colnWebIcon + 1];
			Array.Fill(cells, string.Empty);
			cells[colnDir] = info.Dir;
			cells[colnName] = info.Name;
			cells[colnDate] = info.LastWrite.ToString("G");
			cells[colnUrl] = info.Url;
			items[idx] = new ListViewItem(cells);
		}

		urlListView.BeginUpdate();
		try {
			urlListView.Items.AddRange(items);
			for (int idx = 0; idx < batch.Count; idx++) {
				UrlFileInfo info = batch[idx];
				ListViewItem lvItem = items[idx];

				if (WebImage.IsWebUrl(info.IconFile)) {
					if (m_extractIcon.TryGetCached(info.IconFile, out int cachedIdx)) {
						SetImage(lvItem, colnOrgIcon, cachedIdx);
					} else {
						SetImage(lvItem, colnOrgIcon, m_extractIcon.GetIcon(DefaultIconName, false));
						_ = SetRemoteIconAsync(lvItem, info.IconFile, iconCt);
					}
				} else {
					string iconPath = info.IconFileExists ? info.IconFile : DefaultIconName;
					SetImage(lvItem, colnOrgIcon, m_extractIcon.GetIcon(iconPath, false));
				}
			}
		} finally {
			urlListView.EndUpdate();
		}

		int count = urlListView.Items.Count;
		Text = $"{count} {Application.ProductName}";
		viewCount.Text = count.ToString("#,##0");
	}

	private async Task SetRemoteIconAsync(ListViewItem lvItem, string iconUrl, CancellationToken ct) {
		int imageIdx = await GetRemoteIconIndexAsync(iconUrl, ct);
		if (ct.IsCancellationRequested || lvItem.ListView == null || imageIdx < 0)
			return;
		SetImage(lvItem, colnOrgIcon, imageIdx);
	}

	/// <summary>One download per distinct url, shared by all rows using it.</summary>
	private Task<int> GetRemoteIconIndexAsync(string iconUrl, CancellationToken ct) {
		if (!m_iconDownloads.TryGetValue(iconUrl, out Task<int> task)) {
			task = DownloadIconIndexAsync(iconUrl, ct);
			m_iconDownloads[iconUrl] = task;
		}
		return task;
	}

	private async Task<int> DownloadIconIndexAsync(string iconUrl, CancellationToken ct) {
		Bitmap image;
		string error;
		try {
			(image, error) = await WebImage.DownloadAsync(iconUrl, m_timeout, ct);
		} catch (OperationCanceledException) {
			return -1;
		}

		// Back on the UI thread.
		if (image == null) {
			if (error != null && !ct.IsCancellationRequested)
				statusTx.Text = error;
			return -1;
		}
		if (ct.IsCancellationRequested || IsDisposed) {
			image.Dispose();
			return -1;
		}
		int imageIdx = m_extractIcon.AddImage(image, iconUrl);
		m_largeImageTags[imageIdx] = iconUrl;
		return imageIdx;
	}

	/// <summary>Remove rows and free per-scan icons/caches.</summary>
	private void ClearListForScan() {
		// Stop icon downloads belonging to the previous list.
		m_iconCts.Cancel();
		m_iconCts.Dispose();
		m_iconCts = new CancellationTokenSource();

		urlListView.Items.Clear();
		m_activeItem = m_hoverItem = null;
		SetPanelImage(orgIcon, -1);
		SetPanelImage(webIcon, -1);
		m_webIconImageIdx = -1;
		m_largeImageTags.Clear();
		m_iconDownloads.Clear();
		m_extractIcon.Reset();
	}
}
