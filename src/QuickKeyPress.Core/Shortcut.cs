namespace QuickKeyPress.Core;

/// <summary>One keyboard shortcut. The format is documented in docs/shortcut-data-format.md.</summary>
/// <param name="Id">Stable identifier. Never changes once published; favourites are saved by it.</param>
/// <param name="Application">For example "Google Chrome".</param>
/// <param name="Platform">"Windows", "macOS" or "Linux".</param>
/// <param name="Category">For example "Tabs".</param>
/// <param name="Combination">For example "Ctrl + Shift + T".</param>
/// <param name="Description">For example "Reopen the last closed tab".</param>
public sealed record Shortcut(
    string Id,
    string Application,
    string Platform,
    string Category,
    string Combination,
    string Description);
