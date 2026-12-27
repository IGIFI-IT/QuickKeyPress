using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.ViewModels;

/// <summary>One shortcut row in the panel.</summary>
public sealed class ShortcutItemViewModel
{
    public ShortcutItemViewModel(Shortcut shortcut)
    {
        Shortcut = shortcut;
    }

    public Shortcut Shortcut { get; }

    public string Combination => Shortcut.Combination;

    public string Description => Shortcut.Description;

    public string Category => Shortcut.Category;

    public string Application => Shortcut.Application;

    public string Platform => Shortcut.Platform;
}
