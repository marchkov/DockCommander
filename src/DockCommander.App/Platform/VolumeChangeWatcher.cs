using Avalonia.Threading;

namespace DockCommander.App.Platform;

/// <summary>
/// Notifies when mounted volumes appear or disappear. Prefers a directory watch on the
/// platform mount root and falls back to refreshing when the window is activated.
/// </summary>
internal sealed class VolumeChangeWatcher : IDisposable
{
    private readonly FileSystemWatcher? _watcher;
    private readonly DispatcherTimer _debounce;
    private bool _disposed;

    public event Action? Changed;

    public VolumeChangeWatcher()
    {
        _debounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        _debounce.Tick += (_, _) =>
        {
            _debounce.Stop();
            if (!_disposed) Changed?.Invoke();
        };
        var root = WatchRoot();
        if (root is null || !Directory.Exists(root)) return;
        try
        {
            _watcher = new FileSystemWatcher(root)
            {
                NotifyFilter = NotifyFilters.DirectoryName,
                IncludeSubdirectories = false,
                EnableRaisingEvents = true
            };
            _watcher.Created += (_, _) => Schedule();
            _watcher.Deleted += (_, _) => Schedule();
            _watcher.Renamed += (_, _) => Schedule();
            _watcher.Error += (_, _) => Schedule();
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or PlatformNotSupportedException)
        {
            _watcher?.Dispose();
            _watcher = null;
        }
    }

    public void NotifyWindowActivated() => Schedule();

    static string? WatchRoot()
    {
        if (OperatingSystem.IsMacOS()) return "/Volumes";
        if (OperatingSystem.IsLinux()) return Directory.Exists("/run/media") ? "/run/media" : "/media";
        if (OperatingSystem.IsWindows()) return null; // drive letters; refresh on activation instead
        return null;
    }

    void Schedule()
    {
        if (_disposed) return;
        Dispatcher.UIThread.Post(() =>
        {
            if (_disposed) return;
            _debounce.Stop();
            _debounce.Start();
        });
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _debounce.Stop();
        _watcher?.Dispose();
    }
}
