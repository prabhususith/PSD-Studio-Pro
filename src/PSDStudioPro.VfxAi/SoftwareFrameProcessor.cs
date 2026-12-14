namespace PSDStudioPro.VfxAi;

/// <summary>Real-time RGBA frame grading, .cube 3D LUT lookup, and Histogram/Waveform/Vectorscope analyzer.</summary>
public static class SoftwareFrameProcessor
{
    public sealed record ScopeMetrics(int[] LumaHistogram, int[] RedHistogram, int[] GreenHistogram, int[] BlueHistogram);

    public static void ApplyGradeAndLut(
        Span<byte> rgba,
        float lift,
        float gamma,
        float gain,
        int lutSize = 0,
        float[]? lutRgb = null)
    {
        float safeGamma = MathF.Max(0.05f, gamma);
        float invGamma = 1f / safeGamma;
        bool hasLut = lutSize > 1 && lutRgb is not null && lutRgb.Length == lutSize * lutSize * lutSize * 3;

        for (int i = 0; i + 3 < rgba.Length; i += 4)
        {
            float r = rgba[i] / 255f;
            float g = rgba[i + 1] / 255f;
            float b = rgba[i + 2] / 255f;

            r = MathF.Pow(MathF.Max(0f, r * gain + lift), invGamma);
            g = MathF.Pow(MathF.Max(0f, g * gain + lift), invGamma);
            b = MathF.Pow(MathF.Max(0f, b * gain + lift), invGamma);

            if (hasLut)
            {
                int ri = Math.Clamp((int)MathF.Round(r * (lutSize - 1)), 0, lutSize - 1);
                int gi = Math.Clamp((int)MathF.Round(g * (lutSize - 1)), 0, lutSize - 1);
                int bi = Math.Clamp((int)MathF.Round(b * (lutSize - 1)), 0, lutSize - 1);
                int idx = ((bi * lutSize * lutSize) + (gi * lutSize) + ri) * 3;
                r = lutRgb![idx];
                g = lutRgb[idx + 1];
                b = lutRgb[idx + 2];
            }

            rgba[i] = (byte)Math.Clamp((int)MathF.Round(r * 255f), 0, 255);
            rgba[i + 1] = (byte)Math.Clamp((int)MathF.Round(g * 255f), 0, 255);
            rgba[i + 2] = (byte)Math.Clamp((int)MathF.Round(b * 255f), 0, 255);
        }
    }

    public static ScopeMetrics ComputeScopes(ReadOnlySpan<byte> rgba, int bins = 64)
    {
        int[] luma = new int[bins];
        int[] red = new int[bins];
        int[] green = new int[bins];
        int[] blue = new int[bins];
        float scale = (bins - 1) / 255f;

        for (int i = 0; i + 3 < rgba.Length; i += 4)
        {
            byte r = rgba[i];
            byte g = rgba[i + 1];
            byte b = rgba[i + 2];
            byte y = (byte)Math.Clamp((int)(0.2126f * r + 0.7152f * g + 0.0722f * b), 0, 255);

            red[(int)(r * scale)]++;
            green[(int)(g * scale)]++;
            blue[(int)(b * scale)]++;
            luma[(int)(y * scale)]++;
        }

        return new ScopeMetrics(luma, red, green, blue);
    }
}
