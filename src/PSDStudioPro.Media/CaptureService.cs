using System.Diagnostics;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Media;

/// <summary>60/120fps screen, webcam, and audio recorder using FFmpeg gdigrab/dshow.</summary>
public sealed class CaptureService : ICaptureService
{
    private readonly IMediaEngine _mediaEngine;

    public CaptureService(IMediaEngine? mediaEngine = null)
    {
        _mediaEngine = mediaEngine ?? new MediaEngine();
    }

    public string BuildScreenCaptureFfmpegArgs(string outputPath, int fps = 60, bool includeAudio = true)
    {
        int clampedFps = Math.Clamp(fps, 15, 120);
        string audioPart = includeAudio ? "-f dshow -i audio=\"virtual-audio-capturer\" " : string.Empty;
        return $"-y -f gdigrab -framerate {clampedFps} -i desktop {audioPart}-c:v libx264 -preset ultrafast -pix_fmt yuv420p \"{outputPath}\"";
    }

    public async Task<bool> StartCaptureAsync(string outputPath, int fps = 60, CancellationToken ct = default)
    {
        string ffmpeg = _mediaEngine.ResolveFfmpegExecutable();
        string args = BuildScreenCaptureFfmpegArgs(outputPath, fps, includeAudio: false);
        var psi = new ProcessStartInfo
        {
            FileName = ffmpeg,
            Arguments = args,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var proc = Process.Start(psi);
        if (proc is null)
            return false;

        using CancellationTokenRegistration reg = ct.Register(() =>
        {
            try
            {
                if (!proc.HasExited)
                    proc.StandardInput.WriteLine("q");
            }
            catch
            {
                // Process already exited.
            }
        });

        await proc.WaitForExitAsync(CancellationToken.None);
        return proc.ExitCode == 0;
    }
}
