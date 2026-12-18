using System.Diagnostics;

namespace UrlCleaner;

/// <summary>
/// Process.Start(url) only works on .NET Framework; .NET (Core) defaults UseShellExecute=false.
/// </summary>
static class ShellOpen {
	/// <summary>Open a url, document or folder with its associated program.</summary>
	public static void Open(string target, string arguments = null) {
		using Process _ = Process.Start(new ProcessStartInfo(target) {
			UseShellExecute = true,
			Arguments = arguments ?? string.Empty,
		});
	}
}
