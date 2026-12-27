using QuickKeyPress.App.Hotkeys;

namespace QuickKeyPress.App.Tests;

public class HoldKeyStateMachineTests
{
    [Fact]
    public void Pressing_ctrl_shows_the_panel_and_releasing_hides_it()
    {
        var machine = new HoldKeyStateMachine();

        Assert.Equal(HoldKeyAction.ShowPanel, machine.OnCtrlState(true));
        Assert.True(machine.IsPanelShownByHold);

        Assert.Equal(HoldKeyAction.HidePanel, machine.OnCtrlState(false));
        Assert.False(machine.IsPanelShownByHold);
    }

    [Fact]
    public void Auto_repeat_while_holding_does_nothing()
    {
        var machine = new HoldKeyStateMachine();
        machine.OnCtrlState(true);

        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HoldKeyAction.None, machine.OnCtrlState(true));
        }

        Assert.Equal(HoldKeyAction.HidePanel, machine.OnCtrlState(false));
    }

    [Fact]
    public void A_release_without_a_press_does_nothing()
    {
        var machine = new HoldKeyStateMachine();

        Assert.Equal(HoldKeyAction.None, machine.OnCtrlState(false));
    }

    [Fact]
    public void Holding_ctrl_over_our_own_window_does_not_show_the_panel()
    {
        var machine = new HoldKeyStateMachine(() => true);

        Assert.Equal(HoldKeyAction.None, machine.OnCtrlState(true));
        Assert.True(machine.IsHeld);
        Assert.False(machine.IsPanelShownByHold);
        Assert.Equal(HoldKeyAction.None, machine.OnCtrlState(false));
    }

    [Fact]
    public void The_next_hold_after_our_own_window_is_gone_shows_the_panel()
    {
        var ownWindowActive = true;
        var machine = new HoldKeyStateMachine(() => ownWindowActive);

        machine.OnCtrlState(true);
        machine.OnCtrlState(false);

        ownWindowActive = false;

        Assert.Equal(HoldKeyAction.ShowPanel, machine.OnCtrlState(true));
    }

    [Fact]
    public void Turning_the_feature_off_hides_a_panel_shown_by_the_hold()
    {
        var machine = new HoldKeyStateMachine();
        machine.OnCtrlState(true);

        Assert.Equal(HoldKeyAction.HidePanel, machine.Reset());
        Assert.False(machine.IsHeld);
    }

    [Fact]
    public void Resetting_when_nothing_is_shown_does_nothing()
    {
        var machine = new HoldKeyStateMachine();

        Assert.Equal(HoldKeyAction.None, machine.Reset());
    }
}
