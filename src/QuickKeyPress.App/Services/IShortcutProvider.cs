using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.Services;

/// <summary>
/// Supplies the shortcuts shown by the UI.
/// </summary>
/// <remarks>
/// The desktop application talks to shortcut data only through this interface, so the
/// prototype's temporary data can be swapped for the Core project without touching the views.
/// Once <c>src/QuickKeyPress.Core</c> exists (issue #2), a Core-backed implementation of this
/// interface is the only thing the UI needs; the expected Core entry point is
/// <c>shortcutManager.GetShortcutsFor("Google Chrome")</c>, extended with the same context.
/// </remarks>
public interface IShortcutProvider
{
    /// <summary>Returns the shortcuts for the given application and context.</summary>
    IReadOnlyList<Shortcut> GetShortcutsFor(string application, ShortcutContext context);
}
