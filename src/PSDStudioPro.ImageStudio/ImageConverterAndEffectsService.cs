using System.Diagnostics;

namespace PSDStudioPro.ImageStudio;

public enum ImageEffectPreset
{
    None,
    Grayscale,
    Sepia,
    Invert,
    WarmCinema,
    CoolCyber,
    Sharpen,
    BoxBlur,
    Vignette,
    Emboss,
    HighContrast,
    FilmGrain
}

/// <summary>Pure C# RGBA image processing, effects, and FFmpeg-backed format conversion service.</summary>
public sealed class ImageConverterAndEffectsService
{
    public static readonly IReadOnlyList<string> SupportedExtensions = new[]
    {
        ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tiff", ".webp", ".ico", ".svg", ".tga", ".exr"
    };

    public byte[] ResizeNearestOrBilinear(byte[] src, int w, int h, int newW, int newH, bool useBilinear = true)
    {
        ArgumentNullException.ThrowIfNull(src);
        if (w <= 0 || h <= 0)
            throw new ArgumentOutOfRangeException(nameof(w), "Source dimensions must be positive.");
        if (newW <= 0 || newH <= 0)
            throw new ArgumentOutOfRangeException(nameof(newW), "Target dimensions must be positive.");
        if (src.Length < w * h * 4)
            throw new ArgumentException("Source buffer is smaller than expected RGBA size.", nameof(src));

        byte[] dst = new byte[newW * newH * 4];
        if (w == newW && h == newH)
        {
            Buffer.BlockCopy(src, 0, dst, 0, dst.Length);
            return dst;
        }

        if (!useBilinear)
        {
            for (int y = 0; y < newH; y++)
            {
                int sy = Math.Min(h - 1, (int)((long)y * h / newH));
                for (int x = 0; x < newW; x++)
                {
                    int sx = Math.Min(w - 1, (int)((long)x * w / newW));
                    int srcIdx = (sy * w + sx) * 4;
                    int dstIdx = (y * newW + x) * 4;
                    dst[dstIdx] = src[srcIdx];
                    dst[dstIdx + 1] = src[srcIdx + 1];
                    dst[dstIdx + 2] = src[srcIdx + 2];
                    dst[dstIdx + 3] = src[srcIdx + 3];
                }
            }
            return dst;
        }

        float scaleX = w > 1 && newW > 1 ? (float)(w - 1) / (newW - 1) : 0f;
        float scaleY = h > 1 && newH > 1 ? (float)(h - 1) / (newH - 1) : 0f;

        for (int y = 0; y < newH; y++)
        {
            float fy = y * scaleY;
            int y0 = (int)fy;
            int y1 = Math.Min(h - 1, y0 + 1);
            float wy = fy - y0;

            for (int x = 0; x < newW; x++)
            {
                float fx = x * scaleX;
                int x0 = (int)fx;
                int x1 = Math.Min(w - 1, x0 + 1);
                float wx = fx - x0;

                int i00 = (y0 * w + x0) * 4;
                int i10 = (y0 * w + x1) * 4;
                int i01 = (y1 * w + x0) * 4;
                int i11 = (y1 * w + x1) * 4;
                int dstIdx = (y * newW + x) * 4;

                for (int c = 0; c < 4; c++)
                {
                    float top = src[i00 + c] + (src[i10 + c] - src[i00 + c]) * wx;
                    float bot = src[i01 + c] + (src[i11 + c] - src[i01 + c]) * wx;
                    dst[dstIdx + c] = ClampToByte(top + (bot - top) * wy);
                }
            }
        }

        return dst;
    }



    public byte[] Upscale(byte[] src, int w, int h, int scaleFactor)
    {
        if (scaleFactor < 1)
            throw new ArgumentOutOfRangeException(nameof(scaleFactor), "Scale factor must be at least 1.");

        return ResizeNearestOrBilinear(src, w, h, w * scaleFactor, h * scaleFactor, useBilinear: true);
    }

    /// <summary>
    /// Applies cinema letterbox matting (for example 2.39:1 anamorphic) in-place on an RGBA buffer.
    /// </summary>
    public void AddCinemaLetterboxFrame(byte[] rgba, int w, int h, float targetAspect = 2.39f)
    {
        ValidateRgbaBuffer(rgba, w, h);
        if (targetAspect <= 0f)
            throw new ArgumentOutOfRangeException(nameof(targetAspect), "Target aspect ratio must be positive.");

        int activeHeight = Math.Clamp((int)MathF.Round(w / targetAspect), 1, h);
        int barHeight = Math.Max(0, (h - activeHeight) / 2);
        if (barHeight == 0)
            return;

        for (int y = 0; y < h; y++)
        {
            if (y >= barHeight && y < h - barHeight)
                continue;

            int rowOffset = y * w * 4;
            for (int x = 0; x < w; x++)
            {
                int idx = rowOffset + x * 4;
                rgba[idx] = 0;
                rgba[idx + 1] = 0;
                rgba[idx + 2] = 0;
                rgba[idx + 3] = 255;
            }
        }
    }

    public byte[] ApplyEffect(byte[] rgba, int w, int h, ImageEffectPreset effect, float intensity = 1.0f)
    {
        ValidateRgbaBuffer(rgba, w, h);
        float amount = Math.Clamp(intensity, 0f, 1f);
        if (effect == ImageEffectPreset.None || amount <= 0f)
            return rgba;

        switch (effect)
        {
            case ImageEffectPreset.Grayscale:
            case ImageEffectPreset.Sepia:
            case ImageEffectPreset.Invert:
            case ImageEffectPreset.WarmCinema:
            case ImageEffectPreset.CoolCyber:
            case ImageEffectPreset.HighContrast:
                ApplyPointEffect(rgba, w, h, effect, amount);
                break;

            case ImageEffectPreset.Vignette:
                ApplyVignette(rgba, w, h, amount);
                break;

            case ImageEffectPreset.FilmGrain:
                ApplyFilmGrain(rgba, w, h, amount);
                break;

            case ImageEffectPreset.Sharpen:
                ApplyKernel3x3(rgba, w, h, new float[]
                {
                     0f, -1f,  0f,
                    -1f,  5f, -1f,
                     0f, -1f,  0f
                }, amount);
                break;

            case ImageEffectPreset.BoxBlur:
                ApplyKernel3x3(rgba, w, h, new float[]
                {
                    1f / 9f, 1f / 9f, 1f / 9f,
                    1f / 9f, 1f / 9f, 1f / 9f,
                    1f / 9f, 1f / 9f, 1f / 9f
                }, amount);
                break;

            case ImageEffectPreset.Emboss:
                ApplyKernel3x3(rgba, w, h, new float[]
                {
                    -2f, -1f, 0f,
                    -1f,  1f, 1f,
                     0f,  1f, 2f
                }, amount);
                break;
        }

        return rgba;
    }

    public byte[] AdjustBrightnessContrast(byte[] rgba, float brightness, float contrast)
    {
        ArgumentNullException.ThrowIfNull(rgba);
        float bOffset = brightness * 255f;
        float cFactor = contrast;

        for (int i = 0; i + 3 < rgba.Length; i += 4)
        {
            for (int c = 0; c < 3; c++)
            {
                float v = (rgba[i + c] - 128f) * cFactor + 128f + bOffset;
                rgba[i + c] = ClampToByte(v);
            }
        }

        return rgba;
    }

    public byte[] Rotate90Clockwise(byte[] src, int w, int h)
    {
        ValidateRgbaBuffer(src, w, h);
        byte[] dst = new byte[w * h * 4];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int srcIdx = (y * w + x) * 4;
                int newX = h - 1 - y;
                int newY = x;
                int dstIdx = (newY * h + newX) * 4;

                dst[dstIdx] = src[srcIdx];
                dst[dstIdx + 1] = src[srcIdx + 1];
                dst[dstIdx + 2] = src[srcIdx + 2];
                dst[dstIdx + 3] = src[srcIdx + 3];
            }
        }

        return dst;
    }



    public byte[] FlipHorizontal(byte[] rgba, int w, int h)
    {
        ValidateRgbaBuffer(rgba, w, h);
        int halfW = w / 2;

        for (int y = 0; y < h; y++)
        {
            int rowBase = y * w * 4;
            for (int x = 0; x < halfW; x++)
            {
                int left = rowBase + x * 4;
                int right = rowBase + (w - 1 - x) * 4;
                SwapPixel(rgba, left, right);
            }
        }

        return rgba;
    }

    public byte[] FlipVertical(byte[] rgba, int w, int h)
    {
        ValidateRgbaBuffer(rgba, w, h);
        int rowBytes = w * 4;
        int halfH = h / 2;

        for (int y = 0; y < halfH; y++)
        {
            int topRow = y * rowBytes;
            int botRow = (h - 1 - y) * rowBytes;
            for (int i = 0; i < rowBytes; i++)
            {
                (rgba[topRow + i], rgba[botRow + i]) = (rgba[botRow + i], rgba[topRow + i]);
            }
        }

        return rgba;
    }

    public async Task<bool> ConvertViaFfmpegAsync(
        string inputPath,
        string outputPath,
        int? targetWidth = null,
        int? targetHeight = null,
        string? ffmpegPath = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
            throw new ArgumentException("Input path is required.", nameof(inputPath));
        if (string.IsNullOrWhiteSpace(outputPath))
            throw new ArgumentException("Output path is required.", nameof(outputPath));
        if (!File.Exists(inputPath))
            return false;

        string? outDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(outDir))
            Directory.CreateDirectory(outDir);

        string executable = string.IsNullOrWhiteSpace(ffmpegPath) ? "ffmpeg" : ffmpegPath;
        var args = new List<string>
        {
            "-y",
            "-i", inputPath
        };

        if (targetWidth.HasValue || targetHeight.HasValue)
        {
            int w = targetWidth ?? -1;
            int h = targetHeight ?? -1;
            args.Add("-vf");
            args.Add($"scale={w}:{h}");
        }

        args.Add(outputPath);

        var startInfo = new ProcessStartInfo
        {
            FileName = executable,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (string arg in args)
            startInfo.ArgumentList.Add(arg);

        using var process = new Process { StartInfo = startInfo };
        try
        {
            if (!process.Start())
                return false;

            Task<string> stdOutTask = process.StandardOutput.ReadToEndAsync(ct);
            Task<string> stdErrTask = process.StandardError.ReadToEndAsync(ct);

            await process.WaitForExitAsync(ct).ConfigureAwait(false);
            await Task.WhenAll(stdOutTask, stdErrTask).ConfigureAwait(false);

            return process.ExitCode == 0 && File.Exists(outputPath);
        }
        catch (OperationCanceledException)
        {
            try
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
            }
            catch
            {
                // Best effort process cleanup on cancellation.
            }
            throw;
        }
        catch
        {
            return false;
        }
    }

    private static void ApplyPointEffect(byte[] rgba, int w, int h, ImageEffectPreset effect, float amount)
    {
        int totalBytes = w * h * 4;
        for (int i = 0; i < totalBytes; i += 4)
        {
            float r = rgba[i];
            float g = rgba[i + 1];
            float b = rgba[i + 2];

            float tr = r;
            float tg = g;
            float tb = b;

            switch (effect)
            {
                case ImageEffectPreset.Grayscale:
                {
                    float lum = 0.2126f * r + 0.7152f * g + 0.0722f * b;
                    tr = lum;
                    tg = lum;
                    tb = lum;
                    break;
                }
                case ImageEffectPreset.Sepia:
                {
                    tr = 0.393f * r + 0.769f * g + 0.189f * b;
                    tg = 0.349f * r + 0.686f * g + 0.168f * b;
                    tb = 0.272f * r + 0.534f * g + 0.131f * b;
                    break;
                }
                case ImageEffectPreset.Invert:
                {
                    tr = 255f - r;
                    tg = 255f - g;
                    tb = 255f - b;
                    break;
                }
                case ImageEffectPreset.WarmCinema:
                {
                    tr = r * 1.12f + 10f;
                    tg = g * 1.03f + 4f;
                    tb = b * 0.86f;
                    break;
                }
                case ImageEffectPreset.CoolCyber:
                {
                    tr = r * 0.84f;
                    tg = g * 1.05f + 6f;
                    tb = b * 1.18f + 12f;
                    break;
                }
                case ImageEffectPreset.HighContrast:
                {
                    const float factor = 1.45f;
                    tr = (r - 128f) * factor + 128f;
                    tg = (g - 128f) * factor + 128f;
                    tb = (b - 128f) * factor + 128f;
                    break;
                }
            }

            rgba[i] = ClampToByte(r + (tr - r) * amount);
            rgba[i + 1] = ClampToByte(g + (tg - g) * amount);
            rgba[i + 2] = ClampToByte(b + (tb - b) * amount);
        }
    }

    private static void ApplyVignette(byte[] rgba, int w, int h, float amount)
    {
        float cx = (w - 1) * 0.5f;
        float cy = (h - 1) * 0.5f;
        float maxDistSq = cx * cx + cy * cy;
        if (maxDistSq <= 0f)
            return;

        for (int y = 0; y < h; y++)
        {
            float dy = y - cy;
            for (int x = 0; x < w; x++)
            {
                float dx = x - cx;
                float distRatio = (dx * dx + dy * dy) / maxDistSq;
                float falloff = 1f - Math.Clamp(distRatio * 0.75f * amount, 0f, 0.9f);
                int idx = (y * w + x) * 4;
                rgba[idx] = ClampToByte(rgba[idx] * falloff);
                rgba[idx + 1] = ClampToByte(rgba[idx + 1] * falloff);
                rgba[idx + 2] = ClampToByte(rgba[idx + 2] * falloff);
            }
        }
    }

    private static void ApplyFilmGrain(byte[] rgba, int w, int h, float amount)
    {
        float strength = 32f * amount;
        int totalPixels = w * h;

        for (int p = 0; p < totalPixels; p++)
        {
            uint hash = (uint)p * 747796405u + 2891336453u;
            hash = ((hash >> ((int)(hash >> 28) + 4)) ^ hash) * 277803737u;
            hash = (hash >> 22) ^ hash;
            float noise = ((hash & 0xFF) / 127.5f - 1f) * strength;

            int idx = p * 4;
            rgba[idx] = ClampToByte(rgba[idx] + noise);
            rgba[idx + 1] = ClampToByte(rgba[idx + 1] + noise);
            rgba[idx + 2] = ClampToByte(rgba[idx + 2] + noise);
        }
    }

    private static void ApplyKernel3x3(byte[] rgba, int w, int h, float[] kernel, float amount)
    {
        byte[] src = new byte[w * h * 4];
        Buffer.BlockCopy(rgba, 0, src, 0, src.Length);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float sumR = 0f;
                float sumG = 0f;
                float sumB = 0f;

                for (int ky = -1; ky <= 1; ky++)
                {
                    int sy = Math.Clamp(y + ky, 0, h - 1);
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        int sx = Math.Clamp(x + kx, 0, w - 1);
                        float weight = kernel[(ky + 1) * 3 + (kx + 1)];
                        int sIdx = (sy * w + sx) * 4;
                        sumR += src[sIdx] * weight;
                        sumG += src[sIdx + 1] * weight;
                        sumB += src[sIdx + 2] * weight;
                    }
                }

                int dIdx = (y * w + x) * 4;
                rgba[dIdx] = ClampToByte(src[dIdx] + (sumR - src[dIdx]) * amount);
                rgba[dIdx + 1] = ClampToByte(src[dIdx + 1] + (sumG - src[dIdx + 1]) * amount);
                rgba[dIdx + 2] = ClampToByte(src[dIdx + 2] + (sumB - src[dIdx + 2]) * amount);
            }
        }
    }

    private static void ValidateRgbaBuffer(byte[] rgba, int w, int h)
    {
        ArgumentNullException.ThrowIfNull(rgba);
        if (w <= 0 || h <= 0)
            throw new ArgumentOutOfRangeException(nameof(w), "Image dimensions must be positive.");
        if (rgba.Length < w * h * 4)
            throw new ArgumentException("RGBA buffer is smaller than expected dimensions.", nameof(rgba));
    }

    private static void SwapPixel(byte[] buffer, int idxA, int idxB)
    {
        for (int c = 0; c < 4; c++)
            (buffer[idxA + c], buffer[idxB + c]) = (buffer[idxB + c], buffer[idxA + c]);
    }

    private static byte ClampToByte(float value)
        => (byte)Math.Clamp((int)MathF.Round(value), 0, 255);
}
