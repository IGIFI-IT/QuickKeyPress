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

    private static readonly Shortcut[] SampleShortcuts =
    [
        new(SampleApplication, "Windows", "Editing", "Ctrl + C", "Copy"),
        new(SampleApplication, "Windows", "Editing", "Ctrl + V", "Paste"),
        new(SampleApplication, "Windows", "Editing", "Ctrl + Z", "Undo"),
        new(SampleApplication, "Windows", "Editing", "Ctrl + S", "Save")
    ];

    public IReadOnlyList<Shortcut> GetShortcutsFor(string application)
        => SampleShortcuts;
}
