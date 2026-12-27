using Avalonia;
using QuickKeyPress.App.Controls;

namespace QuickKeyPress.App.Tests;

public class PanelDragControllerTests
{
    /// <summary>
    /// Drives the controller the way a real window does: the pointer moves in screen space and its
    /// window-local coordinate is whatever the current window position leaves.
    /// </summary>
    private sealed class DragHarness
    {
        public PixelPoint Position { get; set; }

        public PanelDragController Controller { get; }

        public DragHarness(PixelPoint start)
        {
            Position = start;
            Controller = new PanelDragController(() => Position, updated => Position = updated);
        }

        public void PressAtScreen(Point screenPoint) => Controller.Start(ToLocal(screenPoint));

        public void MoveToScreen(Point screenPoint) => Controller.Move(ToLocal(screenPoint));

        private Point ToLocal(Point screenPoint)
            => new(screenPoint.X - Position.X, screenPoint.Y - Position.Y);
    }

    [Fact]
    public void Dragging_moves_the_window_by_the_pointer_distance()
    {
        var harness = new DragHarness(new PixelPoint(0, 0));

        harness.PressAtScreen(new Point(100, 100));
        harness.MoveToScreen(new Point(130, 125));

        Assert.Equal(new PixelPoint(30, 25), harness.Position);
    }

    [Fact]
    public void The_window_keeps_following_the_pointer_after_it_moves()
    {
        var harness = new DragHarness(new PixelPoint(0, 0));

        harness.PressAtScreen(new Point(100, 100));
        harness.MoveToScreen(new Point(110, 100));
        harness.MoveToScreen(new Point(110, 100)); // same screen point, no further movement
        harness.MoveToScreen(new Point(130, 100));
        harness.MoveToScreen(new Point(120, 100)); // pointer moves back

        Assert.Equal(new PixelPoint(20, 0), harness.Position);
    }

    [Fact]
    public void Sub_pixel_moves_accumulate_instead_of_being_lost()
    {
        var harness = new DragHarness(new PixelPoint(0, 0));

        harness.PressAtScreen(new Point(0, 0));
        for (var step = 1; step <= 10; step++)
        {
            harness.MoveToScreen(new Point(step * 0.4, 0));
        }

        Assert.Equal(new PixelPoint(4, 0), harness.Position);
    }

    [Fact]
    public void Moving_before_the_drag_starts_does_nothing()
    {
        var harness = new DragHarness(new PixelPoint(10, 10));

        harness.MoveToScreen(new Point(200, 200));

        Assert.Equal(new PixelPoint(10, 10), harness.Position);
        Assert.False(harness.Controller.IsDragging);
    }

    [Fact]
    public void Ending_the_drag_stops_further_movement()
    {
        var harness = new DragHarness(new PixelPoint(10, 10));

        harness.PressAtScreen(new Point(10, 10));
        harness.Controller.End();
        harness.MoveToScreen(new Point(60, 60));

        Assert.Equal(new PixelPoint(10, 10), harness.Position);
    }
}
