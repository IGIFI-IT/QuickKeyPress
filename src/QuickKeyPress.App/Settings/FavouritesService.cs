using QuickKeyPress.App.Models;

namespace QuickKeyPress.App.Settings;

/// <summary>Remembers shortcut favourites and writes them to the settings file.</summary>
public sealed class FavouritesService
{
    private readonly SettingsStore _store;
    private readonly AppSettings _settings;

    public FavouritesService(SettingsStore store, AppSettings settings)
    {
        _store = store;
        _settings = settings;
    }

    /// <summary>Both kinds of saved key, for compatibility with existing callers.</summary>
    public IReadOnlyCollection<string> Favourites
        => _settings.FavouriteShortcutIds.Concat(_settings.FavouriteShortcuts).Distinct(StringComparer.Ordinal).ToArray();

    public event EventHandler? Changed;

    /// <summary>Checks the stable Core ID, falling back to a legacy key only for prototype-only shortcuts.</summary>
    public bool IsFavourite(string? id, string combination)
        => !string.IsNullOrWhiteSpace(id)
            ? _settings.FavouriteShortcutIds.Contains(id)
            : _settings.FavouriteShortcuts.Contains(combination);

    /// <summary>Checks a prototype-only legacy combination.</summary>
    public bool IsFavourite(string combination) => _settings.FavouriteShortcuts.Contains(combination);

    /// <summary>
    /// Moves legacy combinations to Core IDs only when the supplied shortcuts provide one unique ID.
    /// Unmatched or ambiguous combinations remain in the old settings list for a future Core ID.
    /// </summary>
    public void MigrateLegacyFavourites(IEnumerable<Shortcut> shortcuts)
    {
        if (_settings.FavouriteShortcuts.Count == 0)
        {
            return;
        }

        var idsByCombination = shortcuts
            .Where(shortcut => !string.IsNullOrWhiteSpace(shortcut.Id))
            .GroupBy(shortcut => shortcut.Combination, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Select(shortcut => shortcut.Id!).Distinct(StringComparer.Ordinal).ToArray(),
                StringComparer.Ordinal);

        var changed = false;
        foreach (var combination in _settings.FavouriteShortcuts.ToArray())
        {
            if (!idsByCombination.TryGetValue(combination, out var ids) || ids.Length != 1)
            {
                continue;
            }

            if (!_settings.FavouriteShortcutIds.Contains(ids[0]))
            {
                _settings.FavouriteShortcutIds.Add(ids[0]);
                changed = true;
            }

            if (_settings.FavouriteShortcuts.Remove(combination))
            {
                changed = true;
            }
        }

        if (changed)
        {
            SaveAndNotify();
        }
    }

    public void SetFavourite(string? id, string combination, bool isFavourite)
    {
        var hasId = !string.IsNullOrWhiteSpace(id);
        var key = hasId ? id! : combination;
        var collection = hasId ? _settings.FavouriteShortcutIds : _settings.FavouriteShortcuts;
        var changed = isFavourite ? Add(collection, key) : collection.Remove(key);

        if (changed)
        {
            SaveAndNotify();
        }
    }

    /// <summary>Sets a prototype-only favourite by its legacy combination.</summary>
    public void SetFavourite(string combination, bool isFavourite)
    {
        var changed = isFavourite
            ? Add(_settings.FavouriteShortcuts, combination)
            : _settings.FavouriteShortcuts.Remove(combination);

        if (changed)
        {
            SaveAndNotify();
        }
    }

    private static bool Add(List<string> collection, string key)
    {
        if (collection.Contains(key))
        {
            return false;
        }

        collection.Add(key);
        return true;
    }

    private void SaveAndNotify()
    {
        _store.Save(_settings);
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
