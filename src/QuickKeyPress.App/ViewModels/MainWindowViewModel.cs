using System.Collections.ObjectModel;
using System.Windows.Input;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;

namespace QuickKeyPress.App.ViewModels;

/// <summary>Backs the main application window and its five prototype sections.</summary>
public sealed class MainWindowViewModel : ObservableObject
{
    private readonly SettingsStore _store;
    private readonly AppSettings _settings;
    private readonly List<ShortcutItemViewModel> _shortcuts;
    private string _section = "Home";
    private string _searchQuery = string.Empty;
    private string? _categoryFilter;

    public MainWindowViewModel(AppServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        Services = services;
        _store = services.Store;
        _settings = services.Settings;

        Panel = new FloatingPanelViewModel(services.Shortcuts, SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform, services.Favourites);
        _shortcuts = Panel.Shortcuts.ToList();
        services.Favourites.Changed += OnFavouritesChanged;

        Preview = new ObservableCollection<ShortcutItemViewModel>();
        TopShortcuts = new ObservableCollection<ShortcutItemViewModel>();
        SearchResults = new ObservableCollection<ShortcutItemViewModel>();
        FavouriteShortcuts = new ObservableCollection<ShortcutItemViewModel>();
        Categories = new ObservableCollection<CategoryCardViewModel>();

        NavigateCommand = new RelayCommand(parameter => NavigateTo(parameter as string ?? "Home"));
        ToggleFavouriteCommand = new RelayCommand(parameter =>
        {
            if (parameter is ShortcutItemViewModel item)
            {
                Panel.ToggleFavourite(item);
                RefreshCollections();
            }
        });
        OpenCategoryCommand = new RelayCommand(parameter =>
        {
            if (parameter is CategoryCardViewModel category)
            {
                _categoryFilter = category.Name;
                SearchQuery = string.Empty;
                OnPropertyChanged(nameof(IsCategoryFiltered));
                OnPropertyChanged(nameof(SearchScopeText));
                RefreshSearchResults();
                NavigateTo("Search");
            }
        });
        ClearCategoryFilterCommand = new RelayCommand(_ =>
        {
            _categoryFilter = null;
            OnPropertyChanged(nameof(IsCategoryFiltered));
            OnPropertyChanged(nameof(SearchScopeText));
            RefreshCollections();
        });
        BrowseShortcutsCommand = new RelayCommand(_ =>
        {
            _categoryFilter = null;
            SearchQuery = string.Empty;
            OnPropertyChanged(nameof(IsCategoryFiltered));
            OnPropertyChanged(nameof(SearchScopeText));
            RefreshSearchResults();
            NavigateTo("Search");
        });

        RefreshCollections();
    }

    public AppServices Services { get; }

    public FloatingPanelViewModel Panel { get; }

    public ObservableCollection<ShortcutItemViewModel> Preview { get; }

    public ObservableCollection<ShortcutItemViewModel> TopShortcuts { get; }

    public ObservableCollection<ShortcutItemViewModel> SearchResults { get; }

    public ObservableCollection<ShortcutItemViewModel> FavouriteShortcuts { get; }

    public ObservableCollection<CategoryCardViewModel> Categories { get; }

    public ICommand NavigateCommand { get; }

    public ICommand ToggleFavouriteCommand { get; }

    public ICommand OpenCategoryCommand { get; }

    public ICommand ClearCategoryFilterCommand { get; }

    public ICommand BrowseShortcutsCommand { get; }

    public string Application => Panel.Application;

    public string Platform => _shortcuts.FirstOrDefault()?.Platform ?? "Desktop";

    public int ShortcutCount => _shortcuts.Count;

    public int FavouriteCount => _shortcuts.Count(item => item.IsFavourite);

    public int CategoryCount => _shortcuts.Select(item => item.Category).Distinct(StringComparer.OrdinalIgnoreCase).Count();

    public string ShortcutCountText => ShortcutCount == 1 ? "1 shortcut" : $"{ShortcutCount} shortcuts";

    public string FavouriteCountText => FavouriteCount == 1 ? "1 favourite" : $"{FavouriteCount} favourites";

    public string CategoryCountText => CategoryCount == 1 ? "1 category" : $"{CategoryCount} categories";

    public string DataSourceNote =>
        "Shortcuts are temporary sample data supplied through IShortcutProvider. The UI stays separate from the future Core data source.";

    public bool HasSearchResults => SearchResults.Count > 0;

    public bool ShowEmptySearchResults => !HasSearchResults;

    public bool HasFavourites => FavouriteShortcuts.Count > 0;

    public bool ShowEmptyFavourites => !HasFavourites;

    public bool IsCategoryFiltered => _categoryFilter is not null;

    public string SearchResultCountText => SearchResults.Count == 1 ? "1 result" : $"{SearchResults.Count} results";

    public string EmptySearchText => string.IsNullOrWhiteSpace(SearchQuery)
        ? "No shortcuts match this category yet."
        : $"No shortcuts found for \"{SearchQuery.Trim()}\".";

    public string SearchScopeText => _categoryFilter is null
        ? "All sample shortcuts"
        : $"Category: {_categoryFilter}";

    public string PageTitle => _section switch
    {
        "Search" => "Search shortcuts",
        "Favorites" => "Your favorites",
        "Categories" => "Shortcut categories",
        "Settings" => "Settings",
        _ => "Good shortcuts, close at hand"
    };

    public string PageSubtitle => _section switch
    {
        "Search" => "Find the key combination you need.",
        "Favorites" => "The shortcuts you marked with a star.",
        "Categories" => "Browse sample shortcuts by what you want to do.",
        "Settings" => "Tune the prototype to the way you work.",
        _ => "A small home for the shortcuts you use every day."
    };

    public bool IsHome => _section == "Home";

    public bool IsSearch => _section == "Search";

    public bool IsFavorites => _section == "Favorites";

    public bool IsCategories => _section == "Categories";

    public bool IsSettings => _section == "Settings";

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value ?? string.Empty))
            {
                OnPropertyChanged(nameof(EmptySearchText));
                RefreshSearchResults();
            }
        }
    }

    /// <summary>Whether holding Ctrl shows the panel. Saved as soon as it changes.</summary>
    public bool ShowPanelWhileCtrlHeld
    {
        get => _settings.ShowPanelWhileCtrlHeld;
        set
        {
            if (_settings.ShowPanelWhileCtrlHeld == value)
            {
                return;
            }

            _settings.ShowPanelWhileCtrlHeld = value;
            _store.Save(_settings);
            OnPropertyChanged();
            OnPropertyChanged(nameof(HoldKeyStatus));
        }
    }

    public bool HoldKeySupported => Services.HoldKeyWatcher.IsSupported;

    public string HoldKeyStatus => !HoldKeySupported
        ? "Holding Ctrl is not available on this platform yet."
        : ShowPanelWhileCtrlHeld
            ? "Hold Ctrl in any application to show the panel at its pinned spot; release Ctrl to hide it."
            : "Turned off. You can still open the panel from the button above.";

    public void NavigateTo(string section)
    {
        var resolved = section is "Home" or "Search" or "Favorites" or "Categories" or "Settings"
            ? section
            : "Home";

        if (_section == resolved)
        {
            return;
        }

        _section = resolved;
        OnPropertyChanged(nameof(IsHome));
        OnPropertyChanged(nameof(IsSearch));
        OnPropertyChanged(nameof(IsFavorites));
        OnPropertyChanged(nameof(IsCategories));
        OnPropertyChanged(nameof(IsSettings));
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(PageSubtitle));
    }

    private void OnFavouritesChanged(object? sender, EventArgs e)
    {
        foreach (var item in _shortcuts)
        {
            item.IsFavourite = Services.Favourites.IsFavourite(item.Shortcut.Id, item.Combination);
        }

        RefreshCollections();
    }

    private void RefreshCollections()
    {
        Replace(Preview, _shortcuts);
        Replace(TopShortcuts, _shortcuts
            .OrderByDescending(item => item.IsFavourite)
            .Take(4));
        Replace(FavouriteShortcuts, _shortcuts
            .Where(item => item.IsFavourite)
            .OrderBy(item => item.Category, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Combination, StringComparer.OrdinalIgnoreCase));
        OnPropertyChanged(nameof(HasFavourites));
        OnPropertyChanged(nameof(ShowEmptyFavourites));

        var cards = _shortcuts
            .GroupBy(item => item.Category, StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => new CategoryCardViewModel(group.Key, group.ToList()));
        Replace(Categories, cards);

        RefreshSearchResults();
        OnPropertyChanged(nameof(ShortcutCount));
        OnPropertyChanged(nameof(FavouriteCount));
        OnPropertyChanged(nameof(CategoryCount));
        OnPropertyChanged(nameof(ShortcutCountText));
        OnPropertyChanged(nameof(FavouriteCountText));
        OnPropertyChanged(nameof(CategoryCountText));
        OnPropertyChanged(nameof(Platform));
    }

    private void RefreshSearchResults()
    {
        var query = SearchQuery.Trim();
        var results = _shortcuts.Where(item =>
                (_categoryFilter is null || string.Equals(item.Category, _categoryFilter, StringComparison.OrdinalIgnoreCase)) &&
                (query.Length == 0 || Contains(item.Combination, query) || Contains(item.Description, query) || Contains(item.Category, query) || Contains(item.Application, query)))
            .OrderByDescending(item => item.IsFavourite)
            .ThenBy(item => item.Category, StringComparer.OrdinalIgnoreCase)
            .ToList();

        Replace(SearchResults, results);
        OnPropertyChanged(nameof(HasSearchResults));
        OnPropertyChanged(nameof(ShowEmptySearchResults));
        OnPropertyChanged(nameof(SearchResultCountText));
    }

    private static bool Contains(string value, string query)
        => value.Contains(query, StringComparison.OrdinalIgnoreCase);

    private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (var item in items)
        {
            target.Add(item);
        }
    }
}
