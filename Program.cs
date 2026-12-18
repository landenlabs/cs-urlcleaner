namespace UrlCleaner;

static class Program {
	/// <summary>
	/// URL cleaner program entry point.
	///
	/// Author: Dennis Lang - 2011
	/// https://landenlabs.com/
	/// </summary>
	[STAThread]
	static void Main() {
		// Applies ApplicationVisualStyles / HighDpiMode / DefaultFont from the csproj.
		ApplicationConfiguration.Initialize();
		Application.Run(new UrlCleaner());
	}
}
