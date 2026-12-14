using System.ComponentModel;
using System.Runtime.CompilerServices;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Desktop;

/// <summary>Observable queue item for per-item Start, Pause, and Stop download controls.</summary>
public sealed class DownloadQueueItem : INotifyPropertyChanged
{
    private string _title;
    private string _status = "Queued";
    private double _progressPercent;
    private string _speed = "-";
    private string _eta = "-";
    private string _outputPath = string.Empty;

    public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
    public string Url { get; }
    public DownloadRequest Request { get; set; }
    public CancellationTokenSource? Cts { get; set; }

    public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }
    public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }
    public double ProgressPercent { get => _progressPercent; set { _progressPercent = value; OnPropertyChanged(); } }
    public string Speed { get => _speed; set { _speed = value; OnPropertyChanged(); } }
    public string Eta { get => _eta; set { _eta = value; OnPropertyChanged(); } }
    public string OutputPath { get => _outputPath; set { _outputPath = value; OnPropertyChanged(); } }

    public DownloadQueueItem(string url, DownloadRequest request, string? title = null)
    {
        Url = url;
        Request = request;
        _title = string.IsNullOrWhiteSpace(title) ? url : title;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
