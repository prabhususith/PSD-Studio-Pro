using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Audio;

/// <summary>Dubbing and ADR engine with 3-2-1 punch-in, waveform alignment, and pitch/formant voice changer.</summary>
public sealed class DubbingEngine : IDubbingEngine
{
    public IReadOnlyList<int> GetPunchInCountdown(int seconds = 3)
    {
        int clamped = Math.Clamp(seconds, 1, 10);
        return Enumerable.Range(1, clamped).Reverse().ToList();
    }

    public float[] ApplyPitchAndFormantShift(
        ReadOnlySpan<float> monoInput, int sampleRate, double semitones, double formantRatio)
    {
        if (monoInput.IsEmpty)
            return Array.Empty<float>();

        double pitchFactor = Math.Pow(2.0, semitones / 12.0);
        double combined = Math.Clamp(pitchFactor * Math.Clamp(formantRatio, 0.5, 2.0), 0.25, 4.0);
        var output = new float[monoInput.Length];

        // Linear-interpolated resampling window preserving output duration
        for (int i = 0; i < monoInput.Length; i++)
        {
            double srcPos = (i * combined) % monoInput.Length;
            int idx0 = (int)srcPos;
            int idx1 = Math.Min(idx0 + 1, monoInput.Length - 1);
            float frac = (float)(srcPos - idx0);
            output[i] = monoInput[idx0] * (1f - frac) + monoInput[idx1] * frac;
        }
        return output;
    }

    public double ComputeWaveformAlignmentOffsetSeconds(
        ReadOnlySpan<float> reference, ReadOnlySpan<float> dub, int sampleRate)
    {
        if (reference.IsEmpty || dub.IsEmpty || sampleRate <= 0)
            return 0.0;

        int maxLag = Math.Min(sampleRate / 2, Math.Min(reference.Length, dub.Length) / 2);
        if (maxLag <= 0)
            return 0.0;

        int bestLag = 0;
        double bestCorr = double.NegativeInfinity;
        int window = Math.Min(reference.Length, dub.Length) - maxLag;

        for (int lag = -maxLag; lag <= maxLag; lag += Math.Max(1, maxLag / 64))
        {
            double corr = 0;
            for (int i = 0; i < window; i++)
            {
                int refIdx = i + (lag < 0 ? -lag : 0);
                int dubIdx = i + (lag > 0 ? lag : 0);
                if (refIdx < reference.Length && dubIdx < dub.Length)
                    corr += reference[refIdx] * dub[dubIdx];
            }

            if (corr > bestCorr)
            {
                bestCorr = corr;
                bestLag = lag;
            }
        }

        return (double)bestLag / sampleRate;
    }
}
