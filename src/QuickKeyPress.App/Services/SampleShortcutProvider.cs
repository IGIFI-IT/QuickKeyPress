using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.Services;

/// <summary>
/// Temporary sample data for the desktop prototype (issue #17).
/// These entries stand in for Core data and stay behind IShortcutProvider so the screens do not own the data source.
/// </summary>
public sealed class SampleShortcutProvider : IShortcutProvider
{
    /// <summary>The application name the sample data is reported for.</summary>
    public const string SampleApplication = "Google Chrome";

    private static readonly Shortcut[] GeneralShortcuts =
    [
        new(SampleApplication, "Windows", "Editing", "Ctrl + C", "Copy"),
        new(SampleApplication, "Windows", "Editing", "Ctrl + V", "Paste"),
        new(SampleApplication, "Windows", "Editing", "Ctrl + Z", "Undo"),
        new(SampleApplication, "Windows", "Editing", "Ctrl + S", "Save"),
        new(SampleApplication, "Windows", "Tabs", "Ctrl + T", "Open a new tab"),
        new(SampleApplication, "Windows", "Tabs", "Ctrl + W", "Close the current tab"),
        new(SampleApplication, "Windows", "Tabs", "Ctrl + Shift + T", "Reopen the last closed tab"),
        new(SampleApplication, "Windows", "Navigation", "Ctrl + L", "Focus the address bar"),
        new(SampleApplication, "Windows", "Navigation", "Alt + Left", "Go back one page"),
        new(SampleApplication, "Windows", "Navigation", "Alt + Right", "Go forward one page"),
        new(SampleApplication, "Windows", "Pages", "Ctrl + F", "Find text on this page"),
        new(SampleApplication, "Windows", "Pages", "Ctrl + P", "Print this page")
    ];

    /// <summary>What the panel shows while a text field has focus.</summary>
    private static readonly Shortcut[] TextEditingShortcuts =
    [
        new(SampleApplication, "Windows", "Text editing", "Ctrl + X", "Cut"),
        new(SampleApplication, "Windows", "Text editing", "Ctrl + C", "Copy"),
        new(SampleApplication, "Windows", "Text editing", "Ctrl + V", "Paste"),
        new(SampleApplication, "Windows", "Text editing", "Ctrl + Z", "Undo"),
        new(SampleApplication, "Windows", "Text editing", "Ctrl + A", "Select all"),
        new(SampleApplication, "Windows", "Text editing", "Delete", "Delete")
    ];

    public IReadOnlyList<Shortcut> GetShortcutsFor(string application, ShortcutContext context)
        => context == ShortcutContext.TextEditing ? TextEditingShortcuts : GeneralShortcuts;
}
