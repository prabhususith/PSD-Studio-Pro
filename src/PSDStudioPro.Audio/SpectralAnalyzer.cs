namespace PSDStudioPro.Audio;

/// <summary>Radix-2 Cooley-Tukey FFT analyzer for real-time audio spectrum and spectrogram rendering.</summary>
public static class SpectralAnalyzer
{
    public static float[] ComputeMagnitudeSpectrumDb(ReadOnlySpan<float> monoSamples, int fftSize = 512)
    {
        if (fftSize < 16 || (fftSize & (fftSize - 1)) != 0)
            throw new ArgumentException("fftSize must be a power of two >= 16.");

        double[] real = new double[fftSize];
        double[] imag = new double[fftSize];
        int copyLen = Math.Min(monoSamples.Length, fftSize);

        for (int i = 0; i < copyLen; i++)
        {
            double window = 0.5 * (1.0 - Math.Cos(2.0 * Math.PI * i / (fftSize - 1)));
            real[i] = monoSamples[i] * window;
        }

        Fft(real, imag);

        int bins = fftSize / 2;
        float[] magnitudesDb = new float[bins];
        for (int i = 0; i < bins; i++)
        {
            double mag = Math.Sqrt(real[i] * real[i] + imag[i] * imag[i]) / bins;
            magnitudesDb[i] = (float)(20.0 * Math.Log10(Math.Max(1e-6, mag)));
        }
        return magnitudesDb;
    }

    private static void Fft(double[] real, double[] imag)
    {
        int n = real.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
                j ^= bit;
            j ^= bit;
            if (i < j)
            {
                (real[i], real[j]) = (real[j], real[i]);
                (imag[i], imag[j]) = (imag[j], imag[i]);
            }
        }

        for (int len = 2; len <= n; len <<= 1)
        {
            double ang = -2.0 * Math.PI / len;
            double wlenR = Math.Cos(ang);
            double wlenI = Math.Sin(ang);
            for (int i = 0; i < n; i += len)
            {
                double wR = 1.0, wI = 0.0;
                for (int j = 0; j < len / 2; j++)
                {
                    int u = i + j;
                    int v = i + j + len / 2;
                    double tR = real[v] * wR - imag[v] * wI;
                    double tI = real[v] * wI + imag[v] * wR;
                    real[v] = real[u] - tR;
                    imag[v] = imag[u] - tI;
                    real[u] += tR;
                    imag[u] += tI;
                    double nextWR = wR * wlenR - wI * wlenI;
                    wI = wR * wlenI + wI * wlenR;
                    wR = nextWR;
                }
            }
        }
    }
}
