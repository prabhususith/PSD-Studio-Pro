using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Media;

/// <summary>FFmpeg and FFprobe media engine supporting NVENC, AMF, QSV, ProRes, DNxHR, and DCP.</summary>
public sealed class MediaEngine : IMediaEngine
{
    private static readonly IReadOnlyDictionary<HardwareEncoderBackend, (string VideoCodec, string ExtraArgs)> CodecMap =
        new Dictionary<HardwareEncoderBackend, (string, string)>
        {
            [HardwareEncoderBackend.SoftwareX264] = ("libx264", "-preset medium -crf 18 -pix_fmt yuv420p"),
            [HardwareEncoderBackend.SoftwareX265] = ("libx265", "-preset medium -crf 20 -pix_fmt yuv420p"),
            [HardwareEncoderBackend.Nvenc] = ("h264_nvenc", "-preset p5 -rc vbr -cq 19 -pix_fmt yuv420p"),
            [HardwareEncoderBackend.Amf] = ("h264_amf", "-quality balanced -pix_fmt yuv420p"),
            [HardwareEncoderBackend.Qsv] = ("h264_qsv", "-preset medium -pix_fmt yuv420p"),
            [HardwareEncoderBackend.ProRes4444Xq] = ("prores_ks", "-profile:v 5 -pix_fmt yuva444p10le"),
            [HardwareEncoderBackend.DnxHr] = ("dnxhd", "-profile:v dnxhr_hqx -pix_fmt yuv422p10le"),
            [HardwareEncoderBackend.DciDcpJpeg2000] = ("libopenjpeg", "-pix_fmt xyz12le")
        };

    public string CustomFfmpegPath { get; set; } = string.Empty;

    public string ResolveFfmpegExecutable() => ResolveBinary("ffmpeg.exe", new[]
    {
        CustomFfmpegPath,
        Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe"),
        Path.Combine(AppContext.BaseDirectory, "tools", "ffmpeg.exe"),
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "tools", "ffmpeg.exe")),
        Path.Combine(Environment.CurrentDirectory, "tools", "ffmpeg.exe"),
        @"C:\Program Files\KMPlayer\ffmpeg.exe"
    });

    public string ResolveFfprobeExecutable() => ResolveBinary("ffprobe.exe", new[]
    {
        Path.Combine(AppContext.BaseDirectory, "ffprobe.exe"),
        Path.Combine(AppContext.BaseDirectory, "tools", "ffprobe.exe"),
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "tools", "ffprobe.exe")),
        Path.Combine(Environment.CurrentDirectory, "tools", "ffprobe.exe")
    });

    public double ComputeSeekPositionSeconds(double clickX, double controlActualWidth, double durationSeconds)
    {
        if (controlActualWidth <= 0 || durationSeconds <= 0)
            return 0.0;
        double ratio = Math.Clamp(clickX / controlActualWidth, 0.0, 1.0);
        return ratio * durationSeconds;
    }

    public async Task<MediaProbeResult> ProbeAsync(string filePath, CancellationToken ct = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Media file not found.", filePath);

        string ffprobe = ResolveFfprobeExecutable();
        var psi = new ProcessStartInfo
        {
            FileName = ffprobe,
            Arguments = $"-v quiet -print_format json -show_format -show_streams \"{filePath}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffprobe.");
        using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
        Task<string> outTask = proc.StandardOutput.ReadToEndAsync(ct);
        Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
        await Task.WhenAll(outTask, errTask);
        await proc.WaitForExitAsync(ct);
        string stdout = outTask.Result;
        string stderr = errTask.Result;

        if (proc.ExitCode != 0 || string.IsNullOrWhiteSpace(stdout))
            throw new InvalidOperationException($"ffprobe failed (exit {proc.ExitCode}): {stderr}");

        using JsonDocument doc = JsonDocument.Parse(stdout);
        double duration = 0;
        if (doc.RootElement.TryGetProperty("format", out JsonElement fmt) &&
            fmt.TryGetProperty("duration", out JsonElement durEl) &&
            double.TryParse(durEl.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsedDur))
        {
            duration = parsedDur;
        }

        int width = 0, height = 0, audioChannels = 0, sampleRate = 48000;
        double fps = 24.0;
        string vCodec = "none", aCodec = "none";

        if (doc.RootElement.TryGetProperty("streams", out JsonElement streams))
        {
            foreach (JsonElement s in streams.EnumerateArray())
            {
                string? codecType = s.TryGetProperty("codec_type", out JsonElement ctEl) ? ctEl.GetString() : null;
                if (codecType == "video" && vCodec == "none")
                {
                    vCodec = s.TryGetProperty("codec_name", out JsonElement cn) ? cn.GetString() ?? "unknown" : "unknown";
                    width = s.TryGetProperty("width", out JsonElement w) ? w.GetInt32() : 0;
                    height = s.TryGetProperty("height", out JsonElement h) ? h.GetInt32() : 0;
                    if (s.TryGetProperty("r_frame_rate", out JsonElement rfr))
                        fps = ParseFrameRate(rfr.GetString());
                }
                else if (codecType == "audio" && aCodec == "none")
                {
                    aCodec = s.TryGetProperty("codec_name", out JsonElement cn) ? cn.GetString() ?? "unknown" : "unknown";
                    audioChannels = s.TryGetProperty("channels", out JsonElement ch) ? ch.GetInt32() : 2;
                    if (s.TryGetProperty("sample_rate", out JsonElement sr) &&
                        int.TryParse(sr.GetString(), out int parsedSr))
                        sampleRate = parsedSr;
                }
            }
        }

        return new MediaProbeResult(filePath, duration, width, height, fps, vCodec, aCodec, audioChannels, sampleRate);
    }

    public async Task<bool> TranscodeAsync(MediaExportRequest request, CancellationToken ct = default)
    {
        string ffmpeg = ResolveFfmpegExecutable();
        (string vCodec, string extra) = CodecMap[request.Backend];
        string scaleFilter = $"scale={request.Width}:{request.Height}:flags=lanczos";
        string vf = string.IsNullOrWhiteSpace(request.ExtraFilterGraph)
            ? scaleFilter
            : $"{scaleFilter},{request.ExtraFilterGraph}";

        string args = $"-y -i \"{request.InputPath}\" -vf \"{vf}\" -r {request.Fps.ToString(CultureInfo.InvariantCulture)} " +
                      $"-c:v {vCodec} {extra} -c:a {request.AudioCodec} -b:a {request.AudioBitrateKbps}k \"{request.OutputPath}\"";

        var psi = new ProcessStartInfo
        {
            FileName = ffmpeg,
            Arguments = args,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffmpeg.");
        using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
        Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);
        await errTask;
        return proc.ExitCode == 0;
    }

    /// <summary>Converts a video clip into an optimized animated GIF using FFmpeg palettegen/paletteuse.</summary>
    public async Task<bool> ConvertVideoToGifAsync(string inputPath, string outputGifPath, int fps = 15, int width = 640, CancellationToken ct = default)
    {
        string ffmpeg = ResolveFfmpegExecutable();
        string args = $"-y -i \"{inputPath}\" -vf \"fps={Math.Clamp(fps, 5, 30)},scale={Math.Max(160, width)}:-1:flags=lanczos,split[s0][s1];[s0]palettegen[p];[s1][p]paletteuse\" \"{outputGifPath}\"";
        var psi = new ProcessStartInfo { FileName = ffmpeg, Arguments = args, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffmpeg.");
        using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
        Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);
        await errTask;
        return proc.ExitCode == 0;
    }

    /// <summary>Extracts high-quality MP3 audio from any video file.</summary>
    public async Task<bool> ExtractAudioMp3Async(string inputPath, string outputMp3Path, int bitrateKbps = 320, CancellationToken ct = default)
    {
        string ffmpeg = ResolveFfmpegExecutable();
        string args = $"-y -i \"{inputPath}\" -vn -c:a libmp3lame -b:a {Math.Clamp(bitrateKbps, 32, 320)}k \"{outputMp3Path}\"";
        var psi = new ProcessStartInfo { FileName = ffmpeg, Arguments = args, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffmpeg.");
        using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
        Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);
        await errTask;
        return proc.ExitCode == 0;
    }

    /// <summary>Computes SHA-256 integrity hash for any media file.</summary>
    public static string ComputeFileSha256(string filePath)
    {
        using var fs = File.OpenRead(filePath);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(fs)).ToLowerInvariant();
    }

    /// <summary>Generates a 3x3 storyboard contact-sheet PNG from any video using FFmpeg.</summary>
    public async Task<bool> GenerateThumbnailSheetAsync(string inputPath, string outputPngPath, int cols = 3, int rows = 3, CancellationToken ct = default)
    {
        string ffmpeg = ResolveFfmpegExecutable();
        string args = $"-y -i \"{inputPath}\" -vf \"fps=1/5,scale=320:-1,tile={cols}x{rows}\" -frames:v 1 \"{outputPngPath}\"";
        var psi = new ProcessStartInfo { FileName = ffmpeg, Arguments = args, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffmpeg.");
        using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
        Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);
        await errTask;
        return proc.ExitCode == 0;
    }

    /// <summary>Burns an .srt subtitle file directly onto a video via FFmpeg.</summary>
    public async Task<bool> BurnSubtitlesAsync(string inputPath, string srtPath, string outputPath, CancellationToken ct = default)
    {
        string ffmpeg = ResolveFfmpegExecutable();
        string escapedSrt = srtPath.Replace("\\", "/").Replace(":", "\\:");
        string args = $"-y -i \"{inputPath}\" -vf \"subtitles='{escapedSrt}'\" -c:v libx264 -preset fast -pix_fmt yuv420p -c:a copy \"{outputPath}\"";
        var psi = new ProcessStartInfo { FileName = ffmpeg, Arguments = args, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start ffmpeg.");
        using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });
        Task<string> errTask = proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);
        await errTask;
        return proc.ExitCode == 0;
    }

    /// <summary>Builds a Picture-in-Picture (PiP) FFmpeg overlay command combining two video files.</summary>
    public static string BuildPipOverlayArgs(string mainVideoPath, string pipVideoPath, string outputPath, int pipWidth = 420) =>
        $"-y -i \"{mainVideoPath}\" -i \"{pipVideoPath}\" -filter_complex \"[1:v]scale={pipWidth}:-1[pip];[0:v][pip]overlay=W-w-24:H-h-24[outv]\" -map \"[outv]\" -map 0:a? -c:v libx264 -preset fast -pix_fmt yuv420p -c:a aac \"{outputPath}\"";

    private static double ParseFrameRate(string? rate)
    {
        if (string.IsNullOrWhiteSpace(rate))
            return 24.0;
        string[] parts = rate.Split('/');
        if (parts.Length == 2 &&
            double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double num) &&
            double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double den) &&
            den > 0)
            return num / den;
        return double.TryParse(rate, NumberStyles.Float, CultureInfo.InvariantCulture, out double direct) ? direct : 24.0;
    }

    private static string ResolveBinary(string exeName, IEnumerable<string> candidates)
    {
        foreach (string c in candidates)
        {
            if (File.Exists(c))
                return c;
        }
        return exeName;
    }
}
