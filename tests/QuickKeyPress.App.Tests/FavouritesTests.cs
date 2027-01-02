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
        return new FloatingPanelViewModel(new SampleShortcutProvider(), SampleShortcutProvider.SampleApplication, favourites);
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
    public void The_toggle_command_works_from_the_view()
    {
        var viewModel = CreateViewModel(out _);
        var undo = viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + Z");

        viewModel.ToggleFavouriteCommand.Execute(undo);

        Assert.True(undo.IsFavourite);
    }
}
