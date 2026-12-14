using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Media;

/// <summary>Concurrent batch transcoder supporting DCP, ProRes, DNxHR, NVENC, AMF, QSV, MP4, and MKV.</summary>
public sealed class BatchTranscoder : IBatchTranscoder
{
    private readonly IMediaEngine _mediaEngine;

    public BatchTranscoder(IMediaEngine? mediaEngine = null)
    {
        _mediaEngine = mediaEngine ?? new MediaEngine();
    }

    public async Task<IReadOnlyList<BatchTranscodeResult>> RunBatchAsync(
        IEnumerable<MediaExportRequest> jobs,
        int maxConcurrency = 2,
        CancellationToken ct = default)
    {
        var jobList = jobs.ToList();
        var results = new BatchTranscodeResult[jobList.Count];
        using var gate = new SemaphoreSlim(Math.Max(1, maxConcurrency));

        Task[] tasks = jobList.Select(async (job, idx) =>
        {
            await gate.WaitAsync(ct);
            try
            {
                bool ok = await _mediaEngine.TranscodeAsync(job, ct);
                results[idx] = new BatchTranscodeResult(job.OutputPath, ok, ok ? null : "Transcode exited non-zero.");
            }
            catch (Exception ex)
            {
                results[idx] = new BatchTranscodeResult(job.OutputPath, false, ex.Message);
            }
            finally
            {
                gate.Release();
            }
        }).ToArray();

        await Task.WhenAll(tasks);
        return results;
    }
}
