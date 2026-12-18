<table border="0">
  <tr>
    <td>
      <!-- VERSION -->v1.7.0<br>
      <!-- DATE -->18-Dec-2026<br>
      Windows<br>
      <a href="https://landenlabs.com/index.html">Home</a>
    </td>
    <td>
      <a href="https://landenlabs.com/index.html">
        <img src="screens/landenlabs.webp" width="300" alt="Logo">
      </a>
    </td>
  </tr>
</table>

# UrlCleaner

**UrlCleaner** is a (URL) Uniform Resource Locator shortcut cleaner for Windows. It finds Internet Shortcut (`*.url`)
files, verifies that each web link still loads, and makes it easy to delete the broken ones.

Dragging the address bar of a web browser onto the desktop (or into any folder) creates a `.url` shortcut. It's a
quick way to save a page without managing browser bookmarks, and the shortcut opens in whatever browser is the current
default. Over time these shortcuts pile up and many of them go stale. UrlCleaner finds them, checks them and cleans
them up.

**Quick links:** [Download](#download) · [Using UrlCleaner](#using-urlcleaner) · [Web page](https://landenlabs.com/cs-urlcleaner/urlcleaner.html) · [Report an issue](https://github.com/landenlabs/cs-urlcleaner/issues)

![UrlCleaner main screen](screens/main-screen.png)

---

## Features

- **Scan** one or more folders (separate with `;`) recursively for `*.url` files. Folders and files are read in
  parallel, and include/exclude patterns (plain text or regular expressions) pick which urls to keep.
- **Verify** all, selected, or a double-clicked url: the url is checked for being well formed, its host is looked up in
  DNS (in parallel for the whole batch), then the page is loaded in an embedded WebView2 browser. Status, image and
  link counts, page count and load time are shown for each url.
- **Color coding**: rows that load are shaded light green, failures are shaded light red and checked for deletion.
  A sound plays on success or failure (can be muted).
- **Icons**: shows the shortcut's current desktop icon and the site's web icon (favicon). Save the web icon as
  `.ico`/`.png`, or set it as the shortcut's icon.
- **Clean up**: sort by any column, delete checked shortcuts to the Recycle Bin, copy them by drag and drop or
  **Copy**, find duplicate urls, and find text in the list (`Ctrl+F`).

---

## Creating url shortcuts

Drag the url from the browser's address bar to your desktop or a folder:

![Drag a url from the browser to the desktop](screens/browser-drag.png)

---

## Using UrlCleaner

![UrlCleaner steps](screens/steps.png)

1. **Path** — enter the directories to search, separated by `;`, or use **Path...** to pick one.
2. **Scan** — find all `*.url` files. The gear button <img src="screens/gear.png" height="20" alt="gear"> opens the
   options to set the url patterns to include or exclude.
3. **Verify** — **Verify All**, **Verify Selected**, or double-click a row to verify a single url. **Abort** stops the
   verification. The page of the selected url is shown in the browser panel on the right.
4. **Review** — sort by any column and check or uncheck the rows to delete. Failed rows are checked automatically.
5. **Checked** — **Delete** moves the checked shortcuts to the Recycle Bin (and logs them), **Copy** copies their paths.
6. **Icons** — **Save Icon...** saves the site's web icon to disk; **Set to Icon** or **Set to Web** sets it as the
   shortcut's icon. *Set to Icon* is the more reliable choice. If the desktop doesn't show the new icon, Windows' icon
   cache (`Iconcache.db`) may need refreshing.

The **TimeOut Seconds** field sets how long to wait for each page to load.

### Options

The options dialog sets which url web addresses are included or excluded by the scan. Patterns can be simple text or
regular expressions, for example `.` matches any character, `+` one or more of the previous, `*` zero or more of the
previous.

![Options dialog](screens/options-dialog.png)

### Find

`Ctrl+F` opens the Find dialog to search the list.

![Find dialog](screens/find-dialog.png)

---

## Download

Windows 10/11 (x64 or arm64). Needs the
[Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/), which is included with
Windows 11.

The executables are self-contained: no install or .NET runtime needed.

| Download | What it is |
| --- | --- |
| [UrlCleaner.exe](https://github.com/landenlabs/cs-urlcleaner/releases/latest/download/UrlCleaner.exe) | Portable single-file x64 exe: just run it |
| [All releases](https://github.com/landenlabs/cs-urlcleaner/releases) | x64 and arm64 portable zips, release notes and older versions |

---

## Settings

Settings are stored in `%APPDATA%\UrlCleaner.dat`, deleted shortcuts are logged to `%APPDATA%\UrlCleaner.log`, and
the browser profile is kept in `%LOCALAPPDATA%\UrlCleaner\WebView2`.

---

## Building from source

- Requires the **.NET 10 SDK** (`net10.0-windows`).
- Build with Visual Studio (`UrlCleaner.sln`) or `dotnet build`, then `dotnet run`.

### Publishing a single-file build

`build.bat` produces a self-contained, single-file executable and copies it to `%BINDIR%` or the given folder:

```bat
build.bat c:\opt\bin          :: publish single-file x64 exe and copy it to c:\opt\bin
build.bat c:\opt\bin arm64    :: arm64 build
```

### Releases

The version lives in one place, `<Version>` in `UrlCleaner.csproj`; the app reads it from the assembly at runtime.
`set-version.ps1` (from the `common` repo) updates it along with `VERSION` and this README, then commits, tags
`vX.Y.Z` and pushes.

```powershell
..\..\..\common\set-version.ps1 1.7.1 bug fixes
```

Pushing a `v*` tag runs [.github/workflows/build.yml](.github/workflows/build.yml), which builds the x64 and arm64
executables and attaches `UrlCleaner.exe` and the portable zips to a GitHub release.

---

## History

| Version | Changes |
| --- | --- |
| v1.7 | Migrated to .NET 10 and WebView2, parallel scan and DNS lookups, x64/arm64 builds and GitHub releases. |
| v1.6 (Nov 2014) | Fixed icon loading and page count stats, added blank page count column and url page load details. |
| v1.4 | First version published on the web. |

---

## Feedback

Found a bug or have a suggestion? [Open an issue](https://github.com/landenlabs/cs-urlcleaner/issues).

## License

Licensed under the **Apache License, Version 2.0**. See [LICENSE](LICENSE) for the full text.

`GetIcons/IconUtil.cs` is derived from Mono's `System.Drawing` icon code, Copyright (C) 2002 Ximian, Inc. and
(C) 2004-2008 Novell, Inc., under the MIT license (see the file header).
Uses [Microsoft.Web.WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2) and
[Svg](https://www.nuget.org/packages/Svg).

## Author

**Dennis Lang** — LanDen Labs (2009-2026)
<https://landenlabs.com> · <https://github.com/landenlabs/cs-urlcleaner>
