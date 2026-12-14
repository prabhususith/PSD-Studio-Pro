using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.ImageStudio;

/// <summary>Layered RGBA image and matte compositor supporting blend modes and opacity.</summary>
public sealed class ImageCanvas : IImageCanvas
{
    private readonly List<ImageLayer> _layers = new();

    public int Width { get; }
    public int Height { get; }
    public IReadOnlyList<ImageLayer> Layers => _layers;

    public ImageCanvas(int width = 1920, int height = 1080)
    {
        Width = Math.Max(1, width);
        Height = Math.Max(1, height);
    }

    public ImageLayer AddLayer(string name, ImageBlendMode blendMode = ImageBlendMode.Normal, float opacity = 1.0f)
    {
        var layer = new ImageLayer
        {
            Name = name,
            BlendMode = blendMode,
            Opacity = Math.Clamp(opacity, 0f, 1f),
            RgbaPixels = new byte[Width * Height * 4]
        };
        _layers.Add(layer);
        return layer;
    }

    public ImageLayer AddVectorRectLayer(string name, int x, int y, int rectW, int rectH, byte r, byte g, byte b, byte a = 255)
    {
        ImageLayer layer = AddLayer(name, ImageBlendMode.Normal, 1f);
        int x0 = Math.Clamp(x, 0, Width);
        int y0 = Math.Clamp(y, 0, Height);
        int x1 = Math.Clamp(x + rectW, 0, Width);
        int y1 = Math.Clamp(y + rectH, 0, Height);

        for (int py = y0; py < y1; py++)
        for (int px = x0; px < x1; px++)
        {
            int idx = (py * Width + px) * 4;
            layer.RgbaPixels[idx] = r;
            layer.RgbaPixels[idx + 1] = g;
            layer.RgbaPixels[idx + 2] = b;
            layer.RgbaPixels[idx + 3] = a;
        }
        return layer;
    }

    public string ExportSvgDocument(string title = "PSD Studio Pro Vector Canvas")
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{Width}\" height=\"{Height}\" viewBox=\"0 0 {Width} {Height}\">");
        sb.AppendLine($"  <title>{System.Security.SecurityElement.Escape(title)}</title>");
        foreach (ImageLayer layer in _layers.Where(l => l.IsVisible))
        {
            sb.AppendLine($"  <g id=\"{System.Security.SecurityElement.Escape(layer.Name)}\" opacity=\"{layer.Opacity:F2}\"/>");
        }
        sb.AppendLine("</svg>");
        return sb.ToString();
    }

    public void CompositeToRgba(Span<byte> destinationRgba)
    {
        int expectedLength = Width * Height * 4;
        if (destinationRgba.Length < expectedLength)
            throw new ArgumentException("Destination buffer is smaller than canvas RGBA size.");

        destinationRgba.Slice(0, expectedLength).Clear();

        foreach (ImageLayer layer in _layers)
        {
            if (!layer.IsVisible || layer.Opacity <= 0f || layer.RgbaPixels.Length < expectedLength)
                continue;

            ReadOnlySpan<byte> src = layer.RgbaPixels;
            for (int i = 0; i < expectedLength; i += 4)
            {
                float sa = (src[i + 3] / 255f) * layer.Opacity;
                if (sa <= 0f)
                    continue;

                float sr = src[i] / 255f;
                float sg = src[i + 1] / 255f;
                float sb = src[i + 2] / 255f;

                float dr = destinationRgba[i] / 255f;
                float dg = destinationRgba[i + 1] / 255f;
                float db = destinationRgba[i + 2] / 255f;
                float da = destinationRgba[i + 3] / 255f;

                (float br, float bg, float bb) = BlendPixel(layer.BlendMode, dr, dg, db, sr, sg, sb);
                float outR = br * sa + dr * (1f - sa);
                float outG = bg * sa + dg * (1f - sa);
                float outB = bb * sa + db * (1f - sa);
                float outA = sa + da * (1f - sa);

                destinationRgba[i] = (byte)Math.Clamp((int)MathF.Round(outR * 255f), 0, 255);
                destinationRgba[i + 1] = (byte)Math.Clamp((int)MathF.Round(outG * 255f), 0, 255);
                destinationRgba[i + 2] = (byte)Math.Clamp((int)MathF.Round(outB * 255f), 0, 255);
                destinationRgba[i + 3] = (byte)Math.Clamp((int)MathF.Round(outA * 255f), 0, 255);
            }
        }
    }

    private static (float R, float G, float B) BlendPixel(
        ImageBlendMode mode, float dr, float dg, float db, float sr, float sg, float sb) => mode switch
    {
        ImageBlendMode.Multiply => (dr * sr, dg * sg, db * sb),
        ImageBlendMode.Screen => (1f - (1f - dr) * (1f - sr), 1f - (1f - dg) * (1f - sg), 1f - (1f - db) * (1f - sb)),
        ImageBlendMode.Overlay => (
            dr < 0.5f ? 2f * dr * sr : 1f - 2f * (1f - dr) * (1f - sr),
            dg < 0.5f ? 2f * dg * sg : 1f - 2f * (1f - dg) * (1f - sg),
            db < 0.5f ? 2f * db * sb : 1f - 2f * (1f - db) * (1f - sb)),
        _ => (sr, sg, sb)
    };
}
