namespace QuickKeyPress.App.Hotkeys;

/// <summary>What the panel should do after a Ctrl state change.</summary>
public enum HoldKeyAction
{
    None,
    ShowPanel,
    HidePanel
}

/// <summary>
/// Turns raw Ctrl key state into show/hide actions: one show when Ctrl goes down, one hide when it
/// comes back up, and nothing for the auto-repeat events a held key keeps producing.
/// </summary>
public sealed class HoldKeyStateMachine
{
    private readonly Func<bool> _isOwnWindowActive;

    public HoldKeyStateMachine(Func<bool>? isOwnWindowActive = null)
    {
        _isOwnWindowActive = isOwnWindowActive ?? (() => false);
    }

    /// <summary>True while Ctrl is held and the panel was shown by the hold.</summary>
    public bool IsHeld { get; private set; }

    /// <summary>True when the panel is showing because Ctrl is held.</summary>
    public bool IsPanelShownByHold { get; private set; }

    public HoldKeyAction OnCtrlState(bool isCtrlDown)
    {
        if (isCtrlDown)
        {
            if (IsHeld)
            {
                // Auto-repeat while the key stays down.
                return HoldKeyAction.None;
            }

            IsHeld = true;

            // The panel would be pointless over our own window, and it must never take focus.
            if (_isOwnWindowActive())
            {
                return HoldKeyAction.None;
            }

            IsPanelShownByHold = true;
            return HoldKeyAction.ShowPanel;
        }

        if (!IsHeld)
        {
            return HoldKeyAction.None;
        }

        IsHeld = false;
        if (!IsPanelShownByHold)
        {
            return HoldKeyAction.None;
        }

        IsPanelShownByHold = false;
        return HoldKeyAction.HidePanel;
    }

    /// <summary>Forgets any held state, for example when the feature is switched off.</summary>
    public HoldKeyAction Reset()
    {
        var wasShown = IsPanelShownByHold;
        IsHeld = false;
        IsPanelShownByHold = false;
        return wasShown ? HoldKeyAction.HidePanel : HoldKeyAction.None;
    }
}
