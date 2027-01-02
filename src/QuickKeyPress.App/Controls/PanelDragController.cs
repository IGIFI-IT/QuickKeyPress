using Avalonia;

namespace QuickKeyPress.App.Controls;

/// <summary>
/// Moves a window while the user drags a part of it (the panel header).
/// </summary>
/// <remarks>
/// The controller works in window-local pointer coordinates and applies each pointer delta to the
/// window position. When the window moves, the pointer's local coordinate shifts by the same
/// amount, so the reference point is carried forward by the distance the window actually moved.
/// This keeps the panel following the pointer without feedback, and it is testable without a
/// real window because the position getter and setter are injected.
/// </remarks>
public sealed class PanelDragController
{
    private readonly Func<PixelPoint> _getWindowPosition;
    private readonly Action<PixelPoint> _setWindowPosition;
    private Point _lastPointerPosition;
    private double _pendingX;
    private double _pendingY;

    public PanelDragController(Func<PixelPoint> getWindowPosition, Action<PixelPoint> setWindowPosition)
    {
        _getWindowPosition = getWindowPosition ?? throw new ArgumentNullException(nameof(getWindowPosition));
        _setWindowPosition = setWindowPosition ?? throw new ArgumentNullException(nameof(setWindowPosition));
    }

    public bool IsDragging { get; private set; }

    /// <summary>Starts a drag at the given pointer position, in window coordinates.</summary>
    public void Start(Point pointerPosition)
    {
        _lastPointerPosition = pointerPosition;
        _pendingX = 0;
        _pendingY = 0;
        IsDragging = true;
    }

    /// <summary>Moves the window by the distance the pointer travelled since the last update.</summary>
    public void Move(Point pointerPosition)
    {
        if (!IsDragging)
        {
            return;
        }

        _pendingX += pointerPosition.X - _lastPointerPosition.X;
        _pendingY += pointerPosition.Y - _lastPointerPosition.Y;

        var wholeX = (int)Math.Truncate(_pendingX);
        var wholeY = (int)Math.Truncate(_pendingY);
        if (wholeX == 0 && wholeY == 0)
        {
            // No window movement, so the pointer keeps its local coordinate.
            _lastPointerPosition = pointerPosition;
            return;
        }

        _pendingX -= wholeX;
        _pendingY -= wholeY;

        var position = _getWindowPosition();
        _setWindowPosition(new PixelPoint(position.X + wholeX, position.Y + wholeY));

        // The window moved, so the same screen point now sits wholeX/wholeY closer to the origin.
        _lastPointerPosition = new Point(pointerPosition.X - wholeX, pointerPosition.Y - wholeY);
    }

    /// <summary>Ends the drag.</summary>
    public void End()
    {
        IsDragging = false;
        _pendingX = 0;
        _pendingY = 0;
    }
}
