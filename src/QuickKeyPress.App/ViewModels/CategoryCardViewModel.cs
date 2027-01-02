using System.Collections.ObjectModel;

namespace QuickKeyPress.App.ViewModels;

/// <summary>A category summary shown on the Categories screen.</summary>
public sealed class CategoryCardViewModel
{
    public CategoryCardViewModel(string name, IReadOnlyList<ShortcutItemViewModel> shortcuts)
    {
        Name = name;
        ShortcutCount = shortcuts.Count;
        PreviewItems = new ObservableCollection<ShortcutItemViewModel>(shortcuts.Take(3));
    }

    public string Name { get; }

    public int ShortcutCount { get; }

    public string CountLabel => ShortcutCount == 1 ? "1 shortcut" : $"{ShortcutCount} shortcuts";

    public ObservableCollection<ShortcutItemViewModel> PreviewItems { get; }
}
