using QuickKeyPress.App.Hotkeys;
using QuickKeyPress.App.Placement;
using QuickKeyPress.App.Settings;

namespace QuickKeyPress.App.Services;

/// <summary>Everything the windows need, created once at startup.</summary>
public sealed class AppServices
{
    public AppServices(IShortcutProvider shortcuts, SettingsStore store, AppSettings settings, IHoldKeyWatcher holdKeyWatcher)
    {
        Shortcuts = shortcuts;
        Store = store;
        Settings = settings;
        HoldKeyWatcher = holdKeyWatcher;
        Favourites = new FavouritesService(store, settings);
        Placement = new PanelPlacementCoordinator(store, settings);
    }

    public IShortcutProvider Shortcuts { get; }

    public SettingsStore Store { get; }

    public AppSettings Settings { get; }

    public FavouritesService Favourites { get; }

    public PanelPlacementCoordinator Placement { get; }

    public IHoldKeyWatcher HoldKeyWatcher { get; }

    public static AppServices CreateDefault()
    {
        var store = new SettingsStore(SettingsStore.DefaultPath);
        var settings = store.Load();
        return new AppServices(new SampleShortcutProvider(), store, settings, HoldKeyWatcherFactory.Create());
    }
}
