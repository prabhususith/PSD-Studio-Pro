using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Desktop;

/// <summary>Main Adaptive Studio Window supporting 4 Experience Modes, 1,000+ Themes, and all Post-Production tools.</summary>
public partial class MainWindow : Window
{
    private const double PreviewDurationSeconds = 120.0;

    public MainWindow()
    {
        InitializeComponent();
        InitializeStudioState();
    }

    private void InitializeStudioState()
    {
        App.ExperienceModes.ModeChanged += (_, mode) => ApplyExperienceModeVisibility(mode);
        ApplyExperienceModeVisibility(App.ExperienceModes.CurrentMode);

        ThemeCombo.ItemsSource = App.Themes.Themes.Take(150).ToList();
        ThemeCombo.SelectedIndex = 0;
        ApplyThemeBrushes(App.Themes.CurrentTheme);

        AiCapabilitiesList.ItemsSource = App.AiPipeline.AvailableCapabilities;

        string modeLabel = App.PathResolver.IsPortable ? "Portable (.\\config\\)" : "Standard (%APPDATA%)";
        StatusLeftText.Text = $"Config: {modeLabel} | Themes Loaded: {App.Themes.Themes.Count}";
        StatusRightText.Text = "Author: Prabhu Kannan (PSD Technologies)";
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

        StatusLeftText.Text = $"Experience Mode: {mode} | Enabled Features: {App.ExperienceModes.GetEnabledFeatures(mode).Count} | Themes: {App.Themes.Themes.Count}";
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
        catch
        {
            // Keep existing brush if hex is malformed.
        }
    }

    private void ExperienceModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || ExperienceModeCombo.SelectedItem is not ComboBoxItem item)
            return;
        if (Enum.TryParse<ExperienceMode>(item.Content?.ToString(), out ExperienceMode mode))
            App.ExperienceModes.SetMode(mode);
    }

    private void AspectCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || AspectCombo.SelectedItem is not ComboBoxItem item)
            return;
        if (Enum.TryParse<AspectRatioMode>(item.Tag?.ToString(), out AspectRatioMode aspect))
        {
            App.Timeline.CurrentAspectMode = aspect;
            (int w, int h) = App.Timeline.GetCanvasDimensions(3840);
            CanvasResolutionLabel.Text = $"Canvas: {w} x {h} ({item.Content})";
        }
    }

    private void ThemeSearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!IsLoaded)
            return;
        var matches = App.Themes.Search(ThemeSearchBox.Text, 150);
        ThemeCombo.ItemsSource = matches;
        if (matches.Count > 0)
            ThemeCombo.SelectedIndex = 0;
    }

    private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || ThemeCombo.SelectedItem is not ThemeDefinition theme)
            return;
        if (App.Themes.SelectTheme(theme.Id))
            ApplyThemeBrushes(theme);
    }

    private void SeekbarTrack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        Point pt = e.GetPosition(SeekbarTrack);
        double targetSec = App.MediaEngine.ComputeSeekPositionSeconds(pt.X, SeekbarTrack.ActualWidth, PreviewDurationSeconds);
        SeekbarFill.Width = Math.Clamp(pt.X, 0, SeekbarTrack.ActualWidth);
        SeekbarTimeText.Text = $"{TimeSpan.FromSeconds(targetSec):mm\\:ss\\.ff} / {TimeSpan.FromSeconds(PreviewDurationSeconds):mm\\:ss\\.ff}";
    }

    private void AddVideoTrack_Click(object sender, RoutedEventArgs e)
    {
        TimelineTrack t = App.Timeline.AddTrack($"V{App.Timeline.Tracks.Count + 1}", TimelineTrackKind.Video);
        TracksListBox.Items.Add($"[Video] {t.Name} ({t.Id[..6]})");
    }

    private void AddAudioTrack_Click(object sender, RoutedEventArgs e)
    {
        TimelineTrack t = App.Timeline.AddTrack($"A{App.Timeline.Tracks.Count + 1}", TimelineTrackKind.Audio);
        TracksListBox.Items.Add($"[Audio] {t.Name} ({t.Id[..6]})");
    }

    private void GenerateCaptions_Click(object sender, RoutedEventArgs e)
    {
        var segs = App.Timeline.GenerateWordCaptions("PSD Studio Pro IMAX and Social Creator Suite", 0.0);
        NleOutputLog.Text = string.Join(Environment.NewLine, segs.Select(s => $"[{s.StartSeconds:F2}s - {s.EndSeconds:F2}s] {s.Word}"));
    }

    private void ExportChapters_Click(object sender, RoutedEventArgs e)
    {
        NleOutputLog.Text = App.Timeline.ExportYouTubeChapters(new[]
        {
            (0.0, "Intro"),
            (45.0, "IMAX Mastering"),
            (125.0, "Spatial Audio 7.1.4")
        });
    }

    private void BuildDownloadCmd_Click(object sender, RoutedEventArgs e)
    {
        string quality = (DownloadQualityCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "bestvideo+bestaudio/best";
        var req = new DownloadRequest(DownloadUrlBox.Text, App.PathResolver.ProjectsDirectory, quality, quality.Contains("bestaudio") && !quality.Contains("bestvideo"));
        DownloadLogBox.Text = $"yt-dlp {App.Downloader.BuildYtDlpArguments(req)}";
    }

    private void SolveIkTest_Click(object sender, RoutedEventArgs e)
    {
        var joints = App.Animation.SolveTwoBoneIk(0, 0, 100, 100, 120, 80);
        AnimationLogBox.Text = string.Join(Environment.NewLine, joints.Select((j, i) => $"Joint {i}: ({j.X:F2}, {j.Y:F2})"));
    }

    private void LipSyncTest_Click(object sender, RoutedEventArgs e)
    {
        var phonemes = App.Animation.MapTextToLipSyncPhonemes("PSD STUDIO PRO");
        AnimationLogBox.Text = "Phonemes: " + string.Join(" -> ", phonemes);
    }

    private void VerifyVfxDag_Click(object sender, RoutedEventArgs e)
    {
        App.Compositor.AddNode(new CompositorNode("src", "MediaIn", new()));
        App.Compositor.AddNode(new CompositorNode("grade", "AcesColor", new()));
        App.Compositor.AddNode(new CompositorNode("out", "MediaOut", new()));
        App.Compositor.Connect("src", "grade");
        App.Compositor.Connect("grade", "out");
        VfxLogBox.Text = "Topological Order: " + string.Join(" -> ", App.Compositor.GetTopologicalOrder());
    }

    private void PreviewAdmBwf_Click(object sender, RoutedEventArgs e)
    {
        App.Spatial.UpsertObject(new SpatialObject3D("obj1", "Helicopter", 0.5f, 0.8f, 0.4f, 35f, 25f, 0.2f));
        AudioLogBox.Text = App.Spatial.GenerateAdmBwfXml("PSD Studio Pro Master", SpatialBusLayout.Atmos714, App.Spatial.Objects);
    }

    private void TestAdr_Click(object sender, RoutedEventArgs e)
    {
        var count = App.Dubbing.GetPunchInCountdown(3);
        AudioLogBox.Text = "ADR Punch-In Countdown: " + string.Join(" - ", count) + " -> RECORD";
    }

    private void PreviewCapture_Click(object sender, RoutedEventArgs e)
    {
        string outPath = Path.Combine(App.PathResolver.ProjectsDirectory, "capture_60fps.mp4");
        CaptureLogBox.Text = $"ffmpeg {App.Capture.BuildScreenCaptureFfmpegArgs(outPath, 60, true)}";
    }

    private void CommandPaletteBtn_Click(object sender, RoutedEventArgs e) => ShowCommandPalette();

    private void MainWindow_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.P && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
        {
            ShowCommandPalette();
            e.Handled = true;
        }
    }

    private void ShowCommandPalette()
    {
        MessageBox.Show(
            "Commands:\n- Switch Experience Mode (Basic / Moderate / Recommended / Advanced)\n- Switch Aspect Ratio (IMAX 1.43 / 1.90 / 2.39 / 9:16 / 16:9)\n- Search 1,000+ Themes\n- Export ADM BWF / MP4 / MKV",
            "PSD Studio Pro - Command Palette",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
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
}
