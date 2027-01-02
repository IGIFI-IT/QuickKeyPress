using Avalonia;

namespace QuickKeyPress.App.Placement;

/// <summary>
/// Works out where the panel belongs: remembered per screen, and always inside the visible work area
/// so a monitor that has been unplugged cannot leave the panel off-screen.
/// </summary>
public static class PanelPlacement
{
    /// <summary>The smallest gap kept between the panel and the edge of the work area.</summary>
    public const int EdgeMargin = 8;

    /// <summary>Identifies a screen by its work area, so each monitor keeps its own panel position.</summary>
    public static string ScreenKey(PixelRect workArea)
        => $"{workArea.Width}x{workArea.Height}@{workArea.X},{workArea.Y}";

    /// <summary>Keeps the panel fully inside the work area.</summary>
    public static PixelPoint Clamp(PixelPoint desired, PixelSize panelSize, PixelRect workArea)
    {
        var maxX = Math.Max(workArea.X + EdgeMargin, workArea.Right - panelSize.Width - EdgeMargin);
        var maxY = Math.Max(workArea.Y + EdgeMargin, workArea.Bottom - panelSize.Height - EdgeMargin);

        return new PixelPoint(
            Math.Clamp(desired.X, workArea.X + EdgeMargin, maxX),
            Math.Clamp(desired.Y, workArea.Y + EdgeMargin, maxY));
    }

    /// <summary>The default spot when nothing has been saved yet: bottom right of the work area.</summary>
    public static PixelPoint DefaultPosition(PixelSize panelSize, PixelRect workArea)
    {
        var x = workArea.Right - panelSize.Width - 24;
        var y = workArea.Bottom - panelSize.Height - 24;
        return Clamp(new PixelPoint(x, y), panelSize, workArea);
    }

    /// <summary>Returns the saved position for this screen, clamped, or the default spot.</summary>
    public static PixelPoint Resolve(
        Settings.SavedPosition? saved,
        PixelSize panelSize,
        PixelRect workArea)
    {
        if (saved is null)
        {
            return DefaultPosition(panelSize, workArea);
        }

        return Clamp(new PixelPoint(saved.X, saved.Y), panelSize, workArea);
    }
}
