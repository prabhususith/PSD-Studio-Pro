using System.Globalization;
using System.Text;

namespace PSDStudioPro.Timeline;

public sealed record SubtitleCue(int Index, double StartSeconds, double EndSeconds, string Text);

/// <summary>SubRip (.srt) and Advanced Substation Alpha (.ass) subtitle authoring, parsing, and export.</summary>
public static class SubtitleService
{
    public static string ExportSrt(IEnumerable<SubtitleCue> cues)
    {
        var sb = new StringBuilder();
        int idx = 1;
        foreach (SubtitleCue cue in cues.OrderBy(c => c.StartSeconds))
        {
            sb.AppendLine(idx.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine($"{FormatSrtTime(cue.StartSeconds)} --> {FormatSrtTime(cue.EndSeconds)}");
            sb.AppendLine(cue.Text.Trim());
            sb.AppendLine();
            idx++;
        }
        return sb.ToString();
    }

    public static string ExportAss(IEnumerable<SubtitleCue> cues, string title = "PSD Studio Pro Subtitles", int playResX = 1920, int playResY = 1080)
    {
        var sb = new StringBuilder();
        sb.AppendLine("[Script Info]");
        sb.AppendLine($"Title: {title}");
        sb.AppendLine("ScriptType: v4.00+");
        sb.AppendLine($"PlayResX: {playResX}");
        sb.AppendLine($"PlayResY: {playResY}");
        sb.AppendLine();
        sb.AppendLine("[V4+ Styles]");
        sb.AppendLine("Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding");
        sb.AppendLine("Style: Default,Segoe UI,54,&H00FFFFFF,&H000000FF,&H00000000,&H80000000,-1,0,0,0,100,100,0,0,1,2,1,2,40,40,48,1");
        sb.AppendLine();
        sb.AppendLine("[Events]");
        sb.AppendLine("Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text");
        foreach (SubtitleCue cue in cues.OrderBy(c => c.StartSeconds))
        {
            sb.AppendLine($"Dialogue: 0,{FormatAssTime(cue.StartSeconds)},{FormatAssTime(cue.EndSeconds)},Default,,0,0,0,,{cue.Text.Replace("\n", "\\N")}");
        }
        return sb.ToString();
    }

    private static string FormatSrtTime(double sec)
    {
        var ts = TimeSpan.FromSeconds(Math.Max(0, sec));
        return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2},{ts.Milliseconds:D3}";
    }

    private static string FormatAssTime(double sec)
    {
        var ts = TimeSpan.FromSeconds(Math.Max(0, sec));
        return $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds / 10:D2}";
    }
}
