using System.Runtime.InteropServices;

namespace UrlCleaner;

/// <summary>
/// Custom wrapper to ListView to allow images to appear as column data.
///
/// Author: Carlos Carvalho
/// Code found at:
/// http://www.codeproject.com/KB/list/OAKListView.aspx
/// Used by: Dennis Lang - 2009
/// https://landenlabs.com/
/// </summary>
public class OAKListView : ListView {
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct LV_ITEM {
		public uint mask;
		public int iItem;
		public int iSubItem;
		public uint state;
		public uint stateMask;
		public string pszText;
		public int cchTextMax;
		public int iImage;
		public IntPtr lParam;
	}

	public const int LVM_FIRST = 0x1000;
	public const int LVM_SETITEMW = LVM_FIRST + 76;
	public const int LVM_SETEXTENDEDLISTVIEWSTYLE = LVM_FIRST + 54;
	public const uint LVIF_TEXT = 0x0001;
	public const uint LVIF_IMAGE = 0x0002;

	public const int LVS_EX_GRIDLINES = 0x00000001;
	public const int LVS_EX_SUBITEMIMAGES = 0x00000002;
	public const int LVS_EX_CHECKBOXES = 0x00000004;
	public const int LVS_EX_TRACKSELECT = 0x00000008;
	public const int LVS_EX_FULLROWSELECT = 0x00000020; // applies to report mode only

	public OAKListView() {
		DoubleBuffered = true;  // reduce flicker while the scan adds rows.
	}

	/// <summary>
	/// Changing the style of listview to accept image on subitems.
	/// (The old constructor also forced early handle creation and sent the message via WndProc.)
	/// </summary>
	protected override void OnHandleCreated(EventArgs e) {
		base.OnHandleCreated(e);
		const int style = LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_SUBITEMIMAGES | LVS_EX_CHECKBOXES | LVS_EX_TRACKSELECT;
		SendMessage(Handle, LVM_SETEXTENDEDLISTVIEWSTYLE, style, style);
	}

	/// <summary>Set the image shown in a sub-item cell.</summary>
	public void SetSubItemImage(ListViewItem lvItem, int colIdx, int imageIdx) {
		if (!IsHandleCreated || lvItem.ListView != this)
			return;
		var item = new LV_ITEM {
			iItem = lvItem.Index,
			iSubItem = colIdx,
			iImage = imageIdx,
			mask = LVIF_IMAGE,
		};
		string text = lvItem.SubItems[colIdx].Text;
		if (text.Length != 0) {
			item.pszText = text;
			item.mask |= LVIF_TEXT;
		}
		SendMessage(Handle, LVM_SETITEMW, IntPtr.Zero, ref item);
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
	private static extern IntPtr SendMessage(IntPtr hWnd, int msg, nint wParam, nint lParam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
	private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref LV_ITEM lParam);
}
