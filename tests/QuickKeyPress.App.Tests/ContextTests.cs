using QuickKeyPress.App.Models;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Tests;

public class ContextTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "qkp-ctx-" + Guid.NewGuid().ToString("N"));
    private readonly SettingsStore _store;

    public ContextTests()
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
    public void The_panel_starts_with_the_general_shortcuts()
    {
        var viewModel = CreateViewModel(out _);

        Assert.Equal(ShortcutContext.General, viewModel.Context);
        Assert.Equal("Google Chrome", viewModel.ContextLabel);
        Assert.Equal(12, viewModel.Shortcuts.Count);
    }

    [Fact]
    public void A_text_field_switches_to_the_text_editing_shortcuts()
    {
        var viewModel = CreateViewModel(out _);

        viewModel.SetContext(ShortcutContext.TextEditing);

        Assert.True(viewModel.IsTextEditing);
        Assert.Equal("Google Chrome - text field", viewModel.ContextLabel);
        Assert.Equal(
            ["Ctrl + X", "Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + A", "Delete"],
            viewModel.Shortcuts.Select(shortcut => shortcut.Combination));
    }

    [Fact]
    public void Leaving_the_text_field_brings_the_general_list_back()
    {
        var viewModel = CreateViewModel(out _);

        viewModel.SetContext(ShortcutContext.TextEditing);
        viewModel.SetContext(ShortcutContext.General);

        Assert.Equal(12, viewModel.Shortcuts.Count);
        Assert.Equal("Ctrl + C", viewModel.Shortcuts[0].Combination);
    }

    [Fact]
    public void Favourites_stay_first_inside_the_text_editing_set()
    {
        var viewModel = CreateViewModel(out _);
        viewModel.ToggleFavourite(viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + Z"));

        viewModel.SetContext(ShortcutContext.TextEditing);

        Assert.Equal("Ctrl + Z", viewModel.Shortcuts[0].Combination);
        Assert.True(viewModel.Shortcuts[0].IsFavourite);
        Assert.Equal("Ctrl + X", viewModel.Shortcuts[1].Combination);
    }
}
