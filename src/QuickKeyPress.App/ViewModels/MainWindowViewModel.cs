using System.Collections.ObjectModel;
using QuickKeyPress.App.Services;

namespace QuickKeyPress.App.ViewModels;

/// <summary>Backs the main application window.</summary>
public sealed class MainWindowViewModel
{
    public MainWindowViewModel(IShortcutProvider shortcutProvider)
    {
        ArgumentNullException.ThrowIfNull(shortcutProvider);

        ShortcutProvider = shortcutProvider;
        Panel = new FloatingPanelViewModel(shortcutProvider, SampleShortcutProvider.SampleApplication);
        Preview = new ObservableCollection<ShortcutItemViewModel>(
            shortcutProvider.GetShortcutsFor(SampleShortcutProvider.SampleApplication)
                .Select(shortcut => new ShortcutItemViewModel(shortcut)));
    }

    public IShortcutProvider ShortcutProvider { get; }

    public FloatingPanelViewModel Panel { get; }

    public ObservableCollection<ShortcutItemViewModel> Preview { get; }

    public string Application => Panel.Application;

    public string DataSourceNote =>
        "Shortcut data is temporary sample data for this prototype. It is read through IShortcutProvider, " +
        "so the Core project can replace it without changing the views.";
}
