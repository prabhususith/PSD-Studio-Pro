using System.IO;
using System.Windows;
using PSDStudioPro.Animation;
using PSDStudioPro.Audio;
using PSDStudioPro.Core.Contracts;
using PSDStudioPro.Core.Experience;
using PSDStudioPro.Core.Localization;
using PSDStudioPro.Core.Portable;
using PSDStudioPro.Core.Themes;
using PSDStudioPro.ImageStudio;
using PSDStudioPro.Media;
using PSDStudioPro.Timeline;
using PSDStudioPro.VfxAi;

namespace PSDStudioPro.Desktop;

/// <summary>Application bootstrapper wiring all 15 locked studio services, preferences, and Portable Mode.</summary>
public partial class App : Application
{
    public static PortablePathResolver PathResolver { get; private set; } = null!;
    public static StudioPreferences Preferences { get; private set; } = null!;
    public static RecentProjectsService RecentProjects { get; private set; } = null!;
    public static IExperienceModeService ExperienceModes { get; } = new ExperienceModeService();
    public static IThemeRegistry Themes { get; } = new ThemeRegistry();
    public static LocalizationService Localization { get; } = new LocalizationService();
    public static IMediaEngine MediaEngine { get; } = new MediaEngine();
    public static IDownloaderService Downloader { get; } = new DownloaderService();
    public static ITimelineEngine Timeline { get; } = new TimelineEngine();
    public static IAnimationEngine Animation { get; } = new AnimationEngine();
    public static IMoCapEngine MoCap { get; } = new MoCapEngine();
    public static IAiMediaPipeline AiPipeline { get; } = new AiMediaPipeline();
    public static INodeCompositor Compositor { get; } = new NodeCompositor();
    public static IAudioDspGraph AudioDsp { get; } = new AudioDspGraph();
    public static ISpatialRenderer Spatial { get; } = new SpatialRenderer();
    public static IDubbingEngine Dubbing { get; } = new DubbingEngine();
    public static IImageCanvas ImageCanvas { get; } = new ImageCanvas(640, 360);
    public static ICaptureService Capture { get; } = new CaptureService(MediaEngine);
    public static IBatchTranscoder Transcoder { get; } = new BatchTranscoder(MediaEngine);

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show($"Handled Studio Error:\n{args.Exception.Message}", "PSD Studio Pro", MessageBoxButton.OK, MessageBoxImage.Warning);
            args.Handled = true;
        };

        PathResolver = new PortablePathResolver(AppContext.BaseDirectory, e.Args);
        PathResolver.EnsureDirectoriesCreated();
        Preferences = StudioPreferences.Load(PathResolver.SettingsDirectory);
        RecentProjects = new RecentProjectsService(PathResolver.SettingsDirectory);

        if (MediaEngine is MediaEngine me && !string.IsNullOrWhiteSpace(Preferences.CustomFfmpegPath))
            me.CustomFfmpegPath = Preferences.CustomFfmpegPath;
        if (Downloader is DownloaderService ds && !string.IsNullOrWhiteSpace(Preferences.CustomYtDlpPath))
            ds.CustomYtDlpPath = Preferences.CustomYtDlpPath;

        string themeIndex = FindSharedFile("themes", "themes.index.json");
        if (File.Exists(themeIndex))
            Themes.LoadFromFile(themeIndex);

        if (!string.IsNullOrWhiteSpace(Preferences.SelectedThemeId))
            Themes.SelectTheme(Preferences.SelectedThemeId);

        ExperienceModes.SetMode(Preferences.DefaultExperienceMode);
        Timeline.CurrentAspectMode = Preferences.DefaultAspectMode;

        string locFile = FindSharedFile("localization", "en-US.json");
        if (File.Exists(locFile))
            Localization.LoadFromFile(locFile);
    }

    private static string FindSharedFile(string subfolder, string fileName)
    {
        string[] candidates =
        {
            Path.Combine(AppContext.BaseDirectory, "shared", subfolder, fileName),
            Path.Combine(Environment.CurrentDirectory, "shared", subfolder, fileName),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "shared", subfolder, fileName))
        };
        return candidates.FirstOrDefault(File.Exists) ?? candidates[0];
    }
}
