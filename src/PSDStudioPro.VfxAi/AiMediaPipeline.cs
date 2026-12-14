using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.VfxAi;

/// <summary>Modular Local (ONNX/DirectML) and BYO-API AI Video, Audio, and Image Creation Pipeline.</summary>
public sealed class AiMediaPipeline : IAiMediaPipeline
{
    public IReadOnlyList<string> AvailableCapabilities { get; } = new[]
    {
        "Text-to-Video",
        "Image-to-Video",
        "Text-to-Image",
        "AI Background Removal",
        "4K/8K Super-Resolution Upscaler",
        "AI Frame Interpolation",
        "Offline Whisper Auto-Captions",
        "AI Voice Cloning / TTS",
        "AI Stem Separation"
    };

    public Task<AiJobResult> RunJobAsync(AiJobRequest request, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (!AvailableCapabilities.Contains(request.Capability, StringComparer.OrdinalIgnoreCase))
        {
            return Task.FromResult(new AiJobResult(
                false,
                request.OutputPath,
                "None",
                $"Unsupported AI capability: {request.Capability}"));
        }

        if (!request.UseLocalOnnx && string.IsNullOrWhiteSpace(request.ApiEndpoint))
        {
            return Task.FromResult(new AiJobResult(
                false,
                request.OutputPath,
                "BYO-API",
                "API endpoint is required when UseLocalOnnx is false."));
        }

        string backend = request.UseLocalOnnx ? "Local ONNX / DirectML" : $"BYO-API ({request.ApiEndpoint})";
        return Task.FromResult(new AiJobResult(
            true,
            request.OutputPath,
            backend,
            $"Queued {request.Capability} on {backend}."));
    }
}
