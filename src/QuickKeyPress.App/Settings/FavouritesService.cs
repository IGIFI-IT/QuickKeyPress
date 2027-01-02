namespace QuickKeyPress.App.Settings;

/// <summary>Remembers which shortcuts the user marked as favourites, and writes them to the settings file.</summary>
public sealed class FavouritesService
{
    private readonly SettingsStore _store;
    private readonly AppSettings _settings;

    public FavouritesService(SettingsStore store, AppSettings settings)
    {
        _store = store;
        _settings = settings;
    }

    public IReadOnlyCollection<string> Favourites => _settings.FavouriteShortcuts;

    public event EventHandler? Changed;

    public bool IsFavourite(string combination) => _settings.FavouriteShortcuts.Contains(combination);

    public void SetFavourite(string combination, bool isFavourite)
    {
        var changed = isFavourite
            ? !_settings.FavouriteShortcuts.Contains(combination) && Add(combination)
            : _settings.FavouriteShortcuts.Remove(combination);

        if (changed)
        {
            _store.Save(_settings);
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool Add(string combination)
    {
        _settings.FavouriteShortcuts.Add(combination);
        return true;
    }
}
