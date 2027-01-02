using System.Collections.ObjectModel;
using System.Windows.Input;
using QuickKeyPress.App.Models;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;

namespace QuickKeyPress.App.ViewModels;

/// <summary>Backs the floating shortcut panel.</summary>
public sealed class FloatingPanelViewModel : ObservableObject
{
    /// <summary>The lowest panel opacity the user can pick, so the panel never becomes unreadable.</summary>
    public const double MinimumOpacity = 0.4;

    /// <summary>The highest panel opacity: a fully opaque panel.</summary>
    public const double MaximumOpacity = 1.0;

    private readonly FavouritesService? _favourites;
    private readonly IShortcutProvider _shortcutProvider;
    private List<ShortcutItemViewModel> _allItems;
    private ShortcutContext _context = ShortcutContext.General;
    private double _panelOpacity = 0.92;
    private bool _isPinned;

    public FloatingPanelViewModel(IShortcutProvider shortcutProvider, string application, string platform, FavouritesService? favourites = null)
    {
        ArgumentNullException.ThrowIfNull(shortcutProvider);

        Application = application;
        Platform = platform;
        _favourites = favourites;
        _shortcutProvider = shortcutProvider;
        _favourites?.MigrateLegacyFavourites(Enum.GetValues<ShortcutContext>()
            .SelectMany(context => _shortcutProvider.GetShortcutsFor(Application, Platform, context)));
        _allItems = BuildItems();

        Shortcuts = new ObservableCollection<ShortcutItemViewModel>();
        ApplyOrdering();

        ToggleFavouriteCommand = new RelayCommand(parameter =>
        {
            if (parameter is ShortcutItemViewModel item)
            {
                ToggleFavourite(item);
            }
        });
    }

    /// <summary>The application the listed shortcuts belong to.</summary>
    public string Application { get; }

    /// <summary>The platform the listed shortcuts apply to.</summary>
    public string Platform { get; }

    /// <summary>Which shortcuts are relevant right now: the general set, or text editing.</summary>
    public ShortcutContext Context
    {
        get => _context;
        private set
        {
            if (SetProperty(ref _context, value))
            {
                OnPropertyChanged(nameof(ContextLabel));
                OnPropertyChanged(nameof(IsTextEditing));
            }
        }
    }

    public bool IsTextEditing => Context == ShortcutContext.TextEditing;

    public string ContextLabel => Context == ShortcutContext.TextEditing
        ? $"{Application} - text field"
        : Application;

    /// <summary>Switches the list to the shortcuts for the given context.</summary>
    public void SetContext(ShortcutContext context)
    {
        if (Context == context)
        {
            return;
        }

        Context = context;
        _allItems = BuildItems();
        ApplyOrdering();
    }

    /// <summary>Builds the rows for the current context, favourites first, otherwise provider order.</summary>
    private List<ShortcutItemViewModel> BuildItems()
    {
        var items = _shortcutProvider.GetShortcutsFor(Application, Platform, Context)
            .Select(shortcut => new ShortcutItemViewModel(shortcut))
            .ToList();

        foreach (var item in items)
        {
            item.IsFavourite = _favourites?.IsFavourite(item.Shortcut.Id, item.Combination) ?? false;
        }

        return items;
    }

    /// <summary>The shortcuts in display order: favourites first, then the rest.</summary>
    public ObservableCollection<ShortcutItemViewModel> Shortcuts { get; }

    public ICommand ToggleFavouriteCommand { get; }

    /// <summary>How solid the panel is. 1.0 is fully opaque; lower values let the desktop show through.</summary>
    public double PanelOpacity
    {
        get => _panelOpacity;
        set
        {
            var clamped = Math.Clamp(value, MinimumOpacity, MaximumOpacity);
            if (SetProperty(ref _panelOpacity, clamped))
            {
                OnPropertyChanged(nameof(OpacityPercentText));
            }
        }
    }

    /// <summary>Whether the user pinned the panel at its current spot.</summary>
    public bool IsPinned
    {
        get => _isPinned;
        set
        {
            if (SetProperty(ref _isPinned, value))
            {
                OnPropertyChanged(nameof(PinLabel));
                OnPropertyChanged(nameof(PinTooltip));
            }
        }
    }

    public string PinLabel => IsPinned ? "Pinned" : "Pin here";

    public string PinTooltip => IsPinned
        ? "The panel comes back to this spot when you hold Ctrl"
        : "Remember this spot for the panel";

    public string OpacityPercentText => $"{Math.Round(PanelOpacity * 100):0}%";

    public string ShortcutCountText
        => Shortcuts.Count == 1 ? "1 shortcut" : $"{Shortcuts.Count} shortcuts";

    public bool HasShortcuts => Shortcuts.Count > 0;

    public int FavouriteCount => _allItems.Count(item => item.IsFavourite);

    public void ToggleFavourite(ShortcutItemViewModel item)
    {
        item.IsFavourite = !item.IsFavourite;
        _favourites?.SetFavourite(item.Shortcut.Id, item.Combination, item.IsFavourite);
        ApplyOrdering();
    }

    /// <summary>Favourites first, then everything else in the order the provider returned it.</summary>
    public void ApplyOrdering()
    {
        var ordered = _allItems
            .OrderByDescending(item => item.IsFavourite)
            .ToList();

        Shortcuts.Clear();
        foreach (var item in ordered)
        {
            Shortcuts.Add(item);
        }

        OnPropertyChanged(nameof(FavouriteCount));
        OnPropertyChanged(nameof(ShortcutCountText));
        OnPropertyChanged(nameof(HasShortcuts));
    }
}
