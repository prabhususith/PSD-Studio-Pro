using System.Text.Json;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Core.Themes;

/// <summary>Loads, searches, selects, and imports/exports 120+ built-in and 1,050+ indexed studio UI themes.</summary>
public sealed class ThemeRegistry : IThemeRegistry
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly List<ThemeDefinition> _themes = new();
    private readonly Dictionary<string, ThemeDefinition> _byId = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<ThemeDefinition> Themes => _themes;
    public ThemeDefinition CurrentTheme { get; private set; }

    public ThemeRegistry()
    {
        foreach (ThemeDefinition theme in BuildBuiltInThemes())
        {
            _themes.Add(theme);
            _byId[theme.Id] = theme;
        }
        CurrentTheme = _themes[0];
    }

    public void LoadFromFile(string indexPath)
    {
        if (!File.Exists(indexPath))
            return;

        string json = File.ReadAllText(indexPath);
        var loaded = JsonSerializer.Deserialize<List<ThemeDefinition>>(json, JsonOptions);
        if (loaded is null || loaded.Count == 0)
            return;

        foreach (ThemeDefinition raw in loaded)
        {
            if (string.IsNullOrWhiteSpace(raw.Id) || _byId.ContainsKey(raw.Id))
                continue;

            // Enforce high-contrast foreground text so UI fonts are always clearly legible.
            ThemeDefinition safe = raw with
            {
                TextPrimaryHex = raw.IsDark ? "#F3F4F6" : "#111827",
                TextSecondaryHex = raw.IsDark ? "#CBD5E1" : "#374151"
            };
            _themes.Add(safe);
            _byId[safe.Id] = safe;
        }
    }

    public bool SelectTheme(string themeId)
    {
        if (!_byId.TryGetValue(themeId, out ThemeDefinition? found))
            return false;
        CurrentTheme = found;
        return true;
    }

    public IReadOnlyList<ThemeDefinition> Search(string query, int maxResults = 200)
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

    private static IReadOnlyList<ThemeDefinition> BuildBuiltInThemes()
    {
        var list = new List<ThemeDefinition>
        {
            CreateWindowsSystemTheme(),
            new("psd-imax-obsidian", "IMAX Obsidian Gold", "Cinema Dark", true, "#0B0D12", "#141821", "#1B212E", "#E5A93C", "#3A86FF", "#F3F4F6", "#CBD5E1", "#283042"),
            new("psd-adobe-slate", "Adobe Premiere Slate", "Cinema Dark", true, "#1A1A1A", "#232323", "#2D2D2D", "#2680EB", "#38BDF8", "#F5F5F5", "#BDBDBD", "#3F3F46"),
            new("psd-ms-fluent-dark", "Microsoft Fluent Dark", "Modern Dark", true, "#1C1C1C", "#272727", "#323232", "#60CDFF", "#0078D4", "#FFFFFF", "#D1D5DB", "#444444"),
            new("psd-ms-fluent-light", "Microsoft Fluent Light", "Daylight Studio", false, "#F3F3F3", "#FFFFFF", "#EAEAEA", "#0067C0", "#0078D4", "#111827", "#374151", "#CBD5E1"),
            new("psd-resolve-graphite", "Resolve Studio Graphite", "Cinema Dark", true, "#141417", "#1E1E24", "#272730", "#E86F52", "#4CC9F0", "#F3F4F6", "#CBD5E1", "#363644")
        };

        string[] categories = { "Cinema Dark", "Neon Cyber", "Hollywood 70mm", "Daylight Studio", "Nordic Matte", "High Contrast" };
        string[] accents = { "#E5A93C", "#3A86FF", "#10B981", "#F43F5E", "#A855F7", "#06B6D4", "#F97316", "#84CC16", "#EC4899", "#14B8A6" };
        string[] secondary = { "#60A5FA", "#FBBF24", "#34D399", "#FB7185", "#C084FC", "#22D3EE", "#FB923C", "#A3E635", "#F472B6", "#2DD4BF" };

        for (int i = 1; i <= 115; i++)
        {
            string cat = categories[i % categories.Length];
            bool isDark = cat != "Daylight Studio";
            string acc = accents[i % accents.Length];
            string sec = secondary[(i + 3) % secondary.Length];
            int tone = 10 + (i % 18);
            string bg = isDark ? $"#{tone:X2}{(tone + 2):X2}{(tone + 6):X2}" : $"#{(236 + i % 14):X2}{(238 + i % 12):X2}{(242 + i % 10):X2}";
            string surf = isDark ? $"#{(tone + 8):X2}{(tone + 11):X2}{(tone + 17):X2}" : "#FFFFFF";
            string panel = isDark ? $"#{(tone + 15):X2}{(tone + 19):X2}{(tone + 26):X2}" : "#EAECEF";
            string txt1 = isDark ? "#F3F4F6" : "#111827";
            string txt2 = isDark ? "#CBD5E1" : "#374151";
            string border = isDark ? "#334155" : "#CBD5E1";

            list.Add(new ThemeDefinition(
                Id: $"psd-builtin-{i:D3}",
                Name: $"{cat} Studio {i:D2}",
                Category: cat,
                IsDark: isDark,
                BackgroundHex: bg,
                SurfaceHex: surf,
                PanelHex: panel,
                AccentHex: acc,
                SecondaryAccentHex: sec,
                TextPrimaryHex: txt1,
                TextSecondaryHex: txt2,
                BorderHex: border));
        }

        return list;
    }

    /// <summary>Creates a Windows System Default theme matching OS light/dark preference.</summary>
    public static ThemeDefinition CreateWindowsSystemTheme(bool? forceLight = null)
    {
        bool isLight = forceLight ?? DetectWindowsLightTheme();
        return isLight
            ? new ThemeDefinition("psd-windows-default", "Windows System Default", "System", false, "#F3F3F3", "#FFFFFF", "#E5E7EB", "#0067C0", "#0078D4", "#111827", "#374151", "#CBD5E1")
            : new ThemeDefinition("psd-windows-default", "Windows System Default", "System", true, "#1C1C1C", "#252526", "#2D2D30", "#60CDFF", "#0078D4", "#F8FAFC", "#CBD5E1", "#3F3F46");
    }

    private static bool DetectWindowsLightTheme()
    {
        try
        {
            if (!OperatingSystem.IsWindows())
                return false;
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            object? val = key?.GetValue("AppsUseLightTheme");
            return val is int i && i == 1;
        }
        catch
        {
            return false;
        }
    }
}
