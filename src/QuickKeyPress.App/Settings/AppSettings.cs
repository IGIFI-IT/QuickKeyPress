namespace QuickKeyPress.App.Settings;

/// <summary>A saved panel position for one screen.</summary>
public sealed record SavedPosition(int X, int Y);

/// <summary>
/// Everything the desktop application remembers between launches.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Whether holding Ctrl shows the panel over the current application.</summary>
    public bool ShowPanelWhileCtrlHeld { get; set; } = true;

    /// <summary>Whether the user pinned the panel at its saved spot.</summary>
    public bool PanelPinned { get; set; }

    /// <summary>Saved panel position, keyed by screen (see <see cref="Placement.PanelPlacement.ScreenKey"/>).</summary>
    public Dictionary<string, SavedPosition> PanelPlacementByScreen { get; set; } = new();

    /// <summary>Key combinations the user marked as favourites.</summary>
    public List<string> FavouriteShortcuts { get; set; } = new();
}
