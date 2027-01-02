namespace QuickKeyPress.Core;

/// <summary>
/// Keyboard-related helpers. Listening for real key presses is not implemented yet.
/// </summary>
public sealed class KeyboardManager
{
    /// <summary>The platform name, as used in the shortcut data, for the running system.</summary>
    public string CurrentPlatform =>
        OperatingSystem.IsWindows() ? "Windows" :
        OperatingSystem.IsMacOS() ? "macOS" :
        "Linux";

    /// <summary>Splits "Ctrl + Shift + T" into "Ctrl", "Shift", "T".</summary>
    public IReadOnlyList<string> SplitCombination(string combination) =>
        combination.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
}
