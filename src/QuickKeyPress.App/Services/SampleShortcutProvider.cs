using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.Services;

/// <summary>
/// Temporary sample data for the prototype (issue #5).
/// These entries are hard-coded stand-ins until the Core project provides real shortcut data.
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
        new(SampleApplication, "Windows", "Editing", "Ctrl + S", "Save")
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
