using System.Runtime.InteropServices;

namespace QuickKeyPress.App.Hotkeys;

/// <summary>Picks the Ctrl watcher for the platform the application is running on.</summary>
public static class HoldKeyWatcherFactory
{
    public static IHoldKeyWatcher Create()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return new WindowsHoldKeyWatcher();
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return new X11HoldKeyWatcher();
        }

        return new NullHoldKeyWatcher();
    }
}
