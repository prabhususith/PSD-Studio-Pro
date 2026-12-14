using System.Text.Json;
using System.Text.Json.Serialization;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Core.Project;

/// <summary>Represents a .psdproj project file shared across Windows and Android studios.</summary>
public sealed class PsdProjectDocument
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public string SchemaVersion { get; set; } = "1.0.0";
    public string ProjectId { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Untitled Project";
    public string Author { get; set; } = "Prabhu Kannan (PSD Technologies)";
    public ExperienceMode ExperienceMode { get; set; } = ExperienceMode.Recommended;
    public double Fps { get; set; } = 24.0;
    public int Width { get; set; } = 3840;
    public int Height { get; set; } = 2021;
    public AspectRatioMode AspectMode { get; set; } = AspectRatioMode.Imax190;
    public ColorSpacePipeline ColorSpace { get; set; } = ColorSpacePipeline.ACEScct;
    public int SampleRate { get; set; } = 96000;
    public SpatialBusLayout SpatialBus { get; set; } = SpatialBusLayout.Atmos714;
    public List<TimelineTrack> Tracks { get; set; } = new();
    public List<CompositorNode> Nodes { get; set; } = new();
    public List<SpatialObject3D> SpatialObjects { get; set; } = new();
    public List<ChapterMarker> Chapters { get; set; } = new();

    public static (int Width, int Height) ResolveDimensions(AspectRatioMode mode, int longEdge = 3840)
    {
        return mode switch
        {
            AspectRatioMode.Imax143 => (longEdge, (int)Math.Round(longEdge / 1.43 / 2.0) * 2),
            AspectRatioMode.Imax190 => (longEdge, (int)Math.Round(longEdge / 1.90 / 2.0) * 2),
            AspectRatioMode.Scope239 => (longEdge, (int)Math.Round(longEdge / 2.39 / 2.0) * 2),
            AspectRatioMode.Landscape169 => (longEdge, (int)Math.Round(longEdge * 9.0 / 16.0 / 2.0) * 2),
            AspectRatioMode.Vertical916 => ((int)Math.Round(longEdge * 9.0 / 16.0 / 2.0) * 2, longEdge),
            AspectRatioMode.Portrait45 => ((int)Math.Round(longEdge * 4.0 / 5.0 / 2.0) * 2, longEdge),
            AspectRatioMode.Square11 => (longEdge, longEdge),
            _ => (3840, 2160)
        };
    }

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    public static PsdProjectDocument FromJson(string json) =>
        JsonSerializer.Deserialize<PsdProjectDocument>(json, JsonOptions)
        ?? throw new InvalidDataException("Invalid .psdproj JSON document.");
}

public sealed record ChapterMarker(double TimeSeconds, string Title);
