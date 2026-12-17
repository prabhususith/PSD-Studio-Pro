using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Media;

public sealed record DownloadProgressInfo(double Percent, string Speed, string Eta, string RawLine);

public sealed record MediaUrlMetadata(
    string Title,
    string Uploader,
    double DurationSeconds,
    string ThumbnailUrl,
    string? PreviewStreamUrl,
    IReadOnlyList<int> AvailableHeights,
    IReadOnlyList<int> AvailableFpsRates);

/// <summary>
/// Built-in yt-dlp + FFmpeg downloader supporting 240p-16K video, 32-320kbps audio,
/// FPS filtering, auto thumbnail/metadata inspection, cookies, SponsorBlock, aria2c, and embedded stream sniffing.
/// </summary>
public sealed partial class DownloaderService : IDownloaderService
{
    private static readonly HttpClient SnifferHttp = new() { Timeout = TimeSpan.FromSeconds(15) };
    private readonly MediaEngine _mediaEngine = new();

    public string CustomYtDlpPath { get; set; } = string.Empty;

    public IReadOnlyList<string> SupportedPlatforms { get; } = new[]
    {
        "YouTube", "YouTube Shorts", "Instagram Reels", "X (Twitter)", "TikTok", "Vimeo", "Twitch VOD", "HLS/M3U8", "DASH/MP4"
    };

    public string BuildYtDlpArguments(DownloadRequest request)
    {
        string cleanOutDir = request.OutputDirectory.TrimEnd('\\', '/');
        var args = new List<string>
        {
            "--no-warnings",
            "--newline",
            "-P", $"\"{cleanOutDir}\"",
            "-o", "\"%(title)s [%(id)s].%(ext)s\""
        };

        string ffmpegPath = _mediaEngine.ResolveFfmpegExecutable();
        if (File.Exists(ffmpegPath))
            args.Add($"--ffmpeg-location \"{Path.GetDirectoryName(ffmpegPath)}\"");

        if (request.AudioOnly)
        {
            string fmt = string.IsNullOrWhiteSpace(request.AudioFormat) ? "mp3" : request.AudioFormat.ToLowerInvariant();
            args.Add("-x");
            args.Add("--audio-format");
            args.Add(fmt);
            if (request.AudioBitrateKbps is > 0 && fmt is "mp3" or "m4a" or "aac" or "opus")
                args.Add($"--audio-quality {request.AudioBitrateKbps.Value}K");
        }
        else
        {
            string selector = BuildVideoFormatSelector(request);
            args.Add("-f");
            args.Add($"\"{selector}\"");
            string container = string.IsNullOrWhiteSpace(request.OutputContainer) ? "mp4" : request.OutputContainer.ToLowerInvariant();
            args.Add($"--merge-output-format {container}");
        }

        if (request.EmbedSubtitles)
        {
            args.Add("--write-auto-subs");
            args.Add("--sub-langs \"en.*,en\"");
            args.Add("--ignore-errors");
        }
        if (request.EmbedChapters)
            args.Add("--embed-chapters");
        if (!string.IsNullOrWhiteSpace(request.CookiesFromBrowser))
            args.Add($"--cookies-from-browser {request.CookiesFromBrowser.Trim().ToLowerInvariant()}");
        if (request.RemoveSponsorBlock)
            args.Add("--sponsorblock-remove all");
        if (!string.IsNullOrWhiteSpace(request.PlaylistItems))
        {
            args.Add("--yes-playlist");
            args.Add($"--playlist-items \"{request.PlaylistItems.Trim()}\"");
        }
        else
        {
            // Prevent downloading entire Mix/Playlist when a single video URL contains &list=...
            args.Add("--no-playlist");
        }
        if (request.UseAria2c)
            args.Add("--downloader aria2c");

        if (Uri.TryCreate(request.Url, UriKind.Absolute, out Uri? u) &&
            (u.Host.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) ||
             u.Host.Contains("youtu.be", StringComparison.OrdinalIgnoreCase)))
        {
            args.Add("--extractor-args \"youtube:player_client=android_vr,web\"");
        }

        args.Add("--no-check-certificates");
        args.Add("--continue");
        args.Add("--no-mtime");
        args.Add($"\"{request.Url}\"");
        return string.Join(" ", args);
    }

    private static string BuildVideoFormatSelector(DownloadRequest request)
    {
        string heightFilter = request.MaxHeight is > 0 ? $"[height<={request.MaxHeight.Value}]" : string.Empty;
        string fpsFilter = request.TargetFps is > 0 ? $"[fps<={request.TargetFps.Value}]" : string.Empty;

        if (request.EnsureUniversalH264Aac)
        {
            // Prefer H.264 (avc1) + AAC (mp4a) first so Windows/Android players render video natively without black screen.
            return $"bestvideo[vcodec^=avc1]{heightFilter}{fpsFilter}+bestaudio[acodec^=mp4a]/" +
                   $"bestvideo{heightFilter}{fpsFilter}+bestaudio/" +
                   $"best{heightFilter}{fpsFilter}/best";
        }

        if (request.MaxHeight is null && request.TargetFps is null)
            return request.QualityProfile;

        return $"bestvideo{heightFilter}{fpsFilter}+bestaudio/best{heightFilter}{fpsFilter}/best";
    }

    public async Task<MediaUrlMetadata> InspectMediaUrlAsync(string url, CancellationToken ct = default)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("Invalid HTTP/HTTPS URL.");

        return await Task.Run(async () =>
        {
            string ytExtra = (uri.Host.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) || uri.Host.Contains("youtu.be", StringComparison.OrdinalIgnoreCase))
                ? "--extractor-args \"youtube:player_client=android_vr,web\" " : string.Empty;
            var psi = new ProcessStartInfo
            {
                FileName = ResolveYtDlp(CustomYtDlpPath),
                Arguments = $"--dump-single-json --no-warnings --skip-download --no-playlist --no-check-certificates {ytExtra}\"{url}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Unable to launch yt-dlp.");
            using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });

            Task<string> outTask = proc.StandardOutput.ReadToEndAsync(ct);
            Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
            await Task.WhenAll(outTask, errTask);
            await proc.WaitForExitAsync(ct);

            string json = outTask.Result;
            string err = errTask.Result;
            if (proc.ExitCode != 0 || string.IsNullOrWhiteSpace(json))
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(err) ? "Metadata probe failed." : err);

            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;
            string title = root.TryGetProperty("title", out var tEl) ? tEl.GetString() ?? "Untitled" : "Untitled";
            string uploader = root.TryGetProperty("uploader", out var uEl) ? uEl.GetString() ?? "Unknown" : "Unknown";
            double dur = root.TryGetProperty("duration", out var dEl) && dEl.TryGetDouble(out double d) ? d : 0;
            string thumb = root.TryGetProperty("thumbnail", out var thEl) ? thEl.GetString() ?? string.Empty : string.Empty;
            string? previewUrl = root.TryGetProperty("url", out var pEl) ? pEl.GetString() : null;

            var heights = new SortedSet<int>();
            var fpsRates = new SortedSet<int>();
            if (root.TryGetProperty("formats", out var formats) && formats.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement f in formats.EnumerateArray())
                {
                    if (f.TryGetProperty("height", out var hEl) && hEl.ValueKind == JsonValueKind.Number && hEl.TryGetInt32(out int h) && h >= 144)
                        heights.Add(h);
                    if (f.TryGetProperty("fps", out var fEl) && fEl.ValueKind == JsonValueKind.Number && fEl.TryGetDouble(out double fps) && fps >= 10)
                        fpsRates.Add((int)Math.Round(fps));

                    if (string.IsNullOrWhiteSpace(previewUrl) &&
                        f.TryGetProperty("ext", out var extEl) && extEl.GetString() == "mp4" &&
                        f.TryGetProperty("acodec", out var acEl) && acEl.GetString() != "none" &&
                        f.TryGetProperty("vcodec", out var vcEl) && vcEl.GetString() != "none" &&
                        f.TryGetProperty("url", out var fUrlEl))
                    {
                        previewUrl = fUrlEl.GetString();
                    }
                }
            }

            return new MediaUrlMetadata(title, uploader, dur, thumb, previewUrl, heights.ToList(), fpsRates.ToList());
        }, ct);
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

        return await Task.Run(async () =>
        {
            try
            {
                using var proc = Process.Start(psi);
                if (proc is null)
                    return new DownloadResult(false, string.Empty, string.Empty, "Unable to launch yt-dlp.");

                using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
                Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);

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
                    else if (line.Contains("has already been downloaded", StringComparison.OrdinalIgnoreCase))
                        lastOutPath = line.Replace("[download]", string.Empty, StringComparison.OrdinalIgnoreCase)
                                          .Replace("has already been downloaded", string.Empty, StringComparison.OrdinalIgnoreCase)
                                          .Trim();

                    if (TryParseProgress(line, out DownloadProgressInfo? info) && info is not null)
                        progress?.Report(info);
                    else
                        progress?.Report(new DownloadProgressInfo(-1, string.Empty, string.Empty, line));
                }

                string stderr = await errTask;
                await proc.WaitForExitAsync(ct);

                if (proc.ExitCode != 0)
                {
                    // Automatic FFmpeg direct/HLS fallback if yt-dlp fails on embedded or direct stream URLs
                    string? fallbackOut = await TryFfmpegDirectFallbackAsync(request, progress, ct);
                    if (!string.IsNullOrWhiteSpace(fallbackOut))
                        return new DownloadResult(true, fallbackOut, uri.Host, null);

                    return new DownloadResult(false, string.Empty, uri.Host, stderr);
                }

                if (!request.AudioOnly && request.EnsureUniversalH264Aac && File.Exists(lastOutPath))
                    lastOutPath = await EnsurePlayableH264AacAsync(lastOutPath, progress, ct);

                return new DownloadResult(true, lastOutPath, uri.Host, null);
            }
            catch (Exception ex)
            {
                return new DownloadResult(false, string.Empty, uri.Host, ex.Message);
            }
        }, ct);
    }

    private async Task<string?> TryFfmpegDirectFallbackAsync(
        DownloadRequest request,
        IProgress<DownloadProgressInfo>? progress,
        CancellationToken ct)
    {
        try
        {
            string targetUrl = request.Url;
            if (!targetUrl.Contains(".m3u8", StringComparison.OrdinalIgnoreCase) &&
                !targetUrl.Contains(".mpd", StringComparison.OrdinalIgnoreCase) &&
                !targetUrl.Contains(".mp4", StringComparison.OrdinalIgnoreCase))
            {
                var sniffed = await ExtractEmbeddedStreamUrlsAsync(targetUrl, ct);
                if (sniffed.Count == 0) return null;
                targetUrl = sniffed[0];
            }

            string ext = request.AudioOnly ? (request.AudioFormat ?? "mp3") : (request.OutputContainer ?? "mp4");
            string outFile = Path.Combine(request.OutputDirectory, $"PSD_Stream_{DateTime.Now:yyyyMMdd_HHmmss}.{ext}");
            progress?.Report(new DownloadProgressInfo(50, "FFmpeg Fallback", "00:10", $"[fallback] Direct stream capture -> {outFile}"));

            string ffmpeg = _mediaEngine.ResolveFfmpegExecutable();
            string args = request.AudioOnly
                ? $"-y -i \"{targetUrl}\" -vn -b:a {request.AudioBitrateKbps ?? 192}k \"{outFile}\""
                : $"-y -i \"{targetUrl}\" -c:v libx264 -preset fast -pix_fmt yuv420p -c:a aac -b:a 192k -movflags +faststart \"{outFile}\"";

            var psi = new ProcessStartInfo { FileName = ffmpeg, Arguments = args, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
            using var proc = Process.Start(psi);
            if (proc is null) return null;
            using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
            await proc.StandardError.ReadToEndAsync(ct);
            await proc.WaitForExitAsync(ct);
            return proc.ExitCode == 0 && File.Exists(outFile) ? outFile : null;
        }
        catch { return null; }
    }

    private async Task<string> EnsurePlayableH264AacAsync(
        string filePath,
        IProgress<DownloadProgressInfo>? progress,
        CancellationToken ct)
    {
        try
        {
            MediaProbeResult probe = await _mediaEngine.ProbeAsync(filePath, ct);
            bool videoOk = probe.VideoCodec.Equals("h264", StringComparison.OrdinalIgnoreCase);
            bool audioOk = probe.AudioCodec.Equals("aac", StringComparison.OrdinalIgnoreCase) || probe.AudioCodec.Equals("none", StringComparison.OrdinalIgnoreCase);
            if (videoOk && audioOk)
                return filePath;

            progress?.Report(new DownloadProgressInfo(95, "Transcoding", "00:05",
                $"[encode] Converting {probe.VideoCodec}/{probe.AudioCodec} -> H.264/AAC for universal playback..."));

            string dir = Path.GetDirectoryName(filePath) ?? Environment.CurrentDirectory;
            string stem = Path.GetFileNameWithoutExtension(filePath);
            string ext = Path.GetExtension(filePath);
            string encodedPath = Path.Combine(dir, $"{stem}_h264{ext}");

            string ffmpeg = _mediaEngine.ResolveFfmpegExecutable();
            string vPart = videoOk ? "-c:v copy" : "-c:v libx264 -preset fast -crf 20 -pix_fmt yuv420p";
            string aPart = audioOk ? "-c:a copy" : "-c:a aac -b:a 192k";
            var psi = new ProcessStartInfo
            {
                FileName = ffmpeg,
                Arguments = $"-y -i \"{filePath}\" {vPart} {aPart} -movflags +faststart \"{encodedPath}\"",
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var proc = Process.Start(psi);
            if (proc is null) return filePath;
            using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
            await proc.StandardError.ReadToEndAsync(ct);
            await proc.WaitForExitAsync(ct);

            if (proc.ExitCode == 0 && File.Exists(encodedPath))
            {
                File.Delete(filePath);
                File.Move(encodedPath, filePath, overwrite: true);
                progress?.Report(new DownloadProgressInfo(100, "Done", "00:00", "[encode] H.264/AAC conversion complete."));
            }
        }
        catch
        {
            // Keep original downloaded file if ffprobe/ffmpeg transcode is unavailable.
        }
        return filePath;
    }

    public async Task<string> ProbeFormatsAsync(string url, CancellationToken ct = default)
    {
        return await Task.Run(async () =>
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
            using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
            Task<string> outTask = proc.StandardOutput.ReadToEndAsync(ct);
            Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
            await Task.WhenAll(outTask, errTask);
            await proc.WaitForExitAsync(ct);
            return string.IsNullOrWhiteSpace(outTask.Result) ? errTask.Result : outTask.Result;
        }, ct);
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

    public static string ResolveYtDlp(string? customPath = null)
    {
        string[] candidates =
        {
            customPath ?? string.Empty,
            Path.Combine(AppContext.BaseDirectory, "yt-dlp.exe"),
            Path.Combine(AppContext.BaseDirectory, "tools", "yt-dlp.exe"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "tools", "yt-dlp.exe")),
            Path.Combine(Environment.CurrentDirectory, "tools", "yt-dlp.exe")
        };
        return candidates.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c) && File.Exists(c)) ?? "yt-dlp.exe";
    }

    [GeneratedRegex(@"\[download\]\s+(\d+(?:\.\d+)?)%(?:.*?at\s+(\S+))?(?:.*?ETA\s+(\S+))?", RegexOptions.IgnoreCase)]
    private static partial Regex ProgressRegex();

    [GeneratedRegex(@"https?://[^\s""'<>]+?\.(?:m3u8|mpd|mp4|webm)(?:\?[^\s""'<>]*)?", RegexOptions.IgnoreCase)]
    private static partial Regex EmbeddedStreamRegex();
}
