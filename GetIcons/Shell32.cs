using System.Runtime.InteropServices;

namespace UrlCleaner;

/// <summary>
/// Class used to access system shell functions.
///
/// Original code found on the web, author not known.
/// Used by: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
static class Shell32 {
	public const int MAX_PATH = 260;

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct SHFILEINFO {
		public const int NAMESIZE = 80;
		public IntPtr hIcon;
		public int iIcon;
		public uint dwAttributes;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_PATH)]
		public string szDisplayName;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = NAMESIZE)]
		public string szTypeName;
	}

	public const uint SHGFI_ICON = 0x000000100;             // get icon
	public const uint SHGFI_LINKOVERLAY = 0x000008000;      // put a link overlay on icon
	public const uint SHGFI_LARGEICON = 0x000000000;        // get large icon
	public const uint SHGFI_SMALLICON = 0x000000001;        // get small icon
	public const uint SHGFI_OPENICON = 0x000000002;         // get open icon
	public const uint SHGFI_USEFILEATTRIBUTES = 0x000000010;     // use passed dwFileAttribute

	public const uint FILE_ATTRIBUTE_DIRECTORY = 0x00000010;
	public const uint FILE_ATTRIBUTE_NORMAL = 0x00000080;

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetFileInfoW")]
	public static extern IntPtr SHGetFileInfo(
		string pszPath,
		uint dwFileAttributes,
		ref SHFILEINFO psfi,
		uint cbFileInfo,
		uint uFlags);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "ExtractIconExW")]
	public static extern uint ExtractIconEx(string szFileName, int nIconIndex, IntPtr[] phiconLarge, IntPtr[] phiconSmall, uint nIcons);
}

static class User32 {
	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DestroyIcon(IntPtr hIcon);
}
