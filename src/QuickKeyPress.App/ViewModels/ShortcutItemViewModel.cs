using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.ViewModels;

/// <summary>One shortcut row in the panel.</summary>
public sealed class ShortcutItemViewModel : ObservableObject
{
    private bool _isFavourite;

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

    public bool IsFavourite
    {
        get => _isFavourite;
        set
        {
            if (SetProperty(ref _isFavourite, value))
            {
                OnPropertyChanged(nameof(FavouriteGlyph));
                OnPropertyChanged(nameof(FavouriteTooltip));
            }
        }
    }

    /// <summary>The star shown on the row: filled for a favourite.</summary>
    public string FavouriteGlyph => IsFavourite ? "★" : "☆";

    public string FavouriteTooltip => IsFavourite ? "Remove from favourites" : "Mark as favourite";
}
