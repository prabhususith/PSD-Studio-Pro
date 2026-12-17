using System.Text.Json;

namespace PSDStudioPro.Core.Portable;

/// <summary>Manages recently opened .psdproj projects in .\config\settings\recent_projects.json or %APPDATA%.</summary>
public sealed class RecentProjectsService
{
    private readonly string _filePath;
    private readonly List<string> _items = new();

    public IReadOnlyList<string> Items => _items;

    public RecentProjectsService(string settingsDirectory)
    {
        Directory.CreateDirectory(settingsDirectory);
        _filePath = Path.Combine(settingsDirectory, "recent_projects.json");
        Load();
    }

    public void Add(string projectPath)
    {
        if (string.IsNullOrWhiteSpace(projectPath)) return;
        _items.RemoveAll(p => string.Equals(p, projectPath, StringComparison.OrdinalIgnoreCase));
        _items.Insert(0, projectPath);
        if (_items.Count > 15) _items.RemoveRange(15, _items.Count - 15);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(_items));
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            var loaded = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(_filePath));
            if (loaded is not null) _items.AddRange(loaded);
        }
        catch { }
    }
}
