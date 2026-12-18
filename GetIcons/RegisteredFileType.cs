using Microsoft.Win32;

namespace UrlCleaner;

/// <summary>
/// Class used to access registered file type icons.
///
/// Original code found on the web, author not known.
/// Used by: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
static class RegisteredFileType {

	/// <summary>
	/// Look up the DefaultIcon ("file,index") registered for a file extension.
	/// Done lazily per extension - the old code walked every key under HKEY_CLASSES_ROOT
	/// on startup (slow) and leaked the OpenWithProgIds registry handles.
	/// </summary>
	/// <returns>Icon location or null if none registered.</returns>
	public static string GetIconLocation(string ext) {
		if (string.IsNullOrEmpty(ext) || ext[0] != '.')
			return null;
		try {
			using RegistryKey rkFileType = Registry.ClassesRoot.OpenSubKey(ext);
			if (rkFileType?.GetValue("") is not { } defaultValue)
				return null;

			string progId = defaultValue.ToString();
			using (RegistryKey rkOpenWith = rkFileType.OpenSubKey("OpenWithProgIds")) {
				string[] openWithProgIds = rkOpenWith?.GetValueNames();
				if (openWithProgIds is { Length: > 0 } && !string.IsNullOrEmpty(openWithProgIds[0]))
					progId = openWithProgIds[0];
			}

			using RegistryKey rkFileIcon = Registry.ClassesRoot.OpenSubKey(progId + "\\DefaultIcon");
			// Clear all unnecessary " sign in the string to avoid error.
			return rkFileIcon?.GetValue("")?.ToString()?.Replace("\"", "");
		} catch (Exception ex) {
			System.Diagnostics.Debug.WriteLine($"Registry icon lookup failed for {ext}: {ex.Message}");
			return null;
		}
	}

	/// <summary>
	/// Extract the small and large icon images from file.
	/// </summary>
	/// <param name="fileAndParam">path\file,# ex: "C:\\Program Files\\conf.exe,1".</param>
	/// <returns>true if both images extracted. Caller owns (must dispose) the bitmaps.</returns>
	public static bool ExtractIconFromFile(string fileAndParam, out Bitmap largeImage, out Bitmap smallImage) {
		largeImage = smallImage = null;
		var (fileName, iconIndex) = GetEmbeddedIconInfo(fileAndParam);
		if (string.IsNullOrEmpty(fileName))
			return false;

		IntPtr[] hLarge = [IntPtr.Zero];
		IntPtr[] hSmall = [IntPtr.Zero];
		try {
			uint readIconCount = Shell32.ExtractIconEx(fileName, iconIndex, hLarge, hSmall, 1);
			if (readIconCount > 0 && hLarge[0] != IntPtr.Zero && hSmall[0] != IntPtr.Zero) {
				using (Icon icon = Icon.FromHandle(hLarge[0]))
					largeImage = icon.ToBitmap();
				using (Icon icon = Icon.FromHandle(hSmall[0]))
					smallImage = icon.ToBitmap();
				return true;
			}
		} catch (Exception ex) {
			System.Diagnostics.Debug.WriteLine($"ExtractIconEx failed for {fileAndParam}: {ex.Message}");
			largeImage?.Dispose();
			largeImage = null;
		} finally {
			// Release native icons (old code destroyed hLarge twice and leaked hSmall).
			if (hLarge[0] != IntPtr.Zero)
				User32.DestroyIcon(hLarge[0]);
			if (hSmall[0] != IntPtr.Zero)
				User32.DestroyIcon(hSmall[0]);
		}
		return false;
	}

	/// <summary>
	/// Parses "C:\\Program Files\\NetMeeting\\conf.exe,1" into file name and icon index.
	/// Environment variables (%SystemRoot%...) are expanded.
	/// </summary>
	private static (string fileName, int iconIndex) GetEmbeddedIconInfo(string fileAndParam) {
		if (string.IsNullOrEmpty(fileAndParam))
			return (null, 0);

		string fileName = fileAndParam;
		int iconIndex = 0;
		int commaIndex = fileAndParam.LastIndexOf(',');
		if (commaIndex > 0 && int.TryParse(fileAndParam.AsSpan(commaIndex + 1).Trim(), out int idx)) {
			fileName = fileAndParam[..commaIndex];
			iconIndex = idx;	// negative values are resource ids, which ExtractIconEx supports.
		}
		return (Environment.ExpandEnvironmentVariables(fileName.Trim()), iconIndex);
	}
}
