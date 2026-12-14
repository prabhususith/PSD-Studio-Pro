using System.Text;
using PSDStudioPro.Core.Contracts;
using PSDStudioPro.Core.Project;

namespace PSDStudioPro.Timeline;

/// <summary>
/// Multi-track NLE engine supporting IMAX (1.43:1/1.90:1/2.39:1) and Social (9:16/16:9/4:5/1:1)
/// dynamic aspect switching, J/K/L shuttle, ripple delete, animated captions, and silence jump-cut detection.
/// </summary>
public sealed class TimelineEngine : ITimelineEngine
{
    private readonly List<TimelineTrack> _tracks = new();

    public IReadOnlyList<TimelineTrack> Tracks => _tracks;
    public double PlayheadSeconds { get; private set; }
    public double PlaybackRate { get; private set; } = 1.0;
    public AspectRatioMode CurrentAspectMode { get; set; } = AspectRatioMode.Imax190;

    public TimelineTrack AddTrack(string name, TimelineTrackKind kind)
    {
        var track = new TimelineTrack { Name = name, Kind = kind };
        _tracks.Add(track);
        return track;
    }

    public TimelineClip AddClip(string trackId, string mediaPath, double startSeconds, double durationSeconds)
    {
        TimelineTrack track = _tracks.FirstOrDefault(t => t.Id == trackId)
            ?? throw new KeyNotFoundException($"Track {trackId} not found.");

        var clip = new TimelineClip(
            Id: Guid.NewGuid().ToString("N"),
            MediaPath: mediaPath,
            StartSeconds: Math.Max(0, startSeconds),
            DurationSeconds: Math.Max(0.01, durationSeconds),
            InPointSeconds: 0,
            OutPointSeconds: Math.Max(0.01, durationSeconds));

        track.Clips.Add(clip);
        track.Clips.Sort((a, b) => a.StartSeconds.CompareTo(b.StartSeconds));
        return clip;
    }

    public bool RippleDeleteClip(string trackId, string clipId)
    {
        TimelineTrack? track = _tracks.FirstOrDefault(t => t.Id == trackId);
        if (track is null || track.IsLocked)
            return false;

        int index = track.Clips.FindIndex(c => c.Id == clipId);
        if (index < 0)
            return false;

        TimelineClip removed = track.Clips[index];
        track.Clips.RemoveAt(index);

        for (int i = index; i < track.Clips.Count; i++)
        {
            TimelineClip c = track.Clips[i];
            track.Clips[i] = c with { StartSeconds = Math.Max(0, c.StartSeconds - removed.DurationSeconds) };
        }
        return true;
    }

    public void SetShuttleRate(double rate)
    {
        PlaybackRate = Math.Clamp(rate, -32.0, 32.0);
    }

    public void Seek(double seconds)
    {
        PlayheadSeconds = Math.Max(0.0, seconds);
    }

    public (int Width, int Height) GetCanvasDimensions(int baseLongEdge = 3840) =>
        PsdProjectDocument.ResolveDimensions(CurrentAspectMode, baseLongEdge);

    public IReadOnlyList<AnimatedCaptionSegment> GenerateWordCaptions(string transcript, double startSeconds, double wordsPerSecond = 2.5)
    {
        if (string.IsNullOrWhiteSpace(transcript) || wordsPerSecond <= 0)
            return Array.Empty<AnimatedCaptionSegment>();

        string[] words = transcript.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        double step = 1.0 / wordsPerSecond;
        var result = new List<AnimatedCaptionSegment>(words.Length);

        for (int i = 0; i < words.Length; i++)
        {
            double s = startSeconds + (i * step);
            result.Add(new AnimatedCaptionSegment(words[i], s, s + step));
        }
        return result;
    }

    public IReadOnlyList<(double Start, double End)> DetectSilenceSegments(
        ReadOnlySpan<float> monoSamples,
        int sampleRate,
        float thresholdDb = -40f,
        double minSilenceSeconds = 0.5)
    {
        if (monoSamples.IsEmpty || sampleRate <= 0)
            return Array.Empty<(double, double)>();

        float thresholdAmp = MathF.Pow(10f, thresholdDb / 20f);
        int minSamples = (int)(minSilenceSeconds * sampleRate);
        var segments = new List<(double, double)>();

        int silentStart = -1;
        for (int i = 0; i < monoSamples.Length; i++)
        {
            bool isSilent = MathF.Abs(monoSamples[i]) < thresholdAmp;
            if (isSilent && silentStart < 0)
            {
                silentStart = i;
            }
            else if (!isSilent && silentStart >= 0)
            {
                if (i - silentStart >= minSamples)
                    segments.Add(((double)silentStart / sampleRate, (double)i / sampleRate));
                silentStart = -1;
            }
        }

        if (silentStart >= 0 && monoSamples.Length - silentStart >= minSamples)
            segments.Add(((double)silentStart / sampleRate, (double)monoSamples.Length / sampleRate));

        return segments;
    }

    public string ExportYouTubeChapters(IEnumerable<(double TimeSeconds, string Title)> chapters)
    {
        var sb = new StringBuilder();
        foreach ((double time, string title) in chapters.OrderBy(c => c.TimeSeconds))
        {
            var ts = TimeSpan.FromSeconds(Math.Max(0, time));
            string stamp = ts.TotalHours >= 1
                ? $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}"
                : $"{ts.Minutes:D2}:{ts.Seconds:D2}";
            sb.AppendLine($"{stamp} {title.Trim()}");
        }
        return sb.ToString();
    }
}
