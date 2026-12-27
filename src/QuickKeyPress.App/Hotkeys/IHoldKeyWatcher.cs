namespace QuickKeyPress.App.Hotkeys;

/// <summary>
/// Watches the Ctrl key while the application does not have focus, so the panel can appear while it
/// is held. Implementations exist for Windows and for X11; elsewhere the watcher reports itself as
/// unsupported and does nothing.
/// </summary>
public interface IHoldKeyWatcher : IDisposable
{
    /// <summary>False when this platform has no implementation, so the settings toggle can say so.</summary>
    bool IsSupported { get; }

    /// <summary>A short description of how the key is watched, for the settings text.</summary>
    string Description { get; }

    /// <summary>Raised with true while Ctrl goes down and false when it comes back up.</summary>
    event EventHandler<bool>? CtrlStateChanged;

    void Start();

    void Stop();
}
