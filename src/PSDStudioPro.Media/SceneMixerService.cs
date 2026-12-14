namespace PSDStudioPro.Media;

/// <summary>OBS-style multi-source scene mixer building composite Screen + Webcam PiP + Mic + Desktop Audio FFmpeg graphs.</summary>
public static class SceneMixerService
{
    public static string BuildMultiSourceSceneArgs(
        string outputPath,
        int fps = 60,
        bool includeWebcamPip = true,
        string webcamDeviceName = "Integrated Camera",
        string micDeviceName = "Microphone",
        int pipWidth = 320)
    {
        int clampedFps = Math.Clamp(fps, 15, 120);
        if (!includeWebcamPip)
        {
            return $"-y -f gdigrab -framerate {clampedFps} -i desktop -f dshow -i audio=\"{micDeviceName}\" -c:v libx264 -preset ultrafast -pix_fmt yuv420p -c:a aac \"{outputPath}\"";
        }

        return $"-y -f gdigrab -framerate {clampedFps} -i desktop -f dshow -i video=\"{webcamDeviceName}\":audio=\"{micDeviceName}\" " +
               $"-filter_complex \"[1:v]scale={pipWidth}:-1[pip];[0:v][pip]overlay=W-w-24:H-h-24[outv]\" " +
               $"-map \"[outv]\" -map 1:a -c:v libx264 -preset ultrafast -pix_fmt yuv420p -c:a aac \"{outputPath}\"";
    }
}
