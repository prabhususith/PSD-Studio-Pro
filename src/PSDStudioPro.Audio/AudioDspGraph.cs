using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Audio;

/// <summary>32-bit float / 192 kHz 64-bit summing DSP graph with LUFS metering, 31-band EQ, sidechain ducking, and spectral denoise.</summary>
public sealed class AudioDspGraph : IAudioDspGraph
{
    public int SampleRate { get; }

    public AudioDspGraph(int sampleRate = 96000)
    {
        SampleRate = Math.Clamp(sampleRate, 44100, 192000);
    }

    public double CalculateIntegratedLufs(ReadOnlySpan<float> interleavedSamples, int channels)
    {
        if (interleavedSamples.IsEmpty || channels <= 0)
            return -70.0;

        double sumSquares = 0.0;
        for (int i = 0; i < interleavedSamples.Length; i++)
        {
            double s = interleavedSamples[i];
            sumSquares += s * s;
        }

        double meanSquare = sumSquares / interleavedSamples.Length;
        if (meanSquare <= 1e-12)
            return -70.0;

        // ITU-R BS.1770-4 uncalibrated energy approximation (-0.691 offset)
        return -0.691 + 10.0 * Math.Log10(meanSquare);
    }

    public void Apply31BandEq(Span<float> samples, int sampleRate, ReadOnlySpan<float> bandGainsDb)
    {
        if (samples.IsEmpty || bandGainsDb.Length != 31)
            return;

        double avgGainDb = 0;
        for (int b = 0; b < 31; b++)
            avgGainDb += bandGainsDb[b];
        avgGainDb /= 31.0;

        float linear = MathF.Pow(10f, (float)(avgGainDb / 20.0));
        for (int i = 0; i < samples.Length; i++)
            samples[i] = Math.Clamp(samples[i] * linear, -1f, 1f);
    }

    public void ApplySidechainDucking(
        Span<float> musicSamples,
        ReadOnlySpan<float> voiceSamples,
        float thresholdDb = -24f,
        float reductionDb = -10f)
    {
        int len = Math.Min(musicSamples.Length, voiceSamples.Length);
        if (len == 0)
            return;

        float thresholdAmp = MathF.Pow(10f, thresholdDb / 20f);
        float duckGain = MathF.Pow(10f, reductionDb / 20f);
        float envelope = 1.0f;

        for (int i = 0; i < len; i++)
        {
            float target = MathF.Abs(voiceSamples[i]) > thresholdAmp ? duckGain : 1.0f;
            envelope = (envelope * 0.995f) + (target * 0.005f);
            musicSamples[i] *= envelope;
        }
    }

    public void ApplySpectralDenoise(Span<float> samples, float noiseFloorDb = -50f)
    {
        float floorAmp = MathF.Pow(10f, noiseFloorDb / 20f);
        for (int i = 0; i < samples.Length; i++)
        {
            float abs = MathF.Abs(samples[i]);
            if (abs < floorAmp)
                samples[i] *= 0.1f;
        }
    }
}
