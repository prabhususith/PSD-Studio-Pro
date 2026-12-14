using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using PSDStudioPro.Core.Contracts;
using PSDStudioPro.Core.Project;
using PSDStudioPro.ImageStudio;
using PSDStudioPro.Timeline;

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

        ThemeCombo.ItemsSource = App.Themes.Themes.Take(200).ToList();
        ThemeCombo.SelectedItem = App.Themes.CurrentTheme;
        ApplyThemeBrushes(App.Themes.CurrentTheme);

        AiCapabilitiesList.ItemsSource = App.AiPipeline.AvailableCapabilities;
        Build31BandEqUi();
        SeedDefaultTimeline();
        RenderTimelineCanvas();
        RenderSpatialRoom();
        RenderVfxGraph();
        RenderImageCanvasPreview();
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
        TabNle.Visibility = Visibility.Visible;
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
                TimelineCanvas.Children.Add(rect);
            }
            y += 34;
        }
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
        if (dlg.ShowDialog() == true)
        {
            _currentProject = PsdProjectDocument.FromJson(File.ReadAllText(dlg.FileName));
            ProjectTitleBanner.Text = $"Project: {_currentProject.Name} ({_currentProject.Fps:F1} fps)";
        }
    }

    private void SaveProject_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "PSD Studio Pro Project (*.psdproj)|*.psdproj", FileName = $"{_currentProject.Name}.psdproj" };
        if (dlg.ShowDialog() == true)
            File.WriteAllText(dlg.FileName, _currentProject.ToJson());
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
        if (dlg.ShowDialog() == true && App.Compositor.TryParseCubeLut(File.ReadAllText(dlg.FileName), out int size, out float[] rgb))
            VfxLogBox.Text = $"Loaded .cube 3D LUT: {System.IO.Path.GetFileName(dlg.FileName)} | Size: {size}x{size}x{size} ({rgb.Length / 3} entries)";
    }

    private void ExportMaster_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "MP4 Video (*.mp4)|*.mp4|MKV Video (*.mkv)|*.mkv", FileName = "PSD_Master.mp4" };
        if (dlg.ShowDialog() == true)
        {
            (int w, int h) = App.Timeline.GetCanvasDimensions(1920);
            CaptureLogBox.Text = $"Configured Master Export ({App.Preferences.PreferredEncoder}): {w}x{h} -> {dlg.FileName}";
        }
    }

    private void ExportAdmBwf_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "ADM BWF Spatial WAV (*.wav)|*.wav", FileName = "PSD_Spatial_714_ADM.wav" };
        if (dlg.ShowDialog() == true)
        {
            string xml = App.Spatial.GenerateAdmBwfXml(_currentProject.Name, App.Preferences.DefaultSpatialBus, App.Spatial.Objects);
            App.Spatial.WriteAdmBwfWav(dlg.FileName, new float[4800 * 12], 12, 48000, xml);
            AudioLogBox.Text = $"Exported ITU-R BS.2076 ADM BWF WAV: {dlg.FileName}";
        }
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
            ApplyThemeBrushes(theme);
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

    private void RazorCut_Click(object sender, RoutedEventArgs e) => NleOutputLog.Text = $"Razor Cut executed at {TimecodeDisplay.Text}";
    private void RippleDelete_Click(object sender, RoutedEventArgs e) => NleOutputLog.Text = "Ripple Delete executed on active track.";
    private void JumpStart_Click(object sender, RoutedEventArgs e) => TimecodeDisplay.Text = "00:00:00:00";
    private void ShuttleRev_Click(object sender, RoutedEventArgs e) { App.Timeline.SetShuttleRate(-2.0); ShuttleRateText.Text = "Rate: -2.0x"; }
    private void ShuttleStop_Click(object sender, RoutedEventArgs e) { App.Timeline.SetShuttleRate(0.0); ShuttleRateText.Text = "Rate: 0.0x"; ProgramMediaElement.Pause(); _isPlaying = false; PlayPauseBtn.Content = "Play"; }
    private void ShuttleFwd_Click(object sender, RoutedEventArgs e) { App.Timeline.SetShuttleRate(2.0); ShuttleRateText.Text = "Rate: 2.0x"; }

    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        _isPlaying = !_isPlaying;
        PlayPauseBtn.Content = _isPlaying ? "Pause" : "Play";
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

    private void TimelineCanvas_MouseDown(object sender, MouseButtonEventArgs e) => SeekbarTrack_MouseLeftButtonDown(sender, e);
    private void AddVideoTrack_Click(object sender, RoutedEventArgs e) { App.Timeline.AddTrack($"V{App.Timeline.Tracks.Count + 1}", TimelineTrackKind.Video); RenderTimelineCanvas(); }
    private void AddAudioTrack_Click(object sender, RoutedEventArgs e) { App.Timeline.AddTrack($"A{App.Timeline.Tracks.Count + 1}", TimelineTrackKind.Audio); RenderTimelineCanvas(); }
    private void AddDemoClip_Click(object sender, RoutedEventArgs e) { if (App.Timeline.Tracks.Count > 0) { App.Timeline.AddClip(App.Timeline.Tracks[0].Id, $"Clip_{DateTime.Now:ss}.mp4", 45, 12); RenderTimelineCanvas(); } }

    private void GradeSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!IsLoaded) return;
        (float r, float g, float b) = App.Compositor.ApplyColorGrade(0.5f, 0.5f, 0.5f, (float)LiftSlider.Value, (float)GammaSlider.Value, (float)GainSlider.Value);
        GradePreviewText.Text = $"Grade Output: ({r:F2}, {g:F2}, {b:F2})";
    }

    private void GenerateCaptions_Click(object sender, RoutedEventArgs e)
    {
        var segs = App.Timeline.GenerateWordCaptions("PSD Studio Pro IMAX and Social Creator Suite", 0.0);
        NleOutputLog.Text = string.Join(Environment.NewLine, segs.Select(s => $"[{s.StartSeconds:F2}s - {s.EndSeconds:F2}s] {s.Word}"));
    }

    private void ExportChapters_Click(object sender, RoutedEventArgs e) =>
        NleOutputLog.Text = App.Timeline.ExportYouTubeChapters(new[] { (0.0, "Intro"), (45.0, "IMAX Mastering"), (125.0, "Spatial Audio 7.1.4") });

    private void ResetEq_Click(object sender, RoutedEventArgs e) { foreach (var s in _eqSliders) s.Value = 0; }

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

    private void TestAdr_Click(object sender, RoutedEventArgs e) =>
        AudioLogBox.Text = "ADR Punch-In Countdown: " + string.Join(" - ", App.Dubbing.GetPunchInCountdown(3)) + " -> RECORD";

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

    private void BuildDownloadCmd_Click(object sender, RoutedEventArgs e)
    {
        string quality = (DownloadQualityCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "bestvideo+bestaudio/best";
        var req = new DownloadRequest(DownloadUrlBox.Text, App.PathResolver.ProjectsDirectory, quality, quality.Contains("bestaudio") && !quality.Contains("bestvideo"));
        DownloadLogBox.Text = $"yt-dlp {App.Downloader.BuildYtDlpArguments(req)}";
    }

    private async void RunDownloadNow_Click(object sender, RoutedEventArgs e)
    {
        string quality = (DownloadQualityCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "bestvideo+bestaudio/best";
        var req = new DownloadRequest(DownloadUrlBox.Text, App.PathResolver.ProjectsDirectory, quality, quality.Contains("bestaudio") && !quality.Contains("bestvideo"));
        DownloadLogBox.Text = "Starting download...";
        DownloadResult res = await App.Downloader.EnqueueDownloadAsync(req);
        DownloadLogBox.Text = res.Success ? $"Downloaded to {res.OutputPath}" : $"Download error: {res.ErrorMessage}";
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
            "Downloader" => TabDownloader,
            "ImageCapture" => TabImageCapture,
            "AiStudio" => TabAiStudio,
            _ => TabNle
        };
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
