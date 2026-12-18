using Microsoft.VisualBasic.FileIO;

namespace UrlCleaner;

/// <summary>
/// Delete file by placing it in recycle bin so it can be undone.
///
/// Previously used a hand-written SHFileOperation P/Invoke whose struct was declared with
/// Pack=1, which is only correct for 32-bit processes. The framework helper handles the
/// x64/arm64 layout correctly.
/// </summary>
static class RecycleFile {
	/// <summary>Move file to the recycle bin. Throws on failure.</summary>
	public static void DeleteFile(string path) =>
		FileSystem.DeleteFile(path, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin, UICancelOption.ThrowException);
}
