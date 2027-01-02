using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.Services;

/// <summary>
/// Supplies the shortcuts shown by the UI.
/// </summary>
/// <remarks>
/// The app-side context stays separate from Core's application/platform query. A Core-backed
/// implementation should query Core by application and platform, then apply the context in the app.
/// </remarks>
public interface IShortcutProvider
{
    /// <summary>Returns shortcuts for an application, platform, and app-side context.</summary>
    IReadOnlyList<Shortcut> GetShortcutsFor(string application, string platform, ShortcutContext context);
}
