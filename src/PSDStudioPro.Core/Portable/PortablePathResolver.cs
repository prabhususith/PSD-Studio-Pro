namespace PSDStudioPro.Core.Portable;

/// <summary>
/// Resolves configuration, cache, theme, preset, and project directories.
/// When doLocalConf.xml exists beside the executable or --portable is passed,
/// all state is stored locally in .\config\ instead of %APPDATA%.
/// </summary>
public sealed class PortablePathResolver
{
    public const string LocalConfFileName = "doLocalConf.xml";

    public bool IsPortable { get; }
    public string BaseDirectory { get; }
    public string ConfigRoot { get; }
    public string SettingsDirectory => Path.Combine(ConfigRoot, "settings");
    public string ThemesDirectory => Path.Combine(ConfigRoot, "themes");
    public string CacheDirectory => Path.Combine(ConfigRoot, "cache");
    public string PresetsDirectory => Path.Combine(ConfigRoot, "presets");
    public string ProjectsDirectory => Path.Combine(ConfigRoot, "projects");

    public PortablePathResolver(string? baseDirectory = null, string[]? cliArgs = null, string? appDataOverride = null)
    {
        BaseDirectory = string.IsNullOrWhiteSpace(baseDirectory)
            ? AppContext.BaseDirectory
            : Path.GetFullPath(baseDirectory);

        bool hasPortableFlag = cliArgs?.Any(a => string.Equals(a, "--portable", StringComparison.OrdinalIgnoreCase)) ?? false;
        bool hasLocalConf = File.Exists(Path.Combine(BaseDirectory, LocalConfFileName));

        IsPortable = hasPortableFlag || hasLocalConf;

        if (IsPortable)
        {
            ConfigRoot = Path.Combine(BaseDirectory, "config");
        }
        else
        {
            string appData = string.IsNullOrWhiteSpace(appDataOverride)
                ? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
                : appDataOverride;
            ConfigRoot = Path.Combine(appData, "PSDStudioPro");
        }
    }

    /// <summary>Ensures all resolved config subdirectories exist on disk.</summary>
    public void EnsureDirectoriesCreated()
    {
        Directory.CreateDirectory(ConfigRoot);
        Directory.CreateDirectory(SettingsDirectory);
        Directory.CreateDirectory(ThemesDirectory);
        Directory.CreateDirectory(CacheDirectory);
        Directory.CreateDirectory(PresetsDirectory);
        Directory.CreateDirectory(ProjectsDirectory);
    }
}
