namespace QuickKeyPress.App.Hotkeys;

/// <summary>Used where the Ctrl key cannot be watched; the feature stays off.</summary>
public sealed class NullHoldKeyWatcher : IHoldKeyWatcher
{
    public bool IsSupported => false;

    public string Description => "Not available on this platform";

    public event EventHandler<bool>? CtrlStateChanged
    {
        add { }
        remove { }
    }

    public void Start()
    {
    }

    public void Stop()
    {
    }

    public void Dispose()
    {
    }
}
