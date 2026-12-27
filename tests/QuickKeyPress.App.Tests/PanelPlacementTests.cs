using Avalonia;
using QuickKeyPress.App.Placement;
using QuickKeyPress.App.Settings;

namespace QuickKeyPress.App.Tests;

public class PanelPlacementTests
{
    private static readonly PixelRect Screen = new(0, 0, 1920, 1080);
    private static readonly PixelSize Panel = new(380, 264);

    [Fact]
    public void A_saved_position_inside_the_screen_is_used_as_is()
    {
        var position = PanelPlacement.Resolve(new SavedPosition(600, 300), Panel, Screen);

        Assert.Equal(new PixelPoint(600, 300), position);
    }

    [Fact]
    public void Without_a_saved_position_the_panel_goes_to_the_bottom_right()
    {
        var position = PanelPlacement.Resolve(null, Panel, Screen);

        Assert.Equal(new PixelPoint(1920 - 380 - 24, 1080 - 264 - 24), position);
    }

    [Fact]
    public void A_position_from_a_larger_screen_is_pulled_back_inside()
    {
        var position = PanelPlacement.Resolve(new SavedPosition(2200, 1200), Panel, Screen);

        Assert.Equal(Screen.Right - Panel.Width - PanelPlacement.EdgeMargin, position.X);
        Assert.Equal(Screen.Bottom - Panel.Height - PanelPlacement.EdgeMargin, position.Y);
    }

    [Fact]
    public void Negative_positions_are_pushed_inside_the_work_area()
    {
        var position = PanelPlacement.Clamp(new PixelPoint(-500, -300), Panel, Screen);

        Assert.Equal(Screen.X + PanelPlacement.EdgeMargin, position.X);
        Assert.Equal(Screen.Y + PanelPlacement.EdgeMargin, position.Y);
    }

    [Fact]
    public void A_work_area_offset_by_a_second_monitor_is_respected()
    {
        var secondScreen = new PixelRect(1920, 0, 1920, 1080);
        var position = PanelPlacement.Clamp(new PixelPoint(100, 100), Panel, secondScreen);

        Assert.Equal(1920 + PanelPlacement.EdgeMargin, position.X);
    }

    [Fact]
    public void A_panel_larger_than_the_work_area_still_gets_a_visible_position()
    {
        var tinyScreen = new PixelRect(0, 0, 320, 200);
        var position = PanelPlacement.Clamp(new PixelPoint(1000, 1000), Panel, tinyScreen);

        Assert.True(position.X >= tinyScreen.X);
        Assert.True(position.Y >= tinyScreen.Y);
    }

    [Fact]
    public void Each_screen_gets_its_own_key()
    {
        var first = PanelPlacement.ScreenKey(new PixelRect(0, 0, 1920, 1080));
        var second = PanelPlacement.ScreenKey(new PixelRect(1920, 0, 1920, 1080));

        Assert.NotEqual(first, second);
    }
}
