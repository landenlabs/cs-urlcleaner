using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;

namespace UrlCleaner;

/// <summary>
/// URL verification: DNS lookup then load the page in WebView2.
///
/// Changes from the WebBrowser/IE era code:
///   * One WebView2 instance is created once and reused. The old code created (and leaked
///     event subscriptions for) a new WebView2 + browser process for every url.
///   * Page completion is signalled with a TaskCompletionSource instead of a 100ms polling loop,
///     and navigation errors are reported immediately instead of waiting for the timeout.
///   * DNS lookups for all urls of a batch run in parallel (throttled) ahead of the browser,
///     so dead hosts are rejected without waiting for them one by one.
/// </summary>
public partial class UrlCleaner {

	private sealed record NavResult(DocContent Doc, string Error, bool TimedOut) {
		public static readonly NavResult Timeout = new(null, null, true);
		public static NavResult Loaded(DocContent doc) => new(doc, null, false);
		public static NavResult Failed(string error) => new(null, error, false);
	}

	public sealed record ImageRef(string Url, Image Image);

	private Task m_browserReady = Task.CompletedTask;
	private TaskCompletionSource<NavResult> m_navTcs;
	private uint m_goodPageCnt;
	private uint m_blankPageCnt;
	private readonly Stopwatch m_stopWatch = new();
	private readonly List<string> m_logList = [];

	// Host -> pending/complete DNS lookup (UI thread only, reset per verify operation).
	private readonly Dictionary<string, Task<IPAddress[]>> m_dnsCache = new(StringComparer.OrdinalIgnoreCase);
	private static readonly SemaphoreSlim s_dnsThrottle = new(16);

	#region ---- Verify commands ----
	private async void verifyAllBtn_Click(object sender, EventArgs e) {
		await VerifyItemsAsync([.. urlListView.Items.Cast<ListViewItem>()], resetStatus: true);
	}

	private async void verifySelBtn_Click(object sender, EventArgs e) {
		await VerifyItemsAsync([.. urlListView.SelectedItems.Cast<ListViewItem>()], resetStatus: false);
	}

	private async void verifyLoadToolStripMenuItem_Click(object sender, EventArgs e) {
		if (m_hoverItem != null && urlListView.SelectedItems.Count != 0) {
			await VerifyItemsAsync([.. urlListView.SelectedItems.Cast<ListViewItem>()], resetStatus: false);
			m_hoverItem = null;
		}
	}

	/// <summary>Double click - verify one item.</summary>
	private async void urlListView_SelectedIndexChanged(object sender, EventArgs e) {
		Point pt = urlListView.PointToClient(MousePosition);
		ListViewHitTestInfo hitInfo = urlListView.HitTest(pt);
		if (hitInfo.Item != null) {
			hitInfo.Item.Checked = !hitInfo.Item.Checked;   // undo checked box change on double click.
			await VerifyItemsAsync([hitInfo.Item], resetStatus: false, showProgress: false);
		}
	}

	private async Task VerifyItemsAsync(IReadOnlyList<ListViewItem> items, bool resetStatus, bool showProgress = true) {
		if (items.Count == 0 || !TryBeginOperation(out CancellationToken ct))
			return;

		if (showProgress) {
			progressBar.Visible = true;
			progressBar.Value = 0;
			progressBar.Style = ProgressBarStyle.Continuous;
			Cursor = Cursors.WaitCursor;
		}
		if (resetStatus)
			m_goodCnt = m_badCnt = 0;

		m_dnsCache.Clear();
		PrefetchDns(items, ct);

		try {
			for (int idx = 0; idx < items.Count; idx++) {
				ListViewItem lvItem = items[idx];
				if (lvItem.ListView == null)
					continue;	// removed from list while verifying
				if (resetStatus && lvItem.SubItems.Count > colnStatus)
					lvItem.SubItems[colnStatus].Text = string.Empty;

				await Verify(lvItem, ct);
				if (showProgress)
					progressBar.Value = Math.Min(100, (idx + 1) * 100 / items.Count);
			}
		} finally {
			if (showProgress) {
				progressBar.Visible = false;
				Cursor = Cursors.Default;
			}
			EndOperation();
		}
	}
	#endregion

	#region ---- DNS ----
	/// <summary>Start DNS lookups for all hosts in parallel (results awaited later by Verify).</summary>
	private void PrefetchDns(IEnumerable<ListViewItem> items, CancellationToken ct) {
		foreach (ListViewItem lvItem in items) {
			if (lvItem.SubItems.Count > colnUrl
				&& Uri.TryCreate(lvItem.SubItems[colnUrl].Text, UriKind.Absolute, out Uri uri)
				&& Uri.CheckHostName(uri.DnsSafeHost) is UriHostNameType.Dns) {
				Task<IPAddress[]> task = ResolveHostAsync(uri.DnsSafeHost, ct);
				// Observe failures here; Verify awaits the same task and reports the error.
				_ = task.ContinueWith(t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted);
			}
		}
	}

	private Task<IPAddress[]> ResolveHostAsync(string host, CancellationToken ct) {
		if (!m_dnsCache.TryGetValue(host, out Task<IPAddress[]> task)) {
			task = ResolveThrottledAsync(host, ct);
			m_dnsCache[host] = task;
		}
		return task;
	}

	private static async Task<IPAddress[]> ResolveThrottledAsync(string host, CancellationToken ct) {
		await s_dnsThrottle.WaitAsync(ct).ConfigureAwait(false);
		try {
			return await Dns.GetHostAddressesAsync(host, ct).ConfigureAwait(false);
		} finally {
			s_dnsThrottle.Release();
		}
	}
	#endregion

	/// <summary>
	/// Verify url entry, load url resource.
	///     * Well formed url
	///     * Well formed hostname
	///     * DNS hostname lookup
	///     * browser loads page, status is "Done"
	/// </summary>
	private async Task<bool> Verify(ListViewItem lvItem, CancellationToken ct) {
		m_activeItem = lvItem;
		string urlStr = lvItem.SubItems[colnUrl].Text;

		if (ct.IsCancellationRequested) {
			SetUriStatus(lvItem, AbortBrowserStatusStr);
			return false;
		}

		EnsureSubItems(lvItem, colnDuration);
		for (int idx = colnStatus; idx <= colnDuration; idx++) {
			lvItem.SubItems[idx].Text = string.Empty;
			lvItem.SubItems[idx].Tag = null;
		}

		try {
			Uri uri = new(urlStr);
			statusTx.Text = urlStr;

			if (!Uri.CheckSchemeName(uri.Scheme)) {
				SetUriStatus(lvItem, "Invalid Scheme " + uri.Scheme);
			} else if (Uri.CheckHostName(uri.Host) == UriHostNameType.Unknown) {
				SetUriStatus(lvItem, "Unknown Host " + uri.Host);
			} else if (!uri.IsWellFormedOriginalString()) {
				SetUriStatus(lvItem, "Invalid uri " + urlStr);
			} else {
				string host = uri.DnsSafeHost;
				IPAddress[] addressList = await ResolveHostAsync(host, ct).WaitAsync(m_timeout, ct);
				if (addressList.Length == 0) {
					SetUriStatus(lvItem, "Unknown Host " + host);
					return false;
				}

				Debug.WriteLine("Load " + uri.OriginalString);
				m_goodPageCnt = 0;
				m_blankPageCnt = 0;
				m_stopWatch.Restart();

				NavResult result = await LoadWebPageAsync(uri, ct);
				m_stopWatch.Stop();
				if (result.TimedOut) {
					SetUriStatus(lvItem, "Timed Out");
				} else if (result.Error != null) {
					SetUriStatus(lvItem, result.Error);
				} else {
					SetUriStatus(lvItem, GoodBrowserStatusStr);
					await SetUriDetails(lvItem, result.Doc, m_goodPageCnt, m_blankPageCnt, m_stopWatch.Elapsed, ct);
					await StopPageAsync();
					return true;
				}
			}
		} catch (OperationCanceledException) {
			SetUriStatus(lvItem, AbortBrowserStatusStr);
		} catch (TimeoutException) {
			SetUriStatus(lvItem, "DNS Timed Out");
		} catch (Exception ex) {
			SetUriStatus(lvItem, ex.Message);
		} finally {
			if (autoScrollCk.Checked && lvItem.ListView != null)
				lvItem.EnsureVisible();
		}

		return false;
	}

	#region ---- WebView2 ----
	/// <summary>Create the single WebView2 instance used for all verifications.</summary>
	private async Task InitBrowserAsync() {
		try {
			// Keep the browser profile out of the exe folder (which may be read-only, e.g. Program Files).
			string userDataFolder = Path.Combine(
				Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UrlCleaner", "WebView2");
			CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
			await webBrowser.EnsureCoreWebView2Async(env);

			CoreWebView2 core = webBrowser.CoreWebView2;
			core.IsMuted = true;
			core.Settings.AreDefaultScriptDialogsEnabled = false;   // no alert()/confirm() popups
			core.Settings.IsStatusBarEnabled = false;
			core.NewWindowRequested += (_, args) => args.Handled = true;            // block popups
			core.DownloadStarting += (_, args) => args.Cancel = true;               // never download files
			core.PermissionRequested += (_, args) => args.State = CoreWebView2PermissionState.Deny;
			core.BasicAuthenticationRequested += (_, args) => args.Cancel = true;   // no login prompts
			webBrowser.NavigationCompleted += WebView_NavigationCompleted;
		} catch (Exception ex) {
			statusTx.Text = "WebView2 initialization failed: " + ex.Message;
			throw;
		}
	}

	private async Task<NavResult> LoadWebPageAsync(Uri uri, CancellationToken ct) {
		m_logList.Add("Load " + uri);
		await m_browserReady;

		CoreWebView2 core = webBrowser.CoreWebView2;
		var tcs = new TaskCompletionSource<NavResult>(TaskCreationOptions.RunContinuationsAsynchronously);
		m_navTcs = tcs;
		overlay.Visible = false;
		try {
			core.Navigate(uri.AbsoluteUri);
			return await tcs.Task.WaitAsync(m_timeout, ct);
		} catch (TimeoutException) {
			core.Stop();
			return NavResult.Timeout;
		} catch (OperationCanceledException) {
			core.Stop();
			throw;
		} finally {
			m_navTcs = null;
		}
	}

	private async void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e) {
		Debug.WriteLine($"webView2 Complete {e.IsSuccess} code={e.HttpStatusCode} status={e.WebErrorStatus}");
		TaskCompletionSource<NavResult> tcs = m_navTcs;
		if (tcs == null || tcs.Task.IsCompleted)
			return;     // Not verifying, or already handled - ignore late/duplicate events.

		try {
			if (!e.IsSuccess) {
				// Cancelled = replaced by a newer navigation (redirect); wait for that one.
				if (e.WebErrorStatus == CoreWebView2WebErrorStatus.OperationCanceled)
					return;
				string error = e.HttpStatusCode >= 400 ? $"HTTP {e.HttpStatusCode}" : "Failed " + e.WebErrorStatus;
				tcs.TrySetResult(NavResult.Failed(error));
				return;
			}

			if (webBrowser.Source == null || webBrowser.Source.AbsoluteUri == "about:blank")
				m_blankPageCnt++;
			else
				m_goodPageCnt++;

			DocContent docContent = await ExtractPageData();
			// Many pages add their images from script after load completes; give them a moment.
			for (int retry = 0; retry < 4 && docContent.IsSuccess && !docContent.HasImages && !tcs.Task.IsCompleted; retry++) {
				await Task.Delay(500);
				docContent = await ExtractPageData();
			}

			tcs.TrySetResult(docContent.IsSuccess
				? NavResult.Loaded(docContent)
				: NavResult.Failed("Failed to parse " + docContent.Error.Message));
		} catch (Exception ex) {
			tcs.TrySetResult(NavResult.Failed(ex.Message));
		}
	}

	/// <summary>Stop page execution (media, scripts, network) after verification.</summary>
	private async Task StopPageAsync() {
		CoreWebView2 core = webBrowser.CoreWebView2;
		if (core == null)
			return;
		try {
			await core.ExecuteScriptAsync("document.querySelectorAll('video, audio').forEach(m => m.pause());");
		} catch (Exception ex) {
			Debug.WriteLine("Pause media failed " + ex.Message);
		}
		core.Stop();
	}

	public async Task<DocContent> ExtractPageData() {
		// Safety check: Ensure WebView is initialized and a page is loaded
		if (webBrowser?.CoreWebView2 == null)
			return new DocContent(new InvalidOperationException("Browser not initialized"));

		// JavaScript to find all <a> and <img> tags, returned as an object containing two arrays.
		const string script = """
			(function() {
				const links = Array.from(document.querySelectorAll('a[href]')).map(a => a.href);
				const images = Array.from(document.querySelectorAll('img')).map(img => ({
					Src: img.src,
					Alt: img.alt || '',
					Title: img.title || '',
					Width: (img.naturalWidth || 0).toString(),
					Height: (img.naturalHeight || 0).toString()
				}));
				return { Links: links, Images: images };
			})();
			""";

		try {
			// Returns the JSON representation of the JS object.
			string json = await webBrowser.CoreWebView2.ExecuteScriptAsync(script);
			PageContent result = JsonSerializer.Deserialize<PageContent>(json);
			return new DocContent(result ?? new PageContent());
		} catch (Exception ex) {
			Debug.WriteLine($"Extraction failed: {ex.Message}");
			return new DocContent(ex);
		}
	}

	/// <summary>Favicon as rendered by the browser (no extra download).</summary>
	private async Task<ImageRef> GetBrowserFavicon() {
		try {
			CoreWebView2 core = webBrowser.CoreWebView2;
			using Stream iconStream = await core.GetFaviconAsync(CoreWebView2FaviconImageFormat.Png);
			if (iconStream is { Length: > 0 }) {
				using Image tempImage = Image.FromStream(iconStream);
				return new ImageRef(core.FaviconUri, new Bitmap(tempImage));
			}
		} catch (Exception ex) {
			Debug.WriteLine($"Could not retrieve browser favicon: {ex.Message}");
		}
		return null;
	}

	/// <summary>Favicon from the page's link rel=icon (or /favicon.ico), downloaded.</summary>
	private async Task<ImageRef> GetPageIcon(CancellationToken ct) {
		try {
			const string script = """
				(function() {
					var link = document.querySelector('link[rel~="icon"]') ||
							   document.querySelector('link[rel~="shortcut icon"]');
					return link ? link.href : window.location.origin + '/favicon.ico';
				})()
				""";

			// ExecuteScriptAsync returns a JSON-encoded string.
			string iconUrl = JsonSerializer.Deserialize<string>(await webBrowser.CoreWebView2.ExecuteScriptAsync(script));
			if (!string.IsNullOrEmpty(iconUrl)) {
				var (icon, error) = await WebImage.DownloadAsync(iconUrl, m_timeout, ct);
				if (icon != null)
					return new ImageRef(iconUrl, icon);
				Debug.WriteLine(error);
			}
		} catch (OperationCanceledException) {
			throw;
		} catch (Exception ex) {
			Debug.WriteLine($"Legacy Icon Fetch Failed: {ex.Message}");
		}
		return null;
	}

	// Simple classes to hold the extracted data
	public sealed class ImageDetails {
		public string Src { get; set; }
		public string Alt { get; set; }
		public string Title { get; set; }
		public string Width { get; set; }
		public string Height { get; set; }
	}

	public sealed class PageContent {
		public List<string> Links { get; set; }
		public List<ImageDetails> Images { get; set; }
	}

	public sealed class DocContent {
		public PageContent Content { get; }
		public Exception Error { get; }
		public bool IsSuccess => Error == null;
		public bool HasImages => Content?.Images is { Count: > 0 };
		public bool HasLinks => Content?.Links is { Count: > 0 };
		public DocContent(PageContent content) => Content = content;
		public DocContent(Exception ex) => Error = ex;
	}
	#endregion
}
