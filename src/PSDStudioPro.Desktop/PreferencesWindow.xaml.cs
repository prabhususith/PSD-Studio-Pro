using System.Windows;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Desktop;

/// <summary>Studio Preferences dialog editing persistent settings in .\config\ or %APPDATA%.</summary>
public partial class PreferencesWindow : Window
{
    public PreferencesWindow()
    {
        InitializeComponent();
        LoadValues();
    }

    private void LoadValues()
    {
        var p = App.Preferences;
        string mode = App.PathResolver.IsPortable ? "Portable (.\\config\\)" : "Standard (%APPDATA%)";
        PortableStatusText.Text = $"Mode: {mode} | Settings Path: {App.PathResolver.SettingsDirectory}";

        PrefModeCombo.ItemsSource = Enum.GetValues<ExperienceMode>();
        PrefModeCombo.SelectedItem = p.DefaultExperienceMode;

        PrefAspectCombo.ItemsSource = Enum.GetValues<AspectRatioMode>();
        PrefAspectCombo.SelectedItem = p.DefaultAspectMode;

        PrefEncoderCombo.ItemsSource = Enum.GetValues<HardwareEncoderBackend>();
        PrefEncoderCombo.SelectedItem = p.PreferredEncoder;

        PrefColorCombo.ItemsSource = Enum.GetValues<ColorSpacePipeline>();
        PrefColorCombo.SelectedItem = p.DefaultColorSpace;

        PrefSpatialCombo.ItemsSource = Enum.GetValues<SpatialBusLayout>();
        PrefSpatialCombo.SelectedItem = p.DefaultSpatialBus;

        PrefSampleRateCombo.ItemsSource = new[] { 44100, 48000, 96000, 192000 };
        PrefSampleRateCombo.SelectedItem = p.AudioSampleRate;

        AutoSaveBox.Text = p.AutoSaveIntervalMinutes.ToString();
        SafeGuidesCheck.IsChecked = p.ShowSafeAreaGuides;
        SnapCheck.IsChecked = p.EnableTimelineSnap;
        FfmpegPathBox.Text = string.IsNullOrWhiteSpace(p.CustomFfmpegPath) ? App.MediaEngine.ResolveFfmpegExecutable() : p.CustomFfmpegPath;
        YtDlpPathBox.Text = p.CustomYtDlpPath;
        PreferLocalOnnxCheck.IsChecked = p.AiPreferLocalOnnx;
        AiEndpointBox.Text = p.AiByoApiEndpoint;
    }

    private void SaveBtn_Click(object sender, RoutedEventArgs e)
    {
        var p = App.Preferences;
        if (PrefModeCombo.SelectedItem is ExperienceMode em) p.DefaultExperienceMode = em;
        if (PrefAspectCombo.SelectedItem is AspectRatioMode am) p.DefaultAspectMode = am;
        if (PrefEncoderCombo.SelectedItem is HardwareEncoderBackend enc) p.PreferredEncoder = enc;
        if (PrefColorCombo.SelectedItem is ColorSpacePipeline cs) p.DefaultColorSpace = cs;
        if (PrefSpatialCombo.SelectedItem is SpatialBusLayout sb) p.DefaultSpatialBus = sb;
        if (PrefSampleRateCombo.SelectedItem is int sr) p.AudioSampleRate = sr;
        if (int.TryParse(AutoSaveBox.Text, out int mins)) p.AutoSaveIntervalMinutes = Math.Clamp(mins, 1, 60);

        p.ShowSafeAreaGuides = SafeGuidesCheck.IsChecked == true;
        p.EnableTimelineSnap = SnapCheck.IsChecked == true;
        p.CustomFfmpegPath = FfmpegPathBox.Text.Trim();
        p.CustomYtDlpPath = YtDlpPathBox.Text.Trim();
        p.AiPreferLocalOnnx = PreferLocalOnnxCheck.IsChecked == true;
        p.AiByoApiEndpoint = AiEndpointBox.Text.Trim();

        p.Save(App.PathResolver.SettingsDirectory);
        DialogResult = true;
        Close();
    }

    private void CancelBtn_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
