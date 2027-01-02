using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.Services;

/// <summary>
/// Temporary sample data for the desktop prototype (issue #17).
/// Entries with Core IDs reuse those IDs. Prototype-only entries remain without an ID until Core defines one.
/// </summary>
public sealed class SampleShortcutProvider : IShortcutProvider
{
    /// <summary>The application name the sample data is reported for.</summary>
    public const string SampleApplication = "Google Chrome";

    /// <summary>The platform used by the current sample data.</summary>
    public const string SamplePlatform = "Windows";

    private static readonly Shortcut[] GeneralShortcuts =
    [
        new("chrome.windows.copy", SampleApplication, SamplePlatform, "Editing", "Ctrl + C", "Copy"),
        new("chrome.windows.paste", SampleApplication, SamplePlatform, "Editing", "Ctrl + V", "Paste"),
        new(null, SampleApplication, SamplePlatform, "Editing", "Ctrl + Z", "Undo"),
        new(null, SampleApplication, SamplePlatform, "Editing", "Ctrl + S", "Save"),
        new("chrome.windows.new-tab", SampleApplication, SamplePlatform, "Tabs", "Ctrl + T", "Open a new tab"),
        new("chrome.windows.close-tab", SampleApplication, SamplePlatform, "Tabs", "Ctrl + W", "Close the current tab"),
        new("chrome.windows.reopen-tab", SampleApplication, SamplePlatform, "Tabs", "Ctrl + Shift + T", "Reopen the last closed tab"),
        new("chrome.windows.address-bar", SampleApplication, SamplePlatform, "Navigation", "Ctrl + L", "Focus the address bar"),
        new("chrome.windows.back", SampleApplication, SamplePlatform, "Navigation", "Alt + Left", "Go back one page"),
        new("chrome.windows.forward", SampleApplication, SamplePlatform, "Navigation", "Alt + Right", "Go forward one page"),
        new("chrome.windows.find", SampleApplication, SamplePlatform, "Pages", "Ctrl + F", "Find text on this page"),
        new("chrome.windows.print", SampleApplication, SamplePlatform, "Pages", "Ctrl + P", "Print this page")
    ];

    /// <summary>What the panel shows while a text field has focus.</summary>
    private static readonly Shortcut[] TextEditingShortcuts =
    [
        new(null, SampleApplication, SamplePlatform, "Text editing", "Ctrl + X", "Cut"),
        new("chrome.windows.copy", SampleApplication, SamplePlatform, "Text editing", "Ctrl + C", "Copy"),
        new("chrome.windows.paste", SampleApplication, SamplePlatform, "Text editing", "Ctrl + V", "Paste"),
        new(null, SampleApplication, SamplePlatform, "Text editing", "Ctrl + Z", "Undo"),
        new(null, SampleApplication, SamplePlatform, "Text editing", "Ctrl + A", "Select all"),
        new(null, SampleApplication, SamplePlatform, "Text editing", "Delete", "Delete")
    ];

    public IReadOnlyList<Shortcut> GetShortcutsFor(string application, string platform, ShortcutContext context)
    {
        if (!application.Equals(SampleApplication, StringComparison.OrdinalIgnoreCase)
            || !platform.Equals(SamplePlatform, StringComparison.OrdinalIgnoreCase))
        {
            return [];
        }

        return context == ShortcutContext.TextEditing ? TextEditingShortcuts : GeneralShortcuts;
    }
}
