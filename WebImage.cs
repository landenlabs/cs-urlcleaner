using System.Net;
using Svg;

namespace UrlCleaner;

/// <summary>
/// Download and decode web images (favicons). Thread safe, fully async.
///
/// Replaces the old synchronous HttpWebRequest code which ran on the UI thread, did not
/// follow redirects, and decoded with Image.FromStream on a stream that was then disposed
/// (GDI+ requires the stream to stay alive for the lifetime of the Image).
/// </summary>
static class WebImage {
	const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";
	const int MaxImageBytes = 4 * 1024 * 1024;
	const int SvgRasterSize = 48;

	// One shared client for the whole app (a client per request exhausts sockets).
	private static readonly HttpClient s_http = CreateClient();

	// Limit parallel downloads so a scan of thousands of shortcuts doesn't flood the network.
	private static readonly SemaphoreSlim s_throttle = new(8);

	private static HttpClient CreateClient() {
		var handler = new SocketsHttpHandler {
			AllowAutoRedirect = true,
			MaxAutomaticRedirections = 5,
			AutomaticDecompression = DecompressionMethods.All,
			PooledConnectionLifetime = TimeSpan.FromMinutes(5),
			ConnectTimeout = TimeSpan.FromSeconds(15),
		};
		var http = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };    // per-call timeout via token
		http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
		return http;
	}

	public static bool IsWebUrl(string url) =>
		Uri.TryCreate(url, UriKind.Absolute, out Uri uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

	/// <summary>
	/// Download image. Continuations do not capture the UI context, so decoding runs on the thread pool.
	/// </summary>
	/// <returns>(image, null) on success, (null, error message) on failure. Caller owns the image.</returns>
	public static async Task<(Bitmap image, string error)> DownloadAsync(string imageUrl, TimeSpan timeout, CancellationToken ct) {
		imageUrl = WebUtility.HtmlDecode(imageUrl ?? string.Empty);
		if (!IsWebUrl(imageUrl))
			return (null, "Invalid image url " + imageUrl);

		using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
		cts.CancelAfter(timeout);
		try {
			await s_throttle.WaitAsync(cts.Token).ConfigureAwait(false);
			try {
				using HttpResponseMessage response = await s_http.GetAsync(imageUrl, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(false);
				if (!response.IsSuccessStatusCode)
					return (null, $"HTTP {(int)response.StatusCode} {response.ReasonPhrase} {imageUrl}");

				if (response.Content.Headers.ContentLength > MaxImageBytes)
					return (null, "Image too large " + imageUrl);

				byte[] data = await response.Content.ReadAsByteArrayAsync(cts.Token).ConfigureAwait(false);
				if (data.Length == 0)
					return (null, "Empty image " + imageUrl);

				string contentType = response.Content.Headers.ContentType?.MediaType ?? string.Empty;
				System.Diagnostics.Debug.WriteLine($"Image content type: {contentType} {imageUrl}");
				return (Decode(data, contentType, imageUrl), null);
			} finally {
				s_throttle.Release();
			}
		} catch (OperationCanceledException) when (!ct.IsCancellationRequested) {
			return (null, "Timed out " + imageUrl);
		} catch (OperationCanceledException) {
			throw;
		} catch (Exception ex) {
			return (null, ex.Message + " " + imageUrl);
		}
	}

	/// <summary>Decode png/ico/gif/jpg/bmp or rasterize svg into a standalone Bitmap.</summary>
	public static Bitmap Decode(byte[] data, string contentType, string sourceName) {
		using var stream = new MemoryStream(data, writable: false);
		if (IsSvg(data, contentType, sourceName)) {
			SvgDocument svgDocument = SvgDocument.Open<SvgDocument>(stream);
			return svgDocument.Draw(SvgRasterSize, SvgRasterSize);
		}

		// Copy so the bitmap no longer depends on the stream.
		using Image tempImage = Image.FromStream(stream);
		return new Bitmap(tempImage);
	}

	private static bool IsSvg(byte[] data, string contentType, string sourceName) {
		if (contentType.Contains("svg", StringComparison.OrdinalIgnoreCase)
			|| sourceName.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
			return true;
		// Sniff: servers often send svg favicons as text/plain or application/octet-stream.
		ReadOnlySpan<byte> head = data.AsSpan(0, Math.Min(data.Length, 256));
		return head.IndexOf("<svg"u8) >= 0;
	}
}
