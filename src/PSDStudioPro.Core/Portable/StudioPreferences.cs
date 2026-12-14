using System.Text.Json;
using System.Text.Json.Serialization;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Core.Portable;

/// <summary>Persistent user and studio preferences saved to .\config\settings\ or %APPDATA%.</summary>
public sealed class StudioPreferences
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public ExperienceMode DefaultExperienceMode { get; set; } = ExperienceMode.Recommended;
    public AspectRatioMode DefaultAspectMode { get; set; } = AspectRatioMode.Imax190;
    public HardwareEncoderBackend PreferredEncoder { get; set; } = HardwareEncoderBackend.SoftwareX264;
    public ColorSpacePipeline DefaultColorSpace { get; set; } = ColorSpacePipeline.ACEScct;
    public SpatialBusLayout DefaultSpatialBus { get; set; } = SpatialBusLayout.Atmos714;
    public int AudioSampleRate { get; set; } = 96000;
    public double DefaultFps { get; set; } = 24.0;
    public bool ShowSafeAreaGuides { get; set; } = true;
    public bool EnableTimelineSnap { get; set; } = true;
    public int AutoSaveIntervalMinutes { get; set; } = 5;
    public string SelectedThemeId { get; set; } = "psd-imax-obsidian";
    public string CustomFfmpegPath { get; set; } = string.Empty;
    public string CustomYtDlpPath { get; set; } = string.Empty;
    public string AiByoApiEndpoint { get; set; } = string.Empty;
    public bool AiPreferLocalOnnx { get; set; } = true;

    public static StudioPreferences Load(string settingsDirectory)
    {
        string path = Path.Combine(settingsDirectory, "preferences.json");
        if (!File.Exists(path))
            return new StudioPreferences();

        try
        {
            return JsonSerializer.Deserialize<StudioPreferences>(File.ReadAllText(path), JsonOptions)
                   ?? new StudioPreferences();
        }
        catch
        {
            return new StudioPreferences();
        }
    }

    public void Save(string settingsDirectory)
    {
        Directory.CreateDirectory(settingsDirectory);
        string path = Path.Combine(settingsDirectory, "preferences.json");
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }
}
