using System.Collections.ObjectModel;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;

namespace QuickKeyPress.App.ViewModels;

/// <summary>Backs the main application window.</summary>
public sealed class MainWindowViewModel : ObservableObject
{
    private readonly SettingsStore _store;
    private readonly AppSettings _settings;

    public MainWindowViewModel(AppServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        Services = services;
        _store = services.Store;
        _settings = services.Settings;

        Panel = new FloatingPanelViewModel(services.Shortcuts, SampleShortcutProvider.SampleApplication, services.Favourites);
        Preview = new ObservableCollection<ShortcutItemViewModel>(Panel.Shortcuts);
    }

    public AppServices Services { get; }

    public FloatingPanelViewModel Panel { get; }

    public ObservableCollection<ShortcutItemViewModel> Preview { get; }

    public string Application => Panel.Application;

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
            : "Turned off. The panel opens from the button below.";

    public string DataSourceNote =>
        "Shortcut data is temporary sample data for this prototype. It is read through IShortcutProvider, " +
        "so the Core project can replace it without changing the views.";
}
