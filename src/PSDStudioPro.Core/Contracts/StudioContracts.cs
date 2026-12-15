namespace PSDStudioPro.Core.Contracts;

/// <summary>Supported 4-tier adaptive UI experience modes.</summary>
public enum ExperienceMode
{
    Basic,
    Moderate,
    Recommended,
    Advanced
}

/// <summary>Feature capabilities gated or surfaced by experience mode.</summary>
public enum StudioFeature
{
    TrimAndSplit,
    QuickDownload,
    MediaPlayer,
    SocialPresets,
    MultiTrackTimeline,
    AutoCaptions,
    AutoReframe,
    AudioEqAndDucking,
    BatchConverter,
    ColorWheels,
    SpatialAudioMixer,
    DubbingAdr,
    Animation2D3D,
    ImageStudio,
    NodeVfxGraph,
    MoCapViewport,
    Imax12ChAndAdmBwf,
    AcesHdrScopes,
    SpectralRepair,
    Eq31Band,
    AiStudio,
    ScriptPluginConsole
}

/// <summary>Supported IMAX, Cinema, and Social aspect ratio presets.</summary>
public enum AspectRatioMode
{
    Imax143,
    Imax190,
    Scope239,
    Landscape169,
    Vertical916,
    Portrait45,
    Square11
}

/// <summary>Supported color science pipelines.</summary>
public enum ColorSpacePipeline
{
    ACEScct,
    Rec709,
    Rec2020,
    DciP3,
    HdrPq2084,
    HdrHlg
}

/// <summary>Supported spatial audio bus layouts.</summary>
public enum SpatialBusLayout
{
    Stereo,
    Surround51,
    Surround71,
    Atmos714,
    Atmos916,
    Imax12Ch
}

/// <summary>Hardware acceleration encoder backends.</summary>
public enum HardwareEncoderBackend
{
    SoftwareX264,
    SoftwareX265,
    Nvenc,
    Amf,
    Qsv,
    ProRes4444Xq,
    DnxHr,
    DciDcpJpeg2000
}

public sealed record MediaProbeResult(
    string FilePath,
    double DurationSeconds,
    int Width,
    int Height,
    double Fps,
    string VideoCodec,
    string AudioCodec,
    int AudioChannels,
    int SampleRate);

public sealed record MediaExportRequest(
    string InputPath,
    string OutputPath,
    int Width,
    int Height,
    double Fps,
    HardwareEncoderBackend Backend,
    string AudioCodec = "aac",
    int AudioBitrateKbps = 320,
    string? ExtraFilterGraph = null);

public sealed record DownloadRequest(
    string Url,
    string OutputDirectory,
    string QualityProfile = "bestvideo+bestaudio/best",
    bool AudioOnly = false,
    string? AudioFormat = null,
    bool EmbedSubtitles = false,
    bool EmbedChapters = true,
    string? CookiesFromBrowser = null,
    bool RemoveSponsorBlock = false,
    string? PlaylistItems = null,
    bool UseAria2c = false,
    int? MaxHeight = null,
    int? TargetFps = null,
    int? AudioBitrateKbps = null,
    string? OutputContainer = null,
    bool EnsureUniversalH264Aac = true);

public sealed record DownloadResult(
    bool Success,
    string OutputPath,
    string Title,
    string? ErrorMessage = null);

public sealed record ThemeDefinition(
    string Id,
    string Name,
    string Category,
    bool IsDark,
    string BackgroundHex,
    string SurfaceHex,
    string PanelHex,
    string AccentHex,
    string SecondaryAccentHex,
    string TextPrimaryHex,
    string TextSecondaryHex,
    string BorderHex);

public interface IMediaEngine
{
    Task<MediaProbeResult> ProbeAsync(string filePath, CancellationToken ct = default);
    Task<bool> TranscodeAsync(MediaExportRequest request, CancellationToken ct = default);
    double ComputeSeekPositionSeconds(double clickX, double controlActualWidth, double durationSeconds);
    string ResolveFfmpegExecutable();
    string ResolveFfprobeExecutable();
}

public interface IDownloaderService
{
    IReadOnlyList<string> SupportedPlatforms { get; }
    Task<DownloadResult> EnqueueDownloadAsync(DownloadRequest request, CancellationToken ct = default);
    string BuildYtDlpArguments(DownloadRequest request);
}

public interface ITimelineEngine
{
    IReadOnlyList<TimelineTrack> Tracks { get; }
    double PlayheadSeconds { get; }
    double PlaybackRate { get; }
    AspectRatioMode CurrentAspectMode { get; set; }
    TimelineTrack AddTrack(string name, TimelineTrackKind kind);
    TimelineClip AddClip(string trackId, string mediaPath, double startSeconds, double durationSeconds);
    bool RippleDeleteClip(string trackId, string clipId);
    void SetShuttleRate(double rate);
    (int Width, int Height) GetCanvasDimensions(int baseLongEdge = 3840);
    IReadOnlyList<AnimatedCaptionSegment> GenerateWordCaptions(string transcript, double startSeconds, double wordsPerSecond = 2.5);
    IReadOnlyList<(double Start, double End)> DetectSilenceSegments(ReadOnlySpan<float> monoSamples, int sampleRate, float thresholdDb = -40f, double minSilenceSeconds = 0.5);
    string ExportYouTubeChapters(IEnumerable<(double TimeSeconds, string Title)> chapters);
}

public enum TimelineTrackKind { Video, Audio, Adjustment, Subtitle }

public sealed record TimelineClip(
    string Id,
    string MediaPath,
    double StartSeconds,
    double DurationSeconds,
    double InPointSeconds = 0,
    double OutPointSeconds = 0,
    AspectRatioMode? AspectOverride = null);

public sealed class TimelineTrack
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public TimelineTrackKind Kind { get; init; }
    public bool IsMuted { get; set; }
    public bool IsLocked { get; set; }
    public List<TimelineClip> Clips { get; } = new();
}

public sealed record AnimatedCaptionSegment(string Word, double StartSeconds, double EndSeconds);

public interface IAnimationEngine
{
    double EvaluateEasing(string curveName, double t);
    IReadOnlyList<(double X, double Y)> SolveTwoBoneIk(double rootX, double rootY, double len1, double len2, double targetX, double targetY);
    IReadOnlyList<string> MapTextToLipSyncPhonemes(string text);
    bool Import3DMeshMetadata(string filePath, out string format, out int vertexEstimate);
}

public interface IMoCapEngine
{
    IReadOnlyList<MoCapFrame> ParseBvh(string bvhContent);
    string ExportBvh(IEnumerable<MoCapFrame> frames);
    MoCapFrame RetargetToRig(MoCapFrame source, double scaleFactor);
}

public sealed record MoCapJoint(string Name, double X, double Y, double Z, double Rx, double Ry, double Rz);
public sealed record MoCapFrame(int FrameIndex, double TimestampSeconds, IReadOnlyList<MoCapJoint> Joints);

public interface IAiMediaPipeline
{
    IReadOnlyList<string> AvailableCapabilities { get; }
    Task<AiJobResult> RunJobAsync(AiJobRequest request, CancellationToken ct = default);
}

public sealed record AiJobRequest(
    string Capability,
    string PromptOrInputPath,
    string OutputPath,
    bool UseLocalOnnx = true,
    string? ApiEndpoint = null,
    string? ApiKey = null);

public sealed record AiJobResult(bool Success, string OutputPath, string BackendUsed, string Message);

public interface INodeCompositor
{
    bool AddNode(CompositorNode node);
    bool Connect(string sourceNodeId, string targetNodeId);
    IReadOnlyList<string> GetTopologicalOrder();
    bool TryParseCubeLut(string cubeContent, out int lutSize, out float[] rgbData);
    (float R, float G, float B) ApplyColorGrade(float r, float g, float b, float lift, float gamma, float gain);
}

public sealed record CompositorNode(string Id, string NodeType, Dictionary<string, double> Parameters);

public interface IAudioDspGraph
{
    int SampleRate { get; }
    double CalculateIntegratedLufs(ReadOnlySpan<float> interleavedSamples, int channels);
    void Apply31BandEq(Span<float> samples, int sampleRate, ReadOnlySpan<float> bandGainsDb);
    void ApplySidechainDucking(Span<float> musicSamples, ReadOnlySpan<float> voiceSamples, float thresholdDb = -24f, float reductionDb = -10f);
    void ApplySpectralDenoise(Span<float> samples, float noiseFloorDb = -50f);
}

public interface ISpatialRenderer
{
    SpatialBusLayout ActiveLayout { get; set; }
    IReadOnlyList<SpatialObject3D> Objects { get; }
    void UpsertObject(SpatialObject3D obj);
    (float Left, float Right) RenderBinauralSample(float monoSample, float azimuthDeg, float elevationDeg, float distanceMeters);
    string GenerateAdmBwfXml(string programTitle, SpatialBusLayout layout, IEnumerable<SpatialObject3D> objects);
    void WriteAdmBwfWav(string outputPath, float[] interleavedBed, int channels, int sampleRate, string admXml);
}

public sealed record SpatialObject3D(string Id, string Name, float X, float Y, float Z, float AzimuthDeg, float ElevationDeg, float Spread);

public interface IDubbingEngine
{
    IReadOnlyList<int> GetPunchInCountdown(int seconds = 3);
    float[] ApplyPitchAndFormantShift(ReadOnlySpan<float> monoInput, int sampleRate, double semitones, double formantRatio);
    double ComputeWaveformAlignmentOffsetSeconds(ReadOnlySpan<float> reference, ReadOnlySpan<float> dub, int sampleRate);
}

public interface IImageCanvas
{
    int Width { get; }
    int Height { get; }
    IReadOnlyList<ImageLayer> Layers { get; }
    ImageLayer AddLayer(string name, ImageBlendMode blendMode = ImageBlendMode.Normal, float opacity = 1.0f);
    void CompositeToRgba(Span<byte> destinationRgba);
}

public enum ImageBlendMode { Normal, Multiply, Screen, Overlay, SoftLight }

public sealed class ImageLayer
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public ImageBlendMode BlendMode { get; set; }
    public float Opacity { get; set; } = 1.0f;
    public bool IsVisible { get; set; } = true;
    public byte[] RgbaPixels { get; set; } = Array.Empty<byte>();
}

public interface ICaptureService
{
    string BuildScreenCaptureFfmpegArgs(string outputPath, int fps = 60, bool includeAudio = true);
    Task<bool> StartCaptureAsync(string outputPath, int fps = 60, CancellationToken ct = default);
}

public interface IBatchTranscoder
{
    Task<IReadOnlyList<BatchTranscodeResult>> RunBatchAsync(IEnumerable<MediaExportRequest> jobs, int maxConcurrency = 2, CancellationToken ct = default);
}

public sealed record BatchTranscodeResult(string OutputPath, bool Success, string? ErrorMessage = null);

public interface IThemeRegistry
{
    IReadOnlyList<ThemeDefinition> Themes { get; }
    ThemeDefinition CurrentTheme { get; }
    void LoadFromFile(string indexPath);
    bool SelectTheme(string themeId);
    IReadOnlyList<ThemeDefinition> Search(string query, int maxResults = 100);
    string ExportCustomThemeJson(ThemeDefinition theme);
    ThemeDefinition ImportCustomThemeJson(string json);
}

public interface IExperienceModeService
{
    ExperienceMode CurrentMode { get; }
    event EventHandler<ExperienceMode>? ModeChanged;
    void SetMode(ExperienceMode mode);
    bool IsFeatureEnabled(StudioFeature feature);
    IReadOnlyList<StudioFeature> GetEnabledFeatures(ExperienceMode mode);
}
