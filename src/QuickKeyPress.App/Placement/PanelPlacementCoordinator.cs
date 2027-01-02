using Avalonia;
using Avalonia.Controls;
using QuickKeyPress.App.Settings;

namespace QuickKeyPress.App.Placement;

/// <summary>
/// Remembers where the panel was put: restores that spot on the right screen at launch, saves it
/// when the user drags the panel or pins it, and always keeps the panel inside the visible work area.
/// </summary>
public sealed class PanelPlacementCoordinator
{
    private static readonly PixelRect FallbackWorkArea = new(0, 0, 1920, 1080);

    private readonly SettingsStore _store;
    private readonly AppSettings _settings;

    public PanelPlacementCoordinator(SettingsStore store, AppSettings settings)
    {
        _store = store;
        _settings = settings;
        IsPinned = settings.PanelPinned;
    }

    /// <summary>True when the user pinned the panel at its current spot.</summary>
    public bool IsPinned { get; private set; }

    public event EventHandler<bool>? PinnedChanged;

    /// <summary>Moves the panel to its saved spot for the screen it is on, or the default spot.</summary>
    public void RestorePosition(Window window)
    {
        var workArea = WorkAreaFor(window);
        var key = PanelPlacement.ScreenKey(workArea);
        _settings.PanelPlacementByScreen.TryGetValue(key, out var saved);

        window.Position = PanelPlacement.Resolve(saved, PanelSize(window, workArea), workArea);
    }

    /// <summary>Remembers the panel's current spot for the screen it is on.</summary>
    public void SavePosition(Window window)
    {
        var workArea = WorkAreaFor(window);
        var clamped = PanelPlacement.Clamp(window.Position, PanelSize(window, workArea), workArea);
        _settings.PanelPlacementByScreen[PanelPlacement.ScreenKey(workArea)] = new SavedPosition(clamped.X, clamped.Y);
        _store.Save(_settings);
    }

    /// <summary>Pins or unpins the panel; pinning also saves the spot.</summary>
    public bool TogglePin(Window window)
    {
        IsPinned = !IsPinned;
        _settings.PanelPinned = IsPinned;
        if (IsPinned)
        {
            SavePosition(window);
        }
        else
        {
            _store.Save(_settings);
        }

        PinnedChanged?.Invoke(this, IsPinned);
        return IsPinned;
    }

    /// <summary>The work area of the screen the window is on, with a sensible fallback.</summary>
    public static PixelRect WorkAreaFor(Window window)
    {
        var screen = window.Screens.ScreenFromWindow(window)
                     ?? window.Screens.Primary
                     ?? window.Screens.All.FirstOrDefault();

        return screen?.WorkingArea ?? FallbackWorkArea;
    }

    private static PixelSize PanelSize(Window window, PixelRect workArea)
    {
        var screen = window.Screens.ScreenFromWindow(window)
                     ?? window.Screens.Primary
                     ?? window.Screens.All.FirstOrDefault();
        var scaling = screen is null || screen.Scaling <= 0 ? 1.0 : screen.Scaling;

        var width = window.Bounds.Width > 0 ? window.Bounds.Width : window.Width;
        var height = window.Bounds.Height > 0 ? window.Bounds.Height : 320;

        return new PixelSize(
            (int)Math.Round(width * scaling),
            (int)Math.Round(height * scaling));
    }
}
