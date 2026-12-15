using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace PSDStudioPro.Desktop;

/// <summary>Fullscreen Pro Media Player with auto-hide HUD and pt.X / ActualWidth precision seekbar.</summary>
public partial class PlayerHudWindow : Window
{
    private readonly DispatcherTimer _idleTimer = new() { Interval = TimeSpan.FromSeconds(2.5) };
    private readonly DispatcherTimer _tickTimer = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private bool _playing = true;

    public PlayerHudWindow(Uri? mediaUri)
    {
        InitializeComponent();
        if (mediaUri is not null)
        {
            HudMedia.Source = mediaUri;
            HudMedia.Play();
        }
        _idleTimer.Tick += (_, _) => { HudOverlay.Visibility = Visibility.Collapsed; _idleTimer.Stop(); };
        _tickTimer.Tick += (_, _) => UpdateProgress();
        _idleTimer.Start();
        _tickTimer.Start();
    }

    private void UpdateProgress()
    {
        if (!HudMedia.NaturalDuration.HasTimeSpan) return;
        double total = HudMedia.NaturalDuration.TimeSpan.TotalSeconds;
        double pos = HudMedia.Position.TotalSeconds;
        if (total > 0 && HudSeekTrack.ActualWidth > 0)
            HudSeekFill.Width = Math.Clamp((pos / total) * HudSeekTrack.ActualWidth, 0, HudSeekTrack.ActualWidth);
        HudTimeText.Text = $"{HudMedia.Position:mm\\:ss} / {HudMedia.NaturalDuration.TimeSpan:mm\\:ss}";
    }

    private void Window_MouseMove(object sender, MouseEventArgs e)
    {
        HudOverlay.Visibility = Visibility.Visible;
        _idleTimer.Stop();
        _idleTimer.Start();
    }

    private void HudSeekTrack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!HudMedia.NaturalDuration.HasTimeSpan) return;
        double total = HudMedia.NaturalDuration.TimeSpan.TotalSeconds;
        double target = App.MediaEngine.ComputeSeekPositionSeconds(e.GetPosition(HudSeekTrack).X, HudSeekTrack.ActualWidth, total);
        HudMedia.Position = TimeSpan.FromSeconds(target);
        UpdateProgress();
    }

    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        _playing = !_playing;
        if (_playing) HudMedia.Play(); else HudMedia.Pause();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) Close();
        else if (e.Key == Key.Space) PlayPause_Click(sender, e);
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    private void HudMedia_MediaFailed(object? sender, ExceptionRoutedEventArgs e) =>
        HudTimeText.Text = $"Playback error: {e.ErrorException?.Message}";

    protected override void OnClosed(EventArgs e)
    {
        _idleTimer.Stop();
        _tickTimer.Stop();
        HudMedia.Stop();
        base.OnClosed(e);
    }
}
