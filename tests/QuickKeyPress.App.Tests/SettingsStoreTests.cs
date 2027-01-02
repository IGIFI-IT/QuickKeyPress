using QuickKeyPress.App.Settings;

namespace QuickKeyPress.App.Tests;

public class SettingsStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "qkp-tests-" + Guid.NewGuid().ToString("N"));
    private readonly string _file;

    public SettingsStoreTests()
    {
        Directory.CreateDirectory(_directory);
        _file = Path.Combine(_directory, "settings.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Settings_round_trip_through_the_file()
    {
        var store = new SettingsStore(_file);
        var settings = new AppSettings { ShowPanelWhileCtrlHeld = false };
        settings.PanelPlacementByScreen["1920x1080@0,0"] = new SavedPosition(700, 400);
        settings.FavouriteShortcuts.Add("Ctrl + C");

        store.Save(settings);
        var loaded = new SettingsStore(_file).Load();

        Assert.False(loaded.ShowPanelWhileCtrlHeld);
        Assert.Equal(new SavedPosition(700, 400), loaded.PanelPlacementByScreen["1920x1080@0,0"]);
        Assert.Contains("Ctrl + C", loaded.FavouriteShortcuts);
    }

    [Fact]
    public void A_missing_file_gives_defaults()
    {
        var loaded = new SettingsStore(Path.Combine(_directory, "missing.json")).Load();

        Assert.True(loaded.ShowPanelWhileCtrlHeld);
        Assert.Empty(loaded.PanelPlacementByScreen);
        Assert.Empty(loaded.FavouriteShortcuts);
    }

    [Fact]
    public void A_corrupt_file_gives_defaults_instead_of_crashing()
    {
        File.WriteAllText(_file, "{ this is not json");

        var loaded = new SettingsStore(_file).Load();

        Assert.True(loaded.ShowPanelWhileCtrlHeld);
    }

    [Fact]
    public void The_folder_is_created_on_save()
    {
        var nested = Path.Combine(_directory, "a", "b", "settings.json");

        new SettingsStore(nested).Save(new AppSettings());

        Assert.True(File.Exists(nested));
    }

    [Fact]
    public void Favourites_are_saved_and_removed_again()
    {
        var store = new SettingsStore(_file);
        var settings = store.Load();
        var favourites = new FavouritesService(store, settings);

        favourites.SetFavourite("Ctrl + S", true);
        favourites.SetFavourite("Ctrl + S", true);
        Assert.True(favourites.IsFavourite("Ctrl + S"));
        Assert.Single(favourites.Favourites);

        Assert.Contains("Ctrl + S", new SettingsStore(_file).Load().FavouriteShortcuts);

        favourites.SetFavourite("Ctrl + S", false);
        Assert.False(favourites.IsFavourite("Ctrl + S"));
        Assert.Empty(new SettingsStore(_file).Load().FavouriteShortcuts);
    }
}
