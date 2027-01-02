using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using QuickKeyPress.App.Controls;
using QuickKeyPress.App.Placement;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Views;

/// <summary>
/// The floating shortcut panel: a borderless, always-on-top window that can be dragged by its
/// header, whose transparency is controlled by the slider in its footer, and whose position is
/// remembered per screen.
/// </summary>
public partial class FloatingPanelWindow : Window
{
    private readonly PanelDragController _dragController;
    private PanelPlacementCoordinator? _placement;

    public FloatingPanelWindow()
    {
        InitializeComponent();

        _dragController = new PanelDragController(() => Position, position => Position = position);

        DragHandle.PointerPressed += OnDragHandlePointerPressed;
        DragHandle.PointerMoved += OnDragHandlePointerMoved;
        DragHandle.PointerReleased += OnDragHandlePointerReleased;
        DragHandle.PointerCaptureLost += (_, _) => EndDrag();
    }

    /// <summary>
    /// Where the panel's position is remembered. Defaults to the application-wide coordinator;
    /// tests set it directly.
    /// </summary>
    public PanelPlacementCoordinator? PlacementCoordinator
    {
        get => _placement ??= App.Services?.Placement;
        set => _placement = value;
    }

    private PanelPlacementCoordinator? Placement => PlacementCoordinator;

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        // Wait for the first layout pass so the panel's size is known before placing it.
        Dispatcher.UIThread.Post(RestorePosition, DispatcherPriority.Loaded);
    }

    private void RestorePosition()
    {
        var placement = Placement;
        if (placement is null)
        {
            return;
        }

        placement.RestorePosition(this);
        if (DataContext is FloatingPanelViewModel viewModel)
        {
            viewModel.IsPinned = placement.IsPinned;
        }
    }

    private void EndDrag()
    {
        var wasDragging = _dragController.IsDragging;
        _dragController.End();

        if (wasDragging)
        {
            Placement?.SavePosition(this);
        }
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
        EndDrag();
        e.Pointer.Capture(null);
    }

    private void OnPinClick(object? sender, RoutedEventArgs e)
    {
        var placement = Placement;
        if (placement is null)
        {
            return;
        }

        var isPinned = placement.TogglePin(this);
        if (DataContext is FloatingPanelViewModel viewModel)
        {
            viewModel.IsPinned = isPinned;
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
