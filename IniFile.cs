using System.Runtime.InteropServices;
using System.Text;

namespace UrlCleaner;

/// <summary>
/// Read and write .ini files which have the same structure as URL files.
///
/// Reading is done with a managed parser so it is thread-safe (used by the parallel scan),
/// does not truncate long values (GetPrivateProfileString was limited to 255 chars) and
/// reads the whole file once instead of once per key.
/// Writing still uses WritePrivateProfileString so the rest of the file is preserved.
///
/// Example of Url files:
///
///     [{000214A0-0000-0000-C000-000000000046}]
///     Prop3=19,0
///     [InternetShortcut]
///     URL=steam://rungameid/34330
///     IDList=
///     IconFile=C:\Program Files (x86)\Steam\steam\games\71a76cd2fbcd1457887fe57727aa10e5e1ce2ea4.ico
///     IconIndex=0
///
/// Another example:
///     [InternetShortcut]
///     URL=http://technet.microsoft.com/en-us/library/cc723564.aspx
/// </summary>
sealed partial class IniFile(string filePath) {
	[LibraryImport("kernel32", EntryPoint = "WritePrivateProfileStringW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static partial bool WritePrivateProfileString(string section, string key, string val, string filePath);

	// section -> (key -> value), loaded lazily on first Read.
	private Dictionary<string, Dictionary<string, string>> sections;

	public string FilePath { get; } = filePath;

	public void Write(string section, string key, string value) {
		if (!WritePrivateProfileString(section, key, value, FilePath))
			throw new IOException($"Failed to write [{section}] {key} to {FilePath}", Marshal.GetLastPInvokeError());
		sections = null;	// force re-read
	}

	/// <summary>Return value of key in section, or empty string if missing.</summary>
	public string Read(string section, string key) {
		sections ??= Load(FilePath);
		return sections.TryGetValue(section, out var keys) && keys.TryGetValue(key, out var value) ? value : string.Empty;
	}

	private static Dictionary<string, Dictionary<string, string>> Load(string path) {
		var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> current = null;

		using var reader = new StreamReader(path, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
		while (reader.ReadLine() is { } rawLine) {
			ReadOnlySpan<char> line = rawLine.AsSpan().Trim();
			if (line.IsEmpty || line[0] == ';')
				continue;

			if (line[0] == '[') {
				int end = line.IndexOf(']');
				string name = (end > 0 ? line[1..end] : line[1..]).Trim().ToString();
				if (!result.TryGetValue(name, out current)) {
					current = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					result[name] = current;
				}
				continue;
			}

			int eq = line.IndexOf('=');
			if (current != null && eq > 0) {
				// First occurrence wins (same as GetPrivateProfileString).
				current.TryAdd(line[..eq].Trim().ToString(), line[(eq + 1)..].Trim().ToString());
			}
		}
		return result;
	}
}
