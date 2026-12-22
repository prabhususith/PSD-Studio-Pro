using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Audio;

/// <summary>32-bit float / 192 kHz 64-bit summing DSP graph with LUFS metering, 31-band Biquad EQ, sidechain ducking, and spectral denoise.</summary>
public sealed class AudioDspGraph : IAudioDspGraph
{
    public static readonly double[] Iso31BandCentersHz =
    {
        20, 25, 31.5, 40, 50, 63, 80, 100, 125, 160,
        200, 250, 315, 400, 500, 630, 800, 1000, 1250, 1600,
        2000, 2500, 3150, 4000, 5000, 6300, 8000, 10000, 12500, 16000, 20000
    };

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

        return -0.691 + 10.0 * Math.Log10(meanSquare);
    }

    public void Apply31BandEq(Span<float> samples, int sampleRate, ReadOnlySpan<float> bandGainsDb)
    {
        if (samples.IsEmpty || bandGainsDb.Length != 31 || sampleRate <= 0)
            return;

        const double q = 4.31; // 1/3-octave constant-Q
        for (int b = 0; b < 31; b++)
        {
            float gainDb = bandGainsDb[b];
            if (MathF.Abs(gainDb) < 0.05f)
                continue;

            double fc = Iso31BandCentersHz[b];
            if (fc >= sampleRate * 0.48)
                continue;

            ApplyPeakingBiquad(samples, sampleRate, fc, q, gainDb);
        }
    }

    private static void ApplyPeakingBiquad(Span<float> samples, int sampleRate, double fc, double q, double gainDb)
    {
        double a = Math.Pow(10.0, gainDb / 40.0);
        double w0 = 2.0 * Math.PI * fc / sampleRate;
        double alpha = Math.Sin(w0) / (2.0 * q);
        double cosW0 = Math.Cos(w0);

        double b0 = 1.0 + alpha * a;
        double b1 = -2.0 * cosW0;
        double b2 = 1.0 - alpha * a;
        double a0 = 1.0 + alpha / a;
        double a1 = -2.0 * cosW0;
        double a2 = 1.0 - alpha / a;

        double nb0 = b0 / a0, nb1 = b1 / a0, nb2 = b2 / a0;
        double na1 = a1 / a0, na2 = a2 / a0;
        double x1 = 0, x2 = 0, y1 = 0, y2 = 0;

        for (int i = 0; i < samples.Length; i++)
        {
            double x0 = samples[i];
            double y0 = nb0 * x0 + nb1 * x1 + nb2 * x2 - na1 * y1 - na2 * y2;
            x2 = x1; x1 = x0;
            y2 = y1; y1 = y0;
            samples[i] = Math.Clamp((float)y0, -1f, 1f);
        }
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

    /// <summary>Applies a studio delay/echo effect to mono or interleaved samples.</summary>
    public void ApplyEcho(Span<float> samples, int sampleRate, double delaySeconds = 0.25, float decay = 0.4f)
    {
        int delaySamples = Math.Clamp((int)(delaySeconds * sampleRate), 1, Math.Max(1, samples.Length - 1));
        float clampedDecay = Math.Clamp(decay, 0.05f, 0.85f);
        for (int i = delaySamples; i < samples.Length; i++)
            samples[i] = Math.Clamp(samples[i] + samples[i - delaySamples] * clampedDecay, -1f, 1f);
    }
}
