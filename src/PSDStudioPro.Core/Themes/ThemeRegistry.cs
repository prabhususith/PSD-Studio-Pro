using System.Text.Json;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Core.Themes;

/// <summary>Loads, searches, selects, and imports/exports 1,000+ studio UI themes.</summary>
public sealed class ThemeRegistry : IThemeRegistry
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private static readonly ThemeDefinition DefaultFallback = new(
        Id: "psd-imax-obsidian",
        Name: "IMAX Obsidian Gold",
        Category: "Cinema Dark",
        IsDark: true,
        BackgroundHex: "#0B0D12",
        SurfaceHex: "#141821",
        PanelHex: "#1B212E",
        AccentHex: "#E5A93C",
        SecondaryAccentHex: "#3A86FF",
        TextPrimaryHex: "#F2F4F8",
        TextSecondaryHex: "#9AA4B5",
        BorderHex: "#283042");

    private readonly List<ThemeDefinition> _themes = new() { DefaultFallback };
    private readonly Dictionary<string, ThemeDefinition> _byId = new(StringComparer.OrdinalIgnoreCase)
    {
        [DefaultFallback.Id] = DefaultFallback
    };

    public IReadOnlyList<ThemeDefinition> Themes => _themes;
    public ThemeDefinition CurrentTheme { get; private set; } = DefaultFallback;

    public void LoadFromFile(string indexPath)
    {
        if (!File.Exists(indexPath))
            return;

        string json = File.ReadAllText(indexPath);
        var loaded = JsonSerializer.Deserialize<List<ThemeDefinition>>(json, JsonOptions);
        if (loaded is null || loaded.Count == 0)
            return;

        _themes.Clear();
        _byId.Clear();
        foreach (ThemeDefinition theme in loaded)
        {
            if (string.IsNullOrWhiteSpace(theme.Id) || _byId.ContainsKey(theme.Id))
                continue;
            _themes.Add(theme);
            _byId[theme.Id] = theme;
        }

        if (_themes.Count == 0)
        {
            _themes.Add(DefaultFallback);
            _byId[DefaultFallback.Id] = DefaultFallback;
        }

        CurrentTheme = _themes[0];
    }

    public bool SelectTheme(string themeId)
    {
        if (!_byId.TryGetValue(themeId, out ThemeDefinition? found))
            return false;
        CurrentTheme = found;
        return true;
    }

    public IReadOnlyList<ThemeDefinition> Search(string query, int maxResults = 100)
    {
        if (string.IsNullOrWhiteSpace(query))
            return _themes.Take(maxResults).ToList();

        return _themes
            .Where(t => t.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                     || t.Category.Contains(query, StringComparison.OrdinalIgnoreCase)
                     || t.Id.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Take(maxResults)
            .ToList();
    }

    public string ExportCustomThemeJson(ThemeDefinition theme) =>
        JsonSerializer.Serialize(theme, JsonOptions);

    public ThemeDefinition ImportCustomThemeJson(string json)
    {
        ThemeDefinition theme = JsonSerializer.Deserialize<ThemeDefinition>(json, JsonOptions)
            ?? throw new InvalidDataException("Invalid custom theme JSON.");

        if (string.IsNullOrWhiteSpace(theme.Id))
            throw new InvalidDataException("Theme Id is required.");

        if (!_byId.ContainsKey(theme.Id))
            _themes.Add(theme);
        _byId[theme.Id] = theme;
        CurrentTheme = theme;
        return theme;
    }
}
