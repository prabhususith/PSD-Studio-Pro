using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;
using NAudio.Wave;
using PSDStudioPro.Audio;
using PSDStudioPro.Core.Contracts;
using PSDStudioPro.Core.Project;
using PSDStudioPro.ImageStudio;
using PSDStudioPro.Timeline;
using PSDStudioPro.VfxAi;

namespace PSDStudioPro.Desktop;

/// <summary>Main Adaptive Studio Window with Menu Bar, Toolbars, Status Bar, and Interactive Workspaces.</summary>
public partial class MainWindow : Window
{
    private const double PreviewDurationSeconds = 120.0;
    private readonly List<Slider> _eqSliders = new();
    private readonly Stack<string> _undoStack = new();
    private readonly Stack<string> _redoStack = new();
    private PsdProjectDocument _currentProject = new();
    private bool _isPlaying;
    private int _celFrameIndex = 1;
    private readonly Dictionary<int, List<Polyline>> _celStrokes = new();
    private Polyline? _activeCelStroke;
    private double _yaw3D = 0.45;
    private double _pitch3D = 0.35;
    private string? _lastDownloadedPath;
    private string? _previewStreamUrl;
    private WaveOutEvent? _waveOut;
    private CancellationTokenSource? _downloadCts;
    private readonly ObservableCollection<DownloadQueueItem> _downloadQueue = new();
    private readonly DispatcherTimer _proPlayerTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private readonly ImageConverterAndEffectsService _imageFxService = new();
    private readonly FutureMedia2050Service _future2050 = new();
    private readonly SemaphoreSlim _queueGate = new(2, 2);
    private MemoryStream? _eqAudioStream;
    private RawSourceWaveStream? _eqWaveStream;
    private string? _imageFxPath;
    private byte[]? _imageFxOriginalRgba;
    private byte[]? _imageFxCurrentRgba;
    private int _imageFxWidth;
    private int _imageFxHeight;
    private double? _abLoopA;
    private double? _abLoopB;
    private int _activeLutSize;
    private float[]? _activeLutRgb;
    private readonly DispatcherTimer _perfTimer = new() { Interval = TimeSpan.FromSeconds(3) };

    private CancellationTokenSource? _inspectCts;

    public MainWindow()
    {
        InitializeComponent();
        InitializeStudioState();
    }

    private void InitializeStudioState()
    {
        App.ExperienceModes.ModeChanged += (_, mode) => ApplyExperienceModeVisibility(mode);
        ExperienceModeCombo.SelectedIndex = (int)App.ExperienceModes.CurrentMode;
        ApplyExperienceModeVisibility(App.ExperienceModes.CurrentMode);

        ThemeCombo.ItemsSource = App.Themes.Themes;
        ThemeCombo.SelectedItem = App.Themes.CurrentTheme;
        ApplyThemeBrushes(App.Themes.CurrentTheme);

        AiCapabilitiesList.ItemsSource = App.AiPipeline.AvailableCapabilities;
        Build31BandEqUi();
        SeedDefaultTimeline();
        RenderTimelineCanvas();
        RenderSpatialRoom();
        RenderVfxGraph();
        RenderImageCanvasPreview();
        RenderScopes();
        RenderFftSpectrum(new float[512]);
        Render3DViewport();
        DownloadOutputPathBox.Text = App.PathResolver.ProjectsDirectory;
        DownloadQueueList.ItemsSource = _downloadQueue;
        ImageEffectCombo.ItemsSource = Enum.GetValues<ImageEffectPreset>();
        ImageEffectCombo.SelectedIndex = 0;
        ImageTargetExtCombo.ItemsSource = ImageConverterAndEffectsService.SupportedExtensions;
        ImageTargetExtCombo.SelectedItem = ".png";
        _proPlayerTimer.Tick += (_, _) => UpdateProPlayerSeek();
        _proPlayerTimer.Start();
        _perfTimer.Tick += (_, _) => UpdateSystemPerfStatus();
        _perfTimer.Start();
        RefreshRecentProjectsMenu();
        UpdateSystemPerfStatus();
        UpdateToolchainStatus();
    }

    private void UpdateToolchainStatus()
    {
        string ff = App.MediaEngine.ResolveFfmpegExecutable();
        string fp = App.MediaEngine.ResolveFfprobeExecutable();
        bool hasFf = File.Exists(ff);
        bool hasFp = File.Exists(fp);
        string modeLabel = App.PathResolver.IsPortable ? "Portable (.\\config\\)" : "Standard (%APPDATA%)";
        StatusConfigText.Text = $"Storage: {modeLabel} | Themes: {App.Themes.Themes.Count}";
        StatusToolchainText.Text = $"FFmpeg: {(hasFf ? "OK" : "PATH")} | FFprobe: {(hasFp ? "OK" : "PATH")}";
    }

    private void ApplyExperienceModeVisibility(ExperienceMode mode)
    {
        TabDownloader.Visibility = Visibility.Visible;
        TabProPlayer.Visibility = Visibility.Visible;
        TabNle.Visibility = Visibility.Visible;
        TabImageConverterFx.Visibility = App.ExperienceModes.IsFeatureEnabled(StudioFeature.BatchConverter)
            ? Visibility.Visible : Visibility.Collapsed;
        TabImageCapture.Visibility = App.ExperienceModes.IsFeatureEnabled(StudioFeature.BatchConverter)
            ? Visibility.Visible : Visibility.Collapsed;
        TabAnimation.Visibility = App.ExperienceModes.IsFeatureEnabled(StudioFeature.Animation2D3D)
            ? Visibility.Visible : Visibility.Collapsed;
        TabSpatialAudio.Visibility = App.ExperienceModes.IsFeatureEnabled(StudioFeature.SpatialAudioMixer)
            ? Visibility.Visible : Visibility.Collapsed;
        TabVfxColor.Visibility = App.ExperienceModes.IsFeatureEnabled(StudioFeature.NodeVfxGraph)
            ? Visibility.Visible : Visibility.Collapsed;
        TabAiStudio.Visibility = App.ExperienceModes.IsFeatureEnabled(StudioFeature.AiStudio)
            ? Visibility.Visible : Visibility.Collapsed;

        StatusModeText.Text = $"Mode: {mode} ({App.ExperienceModes.GetEnabledFeatures(mode).Count} features)";
    }

    private void ApplyThemeBrushes(ThemeDefinition theme)
    {
        SetBrush("StudioBgBrush", theme.BackgroundHex);
        SetBrush("StudioSurfaceBrush", theme.SurfaceHex);
        SetBrush("StudioPanelBrush", theme.PanelHex);
        SetBrush("StudioAccentBrush", theme.AccentHex);
        SetBrush("StudioSecondaryAccentBrush", theme.SecondaryAccentHex);
        SetBrush("StudioTextPrimaryBrush", theme.TextPrimaryHex);
        SetBrush("StudioTextSecondaryBrush", theme.TextSecondaryHex);
        SetBrush("StudioBorderBrush", theme.BorderHex);
    }

    private static void SetBrush(string key, string hex)
    {
        try
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            Application.Current.Resources[key] = new SolidColorBrush(color);
        }
        catch { }
    }

    private void SeedDefaultTimeline()
    {
        if (App.Timeline.Tracks.Count == 0)
        {
            var v1 = App.Timeline.AddTrack("V1 Master", TimelineTrackKind.Video);
            App.Timeline.AddTrack("A1 Spatial", TimelineTrackKind.Audio);
            App.Timeline.AddClip(v1.Id, "IMAX_Reel_01.mov", 0, 24);
            App.Timeline.AddClip(v1.Id, "Social_Cut_02.mp4", 26, 18);
        }
    }

    private void RenderTimelineCanvas()
    {
        TimelineCanvas.Children.Clear();
        double y = 8;
        foreach (TimelineTrack track in App.Timeline.Tracks)
        {
            var label = new TextBlock
            {
                Text = $"{track.Kind}: {track.Name}",
                Foreground = Brushes.LightGray,
                FontSize = 11
            };
            Canvas.SetLeft(label, 6);
            Canvas.SetTop(label, y + 6);
            TimelineCanvas.Children.Add(label);

            foreach (TimelineClip clip in track.Clips)
            {
                var rect = new Border
                {
                    Width = Math.Max(24, clip.DurationSeconds * 10),
                    Height = 26,
                    CornerRadius = new CornerRadius(3),
                    Background = track.Kind == TimelineTrackKind.Video ? new SolidColorBrush(Color.FromRgb(58, 134, 255)) : new SolidColorBrush(Color.FromRgb(46, 160, 67)),
                    BorderBrush = Brushes.White,
                    BorderThickness = new Thickness(0.5),
                    Child = new TextBlock
                    {
                        Text = System.IO.Path.GetFileName(clip.MediaPath),
                        Foreground = Brushes.White,
                        FontSize = 10,
                        Margin = new Thickness(4, 5, 4, 0),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    }
                };
                Canvas.SetLeft(rect, 130 + clip.StartSeconds * 10);
                Canvas.SetTop(rect, y);
                rect.MouseLeftButtonDown += (_, ev) =>
                {
                    // Shift clip right by 2s on click-nudge to support quick timeline positioning
                    if (Keyboard.Modifiers == ModifierKeys.Shift)
                    {
                        int idx = track.Clips.IndexOf(clip);
                        if (idx >= 0)
                        {
                            track.Clips[idx] = clip with { StartSeconds = clip.StartSeconds + 2.0 };
                            RenderTimelineCanvas();
                        }
                        ev.Handled = true;
                    }
                };
                TimelineCanvas.Children.Add(rect);
            }
            y += 34;
        }
        var playhead = new Line
        {
            X1 = 130 + App.Timeline.PlayheadSeconds * 10,
            X2 = 130 + App.Timeline.PlayheadSeconds * 10,
            Y1 = 0,
            Y2 = Math.Max(150, y + 10),
            Stroke = Brushes.OrangeRed,
            StrokeThickness = 2
        };
        TimelineCanvas.Children.Add(playhead);
        TimelineCanvas.Height = Math.Max(150, y + 20);
    }

    private void Build31BandEqUi()
    {
        string[] freqs =
        {
            "20", "25", "31.5", "40", "50", "63", "80", "100", "125", "160",
            "200", "250", "315", "400", "500", "630", "800", "1k", "1.25k", "1.6k",
            "2k", "2.5k", "3.15k", "4k", "5k", "6.3k", "8k", "10k", "12.5k", "16k", "20k"
        };
        Eq31BandPanel.Children.Clear();
        _eqSliders.Clear();
        foreach (string f in freqs)
        {
            var stack = new StackPanel { Width = 34, Margin = new Thickness(2, 0, 2, 0) };
            var slider = new Slider
            {
                Orientation = Orientation.Vertical,
                Height = 210,
                Minimum = -12,
                Maximum = 12,
                Value = 0,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            _eqSliders.Add(slider);
            stack.Children.Add(slider);
            stack.Children.Add(new TextBlock { Text = f, FontSize = 9, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) });
            Eq31BandPanel.Children.Add(stack);
        }
    }

    private void RenderSpatialRoom()
    {
        SpatialRoomCanvas.Children.Clear();
        var center = new Ellipse { Width = 14, Height = 14, Fill = Brushes.Gold };
        Canvas.SetLeft(center, 170);
        Canvas.SetTop(center, 83);
        SpatialRoomCanvas.Children.Add(center);

        foreach (SpatialObject3D obj in App.Spatial.Objects)
        {
            var dot = new Ellipse { Width = 12, Height = 12, Fill = Brushes.DeepSkyBlue, ToolTip = obj.Name };
            Canvas.SetLeft(dot, Math.Clamp(170 + obj.X * 140, 6, 340));
            Canvas.SetTop(dot, Math.Clamp(83 - obj.Y * 70, 6, 160));
            SpatialRoomCanvas.Children.Add(dot);
        }
    }

    private void RenderVfxGraph()
    {
        VfxNodeCanvas.Children.Clear();
        if (App.Compositor is not PSDStudioPro.VfxAi.NodeCompositor nc)
            return;

        double x = 30;
        foreach (var kv in nc.Nodes)
        {
            var card = new Border
            {
                Width = 140,
                Height = 58,
                CornerRadius = new CornerRadius(4),
                Background = new SolidColorBrush(Color.FromRgb(27, 33, 46)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(229, 169, 60)),
                BorderThickness = new Thickness(1.2),
                Padding = new Thickness(8),
                Child = new StackPanel
                {
                    Children =
                    {
                        new TextBlock { Text = kv.Value.Id, FontWeight = FontWeights.Bold, Foreground = Brushes.White, FontSize = 12 },
                        new TextBlock { Text = kv.Value.NodeType, Foreground = Brushes.LightGray, FontSize = 10 }
                    }
                }
            };
            Canvas.SetLeft(card, x);
            Canvas.SetTop(card, 50);
            VfxNodeCanvas.Children.Add(card);
            x += 180;
        }
    }

    private void RenderImageCanvasPreview()
    {
        int w = App.ImageCanvas.Width;
        int h = App.ImageCanvas.Height;
        byte[] rgba = new byte[w * h * 4];
        App.ImageCanvas.CompositeToRgba(rgba);
        var bmp = BitmapSource.Create(w, h, 96, 96, PixelFormats.Rgba64 == default ? PixelFormats.Bgra32 : PixelFormats.Bgra32, null, rgba, w * 4);
        ImageStudioPreview.Source = bmp;
    }

    private void NewProject_Click(object sender, RoutedEventArgs e)
    {
        _currentProject = new PsdProjectDocument();
        ProjectTitleBanner.Text = $"Project: {_currentProject.Name} ({_currentProject.Fps:F1} fps)";
        _undoStack.Push("New Project");
    }

    private void OpenProject_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "PSD Studio Pro Project (*.psdproj)|*.psdproj|JSON (*.json)|*.json" };
        if (dlg.ShowDialog() != true) return;
        try
        {
            _currentProject = PsdProjectDocument.FromJson(File.ReadAllText(dlg.FileName));
            App.RecentProjects.Add(dlg.FileName);
            ProjectTitleBanner.Text = $"Project: {_currentProject.Name} ({_currentProject.Fps:F1} fps)";
            SetAspect(_currentProject.AspectMode, _currentProject.AspectMode.ToString());
            RenderTimelineCanvas();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to open project: {ex.Message}", "Open Project", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void SaveProject_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "PSD Studio Pro Project (*.psdproj)|*.psdproj", FileName = $"{_currentProject.Name}.psdproj" };
        if (dlg.ShowDialog() != true) return;
        try { File.WriteAllText(dlg.FileName, _currentProject.ToJson()); App.RecentProjects.Add(dlg.FileName); }
        catch (Exception ex) { MessageBox.Show($"Failed to save project: {ex.Message}", "Save Project", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private async void ImportMedia_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Media Files|*.mp4;*.mkv;*.mov;*.avi;*.wav;*.mp3;*.png;*.jpg|All Files|*.*" };
        if (dlg.ShowDialog() != true)
            return;

        MediaPoolList.Items.Add(dlg.FileName);
        try
        {
            MediaProbeResult info = await App.MediaEngine.ProbeAsync(dlg.FileName);
            NleOutputLog.Text = $"Imported: {System.IO.Path.GetFileName(info.FilePath)} | {info.Width}x{info.Height} @ {info.Fps:F2}fps | {info.DurationSeconds:F2}s";
            ProgramMediaElement.Source = new Uri(dlg.FileName);
        }
        catch (Exception ex)
        {
            NleOutputLog.Text = $"Added to pool ({System.IO.Path.GetFileName(dlg.FileName)}). Probe note: {ex.Message}";
        }
    }

    private async void BatchExportThreeAspects_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input))
        {
            NleOutputLog.Text = "Import a media file into the Media Pool first to run 3-aspect Batch Export.";
            return;
        }

        string outDir = App.PathResolver.ProjectsDirectory;
        var jobs = new[]
        {
            new MediaExportRequest(input, System.IO.Path.Combine(outDir, "Master_16x9.mp4"), 1920, 1080, 24, App.Preferences.PreferredEncoder),
            new MediaExportRequest(input, System.IO.Path.Combine(outDir, "Master_9x16.mp4"), 1080, 1920, 30, App.Preferences.PreferredEncoder),
            new MediaExportRequest(input, System.IO.Path.Combine(outDir, "Master_IMAX190.mp4"), 1920, 1010, 24, App.Preferences.PreferredEncoder)
        };
        NleOutputLog.Text = "Running concurrent 3-aspect batch export (16:9, 9:16, IMAX 1.90:1)...";
        var results = await App.Transcoder.RunBatchAsync(jobs, maxConcurrency: 2);
        NleOutputLog.Text = string.Join(Environment.NewLine, results.Select(r => $"{(r.Success ? "[OK]" : "[ERR]")} {r.OutputPath} {r.ErrorMessage}"));
    }

    private async void NormalizeLufs_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input))
        {
            AudioLogBox.Text = "Import a media/audio file into the Media Pool first to normalize to -14 LUFS.";
            return;
        }
        string outPath = System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, $"{System.IO.Path.GetFileNameWithoutExtension(input)}_14LUFS.mp4");
        AudioLogBox.Text = "Normalizing audio to -14 LUFS (YouTube/Social standard)...";
        bool ok = await App.MediaEngine.TranscodeAsync(new MediaExportRequest(input, outPath, 1920, 1080, 24, App.Preferences.PreferredEncoder, ExtraFilterGraph: null));
        AudioLogBox.Text = ok ? $"Normalized master saved: {outPath}" : "Normalization failed.";
    }

    private void AddSelectedPoolClip_Click(object sender, RoutedEventArgs e)
    {
        if (MediaPoolList.SelectedItem is not string path || App.Timeline.Tracks.Count == 0)
            return;
        App.Timeline.AddClip(App.Timeline.Tracks[0].Id, path, 0, 15);
        RenderTimelineCanvas();
    }

    private void Import3DMesh_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "3D Meshes|*.obj;*.fbx;*.gltf;*.glb;*.usd;*.usda" };
        if (dlg.ShowDialog() == true && App.Animation.Import3DMeshMetadata(dlg.FileName, out string fmt, out int verts))
            AnimationLogBox.Text = $"Imported 3D Mesh: {System.IO.Path.GetFileName(dlg.FileName)} | Format: {fmt} | Est. Vertices: {verts}";
    }

    private void ImportCubeLut_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "3D LUT (*.cube)|*.cube" };
        if (dlg.ShowDialog() != true) return;
        try
        {
            if (App.Compositor.TryParseCubeLut(File.ReadAllText(dlg.FileName), out int size, out float[] rgb))
            {
                _activeLutSize = size;
                _activeLutRgb = rgb;
                VfxLogBox.Text = $"Loaded .cube 3D LUT: {System.IO.Path.GetFileName(dlg.FileName)} | Size: {size}x{size}x{size} ({rgb.Length / 3} entries)";
                RenderLiveVfxFrame_Click(sender, e);
            }
            else
                VfxLogBox.Text = $"Invalid or unsupported .cube LUT file: {System.IO.Path.GetFileName(dlg.FileName)}";
        }
        catch (Exception ex) { VfxLogBox.Text = $"LUT import error: {ex.Message}"; }
    }

    private async void ExportMaster_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "MP4 Video (*.mp4)|*.mp4|MKV Video (*.mkv)|*.mkv", FileName = "PSD_Master.mp4" };
        if (dlg.ShowDialog() != true) return;
        (int w, int h) = App.Timeline.GetCanvasDimensions(1920);
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (!string.IsNullOrWhiteSpace(input) && File.Exists(input))
        {
            CaptureLogBox.Text = $"Transcoding {System.IO.Path.GetFileName(input)} -> {w}x{h} ({App.Preferences.PreferredEncoder})...";
            bool ok = await App.MediaEngine.TranscodeAsync(new MediaExportRequest(input, dlg.FileName, w, h, _currentProject.Fps, App.Preferences.PreferredEncoder));
            CaptureLogBox.Text = ok ? $"Master exported: {dlg.FileName}" : "Master export failed. Check FFmpeg path in Preferences.";
        }
        else
        {
            CaptureLogBox.Text = $"Configured Master Export ({App.Preferences.PreferredEncoder}): {w}x{h} -> {dlg.FileName} (Import a media file to transcode).";
        }
    }

    private void ExportAdmBwf_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "ADM BWF Spatial WAV (*.wav)|*.wav", FileName = "PSD_Spatial_714_ADM.wav" };
        if (dlg.ShowDialog() != true) return;
        try
        {
            int sr = App.Preferences.AudioSampleRate;
            string xml = App.Spatial.GenerateAdmBwfXml(_currentProject.Name, App.Preferences.DefaultSpatialBus, App.Spatial.Objects);
            App.Spatial.WriteAdmBwfWav(dlg.FileName, new float[(sr / 10) * 12], 12, sr, xml);
            AudioLogBox.Text = $"Exported ITU-R BS.2076 ADM BWF WAV ({sr}Hz): {dlg.FileName}";
        }
        catch (Exception ex) { AudioLogBox.Text = $"ADM BWF export error: {ex.Message}"; }
    }

    private void Preferences_Click(object sender, RoutedEventArgs e)
    {
        var win = new PreferencesWindow { Owner = this };
        if (win.ShowDialog() == true)
        {
            App.ExperienceModes.SetMode(App.Preferences.DefaultExperienceMode);
            ExperienceModeCombo.SelectedIndex = (int)App.Preferences.DefaultExperienceMode;
            SafeGuideOverlay.Visibility = App.Preferences.ShowSafeAreaGuides ? Visibility.Visible : Visibility.Collapsed;
            UpdateToolchainStatus();
        }
    }

    private void OpenThemeStudio_Click(object sender, RoutedEventArgs e)
    {
        var win = new ThemeStudioWindow(ApplyThemeBrushes) { Owner = this };
        win.ShowDialog();
    }

    private void ExperienceModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && ExperienceModeCombo.SelectedItem is ComboBoxItem item && Enum.TryParse<ExperienceMode>(item.Content?.ToString(), out var mode))
            App.ExperienceModes.SetMode(mode);
    }

    private void AspectCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && AspectCombo.SelectedItem is ComboBoxItem item && Enum.TryParse<AspectRatioMode>(item.Tag?.ToString(), out var aspect))
            SetAspect(aspect, item.Content?.ToString() ?? aspect.ToString());
    }

    private void SetAspectMenu_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuItem mi && Enum.TryParse<AspectRatioMode>(mi.Tag?.ToString(), out var aspect))
            SetAspect(aspect, mi.Header?.ToString() ?? aspect.ToString());
    }

    private void SetAspect(AspectRatioMode aspect, string label)
    {
        App.Timeline.CurrentAspectMode = aspect;
        (int w, int h) = App.Timeline.GetCanvasDimensions(3840);
        CanvasResolutionLabel.Text = $"Program Monitor: {w} x {h} ({label})";
    }

    private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && ThemeCombo.SelectedItem is ThemeDefinition theme && App.Themes.SelectTheme(theme.Id))
        {
            ApplyThemeBrushes(theme);
            App.Preferences.SelectedThemeId = theme.Id;
            App.Preferences.Save(App.PathResolver.SettingsDirectory);
        }
    }

    private void ApplyWindowsDefaultTheme_Click(object sender, RoutedEventArgs e)
    {
        if (App.Themes.SelectTheme("psd-windows-default"))
        {
            ThemeCombo.SelectedItem = App.Themes.CurrentTheme;
            ApplyThemeBrushes(App.Themes.CurrentTheme);
            App.Preferences.SelectedThemeId = App.Themes.CurrentTheme.Id;
            App.Preferences.Save(App.PathResolver.SettingsDirectory);
        }
    }

    private void SetModeBasic_Click(object sender, RoutedEventArgs e) => ExperienceModeCombo.SelectedIndex = 0;
    private void SetModeModerate_Click(object sender, RoutedEventArgs e) => ExperienceModeCombo.SelectedIndex = 1;
    private void SetModeRecommended_Click(object sender, RoutedEventArgs e) => ExperienceModeCombo.SelectedIndex = 2;
    private void SetModeAdvanced_Click(object sender, RoutedEventArgs e) => ExperienceModeCombo.SelectedIndex = 3;

    private void ToggleSafeGuides_Click(object sender, RoutedEventArgs e)
    {
        bool show = SafeGuideOverlay.Visibility != Visibility.Visible;
        SafeGuideOverlay.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        SafeGuidesBtn.IsChecked = show;
        SafeGuidesMenuItem.IsChecked = show;
    }

    private void Undo_Click(object sender, RoutedEventArgs e)
    {
        if (_undoStack.Count > 0) _redoStack.Push(_undoStack.Pop());
    }

    private void Redo_Click(object sender, RoutedEventArgs e)
    {
        if (_redoStack.Count > 0) _undoStack.Push(_redoStack.Pop());
    }

    private void RazorCut_Click(object sender, RoutedEventArgs e)
    {
        if (App.Timeline.Tracks.Count == 0 || App.Timeline.Tracks[0].Clips.Count == 0) return;
        TimelineTrack track = App.Timeline.Tracks[0];
        TimelineClip clip = track.Clips[0];
        if (clip.DurationSeconds > 2.0)
        {
            double half = clip.DurationSeconds / 2.0;
            track.Clips[0] = clip with { DurationSeconds = half };
            App.Timeline.AddClip(track.Id, clip.MediaPath, clip.StartSeconds + half, half);
            RenderTimelineCanvas();
        }
        NleOutputLog.Text = $"Razor Cut executed at {TimecodeDisplay.Text}";
    }

    private void RippleDelete_Click(object sender, RoutedEventArgs e)
    {
        if (App.Timeline.Tracks.Count > 0 && App.Timeline.Tracks[0].Clips.Count > 0)
        {
            App.Timeline.RippleDeleteClip(App.Timeline.Tracks[0].Id, App.Timeline.Tracks[0].Clips[0].Id);
            RenderTimelineCanvas();
        }
        NleOutputLog.Text = "Ripple Delete executed on active track.";
    }
    private void JumpStart_Click(object sender, RoutedEventArgs e) => TimecodeDisplay.Text = "00:00:00:00";
    private void ShuttleRev_Click(object sender, RoutedEventArgs e) { App.Timeline.SetShuttleRate(-2.0); ShuttleRateText.Text = "Rate: -2.0x"; }
    private void ShuttleStop_Click(object sender, RoutedEventArgs e) { App.Timeline.SetShuttleRate(0.0); ShuttleRateText.Text = "Rate: 0.0x"; ProgramMediaElement.Pause(); _isPlaying = false; PlayPauseLabel.Text = "Play"; }
    private void ShuttleFwd_Click(object sender, RoutedEventArgs e) { App.Timeline.SetShuttleRate(2.0); ShuttleRateText.Text = "Rate: 2.0x"; }

    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        _isPlaying = !_isPlaying;
        PlayPauseLabel.Text = _isPlaying ? "Pause" : "Play";
        if (_isPlaying) ProgramMediaElement.Play(); else ProgramMediaElement.Pause();
    }

    private void SeekbarTrack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        Point pt = e.GetPosition(SeekbarTrack);
        double targetSec = App.MediaEngine.ComputeSeekPositionSeconds(pt.X, SeekbarTrack.ActualWidth, PreviewDurationSeconds);
        SeekbarFill.Width = Math.Clamp(pt.X, 0, SeekbarTrack.ActualWidth);
        SeekbarTimeText.Text = $"{TimeSpan.FromSeconds(targetSec):mm\\:ss\\.ff} / {TimeSpan.FromSeconds(PreviewDurationSeconds):mm\\:ss\\.ff}";
        TimecodeDisplay.Text = TimeSpan.FromSeconds(targetSec).ToString(@"hh\:mm\:ss") + ":00";
    }

    private void TimelineCanvas_MouseDown(object sender, MouseButtonEventArgs e)
    {
        double x = e.GetPosition(TimelineCanvas).X;
        double sec = Math.Max(0.0, (x - 130.0) / 10.0);
        if (App.Timeline is TimelineEngine te) te.Seek(sec);
        TimecodeDisplay.Text = TimeSpan.FromSeconds(sec).ToString(@"hh\:mm\:ss") + ":00";
        if (ProgramMediaElement.NaturalDuration.HasTimeSpan)
            ProgramMediaElement.Position = TimeSpan.FromSeconds(Math.Min(sec, ProgramMediaElement.NaturalDuration.TimeSpan.TotalSeconds));
        RenderTimelineCanvas();
    }
    private void AddVideoTrack_Click(object sender, RoutedEventArgs e) { App.Timeline.AddTrack($"V{App.Timeline.Tracks.Count + 1}", TimelineTrackKind.Video); RenderTimelineCanvas(); }
    private void AddAudioTrack_Click(object sender, RoutedEventArgs e) { App.Timeline.AddTrack($"A{App.Timeline.Tracks.Count + 1}", TimelineTrackKind.Audio); RenderTimelineCanvas(); }
    private void AddDemoClip_Click(object sender, RoutedEventArgs e) { if (App.Timeline.Tracks.Count > 0) { App.Timeline.AddClip(App.Timeline.Tracks[0].Id, $"Clip_{DateTime.Now:ss}.mp4", 45, 12); RenderTimelineCanvas(); } }

    private void GradeSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!IsLoaded) return;
        (float r, float g, float b) = App.Compositor.ApplyColorGrade(0.5f, 0.5f, 0.5f, (float)LiftSlider.Value, (float)GammaSlider.Value, (float)GainSlider.Value);
        GradePreviewText.Text = $"Grade Output: ({r:F2}, {g:F2}, {b:F2})";
        RenderScopes();
    }

    private void RenderScopes()
    {
        byte[] sampleRgba = new byte[64 * 64 * 4];
        for (int i = 0; i < sampleRgba.Length; i += 4)
        {
            byte v = (byte)((i / 4) % 256);
            sampleRgba[i] = v;
            sampleRgba[i + 1] = (byte)(255 - v / 2);
            sampleRgba[i + 2] = (byte)((v * 2) % 256);
            sampleRgba[i + 3] = 255;
        }
        SoftwareFrameProcessor.ApplyGradeAndLut(sampleRgba, (float)LiftSlider.Value, (float)GammaSlider.Value, (float)GainSlider.Value);
        var scopes = SoftwareFrameProcessor.ComputeScopes(sampleRgba, 32);
        ScopesCanvas.Children.Clear();
        int[] rH = scopes.RedHistogram;
        int[] gH = scopes.GreenHistogram;
        int[] bH = scopes.BlueHistogram;
        double max = Math.Max(1, Math.Max(rH.Max(), Math.Max(gH.Max(), bH.Max())));
        for (int b = 0; b < 32; b++)
        {
            DrawScopeBar(b * 2.7, rH[b] / max, Color.FromArgb(210, 239, 68, 68));
            DrawScopeBar(90 + b * 2.7, gH[b] / max, Color.FromArgb(210, 34, 197, 94));
            DrawScopeBar(180 + b * 2.7, bH[b] / max, Color.FromArgb(210, 59, 130, 246));
        }
    }

    private void DrawScopeBar(double x, double norm, Color color)
    {
        double h = Math.Max(1, norm * 56.0);
        var bar = new Rectangle { Width = 2.2, Height = h, Fill = new SolidColorBrush(color) };
        Canvas.SetLeft(bar, x);
        Canvas.SetTop(bar, 62 - h);
        ScopesCanvas.Children.Add(bar);
    }

    private void FullscreenHud_Click(object sender, RoutedEventArgs e)
    {
        var hud = new PlayerHudWindow(ProgramMediaElement.Source);
        hud.ShowDialog();
    }

    private void GenerateCaptions_Click(object sender, RoutedEventArgs e)
    {
        var segs = App.Timeline.GenerateWordCaptions("PSD Studio Pro IMAX and Social Creator Suite", 0.0);
        NleOutputLog.Text = string.Join(Environment.NewLine, segs.Select(s => $"[{s.StartSeconds:F2}s - {s.EndSeconds:F2}s] {s.Word}"));
    }

    private void ExportSrt_Click(object sender, RoutedEventArgs e)
    {
        var segs = App.Timeline.GenerateWordCaptions("PSD Studio Pro IMAX and Social Creator Suite", 0.0);
        var cues = segs.Select((s, i) => new SubtitleCue(i + 1, s.StartSeconds, s.EndSeconds, s.Word));
        NleOutputLog.Text = SubtitleService.ExportSrt(cues);
    }

    private void PreviewSceneMixer_Click(object sender, RoutedEventArgs e) =>
        CaptureLogBox.Text = $"ffmpeg {PSDStudioPro.Media.SceneMixerService.BuildMultiSourceSceneArgs(System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, "scene_pip.mp4"))}";

    private void GenerateDcpXml_Click(object sender, RoutedEventArgs e)
    {
        var (cpl, _, _) = PSDStudioPro.Media.DcpAuthoringService.GenerateDcpManifests(_currentProject.Name, 2400, 24);
        CaptureLogBox.Text = cpl;
    }

    private void ExportChapters_Click(object sender, RoutedEventArgs e) =>
        NleOutputLog.Text = App.Timeline.ExportYouTubeChapters(new[] { (0.0, "Intro"), (45.0, "IMAX Mastering"), (125.0, "Spatial Audio 7.1.4") });

    private void ResetEq_Click(object sender, RoutedEventArgs e) { foreach (var s in _eqSliders) s.Value = 0; }

    private void PlayEqAudio_Click(object sender, RoutedEventArgs e) => PlaySynthesizedAudio(withEcho: false);
    private void PlayEqEchoAudio_Click(object sender, RoutedEventArgs e) => PlaySynthesizedAudio(withEcho: true);

    private void PlaySynthesizedAudio(bool withEcho)
    {
        const int sr = 44100;
        float[] buf = new float[sr];
        for (int i = 0; i < buf.Length; i++)
        {
            double t = (double)i / sr;
            buf[i] = 0.25f * (float)(Math.Sin(2 * Math.PI * 220 * t) + Math.Sin(2 * Math.PI * 440 * t) + Math.Sin(2 * Math.PI * 880 * t));
        }

        float[] gains = _eqSliders.Select(s => (float)s.Value).ToArray();
        App.AudioDsp.Apply31BandEq(buf, sr, gains);
        if (withEcho && App.AudioDsp is AudioDspGraph graph)
            graph.ApplyEcho(buf, sr, 0.22, 0.45f);
        RenderFftSpectrum(buf);

        byte[] pcm = new byte[buf.Length * 2];
        for (int i = 0; i < buf.Length; i++)
        {
            short s = (short)Math.Clamp((int)(buf[i] * 32767f), short.MinValue, short.MaxValue);
            pcm[i * 2] = (byte)(s & 0xFF);
            pcm[i * 2 + 1] = (byte)((s >> 8) & 0xFF);
        }

        try
        {
            _waveOut?.Stop();
            _waveOut?.Dispose();
            _eqWaveStream?.Dispose();
            _eqAudioStream?.Dispose();
            _eqAudioStream = new MemoryStream(pcm);
            _eqWaveStream = new RawSourceWaveStream(_eqAudioStream, new WaveFormat(sr, 16, 1));
            _waveOut = new WaveOutEvent();
            _waveOut.Init(_eqWaveStream);
            _waveOut.Play();
            AudioLogBox.Text = $"Playing 31-Band EQ audio via WASAPI/WaveOut | LUFS: {App.AudioDsp.CalculateIntegratedLufs(buf, 1):F2}";
        }
        catch (Exception ex)
        {
            AudioLogBox.Text = $"Audio output device error: {ex.Message}";
        }
    }

    private void RenderFftSpectrum(float[] monoSamples)
    {
        float[] db = SpectralAnalyzer.ComputeMagnitudeSpectrumDb(monoSamples, 512);
        FftSpectrumCanvas.Children.Clear();
        for (int i = 0; i < Math.Min(128, db.Length); i++)
        {
            double norm = Math.Clamp((db[i] + 80.0) / 80.0, 0.02, 1.0);
            double h = norm * 58.0;
            var bar = new Rectangle { Width = 4, Height = h, Fill = Brushes.DeepSkyBlue };
            Canvas.SetLeft(bar, i * 6);
            Canvas.SetTop(bar, 62 - h);
            FftSpectrumCanvas.Children.Add(bar);
        }
    }

    private void SpatialRoomCanvas_MouseDown(object sender, MouseButtonEventArgs e)
    {
        Point p = e.GetPosition(SpatialRoomCanvas);
        float x = (float)((p.X - 170) / 140.0);
        float y = (float)((83 - p.Y) / 70.0);
        App.Spatial.UpsertObject(new SpatialObject3D($"obj_{App.Spatial.Objects.Count + 1}", $"3D_Obj_{App.Spatial.Objects.Count + 1}", x, y, 0.2f, x * 90f, y * 45f, 0.2f));
        RenderSpatialRoom();
    }

    private void PreviewAdmBwf_Click(object sender, RoutedEventArgs e)
    {
        if (App.Spatial.Objects.Count == 0)
            App.Spatial.UpsertObject(new SpatialObject3D("obj1", "Helicopter", 0.5f, 0.8f, 0.4f, 35f, 25f, 0.2f));
        AudioLogBox.Text = App.Spatial.GenerateAdmBwfXml("PSD Studio Pro Master", SpatialBusLayout.Atmos714, App.Spatial.Objects);
    }

    private async void TestAdr_Click(object sender, RoutedEventArgs e)
    {
        string countdown = string.Join(" - ", App.Dubbing.GetPunchInCountdown(3));
        string wavPath = System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, $"adr_{DateTime.Now:HHmmss}.wav");
        try
        {
            using var waveIn = new WaveInEvent { WaveFormat = new WaveFormat(48000, 16, 1) };
            using var writer = new WaveFileWriter(wavPath, waveIn.WaveFormat);
            waveIn.DataAvailable += (_, a) => writer.Write(a.Buffer, 0, a.BytesRecorded);
            waveIn.StartRecording();
            AudioLogBox.Text = $"ADR Punch-In ({countdown}) -> Recording 2s from Microphone...";
            await Task.Delay(2000);
            waveIn.StopRecording();
            AudioLogBox.Text = $"ADR Recorded 2s -> {wavPath}";
        }
        catch (Exception ex)
        {
            AudioLogBox.Text = $"ADR Countdown: {countdown} -> RECORD (No mic device active: {ex.Message})";
        }
    }

    private void VerifyVfxDag_Click(object sender, RoutedEventArgs e)
    {
        App.Compositor.AddNode(new CompositorNode("src", "MediaIn", new()));
        App.Compositor.AddNode(new CompositorNode("grade", "AcesColor", new()));
        App.Compositor.AddNode(new CompositorNode("out", "MediaOut", new()));
        App.Compositor.Connect("src", "grade");
        App.Compositor.Connect("grade", "out");
        RenderVfxGraph();
        VfxLogBox.Text = "Topological Order: " + string.Join(" -> ", App.Compositor.GetTopologicalOrder());
    }

    private void AddGoldLayer_Click(object sender, RoutedEventArgs e) => AddSolidLayer("Gold Matte", 229, 169, 60, 200);
    private void AddBlueLayer_Click(object sender, RoutedEventArgs e) => AddSolidLayer("Blue Screen", 58, 134, 255, 160);

    private void AddSolidLayer(string name, byte r, byte g, byte b, byte a)
    {
        ImageLayer layer = App.ImageCanvas.AddLayer(name, ImageBlendMode.Screen, 0.85f);
        for (int i = 0; i < layer.RgbaPixels.Length; i += 4)
        {
            layer.RgbaPixels[i] = b;
            layer.RgbaPixels[i + 1] = g;
            layer.RgbaPixels[i + 2] = r;
            layer.RgbaPixels[i + 3] = a;
        }
        RenderImageCanvasPreview();
    }

    private void ImageStudioPreview_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;
        if (App.ImageCanvas.Layers.Count == 0) App.ImageCanvas.AddLayer("Brush Layer", ImageBlendMode.Normal, 1f);
        ImageLayer active = App.ImageCanvas.Layers[^1];
        Point pt = e.GetPosition(ImageStudioPreview);
        int cx = (int)(pt.X / Math.Max(1, ImageStudioPreview.ActualWidth) * App.ImageCanvas.Width);
        int cy = (int)(pt.Y / Math.Max(1, ImageStudioPreview.ActualHeight) * App.ImageCanvas.Height);
        for (int dy = -4; dy <= 4; dy++)
        for (int dx = -4; dx <= 4; dx++)
        {
            int px = cx + dx, py = cy + dy;
            if (px >= 0 && px < App.ImageCanvas.Width && py >= 0 && py < App.ImageCanvas.Height)
            {
                int idx = (py * App.ImageCanvas.Width + px) * 4;
                active.RgbaPixels[idx] = 60;
                active.RgbaPixels[idx + 1] = 169;
                active.RgbaPixels[idx + 2] = 229;
                active.RgbaPixels[idx + 3] = 255;
            }
        }
        RenderImageCanvasPreview();
    }

    private void ExportImagePng_Click(object sender, RoutedEventArgs e)
    {
        if (ImageStudioPreview.Source is not BitmapSource bmp) return;
        var dlg = new SaveFileDialog { Filter = "PNG Image (*.png)|*.png", FileName = "PSD_Matte.png" };
        if (dlg.ShowDialog() != true) return;
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(bmp));
        using var fs = File.Create(dlg.FileName);
        enc.Save(fs);
        CaptureLogBox.Text = $"Exported PNG: {dlg.FileName}";
    }

    private void PrevCel_Click(object sender, RoutedEventArgs e) { _celFrameIndex = Math.Max(1, _celFrameIndex - 1); RefreshCelCanvas(); }
    private void NextCel_Click(object sender, RoutedEventArgs e) { _celFrameIndex++; RefreshCelCanvas(); }

    private void Cel2DCanvas_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (!_celStrokes.ContainsKey(_celFrameIndex)) _celStrokes[_celFrameIndex] = new();
        _activeCelStroke = new Polyline { Stroke = Brushes.Gold, StrokeThickness = 2.5 };
        _activeCelStroke.Points.Add(e.GetPosition(Cel2DCanvas));
        _celStrokes[_celFrameIndex].Add(_activeCelStroke);
        RefreshCelCanvas();
    }

    private void Cel2DCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && _activeCelStroke is not null)
            _activeCelStroke.Points.Add(e.GetPosition(Cel2DCanvas));
    }

    private void RefreshCelCanvas()
    {
        CelFrameText.Text = $"Cel Frame: {_celFrameIndex} (Onion Skin Active)";
        Cel2DCanvas.Children.Clear();
        if (_celFrameIndex > 1 && _celStrokes.TryGetValue(_celFrameIndex - 1, out var prev))
        {
            foreach (var p in prev)
                Cel2DCanvas.Children.Add(new Polyline { Points = new PointCollection(p.Points), Stroke = new SolidColorBrush(Color.FromArgb(70, 58, 134, 255)), StrokeThickness = 2 });
        }
        if (_celStrokes.TryGetValue(_celFrameIndex, out var cur))
        {
            foreach (var p in cur)
                Cel2DCanvas.Children.Add(p);
        }
    }

    private void Viewport3DCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;
        Point p = e.GetPosition(Viewport3DCanvas);
        _yaw3D = p.X * 0.015;
        _pitch3D = p.Y * 0.015;
        Render3DViewport();
    }

    private void Render3DViewport()
    {
        Viewport3DCanvas.Children.Clear();
        (double X, double Y, double Z)[] verts =
        {
            (-1,-1,-1),(1,-1,-1),(1,1,-1),(-1,1,-1),
            (-1,-1, 1),(1,-1, 1),(1,1, 1),(-1,1, 1)
        };
        int[,] edges = { {0,1},{1,2},{2,3},{3,0},{4,5},{5,6},{6,7},{7,4},{0,4},{1,5},{2,6},{3,7} };
        var projected = new Point[8];
        double cy = Math.Cos(_yaw3D), sy = Math.Sin(_yaw3D), cp = Math.Cos(_pitch3D), sp = Math.Sin(_pitch3D);
        for (int i = 0; i < 8; i++)
        {
            double x1 = verts[i].X * cy - verts[i].Z * sy;
            double z1 = verts[i].X * sy + verts[i].Z * cy;
            double y2 = verts[i].Y * cp - z1 * sp;
            double z2 = verts[i].Y * sp + z1 * cp + 4.0;
            projected[i] = new Point(180 + (x1 / z2) * 180, 120 + (y2 / z2) * 180);
        }
        for (int e = 0; e < edges.GetLength(0); e++)
        {
            var line = new Line
            {
                X1 = projected[edges[e, 0]].X, Y1 = projected[edges[e, 0]].Y,
                X2 = projected[edges[e, 1]].X, Y2 = projected[edges[e, 1]].Y,
                Stroke = Brushes.DeepSkyBlue, StrokeThickness = 1.6
            };
            Viewport3DCanvas.Children.Add(line);
        }
    }

    private void SendDownloadedToTimeline_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_lastDownloadedPath) || !File.Exists(_lastDownloadedPath))
        {
            DownloadLogBox.AppendText($"Download a valid media file first before sending to timeline.{Environment.NewLine}");
            return;
        }
        if (App.Timeline.Tracks.Count > 0)
        {
            App.Timeline.AddClip(App.Timeline.Tracks[0].Id, _lastDownloadedPath, 48, 20);
            RenderTimelineCanvas();
            WorkspaceTabs.SelectedItem = TabNle;
        }
    }

    private void SolveIkTest_Click(object sender, RoutedEventArgs e) =>
        AnimationLogBox.Text = string.Join(Environment.NewLine, App.Animation.SolveTwoBoneIk(0, 0, 100, 100, 120, 80).Select((j, i) => $"Joint {i}: ({j.X:F2}, {j.Y:F2})"));

    private void LipSyncTest_Click(object sender, RoutedEventArgs e) =>
        AnimationLogBox.Text = "Phonemes: " + string.Join(" -> ", App.Animation.MapTextToLipSyncPhonemes("PSD STUDIO PRO"));

    private void ParseBvhSample_Click(object sender, RoutedEventArgs e)
    {
        string sample = "HIERARCHY\nROOT Hips\n{\nOFFSET 0 0 0\nCHANNELS 6 Xposition Yposition Zposition Zrotation Xrotation Yrotation\n}\nMOTION\nFrames: 1\nFrame Time: 0.033333\n0 10 0 5 10 15";
        var frames = App.MoCap.ParseBvh(sample);
        AnimationLogBox.Text = $"Parsed {frames.Count} BVH frame(s). Root Joint: {frames[0].Joints[0]}";
    }

    private void BrowseDownloadPath_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog
        {
            Title = "Select Download Output Folder",
            InitialDirectory = Directory.Exists(DownloadOutputPathBox.Text) ? DownloadOutputPathBox.Text : App.PathResolver.ProjectsDirectory
        };
        if (dlg.ShowDialog() == true)
            DownloadOutputPathBox.Text = dlg.FolderName;
    }

    private async void DownloadUrlBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!IsLoaded) return;
        string url = DownloadUrlBox.Text.Trim();
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            return;

        _inspectCts?.Cancel();
        _inspectCts?.Dispose();
        _inspectCts = new CancellationTokenSource();
        CancellationToken ct = _inspectCts.Token;
        try
        {
            await Task.Delay(500, ct);
            await InspectUrlInternalAsync(url, ct, allowAutoDownload: true);
        }
        catch (OperationCanceledException) { }
    }

    private async void InspectUrl_Click(object sender, RoutedEventArgs e)
    {
        _inspectCts?.Cancel();
        _inspectCts?.Dispose();
        _inspectCts = new CancellationTokenSource();
        await InspectUrlInternalAsync(DownloadUrlBox.Text.Trim(), _inspectCts.Token, allowAutoDownload: false);
    }

    private async Task InspectUrlInternalAsync(string url, CancellationToken ct, bool allowAutoDownload = false)
    {
        if (App.Downloader is not PSDStudioPro.Media.DownloaderService svc) return;
        DownloadMetaTitle.Text = "Inspecting URL (thumbnail, preview stream, 240p-16K formats, FPS)...";
        DownloadMetaSub.Text = url;
        _previewStreamUrl = null;
        StopDownloadPreview_Click(this, new RoutedEventArgs());

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(25));

        try
        {
            var meta = await svc.InspectMediaUrlAsync(url, timeoutCts.Token);
            if (ct.IsCancellationRequested) return;
            DownloadMetaTitle.Text = meta.Title;
            _previewStreamUrl = meta.PreviewStreamUrl;
            string heightsText = meta.AvailableHeights.Count > 0 ? string.Join(", ", meta.AvailableHeights.Select(h => $"{h}p")) : "Auto";
            string fpsText = meta.AvailableFpsRates.Count > 0 ? string.Join(", ", meta.AvailableFpsRates.Select(f => $"{f}fps")) : "Auto";
            string previewStatus = string.IsNullOrWhiteSpace(_previewStreamUrl) ? "Thumbnail Ready" : "Preview Ready";
            DownloadMetaSub.Text = $"Uploader: {meta.Uploader} | {TimeSpan.FromSeconds(meta.DurationSeconds):mm\\:ss} | {previewStatus} | Res: {heightsText} | FPS: {fpsText}";

            if (!string.IsNullOrWhiteSpace(meta.ThumbnailUrl))
            {
                using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                byte[] imgBytes = await http.GetByteArrayAsync(meta.ThumbnailUrl, timeoutCts.Token);
                using var ms = new MemoryStream(imgBytes);
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = ms;
                bmp.EndInit();
                bmp.Freeze();
                DownloadThumbnailImage.Source = bmp;
            }

            if (allowAutoDownload && AutoDownloadCheck.IsChecked == true && !ct.IsCancellationRequested)
                await ExecuteSingleDownloadAsync(url);
        }
        catch (OperationCanceledException)
        {
            if (!ct.IsCancellationRequested)
                DownloadMetaTitle.Text = "Inspection timed out after 25s.";
        }
        catch (Exception ex)
        {
            DownloadMetaTitle.Text = "URL Inspection Note";
            DownloadMetaSub.Text = ex.Message;
        }
    }

    private void PlayDownloadPreview_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_previewStreamUrl))
        {
            DownloadMetaSub.Text = "No direct preview stream URL available yet. Paste a URL or click Inspect URL first.";
            return;
        }
        DownloadPreviewMedia.Visibility = Visibility.Visible;
        DownloadPreviewMedia.Source = new Uri(_previewStreamUrl);
        DownloadPreviewMedia.Play();
    }

    private void StopDownloadPreview_Click(object sender, RoutedEventArgs e)
    {
        DownloadPreviewMedia.Stop();
        DownloadPreviewMedia.Source = null;
        DownloadPreviewMedia.Visibility = Visibility.Collapsed;
    }

    private void DownloadPresetTierCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || DownloadPresetTierCombo.SelectedItem is not ComboBoxItem item) return;
        string? tag = item.Tag?.ToString();
        if (string.IsNullOrWhiteSpace(tag)) return;

        string[] parts = tag.Split(':');
        if (parts.Length != 4) return;
        string fmtTag = $"{parts[0]}:{parts[1]}";
        SelectComboByTag(DownloadFormatCombo, fmtTag);
        SelectComboByTag(DownloadResCombo, parts[2]);
        SelectComboByTag(DownloadAudioRateCombo, parts[3]);
    }

    private static void SelectComboByTag(ComboBox combo, string tagValue)
    {
        foreach (object item in combo.Items)
        {
            if (item is ComboBoxItem ci && string.Equals(ci.Tag?.ToString(), tagValue, StringComparison.OrdinalIgnoreCase))
            {
                combo.SelectedItem = ci;
                return;
            }
        }
    }

    private async void AutoDownloadNow_Click(object sender, RoutedEventArgs e)
    {
        string url = DownloadUrlBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(url)) return;
        _inspectCts?.Cancel();
        _inspectCts?.Dispose();
        _inspectCts = new CancellationTokenSource();
        await InspectUrlInternalAsync(url, _inspectCts.Token, allowAutoDownload: false);
        if (!_inspectCts.IsCancellationRequested)
            await ExecuteSingleDownloadAsync(url);
    }

    private DownloadRequest BuildCurrentDownloadRequest(string url)
    {
        string fmtTag = (DownloadFormatCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "video:mp4";
        string[] fmtParts = fmtTag.Split(':');
        bool audioOnly = fmtParts[0] == "audio";
        string ext = fmtParts.Length > 1 ? fmtParts[1] : "mp4";

        int maxH = int.TryParse((DownloadResCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(), out int hVal) ? hVal : 0;
        int fps = int.TryParse((DownloadFpsCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(), out int fVal) ? fVal : 0;
        int audioKbps = int.TryParse((DownloadAudioRateCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(), out int aVal) ? aVal : 320;

        string outDir = string.IsNullOrWhiteSpace(DownloadOutputPathBox.Text)
            ? App.PathResolver.ProjectsDirectory
            : DownloadOutputPathBox.Text.Trim();

        string? cookies = (CookiesCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
        if (string.Equals(cookies, "None", StringComparison.OrdinalIgnoreCase)) cookies = null;

        return new DownloadRequest(
            Url: url,
            OutputDirectory: outDir,
            QualityProfile: "bestvideo+bestaudio/best",
            AudioOnly: audioOnly,
            AudioFormat: audioOnly ? ext : null,
            EmbedSubtitles: SubtitlesCheck.IsChecked == true,
            EmbedChapters: true,
            CookiesFromBrowser: cookies,
            RemoveSponsorBlock: SponsorBlockCheck.IsChecked == true,
            PlaylistItems: string.IsNullOrWhiteSpace(PlaylistItemsBox.Text) ? null : PlaylistItemsBox.Text.Trim(),
            UseAria2c: Aria2cCheck.IsChecked == true,
            MaxHeight: maxH > 0 ? maxH : null,
            TargetFps: fps > 0 ? fps : null,
            AudioBitrateKbps: audioKbps,
            OutputContainer: audioOnly ? null : ext,
            EnsureUniversalH264Aac: UniversalH264Check.IsChecked == true);
    }

    private void BuildDownloadCmd_Click(object sender, RoutedEventArgs e) =>
        DownloadLogBox.Text = $"yt-dlp {App.Downloader.BuildYtDlpArguments(BuildCurrentDownloadRequest(DownloadUrlBox.Text))}";

    private void AddToDownloadQueue_Click(object sender, RoutedEventArgs e)
    {
        string url = DownloadUrlBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(url)) return;
        string title = string.IsNullOrWhiteSpace(DownloadMetaTitle.Text) || DownloadMetaTitle.Text.StartsWith("Paste ")
            ? url : DownloadMetaTitle.Text;
        _downloadQueue.Add(new DownloadQueueItem(url, BuildCurrentDownloadRequest(url), title));
    }

    private async void StartQueueItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: DownloadQueueItem item })
            await RunQueueItemAsync(item);
    }

    private void PauseQueueItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: DownloadQueueItem item } && item.Status == "Downloading")
        {
            item.Cts?.Cancel();
            item.Status = "Paused (resumable)";
        }
    }

    private void StopQueueItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: DownloadQueueItem item })
        {
            item.Cts?.Cancel();
            item.Status = "Stopped";
            item.ProgressPercent = 0;
        }
    }

    private async void StartAllQueue_Click(object sender, RoutedEventArgs e)
    {
        foreach (DownloadQueueItem item in _downloadQueue.ToList())
        {
            if (item.Status != "Completed" && item.Status != "Downloading")
                _ = RunQueueItemAsync(item);
        }
        await Task.CompletedTask;
    }

    private void PauseAllQueue_Click(object sender, RoutedEventArgs e)
    {
        foreach (DownloadQueueItem item in _downloadQueue)
        {
            if (item.Status == "Downloading")
            {
                item.Cts?.Cancel();
                item.Status = "Paused (resumable)";
            }
        }
    }

    private void StopAllQueue_Click(object sender, RoutedEventArgs e)
    {
        foreach (DownloadQueueItem item in _downloadQueue)
        {
            item.Cts?.Cancel();
            if (item.Status != "Completed")
            {
                item.Status = "Stopped";
                item.ProgressPercent = 0;
            }
        }
    }

    private void ClearCompletedQueue_Click(object sender, RoutedEventArgs e)
    {
        foreach (DownloadQueueItem item in _downloadQueue.Where(i => i.Status == "Completed" || i.Status == "Stopped").ToList())
            _downloadQueue.Remove(item);
    }

    private async Task RunQueueItemAsync(DownloadQueueItem item)
    {
        if (item.Status == "Downloading") return;
        item.Cts?.Cancel();
        item.Cts?.Dispose();
        item.Cts = new CancellationTokenSource();
        item.Status = "Queued (waiting slot)";

        await _queueGate.WaitAsync(item.Cts.Token);
        item.Status = "Downloading";

        var progress = new Progress<PSDStudioPro.Media.DownloadProgressInfo>(info =>
        {
            if (info.Percent >= 0)
            {
                item.ProgressPercent = info.Percent;
                item.Speed = info.Speed;
                item.Eta = info.Eta;
            }
        });

        try
        {
            DownloadResult res = App.Downloader is PSDStudioPro.Media.DownloaderService svc
                ? await svc.EnqueueDownloadWithProgressAsync(item.Request, progress, item.Cts.Token)
                : await App.Downloader.EnqueueDownloadAsync(item.Request, item.Cts.Token);

            if (res.Success)
            {
                item.Status = "Completed";
                item.ProgressPercent = 100;
                item.OutputPath = res.OutputPath;
                _lastDownloadedPath = res.OutputPath;
            }
            else if (item.Status == "Downloading")
            {
                item.Status = $"Error: {res.ErrorMessage}";
            }
        }
        catch (OperationCanceledException)
        {
            if (item.Status == "Downloading")
                item.Status = "Stopped";
        }
        catch (Exception ex)
        {
            item.Status = $"Error: {ex.Message}";
        }
        finally
        {
            _queueGate.Release();
            item.Cts?.Dispose();
            item.Cts = null;
        }
    }

    private async void ProbeFormats_Click(object sender, RoutedEventArgs e)
    {
        string url = DownloadUrlBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(url)) { DownloadLogBox.Text = "Enter a valid URL first."; return; }
        if (App.Downloader is PSDStudioPro.Media.DownloaderService svc)
        {
            DownloadLogBox.Text = "Probing formats with yt-dlp -F...";
            try { DownloadLogBox.Text = await svc.ProbeFormatsAsync(url); }
            catch (Exception ex) { DownloadLogBox.Text = $"Format probe error: {ex.Message}"; }
        }
    }

    private async void SniffEmbedded_Click(object sender, RoutedEventArgs e)
    {
        if (App.Downloader is PSDStudioPro.Media.DownloaderService svc)
        {
            DownloadLogBox.Text = "Sniffing embedded .m3u8/.mpd/.mp4 URLs...";
            try
            {
                var urls = await svc.ExtractEmbeddedStreamUrlsAsync(DownloadUrlBox.Text.Trim());
                DownloadLogBox.Text = urls.Count > 0 ? string.Join(Environment.NewLine, urls) : "No direct embedded stream URLs found in page HTML.";
                foreach (string u in urls.Take(5)) _downloadQueue.Add(new DownloadQueueItem(u, BuildCurrentDownloadRequest(u)));
            }
            catch (Exception ex) { DownloadLogBox.Text = $"Sniff error: {ex.Message}"; }
        }
    }

    private async void DownloadVideoNow_Click(object sender, RoutedEventArgs e)
    {
        var req = BuildCurrentDownloadRequest(DownloadUrlBox.Text.Trim()) with
        {
            AudioOnly = false,
            AudioFormat = null,
            OutputContainer = "mp4"
        };
        await ExecuteDownloadRequestAsync(req);
    }

    private async void DownloadAudioNow_Click(object sender, RoutedEventArgs e)
    {
        var baseReq = BuildCurrentDownloadRequest(DownloadUrlBox.Text.Trim());
        string audioFmt = baseReq.AudioOnly && !string.IsNullOrWhiteSpace(baseReq.AudioFormat) ? baseReq.AudioFormat : "mp3";
        var req = baseReq with
        {
            AudioOnly = true,
            AudioFormat = audioFmt,
            OutputContainer = null
        };
        await ExecuteDownloadRequestAsync(req);
    }

    private async void RunDownloadNow_Click(object sender, RoutedEventArgs e) => await ExecuteSingleDownloadAsync(DownloadUrlBox.Text.Trim());

    private async void ProcessDownloadQueue_Click(object sender, RoutedEventArgs e)
    {
        foreach (object item in DownloadQueueList.Items.Cast<object>().ToList())
        {
            if (item is string url) await ExecuteSingleDownloadAsync(url);
        }
    }

    private void CancelDownload_Click(object sender, RoutedEventArgs e) => _downloadCts?.Cancel();

    private Task ExecuteSingleDownloadAsync(string url) =>
        ExecuteDownloadRequestAsync(BuildCurrentDownloadRequest(url));

    private async Task ExecuteDownloadRequestAsync(DownloadRequest req)
    {
        _downloadCts?.Cancel();
        _downloadCts?.Dispose();
        _downloadCts = new CancellationTokenSource();
        DownloadProgressBar.Value = 0;
        DownloadProgressText.Text = "Starting (0%)...";
        DownloadLogBox.Text = $"Starting download: {req.Url}{Environment.NewLine}";

        var progress = new Progress<PSDStudioPro.Media.DownloadProgressInfo>(info =>
        {
            if (info.Percent >= 0)
            {
                DownloadProgressBar.Value = info.Percent;
                DownloadProgressText.Text = $"{info.Percent:F1}% | Speed: {info.Speed} | ETA: {info.Eta}";
            }
            DownloadLogBox.AppendText(info.RawLine + Environment.NewLine);
            DownloadLogBox.ScrollToEnd();
        });

        DownloadResult res = App.Downloader is PSDStudioPro.Media.DownloaderService svc
            ? await svc.EnqueueDownloadWithProgressAsync(req, progress, _downloadCts.Token)
            : await App.Downloader.EnqueueDownloadAsync(req, _downloadCts.Token);

        if (res.Success)
        {
            _lastDownloadedPath = res.OutputPath;
            DownloadProgressBar.Value = 100;
            DownloadProgressText.Text = $"Completed: {res.OutputPath}";
        }
        else
        {
            DownloadProgressText.Text = $"Error: {res.ErrorMessage}";
        }
    }

    private async void QueueAiJob_Click(object sender, RoutedEventArgs e)
    {
        string cap = AiCapabilitiesList.SelectedItem?.ToString() ?? App.AiPipeline.AvailableCapabilities[0];
        var res = await App.AiPipeline.RunJobAsync(new AiJobRequest(cap, "Prompt", "output.mp4", App.Preferences.AiPreferLocalOnnx, App.Preferences.AiByoApiEndpoint));
        AiLogBox.Text = $"{res.BackendUsed}: {res.Message}";
    }

    private void PreviewCapture_Click(object sender, RoutedEventArgs e) =>
        CaptureLogBox.Text = $"ffmpeg {App.Capture.BuildScreenCaptureFfmpegArgs(System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, "capture_60fps.mp4"), 60, true)}";

    private void SwitchTab_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem mi) return;
        string? tag = mi.Tag?.ToString();
        WorkspaceTabs.SelectedItem = tag switch
        {
            "ProPlayer" => TabProPlayer,
            "Downloader" => TabDownloader,
            "ImageConverterFx" => TabImageConverterFx,
            "ImageCapture" => TabImageCapture,
            "AiStudio" => TabAiStudio,
            _ => TabNle
        };
    }

    // === Inbuilt Pro Video & Audio Player ===
    private void ProPlayerAddFiles_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Multiselect = true, Filter = "Video and Audio|*.mp4;*.mkv;*.mov;*.avi;*.webm;*.mp3;*.wav;*.flac;*.m4a|All Files|*.*" };
        if (dlg.ShowDialog() != true) return;
        foreach (string f in dlg.FileNames) ProPlayerPlaylist.Items.Add(f);
        if (ProPlayerPlaylist.SelectedIndex < 0 && ProPlayerPlaylist.Items.Count > 0)
        {
            ProPlayerPlaylist.SelectedIndex = 0;
            PlaySelectedProPlayerItem();
        }
    }

    private void ProPlayerClear_Click(object sender, RoutedEventArgs e)
    {
        ProPlayerMedia.Stop();
        ProPlayerMedia.Source = null;
        ProPlayerPlaylist.Items.Clear();
        ProPlayerSeekFill.Width = 0;
        ProPlayerTimeText.Text = "00:00 / 00:00";
        ProPlayerInfoText.Text = "Playlist cleared.";
    }
    private void ProPlayerPlaylist_DoubleClick(object sender, MouseButtonEventArgs e) => PlaySelectedProPlayerItem();
    private void ProPlayerPlay_Click(object sender, RoutedEventArgs e) { if (ProPlayerMedia.Source is null) PlaySelectedProPlayerItem(); else ProPlayerMedia.Play(); }
    private void ProPlayerPause_Click(object sender, RoutedEventArgs e) => ProPlayerMedia.Pause();
    private void ProPlayerStop_Click(object sender, RoutedEventArgs e) => ProPlayerMedia.Stop();

    private void ProPlayerPrev_Click(object sender, RoutedEventArgs e)
    {
        if (ProPlayerPlaylist.Items.Count == 0) return;
        ProPlayerPlaylist.SelectedIndex = Math.Max(0, ProPlayerPlaylist.SelectedIndex - 1);
        PlaySelectedProPlayerItem();
    }

    private void ProPlayerNext_Click(object sender, RoutedEventArgs e)
    {
        if (ProPlayerPlaylist.Items.Count == 0) return;
        ProPlayerPlaylist.SelectedIndex = (ProPlayerPlaylist.SelectedIndex + 1) % ProPlayerPlaylist.Items.Count;
        PlaySelectedProPlayerItem();
    }

    private void ProPlayerMedia_Ended(object sender, RoutedEventArgs e)
    {
        if (ProPlayerPlaylist.SelectedIndex + 1 < ProPlayerPlaylist.Items.Count)
        {
            ProPlayerPlaylist.SelectedIndex++;
            PlaySelectedProPlayerItem();
        }
        else
        {
            ProPlayerMedia.Stop();
        }
    }

    private async void PlaySelectedProPlayerItem()
    {
        if (ProPlayerPlaylist.SelectedItem is not string path) return;
        if (!File.Exists(path))
        {
            ProPlayerInfoText.Text = $"File not found: {path}";
            return;
        }
        ProPlayerMedia.Source = new Uri(path);
        ProPlayerMedia.Volume = ProPlayerVolSlider.Value;
        if (ProPlayerSpeedCombo.SelectedItem is ComboBoxItem ci && double.TryParse(ci.Tag?.ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double r))
            ProPlayerMedia.SpeedRatio = r;
        ProPlayerMedia.Play();
        try
        {
            MediaProbeResult info = await App.MediaEngine.ProbeAsync(path);
            ProPlayerInfoText.Text = $"{System.IO.Path.GetFileName(path)} | {info.Width}x{info.Height} @ {info.Fps:F2}fps | {info.VideoCodec}/{info.AudioCodec} ({info.SampleRate}Hz)";
        }
        catch { ProPlayerInfoText.Text = System.IO.Path.GetFileName(path); }
    }

    private void ProPlayerSpeed_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && ProPlayerSpeedCombo.SelectedItem is ComboBoxItem ci && double.TryParse(ci.Tag?.ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double r))
            ProPlayerMedia.SpeedRatio = r;
    }

    private void ProPlayerVol_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (IsLoaded) ProPlayerMedia.Volume = ProPlayerVolSlider.Value;
    }

    private void ProPlayerSeek_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (!ProPlayerMedia.NaturalDuration.HasTimeSpan) return;
        double total = ProPlayerMedia.NaturalDuration.TimeSpan.TotalSeconds;
        double target = App.MediaEngine.ComputeSeekPositionSeconds(e.GetPosition(ProPlayerSeekTrack).X, ProPlayerSeekTrack.ActualWidth, total);
        ProPlayerMedia.Position = TimeSpan.FromSeconds(target);
        UpdateProPlayerSeek();
    }

    private void UpdateProPlayerSeek()
    {
        if (!ProPlayerMedia.NaturalDuration.HasTimeSpan) return;
        double total = ProPlayerMedia.NaturalDuration.TimeSpan.TotalSeconds;
        double pos = ProPlayerMedia.Position.TotalSeconds;
        if (_abLoopA is double a && _abLoopB is double b && b > a && pos >= b)
            ProPlayerMedia.Position = TimeSpan.FromSeconds(a);
        if (total > 0 && ProPlayerSeekTrack.ActualWidth > 0)
            ProPlayerSeekFill.Width = Math.Clamp((pos / total) * ProPlayerSeekTrack.ActualWidth, 0, ProPlayerSeekTrack.ActualWidth);
        ProPlayerTimeText.Text = $"{ProPlayerMedia.Position:mm\\:ss} / {ProPlayerMedia.NaturalDuration.TimeSpan:mm\\:ss}";
    }

    private void ProPlayerSetA_Click(object sender, RoutedEventArgs e)
    {
        _abLoopA = ProPlayerMedia.Position.TotalSeconds;
        ProPlayerInfoText.Text = $"A-B Loop Start (A): {_abLoopA:F2}s";
    }

    private void ProPlayerSetB_Click(object sender, RoutedEventArgs e)
    {
        _abLoopB = ProPlayerMedia.Position.TotalSeconds;
        ProPlayerInfoText.Text = $"A-B Loop Active: {_abLoopA ?? 0:F2}s -> {_abLoopB:F2}s";
    }

    private void ProPlayerClearAB_Click(object sender, RoutedEventArgs e)
    {
        _abLoopA = null;
        _abLoopB = null;
        ProPlayerInfoText.Text = "A-B Loop cleared.";
    }

    private async void ConvertVideoToGif_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input)) { CaptureLogBox.Text = "Import a video file in Media Pool first."; return; }
        string outGif = System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, $"{System.IO.Path.GetFileNameWithoutExtension(input)}.gif");
        CaptureLogBox.Text = "Converting video to animated GIF...";
        bool ok = App.MediaEngine is PSDStudioPro.Media.MediaEngine me && await me.ConvertVideoToGifAsync(input, outGif);
        CaptureLogBox.Text = ok ? $"GIF created: {outGif}" : "GIF conversion failed.";
    }

    private async void ExtractMp3_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input)) { CaptureLogBox.Text = "Import a video/audio file in Media Pool first."; return; }
        string outMp3 = System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, $"{System.IO.Path.GetFileNameWithoutExtension(input)}.mp3");
        CaptureLogBox.Text = "Extracting 320kbps MP3 audio...";
        bool ok = App.MediaEngine is PSDStudioPro.Media.MediaEngine me && await me.ExtractAudioMp3Async(input, outMp3, 320);
        CaptureLogBox.Text = ok ? $"MP3 extracted: {outMp3}" : "MP3 extraction failed.";
    }

    private async void InspectSha256_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input)) { CaptureLogBox.Text = "Import a file in Media Pool first."; return; }
        string sha = PSDStudioPro.Media.MediaEngine.ComputeFileSha256(input);
        try
        {
            var probe = await App.MediaEngine.ProbeAsync(input);
            CaptureLogBox.Text = $"File: {input}\nSHA-256: {sha}\nVideo: {probe.VideoCodec} {probe.Width}x{probe.Height} @ {probe.Fps:F2}fps\nAudio: {probe.AudioCodec} {probe.AudioChannels}ch {probe.SampleRate}Hz";
        }
        catch (Exception ex) { CaptureLogBox.Text = $"SHA-256: {sha}\nProbe note: {ex.Message}"; }
    }

    private void ProPlayerFullscreen_Click(object sender, RoutedEventArgs e) => new PlayerHudWindow(ProPlayerMedia.Source).ShowDialog();

    // === Universal Image Converter, Upscaler & Pro Effects ===
    private void OpenImageFx_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tiff;*.webp;*.ico;*.tga|All Files|*.*" };
        if (dlg.ShowDialog() != true) return;
        try
        {
            _imageFxPath = dlg.FileName;
            var bmp = new BitmapImage(new Uri(_imageFxPath));
            var fmt = new FormatConvertedBitmap(bmp, PixelFormats.Bgra32, null, 0);
            _imageFxWidth = fmt.PixelWidth;
            _imageFxHeight = fmt.PixelHeight;
            _imageFxOriginalRgba = new byte[_imageFxWidth * _imageFxHeight * 4];
            fmt.CopyPixels(_imageFxOriginalRgba, _imageFxWidth * 4, 0);
            _imageFxCurrentRgba = (byte[])_imageFxOriginalRgba.Clone();
            ImageFxStatusText.Text = $"Loaded: {System.IO.Path.GetFileName(_imageFxPath)} ({_imageFxWidth}x{_imageFxHeight})";
            RenderImageFxPreview();
        }
        catch (Exception ex) { ImageFxStatusText.Text = $"Unable to decode image directly: {ex.Message}"; }
    }

    private void ImageFxFilter_Changed(object sender, SelectionChangedEventArgs e) => RecomputeImageFx();
    private void ImageFxSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e) => RecomputeImageFx();

    private void RecomputeImageFx()
    {
        if (!IsLoaded || _imageFxOriginalRgba is null) return;
        _imageFxCurrentRgba = (byte[])_imageFxOriginalRgba.Clone();
        if (ImageEffectCombo.SelectedItem is ImageEffectPreset preset && preset != ImageEffectPreset.None)
            _imageFxService.ApplyEffect(_imageFxCurrentRgba, _imageFxWidth, _imageFxHeight, preset);
        _imageFxService.AdjustBrightnessContrast(_imageFxCurrentRgba, (float)ImageBrightSlider.Value, (float)ImageContrastSlider.Value);
        RenderImageFxPreview();
    }

    private void RotateImageFx_Click(object sender, RoutedEventArgs e)
    {
        if (_imageFxOriginalRgba is null) return;
        _imageFxOriginalRgba = _imageFxService.Rotate90Clockwise(_imageFxOriginalRgba, _imageFxWidth, _imageFxHeight);
        (_imageFxWidth, _imageFxHeight) = (_imageFxHeight, _imageFxWidth);
        RecomputeImageFx();
    }

    private void FlipHImageFx_Click(object sender, RoutedEventArgs e)
    {
        if (_imageFxOriginalRgba is null) return;
        _imageFxService.FlipHorizontal(_imageFxOriginalRgba, _imageFxWidth, _imageFxHeight);
        RecomputeImageFx();
    }

    private void FlipVImageFx_Click(object sender, RoutedEventArgs e)
    {
        if (_imageFxOriginalRgba is null) return;
        _imageFxService.FlipVertical(_imageFxOriginalRgba, _imageFxWidth, _imageFxHeight);
        RecomputeImageFx();
    }

    private void CinemaFrameImageFx_Click(object sender, RoutedEventArgs e)
    {
        if (_imageFxOriginalRgba is null) return;
        _imageFxService.AddCinemaLetterboxFrame(_imageFxOriginalRgba, _imageFxWidth, _imageFxHeight, 2.39f);
        RecomputeImageFx();
    }

    private void ResetImageFx_Click(object sender, RoutedEventArgs e)
    {
        if (_imageFxOriginalRgba is null) return;
        ImageEffectCombo.SelectedIndex = 0;
        ImageBrightSlider.Value = 0;
        ImageContrastSlider.Value = 1.0;
        _imageFxCurrentRgba = (byte[])_imageFxOriginalRgba.Clone();
        RenderImageFxPreview();
    }

    private void RenderImageFxPreview()
    {
        if (_imageFxCurrentRgba is null || _imageFxWidth <= 0 || _imageFxHeight <= 0) return;
        ImageFxPreview.Source = BitmapSource.Create(_imageFxWidth, _imageFxHeight, 96, 96, PixelFormats.Bgra32, null, _imageFxCurrentRgba, _imageFxWidth * 4);
    }

    private async void ConvertAndSaveImage_Click(object sender, RoutedEventArgs e)
    {
        if (_imageFxCurrentRgba is null) return;
        string ext = ImageTargetExtCombo.SelectedItem?.ToString() ?? ".png";
        var dlg = new SaveFileDialog { Filter = $"Target Image (*{ext})|*{ext}|All Files|*.*", FileName = $"PSD_Converted{ext}" };
        if (dlg.ShowDialog() != true) return;

        int scale = int.TryParse((ImageUpscaleCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(), out int s) ? s : 1;
        byte[] finalPixels = scale > 1
            ? _imageFxService.Upscale(_imageFxCurrentRgba, _imageFxWidth, _imageFxHeight, scale)
            : _imageFxCurrentRgba;
        int outW = _imageFxWidth * scale;
        int outH = _imageFxHeight * scale;

        string tmpPng = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"psd_img_{Guid.NewGuid():N}.png");
        try
        {
            var bmp = BitmapSource.Create(outW, outH, 96, 96, PixelFormats.Bgra32, null, finalPixels, outW * 4);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using (var fs = File.Create(tmpPng)) enc.Save(fs);

            if (ext.Equals(".png", StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(tmpPng, dlg.FileName, true);
                ImageFxStatusText.Text = $"Saved {outW}x{outH} PNG -> {dlg.FileName}";
            }
            else if (ext.Equals(".svg", StringComparison.OrdinalIgnoreCase) && App.ImageCanvas is ImageCanvas ic)
            {
                File.WriteAllText(dlg.FileName, ic.ExportSvgDocument(System.IO.Path.GetFileNameWithoutExtension(dlg.FileName)));
                ImageFxStatusText.Text = $"Exported SVG -> {dlg.FileName}";
            }
            else
            {
                bool ok = await _imageFxService.ConvertViaFfmpegAsync(tmpPng, dlg.FileName, outW, outH, App.MediaEngine.ResolveFfmpegExecutable());
                ImageFxStatusText.Text = ok ? $"Converted {outW}x{outH} {ext} -> {dlg.FileName}" : $"FFmpeg conversion to {ext} failed.";
            }
        }
        catch (Exception ex) { ImageFxStatusText.Text = $"Save error: {ex.Message}"; }
        finally { if (File.Exists(tmpPng)) File.Delete(tmpPng); }
    }

    private void MediaElement_MediaFailed(object? sender, ExceptionRoutedEventArgs e) =>
        StatusToolchainText.Text = $"Media error: {e.ErrorException?.Message}";

    private void CopilotPromptBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { RunCopilotCommand_Click(sender, e); e.Handled = true; }
    }

    private void RunCopilotCommand_Click(object sender, RoutedEventArgs e)
    {
        StudioIntent intent = _future2050.ParseNaturalLanguageCommand(CopilotPromptBox.Text);
        switch (intent.Action)
        {
            case "SetWorkspaceMode":
                string m = intent.Parameters.GetValueOrDefault("mode", "recommended");
                ExperienceModeCombo.SelectedIndex = m == "basic" ? 0 : (m == "pro" ? 3 : 2);
                break;
            case "SetAspectRatio":
                string ratio = intent.Parameters.GetValueOrDefault("ratio", "1.90:1");
                AspectRatioMode mode = ratio == "9:16" ? AspectRatioMode.Vertical916 : AspectRatioMode.Imax190;
                SetAspect(mode, ratio);
                break;
            case "OpenTool":
                string tool = intent.Parameters.GetValueOrDefault("tool", "nle");
                WorkspaceTabs.SelectedItem = tool switch
                {
                    "downloader" => TabDownloader,
                    "player" => TabProPlayer,
                    "image-converter" => TabImageConverterFx,
                    "future2050" => TabFuture2050,
                    _ => TabNle
                };
                break;
            case "ExportSubtitles":
                WorkspaceTabs.SelectedItem = TabNle;
                ExportSrt_Click(sender, e);
                break;
            case "SetTheme":
                ApplyWindowsDefaultTheme_Click(sender, e);
                break;
            default:
                StatusModeText.Text = $"Copilot: {intent.Action} ({intent.NormalizedPrompt})";
                break;
        }
    }

    private void SignC2pa_Click(object sender, RoutedEventArgs e)
    {
        string target = MediaPoolList.SelectedItem as string ?? _currentProject.Name;
        Future2050LogBox.Text = _future2050.SignC2paProvenanceManifest(target, "Prabhu Kannan", "PSD Technologies");
    }

    private void GenerateAv1Ladder_Click(object sender, RoutedEventArgs e) =>
        Future2050LogBox.Text = _future2050.GenerateAdaptiveStreamingLadderArgs("input.mp4", App.PathResolver.ProjectsDirectory);

    private void BuildXr180_Click(object sender, RoutedEventArgs e) =>
        Future2050LogBox.Text = _future2050.BuildStereoscopicXr180Args("left_eye.mp4", "right_eye.mp4", "xr180_mvhevc.mp4");

    private void Generate3Dgs_Click(object sender, RoutedEventArgs e) =>
        Future2050LogBox.Text = _future2050.Generate3DGaussianSplatMetadata(_currentProject.Name, 50000);

    private void UpdateSystemPerfStatus()
    {
        long mb = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / (1024 * 1024);
        StatusPerfText.Text = $"RAM: {mb} MB";
    }

    private void RefreshRecentProjectsMenu()
    {
        RecentProjectsMenu.Items.Clear();
        if (App.RecentProjects.Items.Count == 0)
        {
            RecentProjectsMenu.Items.Add(new MenuItem { Header = "(No recent projects)", IsEnabled = false });
            return;
        }
        foreach (string path in App.RecentProjects.Items)
        {
            var mi = new MenuItem { Header = System.IO.Path.GetFileName(path), ToolTip = path, Tag = path };
            mi.Click += (s, _) =>
            {
                if (s is MenuItem { Tag: string p } && File.Exists(p))
                {
                    _currentProject = PsdProjectDocument.FromJson(File.ReadAllText(p));
                    ProjectTitleBanner.Text = $"Project: {_currentProject.Name} ({_currentProject.Fps:F1} fps)";
                }
            };
            RecentProjectsMenu.Items.Add(mi);
        }
    }

    private async void ExportSpeedFade_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input))
        {
            NleOutputLog.Text = "Import a video file in Media Pool first to export 2x Timelapse + Fade.";
            return;
        }
        string outPath = System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, $"{System.IO.Path.GetFileNameWithoutExtension(input)}_2xFade.mp4");
        NleOutputLog.Text = "Exporting 2x Timelapse + Fade-In/Out...";
        bool ok = await App.MediaEngine.TranscodeAsync(new MediaExportRequest(
            input, outPath, 1920, 1080, 24, App.Preferences.PreferredEncoder,
            ExtraFilterGraph: "setpts=0.5*PTS,fade=t=in:st=0:d=0.5"));
        NleOutputLog.Text = ok ? $"Exported 2x Timelapse + Fade: {outPath}" : "Export failed.";
    }

    private void PreviewPipOverlay_Click(object sender, RoutedEventArgs e) =>
        NleOutputLog.Text = $"ffmpeg {PSDStudioPro.Media.MediaEngine.BuildPipOverlayArgs("main.mp4", "pip_cam.mp4", System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, "pip_master.mp4"))}";

    private async void BurnSrtVideo_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input)) { NleOutputLog.Text = "Import a video in Media Pool first."; return; }
        var dlg = new OpenFileDialog { Filter = "SubRip Subtitles (*.srt)|*.srt" };
        if (dlg.ShowDialog() != true) return;
        string outPath = System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, $"{System.IO.Path.GetFileNameWithoutExtension(input)}_subbed.mp4");
        NleOutputLog.Text = "Burning .srt subtitles into video...";
        bool ok = App.MediaEngine is PSDStudioPro.Media.MediaEngine me && await me.BurnSubtitlesAsync(input, dlg.FileName, outPath);
        NleOutputLog.Text = ok ? $"Burned subtitles -> {outPath}" : "Subtitle burn-in failed.";
    }

    private async void GenerateStoryboard_Click(object sender, RoutedEventArgs e)
    {
        string? input = MediaPoolList.SelectedItem as string ?? (MediaPoolList.Items.Count > 0 ? MediaPoolList.Items[0] as string : null);
        if (string.IsNullOrWhiteSpace(input) || !File.Exists(input)) { CaptureLogBox.Text = "Import a video in Media Pool first."; return; }
        string outPng = System.IO.Path.Combine(App.PathResolver.ProjectsDirectory, $"{System.IO.Path.GetFileNameWithoutExtension(input)}_storyboard.png");
        CaptureLogBox.Text = "Generating 3x3 Storyboard contact sheet...";
        bool ok = App.MediaEngine is PSDStudioPro.Media.MediaEngine me && await me.GenerateThumbnailSheetAsync(input, outPng);
        CaptureLogBox.Text = ok ? $"Storyboard sheet saved: {outPng}" : "Storyboard generation failed.";
    }

    private void RenderLiveVfxFrame_Click(object sender, RoutedEventArgs e)
    {
        const int w = 320, h = 180;
        byte[] rgba = new byte[w * h * 4];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            int idx = (y * w + x) * 4;
            rgba[idx] = (byte)(x * 255 / w);
            rgba[idx + 1] = (byte)(y * 255 / h);
            rgba[idx + 2] = (byte)(255 - (x * 255 / w));
            rgba[idx + 3] = 255;
        }
        SoftwareFrameProcessor.ApplyGradeAndLut(rgba, (float)LiftSlider.Value, (float)GammaSlider.Value, (float)GainSlider.Value, _activeLutSize, _activeLutRgb);
        VfxPreviewImage.Source = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, rgba, w * 4);
    }

    protected override void OnClosed(EventArgs e)
    {
        _perfTimer.Stop();
        _proPlayerTimer.Stop();
        _inspectCts?.Cancel();
        _inspectCts?.Dispose();
        _downloadCts?.Cancel();
        _downloadCts?.Dispose();
        _waveOut?.Stop();
        _waveOut?.Dispose();
        _eqWaveStream?.Dispose();
        _eqAudioStream?.Dispose();
        base.OnClosed(e);
    }

    private void CheckToolchain_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show($"FFmpeg: {App.MediaEngine.ResolveFfmpegExecutable()}\nFFprobe: {App.MediaEngine.ResolveFfprobeExecutable()}", "Toolchain Paths", MessageBoxButton.OK, MessageBoxImage.Information);

    private void ShortcutsRef_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Ctrl+N: New Project\nCtrl+O: Open Project\nCtrl+S: Save Project\nCtrl+I: Import Media\nCtrl+E: Export Master\nCtrl+,: Preferences\nCtrl+Shift+P: Command Palette\nSpace: Play/Pause | J/K/L: Shuttle | C: Razor", "Keyboard Shortcuts", MessageBoxButton.OK, MessageBoxImage.Information);

    private void PortableInfo_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show($"Portable Mode: {App.PathResolver.IsPortable}\nConfig Root: {App.PathResolver.ConfigRoot}", "Portable Storage", MessageBoxButton.OK, MessageBoxImage.Information);

    private void CommandPaletteBtn_Click(object sender, RoutedEventArgs e) => ShortcutsRef_Click(sender, e);

    private void MainWindow_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.P && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
        {
            CommandPaletteBtn_Click(sender, e);
            e.Handled = true;
        }
        else if (e.Key == Key.OemComma && Keyboard.Modifiers == ModifierKeys.Control)
        {
            Preferences_Click(sender, e);
            e.Handled = true;
        }
    }

    private void AboutBtn_Click(object sender, RoutedEventArgs e)
    {
        string mode = App.PathResolver.IsPortable ? "Portable (.\\config\\)" : "Standard (%APPDATA%)";
        MessageBox.Show(
            $"PSD Studio Pro v1.0.0\nIMAX, Animation, AI and Hollywood Post-Production Suite\n\nAuthor: Prabhu Kannan (PSD Technologies)\nSupport: prabhukannanmail@gmail.com\nStorage Mode: {mode}\nConfig Path: {App.PathResolver.ConfigRoot}",
            "About PSD Studio Pro",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}
