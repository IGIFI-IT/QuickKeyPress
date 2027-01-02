namespace QuickKeyPress.App.Models;

/// <summary>
/// A keyboard shortcut shown by the desktop app.
/// </summary>
/// <param name="Id">Core's stable ID when the shortcut exists in Core; null for prototype-only shortcuts Core does not define yet.</param>
/// <param name="Application">The application the shortcut belongs to, for example "Google Chrome".</param>
/// <param name="Platform">The operating system the shortcut applies to, for example "Windows".</param>
/// <param name="Category">The feature area, for example "Editing".</param>
/// <param name="Combination">The key combination, for example "Ctrl + C".</param>
/// <param name="Description">What the shortcut does, for example "Copy".</param>
public sealed record Shortcut(
    string? Id,
    string Application,
    string Platform,
    string Category,
    string Combination,
    string Description);
