namespace QuickKeyPress.App.Models;

/// <summary>What the user is doing, which decides which shortcuts are useful.</summary>
public enum ShortcutContext
{
    /// <summary>Normal shortcuts for the application.</summary>
    General,

    /// <summary>A text field has focus, so text-editing shortcuts are the useful ones.</summary>
    TextEditing
}
