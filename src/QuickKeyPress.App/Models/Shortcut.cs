namespace QuickKeyPress.App.Models;

/// <summary>
/// A single keyboard shortcut entry.
/// The fields mirror the data format agreed for the Core project (issue #3):
/// application, platform, category, combination and description.
/// </summary>
/// <param name="Application">The application the shortcut belongs to, for example "Google Chrome".</param>
/// <param name="Platform">The operating system the shortcut applies to, for example "Windows".</param>
/// <param name="Category">The feature area, for example "Editing".</param>
/// <param name="Combination">The key combination, for example "Ctrl + C".</param>
/// <param name="Description">What the shortcut does, for example "Copy".</param>
public sealed record Shortcut(
    string Application,
    string Platform,
    string Category,
    string Combination,
    string Description);
