using System.Diagnostics;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Media;

/// <summary>Built-in yt-dlp + FFmpeg downloader for YouTube, Instagram, X, TikTok, Vimeo, Twitch, and HLS/DASH.</summary>
public sealed class DownloaderService : IDownloaderService
{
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

        args.Add($"\"{request.Url}\"");
        return string.Join(" ", args);
    }

    public async Task<DownloadResult> EnqueueDownloadAsync(DownloadRequest request, CancellationToken ct = default)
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

            string stdout = await proc.StandardOutput.ReadToEndAsync(ct);
            string stderr = await proc.StandardError.ReadToEndAsync(ct);
            await proc.WaitForExitAsync(ct);

            return proc.ExitCode == 0
                ? new DownloadResult(true, request.OutputDirectory, uri.Host, null)
                : new DownloadResult(false, string.Empty, uri.Host, string.IsNullOrWhiteSpace(stderr) ? stdout : stderr);
        }
        catch (Exception ex)
        {
            return new DownloadResult(false, string.Empty, uri.Host, ex.Message);
        }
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
}
