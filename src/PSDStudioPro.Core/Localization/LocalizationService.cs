using System.Text.Json;

namespace PSDStudioPro.Core.Localization;

/// <summary>Provides localized UI strings and keyboard shortcut mappings.</summary>
public sealed class LocalizationService
{
    private readonly Dictionary<string, string> _strings = new(StringComparer.OrdinalIgnoreCase);

    public string CurrentLocale { get; private set; } = "en-US";
    public int Count => _strings.Count;

    public void LoadFromFile(string jsonPath, string locale = "en-US")
    {
        CurrentLocale = locale;
        if (!File.Exists(jsonPath))
            return;

        var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(jsonPath));
        if (parsed is null)
            return;

        foreach (var kv in parsed)
            _strings[kv.Key] = kv.Value;
    }

    public string Get(string key, string fallback = "") =>
        _strings.TryGetValue(key, out string? value) ? value : (string.IsNullOrEmpty(fallback) ? key : fallback);
}
