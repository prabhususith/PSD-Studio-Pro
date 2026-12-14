using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Core.Experience;

/// <summary>Manages the 4-tier adaptive UI experience modes (Basic, Moderate, Recommended, Advanced).</summary>
public sealed class ExperienceModeService : IExperienceModeService
{
    private static readonly IReadOnlyDictionary<ExperienceMode, HashSet<StudioFeature>> FeatureMatrix =
        BuildMatrix();

    public ExperienceMode CurrentMode { get; private set; } = ExperienceMode.Recommended;
    public event EventHandler<ExperienceMode>? ModeChanged;

    public void SetMode(ExperienceMode mode)
    {
        if (CurrentMode == mode)
            return;

        CurrentMode = mode;
        ModeChanged?.Invoke(this, mode);
    }

    public bool IsFeatureEnabled(StudioFeature feature) =>
        FeatureMatrix[CurrentMode].Contains(feature);

    public IReadOnlyList<StudioFeature> GetEnabledFeatures(ExperienceMode mode) =>
        FeatureMatrix[mode].OrderBy(f => (int)f).ToList();

    private static IReadOnlyDictionary<ExperienceMode, HashSet<StudioFeature>> BuildMatrix()
    {
        var basic = new HashSet<StudioFeature>
        {
            StudioFeature.TrimAndSplit,
            StudioFeature.QuickDownload,
            StudioFeature.MediaPlayer,
            StudioFeature.SocialPresets
        };

        var moderate = new HashSet<StudioFeature>(basic)
        {
            StudioFeature.MultiTrackTimeline,
            StudioFeature.AutoCaptions,
            StudioFeature.AutoReframe,
            StudioFeature.AudioEqAndDucking,
            StudioFeature.BatchConverter
        };

        var recommended = new HashSet<StudioFeature>(moderate)
        {
            StudioFeature.ColorWheels,
            StudioFeature.SpatialAudioMixer,
            StudioFeature.DubbingAdr,
            StudioFeature.Animation2D3D,
            StudioFeature.ImageStudio
        };

        var advanced = new HashSet<StudioFeature>(recommended)
        {
            StudioFeature.NodeVfxGraph,
            StudioFeature.MoCapViewport,
            StudioFeature.Imax12ChAndAdmBwf,
            StudioFeature.AcesHdrScopes,
            StudioFeature.SpectralRepair,
            StudioFeature.Eq31Band,
            StudioFeature.AiStudio,
            StudioFeature.ScriptPluginConsole
        };

        return new Dictionary<ExperienceMode, HashSet<StudioFeature>>
        {
            [ExperienceMode.Basic] = basic,
            [ExperienceMode.Moderate] = moderate,
            [ExperienceMode.Recommended] = recommended,
            [ExperienceMode.Advanced] = advanced
        };
    }
}
