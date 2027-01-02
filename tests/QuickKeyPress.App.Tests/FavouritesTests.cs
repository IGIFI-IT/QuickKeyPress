using QuickKeyPress.App.Models;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Tests;

public class FavouritesTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "qkp-fav-" + Guid.NewGuid().ToString("N"));
    private readonly SettingsStore _store;

    public FavouritesTests()
    {
        Directory.CreateDirectory(_directory);
        _store = new SettingsStore(Path.Combine(_directory, "settings.json"));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private FloatingPanelViewModel CreateViewModel(out FavouritesService favourites)
    {
        var settings = _store.Load();
        favourites = new FavouritesService(_store, settings);
        return new FloatingPanelViewModel(new SampleShortcutProvider(), SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform, favourites);
    }

    [Fact]
    public void Shortcuts_start_in_the_provider_order()
    {
        var viewModel = CreateViewModel(out _);

        Assert.Equal(12, viewModel.Shortcuts.Count);
        Assert.Equal(
            ["Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + S"],
            viewModel.Shortcuts.Take(4).Select(shortcut => shortcut.Combination));
    }

    [Fact]
    public void A_favourite_moves_to_the_top()
    {
        var viewModel = CreateViewModel(out _);
        var save = viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + S");

        viewModel.ToggleFavourite(save);

        Assert.True(save.IsFavourite);
        Assert.Equal("Ctrl + S", viewModel.Shortcuts[0].Combination);
        Assert.Equal(1, viewModel.FavouriteCount);
        Assert.Equal("★", save.FavouriteGlyph);
    }

    [Fact]
    public void Several_favourites_keep_their_relative_order()
    {
        var viewModel = CreateViewModel(out _);

        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + Z"));
        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + C"));

        Assert.Equal(
            ["Ctrl + C", "Ctrl + Z", "Ctrl + V", "Ctrl + S"],
            viewModel.Shortcuts.Take(4).Select(shortcut => shortcut.Combination));
    }

    [Fact]
    public void Removing_a_favourite_puts_it_back_in_order()
    {
        var viewModel = CreateViewModel(out _);
        var copy = viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + C");

        viewModel.ToggleFavourite(copy);
        viewModel.ToggleFavourite(copy);

        Assert.False(copy.IsFavourite);
        Assert.Equal(
            ["Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + S"],
            viewModel.Shortcuts.Take(4).Select(shortcut => shortcut.Combination));
    }

    [Fact]
    public void Favourites_are_remembered_for_the_next_start()
    {
        var viewModel = CreateViewModel(out _);
        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + V"));

        var restarted = CreateViewModel(out _);

        Assert.Equal("Ctrl + V", restarted.Shortcuts[0].Combination);
        Assert.True(restarted.Shortcuts[0].IsFavourite);
    }

    [Fact]
    public void Core_shortcut_favourites_are_saved_by_id()
    {
        var viewModel = CreateViewModel(out _);
        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + V"));

        var loaded = _store.Load();

        Assert.Contains("chrome.windows.paste", loaded.FavouriteShortcutIds);
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Tests;

public class FavouritesTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "qkp-fav-" + Guid.NewGuid().ToString("N"));
    private readonly SettingsStore _store;

    public FavouritesTests()
    {
        Directory.CreateDirectory(_directory);
        _store = new SettingsStore(Path.Combine(_directory, "settings.json"));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private FloatingPanelViewModel CreateViewModel(out FavouritesService favourites)
    {
        var settings = _store.Load();
        favourites = new FavouritesService(_store, settings);
        return new FloatingPanelViewModel(new SampleShortcutProvider(), SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform, favourites);
    }

    [Fact]
    public void Shortcuts_start_in_the_provider_order()
    {
        var viewModel = CreateViewModel(out _);

        Assert.Equal(12, viewModel.Shortcuts.Count);
        Assert.Equal(
            ["Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + S"],
            viewModel.Shortcuts.Take(4).Select(shortcut => shortcut.Combination));
    }

    [Fact]
    public void A_favourite_moves_to_the_top()
    {
        var viewModel = CreateViewModel(out _);
        var save = viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + S");

        viewModel.ToggleFavourite(save);

        Assert.True(save.IsFavourite);
        Assert.Equal("Ctrl + S", viewModel.Shortcuts[0].Combination);
        Assert.Equal(1, viewModel.FavouriteCount);
        Assert.Equal("★", save.FavouriteGlyph);
    }

    [Fact]
    public void Several_favourites_keep_their_relative_order()
    {
        var viewModel = CreateViewModel(out _);

        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + Z"));
        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + C"));

        Assert.Equal(
            ["Ctrl + C", "Ctrl + Z", "Ctrl + V", "Ctrl + S"],
            viewModel.Shortcuts.Take(4).Select(shortcut => shortcut.Combination));
    }

    [Fact]
    public void Removing_a_favourite_puts_it_back_in_order()
    {
        var viewModel = CreateViewModel(out _);
        var copy = viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + C");

        viewModel.ToggleFavourite(copy);
        viewModel.ToggleFavourite(copy);

        Assert.False(copy.IsFavourite);
        Assert.Equal(
            ["Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + S"],
            viewModel.Shortcuts.Take(4).Select(shortcut => shortcut.Combination));
    }

    [Fact]
    public void Favourites_are_remembered_for_the_next_start()
    {
        var viewModel = CreateViewModel(out _);
        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + V"));

        var restarted = CreateViewModel(out _);

        Assert.Equal("Ctrl + V", restarted.Shortcuts[0].Combination);
        Assert.True(restarted.Shortcuts[0].IsFavourite);
    }

    [Fact]
    public void Core_shortcut_favourites_are_saved_by_id()
    {
        var viewModel = CreateViewModel(out _);
        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + V"));

        var loaded = _store.Load();

        Assert.Contains("chrome.windows.paste", loaded.FavouriteShortcutIds);
        Assert.DoesNotContain("Ctrl + V", loaded.FavouriteShortcuts);
    }

    [Fact]
    public void Legacy_favourites_migrate_only_when_one_core_id_matches()
    {
        var settings = _store.Load();
        settings.FavouriteShortcuts.AddRange(["Ctrl + C", "Ctrl + S"]);
        _store.Save(settings);

        var viewModel = CreateViewModel(out _);
        var migrated = _store.Load();

        Assert.Contains("chrome.windows.copy", migrated.FavouriteShortcutIds);
        Assert.DoesNotContain("Ctrl + C", migrated.FavouriteShortcuts);
        Assert.Contains("Ctrl + S", migrated.FavouriteShortcuts);
        Assert.True(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + C").IsFavourite);
        Assert.True(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + S").IsFavourite);
    }

    [Fact]
    public void Ambiguous_legacy_favourite_is_retained_without_guessing_an_id()
    {
        var settings = _store.Load();
        settings.FavouriteShortcuts.Add("Ctrl + P");
        _store.Save(settings);
        var favourites = new FavouritesService(_store, settings);
        var shortcuts = new[]
        {
            new Shortcut("app-a.windows.print", "App A", "Windows", "Pages", "Ctrl + P", "Print"),
            new Shortcut("app-b.windows.print", "App B", "Windows", "Pages", "Ctrl + P", "Print")
        };

        favourites.MigrateLegacyFavourites(shortcuts);

        Assert.Equal(["Ctrl + P"], settings.FavouriteShortcuts);
        Assert.Empty(settings.FavouriteShortcutIds);
    }

    [Fact]
    public void The_toggle_command_works_from_the_view()
    {
        var viewModel = CreateViewModel(out _);
        var undo = viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + Z");

        viewModel.ToggleFavouriteCommand.Execute(undo);

        Assert.True(undo.IsFavourite);
    }
}
