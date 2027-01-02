using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using QuickKeyPress.App.Controls;

namespace QuickKeyPress.App.Views;

/// <summary>
/// The floating shortcut panel: a borderless, always-on-top window that can be dragged by its
/// header and whose transparency is controlled by the slider in its footer.
/// </summary>
public partial class FloatingPanelWindow : Window
{
    private const int ScreenMargin = 24;

    private readonly PanelDragController _dragController;

    public FloatingPanelWindow()
    {
        InitializeComponent();

        _dragController = new PanelDragController(() => Position, position => Position = position);

        DragHandle.PointerPressed += OnDragHandlePointerPressed;
        DragHandle.PointerMoved += OnDragHandlePointerMoved;
        DragHandle.PointerReleased += OnDragHandlePointerReleased;
        DragHandle.PointerCaptureLost += (_, _) => _dragController.End();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        // Wait for the first layout pass so the panel's height is known before placing it.
        Dispatcher.UIThread.Post(MoveToDefaultPosition, DispatcherPriority.Loaded);
    }

    private void MoveToDefaultPosition()
    {
        var screen = Screens.Primary ?? Screens.All.FirstOrDefault();
        if (screen is null)
        {
            return;
        }

        var area = screen.WorkingArea;
        var scaling = screen.Scaling <= 0 ? 1.0 : screen.Scaling;
        var widthPixels = (int)Math.Round(Width * scaling);
        var heightPixels = (int)Math.Round((Bounds.Height > 0 ? Bounds.Height : 320) * scaling);

        Position = new PixelPoint(
            Math.Max(area.X, area.Right - widthPixels - ScreenMargin),
            Math.Max(area.Y, area.Bottom - heightPixels - ScreenMargin));
    }

    private void OnDragHandlePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _dragController.Start(e.GetPosition(this));
        e.Pointer.Capture(DragHandle);
        e.Handled = true;
    }

    private void OnDragHandlePointerMoved(object? sender, PointerEventArgs e)
        => _dragController.Move(e.GetPosition(this));

    private void OnDragHandlePointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _dragController.End();
        e.Pointer.Capture(null);
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
