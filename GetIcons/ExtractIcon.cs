namespace UrlCleaner;

/// <summary>
/// Manage icons stored in a pair of (small, large) image lists which share the same indices.
/// Must be used from the UI thread (ImageList is not thread safe).
///
/// Author: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
sealed class ExtractIcon {
	private readonly ImageList smallImages;
	private readonly ImageList largeImages;
	private readonly int baseCount;

	// Cache: extension / file path / url -> image index.
	private readonly Dictionary<string, int> extIcons = new(StringComparer.OrdinalIgnoreCase);
	private readonly Dictionary<string, int> keyIcons = new(StringComparer.OrdinalIgnoreCase);
	private readonly Dictionary<int, int> folderImageIndex = [];

	public ExtractIcon(ImageList smallImages, ImageList largeImages) {
		this.smallImages = smallImages;
		this.largeImages = largeImages;
		baseCount = smallImages.Images.Count;

		// Force native handle creation so ImageList copies added images into the native list
		// instead of holding on to our (disposable) originals.
		_ = smallImages.Handle;
		_ = largeImages.Handle;
	}

	/// <summary>
	/// Drop all icons added since construction so repeated scans don't grow the lists forever.
	/// </summary>
	public void Reset() {
		ImageList.ImageCollection small = smallImages.Images;
		ImageList.ImageCollection large = largeImages.Images;
		for (int idx = small.Count - 1; idx >= baseCount; idx--)
			small.RemoveAt(idx);
		for (int idx = large.Count - 1; idx >= baseCount; idx--)
			large.RemoveAt(idx);
		extIcons.Clear();
		keyIcons.Clear();
		folderImageIndex.Clear();
	}

	/// <summary>True if an icon for key (file path or url) is already loaded.</summary>
	public bool TryGetCached(string key, out int iconIndex) => keyIcons.TryGetValue(key, out iconIndex);

	/// <summary>
	/// Get small and large icon associated with file extension or folder
	/// </summary>
	/// <param name="name">File name or path</param>
	/// <param name="folderIcon">true=get Folder or link icon</param>
	/// <returns>Image index</returns>
	public int GetIcon(string name, bool folderIcon) {
		string ext = Path.GetExtension(name).ToLowerInvariant();

		if (ext.Length > 0) {
			if (ext is ".ico" or ".png") {
				if (keyIcons.TryGetValue(name, out int cached))
					return cached;
				try {
					// Load a copy so the file handle is closed immediately.
					using Stream stream = File.OpenRead(name);
					using Image tempImage = Image.FromStream(stream);
					return AddImage(new Bitmap(tempImage), name);
				} catch { }
			}

			// Check if icon already loaded. Don't cache exe or lnk
			if (!folderIcon && ext != ".exe" && ext != ".lnk" && extIcons.TryGetValue(ext, out int iconIndex))
				return iconIndex;

			// Get registered file icon
			iconIndex = GetRegIcon(ext);
			if (iconIndex != -1)
				return iconIndex;
		}

		// Get shell file icon
		return GetShellIcon(name, folderIcon);
	}

	/// <summary>
	///  Get registered icons.
	/// </summary>
	private int GetRegIcon(string ext) {
		string fileAndParam = RegisteredFileType.GetIconLocation(ext);
		if (string.IsNullOrEmpty(fileAndParam))
			return -1;

		if (!RegisteredFileType.ExtractIconFromFile(fileAndParam, out Bitmap large, out Bitmap small))
			return -1;

		int iconIdx = AddPair(small, large);
		if (ext != ".exe" && ext != ".lnk")
			extIcons[ext] = iconIdx;
		return iconIdx;
	}

	/// <summary>
	/// Gets the Shell Icon for the given file.
	/// </summary>
	private int GetShellIcon(string name, bool folderIcon) {
		string ext = Path.GetExtension(name);

		// Check if icon already loaded. Don't cache exe or lnk
		if (!folderIcon && ext != ".exe" && ext != ".lnk" && extIcons.TryGetValue(ext, out int iconIndex))
			return iconIndex;

		uint flags = Shell32.SHGFI_ICON | Shell32.SHGFI_USEFILEATTRIBUTES;
		uint dwAttr = Shell32.FILE_ATTRIBUTE_NORMAL;

		if (folderIcon) {
			flags = Shell32.SHGFI_ICON | Shell32.SHGFI_OPENICON;
			dwAttr = 0;
		}
		if (ext == ".lnk")
			flags |= Shell32.SHGFI_LINKOVERLAY;

		var shfi = new Shell32.SHFILEINFO();
		uint size = (uint)System.Runtime.InteropServices.Marshal.SizeOf(shfi);
		Shell32.SHGetFileInfo(name, dwAttr, ref shfi, size, flags | Shell32.SHGFI_SMALLICON);
		if (shfi.hIcon == IntPtr.Zero)
			return -1;

		// Check if we already have folder icon.
		int iconKey = shfi.iIcon;
		if (folderIcon && folderImageIndex.TryGetValue(iconKey, out iconIndex)) {
			User32.DestroyIcon(shfi.hIcon);
			return iconIndex;
		}

		Bitmap smallImage = ToBitmapAndDestroy(shfi.hIcon);

		shfi = new Shell32.SHFILEINFO();
		Shell32.SHGetFileInfo(name, dwAttr, ref shfi, size, flags | Shell32.SHGFI_LARGEICON);
		Bitmap largeImage = shfi.hIcon != IntPtr.Zero ? ToBitmapAndDestroy(shfi.hIcon) : new Bitmap(smallImage);

		iconIndex = AddPair(smallImage, largeImage);

		// Update image index database
		if (folderIcon)
			folderImageIndex[iconKey] = iconIndex;
		else if (ext != ".exe" && ext != ".lnk")
			extIcons[ext] = iconIndex;

		return iconIndex;
	}

	private static Bitmap ToBitmapAndDestroy(IntPtr hIcon) {
		try {
			using Icon icon = Icon.FromHandle(hIcon);
			return icon.ToBitmap();
		} finally {
			User32.DestroyIcon(hIcon);
		}
	}

	/// <summary>
	/// Add image to small and large image list and return its index.
	/// Takes ownership of (disposes) newImage. When key is provided the index is cached so the
	/// same file/url is only added once (the old pixel "duplicate" check compared two freshly
	/// created Bitmap objects by reference - it never matched and leaked a Bitmap per compare).
	/// </summary>
	public int AddImage(Image newImage, string key = null) {
		if (key != null && keyIcons.TryGetValue(key, out int cached)) {
			newImage.Dispose();
			return cached;
		}
		int imageIdx;
		using (newImage) {
			imageIdx = largeImages.Images.Count;
			largeImages.Images.Add(newImage);
			smallImages.Images.Add(newImage);
		}
		if (key != null)
			keyIcons[key] = imageIdx;
		return imageIdx;
	}

	private int AddPair(Bitmap small, Bitmap large) {
		int imageIdx = largeImages.Images.Count;
		using (small)
		using (large) {
			largeImages.Images.Add(large);
			smallImages.Images.Add(small);
		}
		return imageIdx;
	}
}
