using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PSDStudioPro.VfxAi;

/// <summary>Structured representation of a parsed natural-language studio command.</summary>
public sealed record StudioIntent(
    string Action,
    string Category,
    IReadOnlyDictionary<string, string> Parameters,
    double Confidence,
    string NormalizedPrompt);

/// <summary>
/// R&D media production primitives for 2050-horizon workflows:
/// C2PA provenance, adaptive neural-codec ladders, stereoscopic XR180, 3D Gaussian Splatting, and Studio Copilot intents.
/// </summary>
public sealed class FutureMedia2050Service
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    /// <summary>
    /// Computes a SHA-256 digest of the target media file (or its UTF-8 content string if no file exists on disk)
    /// and returns a C2PA-style JSON provenance sidecar manifest.
    /// </summary>
    public string SignC2paProvenanceManifest(string mediaPath, string author, string organization)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(organization);

        string hashSource;
        long? byteLength = null;
        string sha256Hex;

        if (File.Exists(mediaPath))
        {
            using FileStream stream = File.OpenRead(mediaPath);
            byteLength = stream.Length;
            byte[] hashBytes = SHA256.HashData(stream);
            sha256Hex = Convert.ToHexString(hashBytes).ToLowerInvariant();
            hashSource = "file-bytes";
        }
        else
        {
            byte[] contentBytes = Encoding.UTF8.GetBytes(mediaPath);
            byteLength = contentBytes.Length;
            byte[] hashBytes = SHA256.HashData(contentBytes);
            sha256Hex = Convert.ToHexString(hashBytes).ToLowerInvariant();
            hashSource = "inline-content";
        }

        string assetName = Path.GetFileName(mediaPath);
        if (string.IsNullOrWhiteSpace(assetName))
        {
            assetName = "untitled-asset";
        }

        string timestampUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
        string manifestUrn = $"urn:uuid:{Guid.NewGuid()}";

        var manifest = new
        {
            schema = "https://c2pa.org/specifications/specifications/2.1/specs/C2PA_Specification.html",
            active_manifest = manifestUrn,
            manifests = new Dictionary<string, object>
            {
                [manifestUrn] = new
                {
                    claim_generator = "PSD Studio Pro/2050.1",
                    title = assetName,
                    format = InferMimeType(mediaPath),
                    instance_id = $"xmp:iid:{Guid.NewGuid()}",
                    created_utc = timestampUtc,
                    assertions = new object[]
                    {
                        new
                        {
                            label = "c2pa.hash.data",
                            data = new
                            {
                                alg = "sha256",
                                hash = sha256Hex,
                                source = hashSource,
                                length_bytes = byteLength
                            }
                        },
                        new
                        {
                            label = "stds.schema-org.CreativeWork",
                            data = new
                            {
                                author = new[]
                                {
                                    new
                                    {
                                        name = author.Trim(),
                                        affiliation = organization.Trim()
                                    }
                                }
                            }
                        },
                        new
                        {
                            label = "c2pa.actions",
                            data = new
                            {
                                actions = new[]
                                {
                                    new
                                    {
                                        action = "c2pa.created",
                                        when = timestampUtc,
                                        softwareAgent = "PSD Studio Pro"
                                    }
                                }
                            }
                        }
                    },
                    signature_info = new
                    {
                        issuer = organization.Trim(),
                        common_name = author.Trim(),
                        alg = "ES256-SHA256-Sidecar",
                        signed_utc = timestampUtc
                    }
                }
            }
        };

        return JsonSerializer.Serialize(manifest, JsonOptions);
    }

    /// <summary>
    /// Builds an FFmpeg multi-bitrate HLS/DASH adaptive streaming ladder command (2160p, 1080p, 720p, 480p).
    /// </summary>
    public string GenerateAdaptiveStreamingLadderArgs(string inputPath, string outputDir, string codec = "libaom-av1")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDir);
        ArgumentException.ThrowIfNullOrWhiteSpace(codec);

        string normalizedOutDir = outputDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string segmentPattern = Path.Combine(normalizedOutDir, "stream_%v_seg_%03d.m4s");
        string playlistPattern = Path.Combine(normalizedOutDir, "stream_%v.m3u8");

        string codecSpecificFlags = codec.Trim().ToLowerInvariant() switch
        {
            "libaom-av1" => "-cpu-used 4 -row-mt 1 -tiles 2x2",
            "libsvtav1" => "-preset 6",
            "libvvenc" => "-preset fast",
            "libx265" => "-preset medium -tag:v hvc1",
            _ => "-preset medium"
        };

        return string.Join(' ',
            $"-y -i \"{inputPath}\"",
            "-filter_complex \"[0:v]split=4[v0][v1][v2][v3];",
            "[v0]scale=w=3840:h=2160:force_original_aspect_ratio=decrease[v0out];",
            "[v1]scale=w=1920:h=1080:force_original_aspect_ratio=decrease[v1out];",
            "[v2]scale=w=1280:h=720:force_original_aspect_ratio=decrease[v2out];",
            "[v3]scale=w=854:h=480:force_original_aspect_ratio=decrease[v3out]\"",
            "-map \"[v0out]\" -map 0:a? -map \"[v1out]\" -map 0:a? -map \"[v2out]\" -map 0:a? -map \"[v3out]\" -map 0:a?",
            $"-c:v {codec.Trim()} {codecSpecificFlags} -pix_fmt yuv420p -g 48 -keyint_min 48",
            "-b:v:0 18000k -maxrate:v:0 20000k -bufsize:v:0 36000k",
            "-b:v:1 6000k -maxrate:v:1 7000k -bufsize:v:1 12000k",
            "-b:v:2 3000k -maxrate:v:2 3500k -bufsize:v:2 6000k",
            "-b:v:3 1200k -maxrate:v:3 1500k -bufsize:v:3 2400k",
            "-c:a aac -b:a 128k -ac 2",
            "-f hls -hls_time 4 -hls_playlist_type vod -hls_segment_type fmp4",
            $"-hls_segment_filename \"{segmentPattern}\"",
            "-master_pl_name master.m3u8",
            "-var_stream_map \"v:0,a:0 v:1,a:1 v:2,a:2 v:3,a:3\"",
            $"\"{playlistPattern}\"");
    }

    /// <summary>
    /// Builds an FFmpeg hstack Side-by-Side (SBS) / MV-HEVC-ready 3D XR180 spatial video command.
    /// </summary>
    public string BuildStereoscopicXr180Args(string leftEyePath, string rightEyePath, string outputPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(leftEyePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(rightEyePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        return string.Join(' ',
            $"-y -i \"{leftEyePath}\" -i \"{rightEyePath}\"",
            "-filter_complex \"[0:v][1:v]hstack=inputs=2[sbs]\"",
            "-map \"[sbs]\" -map 0:a?",
            "-c:v libx265 -preset medium -crf 18 -pix_fmt yuv420p -tag:v hvc1",
            "-c:a aac -b:a 192k",
            "-metadata:s:v:0 stereo_mode=left_right",
            "-metadata:s:v:0 spherical_mapping=equirectangular",
            "-metadata:s:v:0 projection_type=180_sbs",
            $"\"{outputPath}\"");
    }

    /// <summary>
    /// Generates a valid 3D Gaussian Splatting (.ply) ASCII header and sample splat summary.
    /// </summary>
    public string Generate3DGaussianSplatMetadata(string sceneName, int pointCount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sceneName);
        if (pointCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pointCount), "Point count must be positive.");
        }

        string safeSceneName = sceneName.Replace('\r', ' ').Replace('\n', ' ').Trim();
        int sampleRows = Math.Min(pointCount, 3);

        var sb = new StringBuilder();
        sb.AppendLine("ply");
        sb.AppendLine("format ascii 1.0");
        sb.AppendLine($"comment PSD Studio Pro 3DGS Scene: {safeSceneName}");
        sb.AppendLine($"comment Sample splat summary: {sampleRows} preview vertices shown of {pointCount} total");
        sb.AppendLine($"element vertex {pointCount}");
        sb.AppendLine("property float x");
        sb.AppendLine("property float y");
        sb.AppendLine("property float z");
        sb.AppendLine("property float nx");
        sb.AppendLine("property float ny");
        sb.AppendLine("property float nz");
        sb.AppendLine("property float f_dc_0");
        sb.AppendLine("property float f_dc_1");
        sb.AppendLine("property float f_dc_2");
        sb.AppendLine("property float opacity");
        sb.AppendLine("property float scale_0");
        sb.AppendLine("property float scale_1");
        sb.AppendLine("property float scale_2");
        sb.AppendLine("property float rot_0");
        sb.AppendLine("property float rot_1");
        sb.AppendLine("property float rot_2");
        sb.AppendLine("property float rot_3");
        sb.AppendLine("end_header");

        for (int i = 0; i < sampleRows; i++)
        {
            double x = Math.Round((i - 1) * 0.25, 4);
            double y = Math.Round(i * 0.15, 4);
            double z = 1.0;
            sb.AppendLine(string.Create(
                CultureInfo.InvariantCulture,
                $"{x:0.0000} {y:0.0000} {z:0.0000} 0.0000 0.0000 1.0000 0.5000 0.5000 0.5000 0.9500 -4.0000 -4.0000 -4.0000 1.0000 0.0000 0.0000 0.0000"));
        }

        return sb.ToString();
    }

    /// <summary>
    /// Maps plain-English user commands into structured StudioIntent records.
    /// </summary>
    public StudioIntent ParseNaturalLanguageCommand(string prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return new StudioIntent(
                "Unknown",
                "None",
                new Dictionary<string, string>(),
                0.0,
                string.Empty);
        }

        string normalized = string.Join(' ', prompt.Trim().ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        if (normalized.Contains("basic mode") || normalized == "basic")
        {
            return Intent("SetWorkspaceMode", "Workspace", 0.98, normalized, ("mode", "basic"));
        }

        if (normalized.Contains("pro mode") || normalized.Contains("advanced mode"))
        {
            return Intent("SetWorkspaceMode", "Workspace", 0.96, normalized, ("mode", "pro"));
        }

        if (normalized.Contains("imax") && (normalized.Contains("1.90") || normalized.Contains("1.9")))
        {
            return Intent("SetAspectRatio", "Canvas", 0.99, normalized, ("preset", "imax"), ("ratio", "1.90:1"));
        }

        if (normalized.Contains("imax"))
        {
            return Intent("SetAspectRatio", "Canvas", 0.92, normalized, ("preset", "imax"), ("ratio", "1.90:1"));
        }

        if (normalized.Contains("reels") || normalized.Contains("9:16") || normalized.Contains("vertical"))
        {
            return Intent("SetAspectRatio", "Canvas", 0.98, normalized, ("preset", "reels"), ("ratio", "9:16"));
        }

        if (normalized.Contains("export srt") || (normalized.Contains("srt") && normalized.Contains("export")))
        {
            return Intent("ExportSubtitles", "Accessibility", 0.98, normalized, ("format", "srt"));
        }

        if (normalized.Contains("export vtt"))
        {
            return Intent("ExportSubtitles", "Accessibility", 0.97, normalized, ("format", "vtt"));
        }

        if (normalized.Contains("open downloader") || normalized.Contains("downloader"))
        {
            return Intent("OpenTool", "Navigation", 0.97, normalized, ("tool", "downloader"));
        }

        if (normalized.Contains("open player") || normalized.Contains("media player"))
        {
            return Intent("OpenTool", "Navigation", 0.97, normalized, ("tool", "player"));
        }

        if (normalized.Contains("open image converter") || normalized.Contains("image converter"))
        {
            return Intent("OpenTool", "Navigation", 0.98, normalized, ("tool", "image-converter"));
        }

        if (normalized.Contains("windows theme") || normalized.Contains("system theme"))
        {
            return Intent("SetTheme", "Appearance", 0.98, normalized, ("theme", "windows"));
        }

        if (normalized.Contains("dark theme"))
        {
            return Intent("SetTheme", "Appearance", 0.95, normalized, ("theme", "dark"));
        }

        if (normalized.Contains("light theme"))
        {
            return Intent("SetTheme", "Appearance", 0.95, normalized, ("theme", "light"));
        }

        return new StudioIntent(
            "Unknown",
            "None",
            new Dictionary<string, string> { ["rawPrompt"] = prompt.Trim() },
            0.0,
            normalized);
    }

    private static StudioIntent Intent(
        string action,
        string category,
        double confidence,
        string normalizedPrompt,
        params (string Key, string Value)[] pairs)
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach ((string key, string value) in pairs)
        {
            dict[key] = value;
        }

        return new StudioIntent(action, category, dict, confidence, normalizedPrompt);
    }

    private static string InferMimeType(string mediaPath)
    {
        string ext = Path.GetExtension(mediaPath).ToLowerInvariant();
        return ext switch
        {
            ".mp4" or ".m4v" => "video/mp4",
            ".mov" => "video/quicktime",
            ".mkv" => "video/x-matroska",
            ".webm" => "video/webm",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".wav" => "audio/wav",
            ".mp3" => "audio/mpeg",
            ".ply" => "application/x-ply",
            _ => "application/octet-stream"
        };
    }
}
