using System.Diagnostics;
using System.Media;
using System.Text.RegularExpressions;

/// <summary>
/// URL cleaner
///
/// Features:
/// * scan directory for files with extension .url and populate sortable list view.
/// * verify all or selected files by loading resource
/// * set checkbox if load fails
/// * use can delete or move failed URL files.
///
/// Author: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>

/*
Example of Url files:

	[{000214A0-0000-0000-C000-000000000046}]
	Prop3=19,0
	[InternetShortcut]
	URL=steam://rungameid/34330
	IDList=
	IconFile=C:\Program Files (x86)\Steam\steam\games\71a76cd2fbcd1457887fe57727aa10e5e1ce2ea4.ico
	IconIndex=0

 Another example:
	[InternetShortcut]
	URL=http://technet.microsoft.com/en-us/library/cc723564.aspx
*/
namespace UrlCleaner;

/// <summary>
/// URL cleaner main class and user interface.
///
/// Author: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
public partial class UrlCleaner : Form {
	public UrlCleaner() {
		InitializeComponent();

		// Constants to Listview columns.
		colnDir = colDir.Index;
		colnName = colName.Index;
		colnDate = colDate.Index;
		colnUrl = colURL.Index;             // tag is string, url to web image.
		colnStatus = colStatus.Index;
		colnOrgIcon = colOrgIcon.Index;     // tag is integer, to large image offset.
		colnWebIcon = colWebIcon.Index;     // tag is integer, to large image offset.
		colnNumImage = colImages.Index;
		colnNumLink = colLinks.Index;
		colnNumPage = colPages.Index;
		colnNumBlankPage = colBlankPages.Index;
		colnDuration = colDuration.Index;

		// Make both image lists the same size (and indices).
		m_largeImages.ColorDepth = ColorDepth.Depth32Bit;
		m_largeImages.ImageSize = new Size(48, 48);
		_ = m_largeImages.Handle;   // create native list first so Add copies (and we can dispose) the images
		foreach (Image image in smallImages.Images) {
			using (image)
				m_largeImages.Images.Add(image);
		}
		m_extractIcon = new ExtractIcon(smallImages, m_largeImages);

		// Sounds are loaded once (Resources.xxx creates a new stream on every access).
		m_goodSound = LoadSound(Properties.Resources.good);
		m_badSound = LoadSound(Properties.Resources.bad);

		findDialog.findEventHandler += findDialog_findEventHandler;

		Text = $"{Application.ProductName} v{Application.ProductVersion}";
		urlListView.ListViewItemSorter = new ListViewColumnSorter(ListViewColumnSorter.SortDataType.eAuto);
		pathTx.Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		timeoutTx.Text = m_timeout.TotalSeconds.ToString();

		// Restore previously saved settings.
		RestoreSettings();

		// Default some controls off (not visible).
		verifyAbortGrp.Visible = false;
		delMovGrp.Visible = false;
	}

	#region ---- Data Members ----
	public sealed class FindInfo {
		public int index;
	}
	private readonly FindInfo findInfo = new() { index = 0 };
	private readonly FindDialog findDialog = new();

	private ListViewItem m_hoverItem;
	private ListViewItem m_activeItem;

	private uint m_goodCnt;
	private uint m_badCnt;
	const string GoodBrowserStatusStr = "Done";
	const string AbortBrowserStatusStr = "Aborted";

	// Constants to column positions.
	private readonly int colnDir;
	private readonly int colnName;
	private readonly int colnDate;
	private readonly int colnUrl;
	private readonly int colnStatus;
	private readonly int colnOrgIcon;
	private readonly int colnWebIcon;
	private readonly int colnNumImage;
	private readonly int colnNumLink;
	private readonly int colnNumPage;
	private readonly int colnNumBlankPage;
	private readonly int colnDuration;

	const int emptyImageIdx = 4;

	private readonly ImageList m_largeImages = new();
	private readonly ExtractIcon m_extractIcon;
	private readonly Dictionary<int, string> m_largeImageTags = [];
	private int m_webIconImageIdx = -1;

	private readonly SoundPlayer m_goodSound;
	private readonly SoundPlayer m_badSound;
	private bool m_mute;

	private TimeSpan m_timeout = TimeSpan.FromSeconds(10);

	// Current long running operation (scan or verify) and background icon downloads.
	private CancellationTokenSource m_opCts;
	private CancellationTokenSource m_iconCts = new();

	private FilterUI.CheckedValue[] m_includeFilters =
	[
		new() { enable = true, value = "http://" },
		new() { enable = true, value = "https://" },
	];
	private FilterUI.CheckedValue[] m_excludeFilters =
	[
		new() { enable = true, value = "stream://" },
		new() { enable = true, value = ".pdf" },
	];

	#endregion

	#region ---- Form lifetime ----
	protected override void OnLoad(EventArgs e) {
		base.OnLoad(e);
		m_browserReady = InitBrowserAsync();
	}

	/// <summary>
	/// Save settings when application closes.
	/// </summary>
	protected override void OnFormClosing(FormClosingEventArgs e) {
		SaveSettings();
		m_opCts?.Cancel();
		m_iconCts.Cancel();
		base.OnFormClosing(e);
	}

	protected override void OnFormClosed(FormClosedEventArgs e) {
		// Resources not owned by the designer 'components' container.
		SetPanelImage(orgIcon, -1);
		SetPanelImage(webIcon, -1);
		findDialog.Dispose();
		m_largeImages.Dispose();
		m_goodSound.Stream?.Dispose();
		m_goodSound.Dispose();
		m_badSound.Stream?.Dispose();
		m_badSound.Dispose();
		m_iconCts.Dispose();
		base.OnFormClosed(e);
	}

	/// <summary>
	/// Start a cancellable operation. Only one runs at a time because they share the browser and list.
	/// </summary>
	private bool TryBeginOperation(out CancellationToken ct) {
		if (m_opCts != null) {
			statusTx.Text = "Busy - press Abort to stop the current operation";
			ct = CancellationToken.None;
			return false;
		}
		m_opCts = new CancellationTokenSource();
		ct = m_opCts.Token;
		return true;
	}

	private void EndOperation() {
		m_opCts?.Dispose();
		m_opCts = null;
	}
	#endregion

	#region ---- Basic UI controls ----
	/// <summary>
	/// User closing program via 'close' button.
	/// </summary>
	private void closeBtn_Click(object sender, EventArgs e) => Close();

	private void aboutBtn_Click(object sender, EventArgs e) => new AboutDlg().Show();   // modeless forms dispose on close

	private void helpBtn_Click(object sender, EventArgs e) => new HelpDlg().Show();

	private void urlBtn_Click(object sender, EventArgs e) => new UrlDlg { UrlList = m_logList }.Show();
	#endregion

	#region ---- Information Bar button controls
	/// <summary>
	/// Get new Timeout value (in seconds).
	/// </summary>
	private void timeoutTx_TextChanged(object sender, EventArgs e) {
		if (uint.TryParse(timeoutTx.Text, out uint timeoutSeconds) && timeoutSeconds > 0)
			m_timeout = TimeSpan.FromSeconds(timeoutSeconds);
	}

	/// <summary>
	///  Save web icon locally as either Png or 32bit Icon
	/// </summary>
	private void saveIconBtn_Click(object sender, EventArgs e) {
		if (m_webIconImageIdx == -1) {
			statusTx.Text = "No icon available";
			return;
		}
		if (saveIconDlg.ShowDialog() != DialogResult.OK)
			return;

		try {
			using Image webIcon = m_largeImages.Images[m_webIconImageIdx];
			if (saveIconDlg.FilterIndex == 1) {
				// Save 32bit icon.
				SaveIcon(webIcon, saveIconDlg.FileName);
			} else {
				using Bitmap image = new(webIcon);
				image.Save(saveIconDlg.FileName);
			}

			m_largeImageTags[m_webIconImageIdx] = saveIconDlg.FileName;
			setWebBtn.Enabled = true;
		} catch (Exception ex) {
			statusTx.Text = ex.Message;
		}
	}

	private static void SaveIcon(Image image, string path) {
		using Bitmap image32 = new(image, new Size(48, 48));
		using FileStream saveToStream = new(path, FileMode.Create);     // Create truncates (OpenOrCreate left old bytes)
		IconUtil.SaveBitmapAsIcon(image32, saveToStream);
	}

	/// <summary>
	///  Save Icon locally and Set URL to use icon for presentation.
	/// </summary>
	private void setIconBtn_Click(object sender, EventArgs e) {
		if (m_activeItem == null)
			return;
		try {
			int webIconImageIdx = GetImage(m_activeItem, colnWebIcon);
			if (webIconImageIdx < 0 || webIconImageIdx == emptyImageIdx) {
				statusTx.Text = "No web icon - verify the url first";
				return;
			}

			var iniFile = new IniFile(ItemPath(m_activeItem));
			string urlStr = iniFile.Read("InternetShortcut", "URL");
			if (urlStr.Length != 0) {
				Uri uri = new(urlStr);
				string iconPath = Path.Combine(
					Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
					uri.Host.Replace('.', '_') + ".ico");

				using (Image webImage = m_largeImages.Images[webIconImageIdx])
					SaveIcon(webImage, iconPath);

				iniFile.Write("InternetShortcut", "IconFile", iconPath);
				iniFile.Write("InternetShortcut", "IconIndex", "0");
				iniFile.Write("InternetShortcut", "IDList", "");
				iniFile.Write("InternetShortcut", "HotKey", "0");
				statusTx.Text = "Set icon " + iconPath;
			}
		} catch (Exception ex) {
			statusTx.Text = ex.Message;
		}
	}

	/// <summary>
	/// Set URL to use web icon image directly from network.
	/// </summary>
	private void setWebBtn_Click(object sender, EventArgs e) {
		if (m_activeItem == null || !m_largeImageTags.TryGetValue(m_webIconImageIdx, out string urlWebImage))
			return;
		try {
			var iniFile = new IniFile(ItemPath(m_activeItem));
			string urlStr = iniFile.Read("InternetShortcut", "URL");
			if (urlStr.Length != 0) {
				/*
				Example URL with icon set directly to web page.

				[InternetShortcut]
				URL=http://stackoverflow.com/questions/871234/circular-lock-free-buffer
				IconFile=http://sstatic.net/stackoverflow/img/favicon.ico
				IconIndex=1
				*/
				iniFile.Write("InternetShortcut", "IconFile", urlWebImage);
				iniFile.Write("InternetShortcut", "IconIndex", "0");
				iniFile.Write("InternetShortcut", "IDList", "");
			}
			statusTx.Text = "Set web url " + urlWebImage;
		} catch (Exception ex) {
			statusTx.Text = ex.Message;
		}
	}
	#endregion

	#region ---- Log file ----
	private static string AppDataFile(string name) =>
		Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), name);

	private static void LogIt(string msg) {
		try {
			// Old code never closed the StreamWriter: leaked a handle and lost unflushed lines.
			File.AppendAllText(AppDataFile("UrlCleaner.log"), $"{DateTime.Now:G}, {msg}{Environment.NewLine}");
		} catch { }
	}
	#endregion

	#region ---- Save and Restore settings ----
	/// <summary>
	/// Restore saved path and filters.
	/// </summary>
	private void RestoreSettings() {
		try {
			string settingsFile = AppDataFile("UrlCleaner.dat");
			if (!File.Exists(settingsFile))
				return;
			foreach (string rawLine in File.ReadLines(settingsFile)) {
				string lineString = rawLine.Trim();
				if (lineString.Length == 0 || lineString[0] == ';')
					continue;
				// Split on first '=' only - filter patterns may contain '='.
				string[] fields = lineString.Split('=', 2);
				if (fields.Length != 2)
					continue;
				switch (fields[0].Trim().ToLowerInvariant()) {
					case "path":
						pathTx.Text = fields[1].Trim();
						break;
					case "include":
						m_includeFilters = FilterUI.Parse(fields[1].Trim());
						break;
					case "exclude":
						m_excludeFilters = FilterUI.Parse(fields[1].Trim());
						break;
				}
			}
		} catch { }
	}

	/// <summary>
	/// Save some user values so they can be restored next time application starts.
	/// </summary>
	private void SaveSettings() {
		try {
			File.WriteAllLines(AppDataFile("UrlCleaner.dat"), [
				"path=" + pathTx.Text,
				"include=" + FilterUI.ToString(m_includeFilters),
				"exclude=" + FilterUI.ToString(m_excludeFilters),
			]);
		} catch { }
	}
	#endregion

	#region ---- URL Path controls ----
	private void pathTx_TextChanged(object sender, EventArgs e) {
		scanBtn.Enabled = pathTx.Text.Length != 0 && m_opCts == null;
	}

	private void pathTx_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
		if (e.KeyCode == Keys.Tab)
			e.IsInputKey = true;
	}

	private void pathBtn_Click(object sender, EventArgs e) {
		try {
			string firstDir = pathTx.Text.Split(';')[0];
			if (Directory.Exists(firstDir)) {
				folderDlg.SelectedPath = firstDir;
				folderDlg.RootFolder = Environment.SpecialFolder.Desktop;
			}
		} catch (Exception ex) {
			statusTx.Text = ex.Message;
		}

		if (folderDlg.ShowDialog() == DialogResult.OK)
			pathTx.Text = folderDlg.SelectedPath;
	}
	#endregion

	#region ---- URL Listview methods ----
	/// <summary>
	/// Column header click fires sort.
	/// Supports two tier sorting.
	/// </summary>
	private void ColumnSort_Click(object sender, ColumnClickEventArgs e) {
		bool isControl = ModifierKeys == Keys.Control;

		if (sender is not ListView listView || listView.ListViewItemSorter is not ListViewColumnSorter sorter)
			return;

		// Determine if clicked column is already the column that is being sorted.
		if (e.Column == sorter.SortColumn1) {
			// Reverse the current sort direction for this column.
			sorter.Order1 = sorter.Order1 == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
		} else {
			// Set the column number that is to be sorted; default to ascending.
			sorter.SortColumn2 = sorter.SortColumn1;
			sorter.Order2 = sorter.Order1;
			sorter.SortColumn1 = e.Column;
			sorter.Order1 = SortOrder.Ascending;
		}

		sorter.SortCheckedState = isControl && sorter.SortColumn1 == 0;
		sorter.SortType = listView.Columns[sorter.SortColumn1].TextAlign == HorizontalAlignment.Right
			? ListViewColumnSorter.SortDataType.eNumeric
			: ListViewColumnSorter.SortDataType.eAlpha;

		UpdateSortArrows(listView, sorter);
		listView.Sort();
	}

	private void ApplySort(ListViewColumnSorter sorter, int col1, SortOrder order1, int col2, SortOrder order2) {
		sorter.SortColumn1 = col1;
		sorter.Order1 = order1;
		sorter.SortColumn2 = col2;
		sorter.Order2 = order2;
		UpdateSortArrows(urlListView, sorter);
		urlListView.Sort();
	}

	private static void UpdateSortArrows(ListView listView, ListViewColumnSorter sorter) {
		// Clear old arrows and set new arrow
		foreach (ColumnHeader colHdr in listView.Columns)
			colHdr.ImageIndex = emptyImageIdx;

		if (sorter.SortColumn1 != sorter.SortColumn2)
			listView.Columns[sorter.SortColumn2].ImageIndex = (sorter.Order2 == SortOrder.Ascending) ? 2 : 3;
		listView.Columns[sorter.SortColumn1].ImageIndex = (sorter.Order1 == SortOrder.Ascending) ? 0 : 1;
	}

	private void urlListView_MouseMove(object sender, MouseEventArgs e) {
		if (e.Button == MouseButtons.Right && urlListView.SelectedItems.Count != 0) {
			string[] fileList = [.. urlListView.SelectedItems.Cast<ListViewItem>().Select(ItemPath)];
			DoDragDrop(new DataObject(DataFormats.FileDrop, fileList), DragDropEffects.Copy);
		}
	}

	private void urlListView_KeyUp(object sender, KeyEventArgs e) {
		switch (e.KeyCode) {
			case Keys.V:    // verify (load) url link.
				verifyLoadToolStripMenuItem_Click(null, EventArgs.Empty);
				break;
		}
	}

	private void UrlCleaner_KeyUp(object sender, KeyEventArgs e) {
		switch (e.KeyCode) {
			case Keys.F:    // Launch Find dialog in response to control-f.
				if (e.Control)
					findMenu_Click(sender, EventArgs.Empty);
				break;
			case Keys.F3:
				Find(urlListView, findInfo, new FindDialog.FindEventArgs() { action = FindDialog.FindEventArgs.Action.Next });
				break;
		}
	}

	private void urlListView_ItemChecked(object sender, ItemCheckedEventArgs e) {
		delMovGrp.Visible = urlListView.CheckedItems.Count != 0;
	}

	private void urlListView_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e) {
		m_hoverItem = e.Item;
	}

	private void urlListView_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e) {
		m_hoverItem = e.Item;
		ShowUrlDetail(m_hoverItem);
	}

	private void EnsureSubItems(ListViewItem lvItem, int lastColumn) {
		while (lvItem.SubItems.Count < lastColumn + 1)
			lvItem.SubItems.Add(string.Empty);
	}

	/// <summary>
	/// Set status message and line color
	/// </summary>
	/// <returns>true if status changed</returns>
	private bool SetUriStatus(ListViewItem lvItem, string msg) {
		EnsureSubItems(lvItem, colnStatus);
		if (lvItem.SubItems[colnStatus].Text == msg)
			return false;

		lvItem.SubItems[colnStatus].Text = msg;
		if (msg == GoodBrowserStatusStr) {
			overlay.Visible = false;
			UpdateGood(1);
			PlaySound(Sounds.eGood);
			lvItem.BackColor = Color.PaleGreen;
		} else if (msg == AbortBrowserStatusStr) {
			overlay.Visible = true;
			lvItem.BackColor = Color.LightYellow;
			lvItem.Checked = false;
		} else {
			overlay.Visible = true;
			UpdateBad(1);
			PlaySound(Sounds.eFail);
			lvItem.BackColor = Color.LightPink;
			lvItem.Checked = true;
		}
		return true;
	}

	private async Task SetUriDetails(ListViewItem lvItem, DocContent docContent,
		uint goodPageCnt, uint blankPageCnt, TimeSpan duration, CancellationToken ct) {

		PageContent pageContent = docContent.Content;
		EnsureSubItems(lvItem, colnDuration);

		int imageCnt = (goodPageCnt > 1 && lvItem.SubItems[colnNumImage].Tag is int prevImages ? prevImages : 0)
			+ (pageContent?.Images?.Count ?? 0);
		lvItem.SubItems[colnNumImage].Text = imageCnt.ToString("#,##0");
		lvItem.SubItems[colnNumImage].Tag = imageCnt;

		int linkCnt = (goodPageCnt > 1 && lvItem.SubItems[colnNumLink].Tag is int prevLinks ? prevLinks : 0)
			+ (pageContent?.Links?.Count ?? 0);
		lvItem.SubItems[colnNumLink].Text = linkCnt.ToString("#,##0");
		lvItem.SubItems[colnNumLink].Tag = linkCnt;

		lvItem.SubItems[colnNumPage].Text = goodPageCnt.ToString("#,##0");
		lvItem.SubItems[colnNumBlankPage].Text = blankPageCnt.ToString("#,##0");
		lvItem.SubItems[colnDuration].Text = ((int)duration.TotalSeconds).ToString("#,##0");

		SetPanelImage(orgIcon, GetImage(lvItem, colnOrgIcon));
		m_webIconImageIdx = -1;
		setWebBtn.Enabled = false;

		// Favicon: rendered by browser, else link rel=icon / favicon.ico, else first page image.
		ImageRef favIconRef = await GetBrowserFavicon() ?? await GetPageIcon(ct);
		if (favIconRef == null && docContent.HasImages) {
			string imageUrl = pageContent.Images[0].Src;
			var (image, _) = await WebImage.DownloadAsync(imageUrl, m_timeout, ct);
			if (image != null)
				favIconRef = new ImageRef(imageUrl, image);
		}

		if (lvItem.ListView == null) {
			favIconRef?.Image.Dispose();    // row removed while loading
			return;
		}

		if (favIconRef != null) {
			string favUrl = favIconRef.Url ?? string.Empty;
			int imageIdx = m_extractIcon.AddImage(favIconRef.Image, favUrl.Length != 0 ? favUrl : null);
			if (favUrl.Length != 0)
				m_largeImageTags[imageIdx] = favUrl;

			EnsureSubItems(lvItem, colnWebIcon);
			SetImage(lvItem, colnWebIcon, imageIdx);
			lvItem.SubItems[colnUrl].Tag = favUrl;
			SetPanelImage(webIcon, imageIdx);
			m_webIconImageIdx = imageIdx;
			setWebBtn.Enabled = m_largeImageTags.ContainsKey(imageIdx);
		} else {
			if (docContent.HasImages)
				SetUriStatus(lvItem, "No FavIcon");
			SetPanelImage(webIcon, -1);
			SetImage(lvItem, colnWebIcon, emptyImageIdx);
		}
	}
	#endregion

	#region ---- Image/Icon methods ----
	private void SetImage(ListViewItem lvItem, int colIdx, int imageIdx) {
		if (imageIdx < 0)
			return;
		lvItem.SubItems[colIdx].Tag = imageIdx;
		urlListView.SetSubItemImage(lvItem, colIdx, imageIdx);
	}

	private static int GetImage(ListViewItem lvItem, int colIdx) =>
		lvItem.SubItems.Count > colIdx && lvItem.SubItems[colIdx].Tag is int idx ? idx : -1;

	/// <summary>
	/// Show large image in panel. ImageList.Images[i] returns a new Bitmap on every call,
	/// so the previous panel image must be disposed (old code leaked one per selection).
	/// </summary>
	private void SetPanelImage(Panel panel, int imageIdx) {
		Image old = panel.BackgroundImage;
		panel.BackgroundImage = imageIdx >= 0 && imageIdx < m_largeImages.Images.Count ? m_largeImages.Images[imageIdx] : null;
		old?.Dispose();
	}
	#endregion

	#region ---- Sound ----
	enum Sounds { eNone, eGood, eFail, eAbort };
	private long m_lastPlayTicks;

	private static SoundPlayer LoadSound(Stream stream) {
		var player = new SoundPlayer(stream);
		player.Load();
		return player;
	}

	/// <summary>
	/// Play a sound.  Ignore play if recently played.
	/// </summary>
	private void PlaySound(Sounds sound) {
		if (m_mute || sound == Sounds.eNone)
			return;
		if (Stopwatch.GetElapsedTime(m_lastPlayTicks).TotalSeconds > 2) {
			(sound == Sounds.eGood ? m_goodSound : m_badSound).Play();
			m_lastPlayTicks = Stopwatch.GetTimestamp();
		}
	}

	private void muteBtn_Click(object sender, EventArgs e) {
		m_mute = !m_mute;
		Image old = muteBtn.BackgroundImage;
		muteBtn.BackgroundImage = m_mute ? Properties.Resources.muteOn : Properties.Resources.muteOff;
		old?.Dispose();
	}
	#endregion

	private void UpdateGood(int dir) {
		if (dir > 0)
			m_goodCnt++;
		else if (m_goodCnt > 0)
			m_goodCnt--;
		goodTx.Text = m_goodCnt.ToString();
	}

	private void UpdateBad(int dir) {
		if (dir > 0)
			m_badCnt++;
		else if (m_badCnt > 0)
			m_badCnt--;
		badTx.Text = m_badCnt.ToString();
	}

	#region ---- Main Button click methods ----
	private void abortBtn_Click(object sender, EventArgs e) {
		m_opCts?.Cancel();
		m_iconCts.Cancel();
		PlaySound(Sounds.eAbort);
	}

	/// <summary>
	/// Delete (to recycle bin) checked url files.
	/// </summary>
	private async void deleteBtn_Click(object sender, EventArgs e) {
		ListViewItem[] items = [.. urlListView.CheckedItems.Cast<ListViewItem>()];
		if (items.Length == 0)
			return;
		await FlashAsync(items, 2);
		if (MessageBox.Show($"Are you sure you want to delete {items.Length} url shortcuts ?",
				"Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
			DeleteFiles(items);
	}

	private void clearCntBtn_Click(object sender, EventArgs e) {
		m_goodCnt = m_badCnt = 0;
		goodTx.Text = badTx.Text = string.Empty;
	}

	private void clearColors_Click(object sender, EventArgs e) {
		urlListView.BeginUpdate();
		foreach (ListViewItem lvItem in urlListView.Items)
			lvItem.BackColor = urlListView.BackColor;
		urlListView.EndUpdate();
	}

	private void configBtn_Click(object sender, EventArgs e) {
		using var optionsDlg = new OptionsDlg { Include = m_includeFilters, Exclude = m_excludeFilters };
		if (optionsDlg.ShowDialog(this) == DialogResult.OK) {
			m_includeFilters = optionsDlg.Include;
			m_excludeFilters = optionsDlg.Exclude;
		}
	}

	private void copyBtn_Click(object sender, EventArgs e) {
		if (urlListView.CheckedItems.Count != 0)
			Clipboard.SetText(string.Join("\r\n", urlListView.CheckedItems.Cast<ListViewItem>().Select(ItemPath)));
	}
	#endregion

	#region ---- Popup menu list methods -----
	private void openInBrowserToolStripMenuItem_Click(object sender, EventArgs e) {
		if (m_hoverItem == null)
			return;
		try {
			ShellOpen.Open(m_hoverItem.SubItems[colnUrl].Text);
		} catch (Exception ex) {
			statusTx.Text = ex.Message;
		}
	}

	private void openContainerToolStripMenuItem_Click(object sender, EventArgs e) {
		if (m_hoverItem == null)
			return;
		string fullPath = ItemPath(m_hoverItem);
		if (File.Exists(fullPath))
			ShellOpen.Open("explorer.exe", $"/select,\"{fullPath}\"");
		else
			statusTx.Text = "Invalid file " + fullPath;
	}

	private void openInNotepadToolStripMenuItem_Click(object sender, EventArgs e) {
		if (m_hoverItem == null)
			return;
		string fullPath = ItemPath(m_hoverItem);
		if (File.Exists(fullPath))
			ShellOpen.Open("notepad.exe", $"\"{fullPath}\"");
		else
			statusTx.Text = "Invalid file " + fullPath;
	}

	private async void deleteToolStripMenuItem_Click(object sender, EventArgs e) {
		if (m_hoverItem == null)
			return;
		ListViewItem[] items = [.. urlListView.SelectedItems.Cast<ListViewItem>()];
		if (items.Length == 0)
			return;
		await FlashAsync(items, 2);
		if (items.Length == 1 ||
			MessageBox.Show($"Are you sure you want to delete {items.Length} url shortcuts ?",
				"Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes) {
			DeleteFiles(items);
			m_hoverItem = null;
		}
	}

	private void removeFromListToolStripMenuItem_Click(object sender, EventArgs e) {
		if (m_hoverItem == null)
			return;
		urlListView.BeginUpdate();
		foreach (ListViewItem lvItem in urlListView.SelectedItems.Cast<ListViewItem>().ToArray())
			urlListView.Items.Remove(lvItem);
		urlListView.EndUpdate();
		m_hoverItem = null;
	}

	private void checkDuplicatesToolStripMenuItem_Click(object sender, EventArgs e) {
		uint dupCnt = 0;

		urlListView.BeginUpdate();

		// Sort by Url column.
		ColumnSort_Click(urlListView, new ColumnClickEventArgs(colnUrl));

		int cnt = urlListView.Items.Count;
		if (cnt > 1) {
			string urlStr = urlListView.Items[0].SubItems[colnUrl].Text;
			for (int idx = 1; idx < cnt; idx++) {
				ListViewItem lvItem = urlListView.Items[idx];
				lvItem.Checked = lvItem.SubItems[colnUrl].Text == urlStr;
				if (lvItem.Checked)
					dupCnt++;
				else
					urlStr = lvItem.SubItems[colnUrl].Text;
			}
		}

		urlListView.EndUpdate();
		statusTx.Text = $"{dupCnt} Duplicates found in {cnt} items";
	}
	#endregion

	#region ---- Misc support methods ----
	private string ItemPath(ListViewItem lvItem) =>
		Path.Combine(lvItem.SubItems[colnDir].Text, lvItem.SubItems[colnName].Text);

	/// <summary>
	/// Swap fore/back colors to highlight items about to be deleted.
	/// (Was Thread.Sleep + Application.DoEvents on the UI thread.)
	/// </summary>
	private static async Task FlashAsync(IReadOnlyList<ListViewItem> items, int flashes) {
		static void Swap(IEnumerable<ListViewItem> list) {
			foreach (ListViewItem lvItem in list)
				(lvItem.BackColor, lvItem.ForeColor) = (lvItem.ForeColor, lvItem.BackColor);
		}
		while (flashes-- > 0) {
			Swap(items);
			await Task.Delay(1000);
			Swap(items);
			await Task.Delay(1000);
		}
	}

	private void DeleteFiles(IEnumerable<ListViewItem> items) {
		urlListView.BeginUpdate();
		try {
			foreach (ListViewItem lvItem in items)
				DeleteFile(lvItem);
		} finally {
			urlListView.EndUpdate();
		}
	}

	private void DeleteFile(ListViewItem lvItem) {
		string fullPath = ItemPath(lvItem);
		if (!File.Exists(fullPath))
			return;
		try {
			RecycleFile.DeleteFile(fullPath);
			LogIt("Deleted " + fullPath);
			if (lvItem.SubItems.Count > colnStatus && lvItem.SubItems[colnStatus].Text == GoodBrowserStatusStr)
				UpdateGood(-1);
			else
				UpdateBad(-1);

			urlListView.Items.Remove(lvItem);
		} catch (Exception ex) {
			statusTx.Text = ex.Message + " " + fullPath;
		}
	}

	private void ShowUrlDetail(ListViewItem lvItem) {
		try {
			string status = lvItem.SubItems.Count > colnStatus ? lvItem.SubItems[colnStatus].Text : string.Empty;
			statusTx.Text = lvItem.SubItems[colnUrl].Text + " Status:" + status;
			SetPanelImage(orgIcon, GetImage(lvItem, colnOrgIcon));
			m_webIconImageIdx = GetImage(lvItem, colnWebIcon);
			SetPanelImage(webIcon, m_webIconImageIdx);
		} catch (Exception ex) {
			statusTx.Text = ex.Message;
		}
	}
	#endregion

	#region ---- Find ----
	private void findMenu_Click(object sender, EventArgs e) {
		findDialog.GetArgs.action = FindDialog.FindEventArgs.Action.First;
		findDialog.Show();
	}

	private void findAgainMenu_Click(object sender, EventArgs e) {
		findDialog.GetArgs.action = FindDialog.FindEventArgs.Action.First;
		if (findDialog.GetArgs.toFind.Length == 0)
			findDialog.Show();
		else
			findDialog_findEventHandler(null, findDialog.GetArgs);
	}

	void findDialog_findEventHandler(object sender, FindDialog.FindEventArgs e) {
		Find(urlListView, findInfo, e);
	}

	void Find(ListView listView, FindInfo findInfo, FindDialog.FindEventArgs e) {
		if (string.IsNullOrEmpty(e.toFind))
			return;

		if (e.action == FindDialog.FindEventArgs.Action.First) {
			listView.SelectedIndices.Clear();
			findInfo.index = -1;
		} else if (e.action == FindDialog.FindEventArgs.Action.All) {
			listView.SelectedIndices.Clear();
			findInfo.index = -1;
			listView.BeginUpdate();
			while ((findInfo.index = FindMatch(listView, e, findInfo.index)) != -1) {
				listView.EnsureVisible(findInfo.index);
				listView.SelectedIndices.Add(findInfo.index);
			}
			listView.EndUpdate();

			PlaySound(listView.SelectedIndices.Count != 0 ? Sounds.eGood : Sounds.eFail);
			return;
		}

		// Search ListView.
		findInfo.index = FindMatch(listView, e, findInfo.index);
		if (findInfo.index == -1) {
			MessageBox.Show("No Match for:" + e.toFind);
			PlaySound(Sounds.eFail);
		} else {
			PlaySound(Sounds.eGood);
			listView.EnsureVisible(findInfo.index);
			listView.SelectedIndices.Add(findInfo.index);
		}
	}

	/// <summary>
	/// Find a match, starting search just after previous match.
	/// </summary>
	/// <returns>Matching row index or -1 on failure</returns>
	static int FindMatch(ListView listView, FindDialog.FindEventArgs e, int prevIndex) {
		Func<string, bool> isMatch;
		if (e.isRegularExpression) {
			Regex regex;
			try {
				// Build once per search, not once per cell.
				regex = new Regex(e.toFind, e.isMatchCase ? RegexOptions.None : RegexOptions.IgnoreCase);
			} catch (ArgumentException) {
				return -1;
			}
			isMatch = regex.IsMatch;
		} else {
			StringComparison comparison = e.isMatchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
			isMatch = text => text.Contains(e.toFind, comparison);
		}

		int index = prevIndex;
		while (++index < listView.Items.Count) {
			foreach (ListViewItem.ListViewSubItem subItem in listView.Items[index].SubItems) {
				if (subItem != null && isMatch(subItem.Text))
					return index;
			}
		}
		return -1;
	}
	#endregion
}
