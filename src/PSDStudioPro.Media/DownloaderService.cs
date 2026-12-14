using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Media;

public sealed record DownloadProgressInfo(double Percent, string Speed, string Eta, string RawLine);

/// <summary>
/// Built-in yt-dlp + FFmpeg downloader supporting YouTube, Instagram, X, TikTok, Vimeo, Twitch,
/// embedded HLS/M3U8/DASH streams, browser cookies, SponsorBlock, playlist ranges, aria2c, and live progress.
/// </summary>
public sealed partial class DownloaderService : IDownloaderService
{
    private static readonly HttpClient SnifferHttp = new() { Timeout = TimeSpan.FromSeconds(15) };

    public IReadOnlyList<string> SupportedPlatforms { get; } = new[]
    {
        "YouTube", "YouTube Shorts", "Instagram Reels", "X (Twitter)", "TikTok", "Vimeo", "Twitch VOD", "HLS/M3U8", "DASH/MP4"
    };

    public string BuildYtDlpArguments(DownloadRequest request)
    {
        var args = new List<string>
        {
            "--no-warnings",
            "--newline",
            "-P", $"\"{request.OutputDirectory}\"",
            "-o", "\"%(title)s [%(id)s].%(ext)s\""
        };

        if (request.AudioOnly)
        {
            string fmt = string.IsNullOrWhiteSpace(request.AudioFormat) ? "mp3" : request.AudioFormat;
            args.Add("-x");
            args.Add("--audio-format");
            args.Add(fmt);
        }
        else
        {
            args.Add("-f");
            args.Add($"\"{request.QualityProfile}\"");
            args.Add("--merge-output-format");
            args.Add("mp4");
        }

        if (request.EmbedSubtitles)
            args.Add("--write-auto-subs");
        if (request.EmbedChapters)
            args.Add("--embed-chapters");
        if (!string.IsNullOrWhiteSpace(request.CookiesFromBrowser))
            args.Add($"--cookies-from-browser {request.CookiesFromBrowser.Trim().ToLowerInvariant()}");
        if (request.RemoveSponsorBlock)
            args.Add("--sponsorblock-remove all");
        if (!string.IsNullOrWhiteSpace(request.PlaylistItems))
            args.Add($"--playlist-items \"{request.PlaylistItems.Trim()}\"");
        if (request.UseAria2c)
            args.Add("--downloader aria2c");

        args.Add($"\"{request.Url}\"");
        return string.Join(" ", args);
    }

    public Task<DownloadResult> EnqueueDownloadAsync(DownloadRequest request, CancellationToken ct = default) =>
        EnqueueDownloadWithProgressAsync(request, null, ct);

    public async Task<DownloadResult> EnqueueDownloadWithProgressAsync(
        DownloadRequest request,
        IProgress<DownloadProgressInfo>? progress,
        CancellationToken ct = default)
    {
        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return new DownloadResult(false, string.Empty, string.Empty, "Invalid HTTP/HTTPS media URL.");
        }

        Directory.CreateDirectory(request.OutputDirectory);
        string ytDlp = ResolveYtDlp();
        string args = BuildYtDlpArguments(request);

        var psi = new ProcessStartInfo
        {
            FileName = ytDlp,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using var proc = Process.Start(psi);
            if (proc is null)
                return new DownloadResult(false, string.Empty, string.Empty, "Unable to launch yt-dlp.");

            string lastOutPath = request.OutputDirectory;
            while (!proc.StandardOutput.EndOfStream)
            {
                ct.ThrowIfCancellationRequested();
                string? line = await proc.StandardOutput.ReadLineAsync(ct);
                if (line is null) continue;

                if (line.Contains("Destination:", StringComparison.OrdinalIgnoreCase))
                    lastOutPath = line.Split("Destination:", 2)[1].Trim();
                else if (line.Contains("Merging formats into", StringComparison.OrdinalIgnoreCase))
                    lastOutPath = line.Split("Merging formats into", 2)[1].Trim().Trim('"');

                if (TryParseProgress(line, out DownloadProgressInfo? info) && info is not null)
                    progress?.Report(info);
                else
                    progress?.Report(new DownloadProgressInfo(-1, string.Empty, string.Empty, line));
            }

            string stderr = await proc.StandardError.ReadToEndAsync(ct);
            await proc.WaitForExitAsync(ct);

            return proc.ExitCode == 0
                ? new DownloadResult(true, lastOutPath, uri.Host, null)
                : new DownloadResult(false, string.Empty, uri.Host, stderr);
        }
        catch (Exception ex)
        {
            return new DownloadResult(false, string.Empty, uri.Host, ex.Message);
        }
    }

    public async Task<string> ProbeFormatsAsync(string url, CancellationToken ct = default)
    {
        var psi = new ProcessStartInfo
        {
            FileName = ResolveYtDlp(),
            Arguments = $"--no-warnings -F \"{url}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Unable to launch yt-dlp.");
        string stdout = await proc.StandardOutput.ReadToEndAsync(ct);
        string stderr = await proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);
        return string.IsNullOrWhiteSpace(stdout) ? stderr : stdout;
    }

    public async Task<IReadOnlyList<string>> ExtractEmbeddedStreamUrlsAsync(string webpageUrl, CancellationToken ct = default)
    {
        if (!Uri.TryCreate(webpageUrl, UriKind.Absolute, out Uri? uri))
            return Array.Empty<string>();

        string html = await SnifferHttp.GetStringAsync(uri, ct);
        var matches = EmbeddedStreamRegex().Matches(html);
        return matches.Select(m => m.Value.Trim('"', '\'', ' ')).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static bool TryParseProgress(string line, out DownloadProgressInfo? info)
    {
        Match m = ProgressRegex().Match(line);
        if (m.Success && double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
        {
            info = new DownloadProgressInfo(pct, m.Groups[2].Value, m.Groups[3].Value, line);
            return true;
        }
        info = null;
        return false;
    }

    private static string ResolveYtDlp()
    {
        string[] candidates =
        {
            Path.Combine(AppContext.BaseDirectory, "yt-dlp.exe"),
            Path.Combine(AppContext.BaseDirectory, "tools", "yt-dlp.exe"),
            Path.Combine(Environment.CurrentDirectory, "tools", "yt-dlp.exe")
        };
        return candidates.FirstOrDefault(File.Exists) ?? "yt-dlp.exe";
    }

    [GeneratedRegex(@"\[download\]\s+(\d+(?:\.\d+)?)%.*?at\s+(\S+).*?ETA\s+(\S+)", RegexOptions.IgnoreCase)]
    private static partial Regex ProgressRegex();

    [GeneratedRegex(@"https?://[^\s""'<>]+?\.(?:m3u8|mpd|mp4|webm)(?:\?[^\s""'<>]*)?", RegexOptions.IgnoreCase)]
    private static partial Regex EmbeddedStreamRegex();
}
