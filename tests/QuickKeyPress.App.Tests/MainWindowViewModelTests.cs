using QuickKeyPress.App.Hotkeys;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Tests;

public sealed class MainWindowViewModelTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "qkp-main-vm-" + Guid.NewGuid().ToString("N"));
    private readonly SettingsStore _store;
    private readonly MainWindowViewModel _viewModel;

    public MainWindowViewModelTests()
    {
        Directory.CreateDirectory(_directory);
        _store = new SettingsStore(Path.Combine(_directory, "settings.json"));
        var settings = _store.Load();
        _viewModel = new MainWindowViewModel(new AppServices(
            new SampleShortcutProvider(), _store, settings, new NullHoldKeyWatcher()));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Starts_on_home_with_all_five_sections_available()
    {
        Assert.True(_viewModel.IsHome);
        Assert.Equal("Good shortcuts, close at hand", _viewModel.PageTitle);
        Assert.Equal(12, _viewModel.ShortcutCount);
        Assert.Equal(4, _viewModel.CategoryCount);
        Assert.Equal(12, _viewModel.SearchResults.Count);
        Assert.Equal(["Editing", "Navigation", "Pages", "Tabs"], _viewModel.Categories.Select(category => category.Name));
    }

    [Fact]
    public void Navigation_updates_the_selected_page()
    {
        _viewModel.NavigateTo("Settings");

        Assert.True(_viewModel.IsSettings);
        Assert.False(_viewModel.IsHome);
        Assert.Equal("Settings", _viewModel.PageTitle);

        _viewModel.NavigateCommand.Execute("Favorites");

        Assert.True(_viewModel.IsFavorites);
        Assert.False(_viewModel.IsSettings);
    }

    [Fact]
    public void Search_matches_keys_descriptions_categories_and_applications()
    {
        _viewModel.NavigateTo("Search");

        _viewModel.SearchQuery = "ctrl + t";
        Assert.Equal("Open a new tab", Assert.Single(_viewModel.SearchResults).Description);

        _viewModel.SearchQuery = "navigation";
        Assert.Equal(3, _viewModel.SearchResults.Count);

        _viewModel.SearchQuery = "chrome";
        Assert.Equal(12, _viewModel.SearchResults.Count);

        _viewModel.SearchQuery = "does not exist";
        Assert.True(_viewModel.ShowEmptySearchResults);
        Assert.Equal("No shortcuts found for \"does not exist\".", _viewModel.EmptySearchText);
    }

    [Fact]
    public void Category_cards_open_search_scoped_to_that_category()
    {
        var tabs = _viewModel.Categories.Single(category => category.Name == "Tabs");

        _viewModel.OpenCategoryCommand.Execute(tabs);

        Assert.True(_viewModel.IsSearch);
        Assert.True(_viewModel.IsCategoryFiltered);
        Assert.Equal("Category: Tabs", _viewModel.SearchScopeText);
        Assert.Equal(3, _viewModel.SearchResults.Count);
        Assert.All(_viewModel.SearchResults, item => Assert.Equal("Tabs", item.Category));

        _viewModel.ClearCategoryFilterCommand.Execute(null);
        Assert.False(_viewModel.IsCategoryFiltered);
        Assert.Equal(12, _viewModel.SearchResults.Count);
    }

    [Fact]
    public void Favorite_actions_update_the_favorites_screen_and_counts()
    {
        var item = _viewModel.SearchResults.Single(shortcut => shortcut.Combination == "Ctrl + S");

        _viewModel.ToggleFavouriteCommand.Execute(item);

        Assert.True(item.IsFavourite);
        Assert.Equal(1, _viewModel.FavouriteCount);
        Assert.Same(item, Assert.Single(_viewModel.FavouriteShortcuts));
        Assert.True(_viewModel.HasFavourites);

        _viewModel.NavigateTo("Favorites");
        _viewModel.ToggleFavouriteCommand.Execute(item);
        Assert.True(_viewModel.ShowEmptyFavourites);
    }
}
