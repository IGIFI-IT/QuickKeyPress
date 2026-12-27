using System.Collections.ObjectModel;
using QuickKeyPress.App.Services;

namespace QuickKeyPress.App.ViewModels;

/// <summary>Backs the floating shortcut panel.</summary>
public sealed class FloatingPanelViewModel : ObservableObject
{
    /// <summary>The lowest panel opacity the user can pick, so the panel never becomes unreadable.</summary>
    public const double MinimumOpacity = 0.4;

    /// <summary>The highest panel opacity: a fully opaque panel.</summary>
    public const double MaximumOpacity = 1.0;

    private double _panelOpacity = 0.92;

    public FloatingPanelViewModel(IShortcutProvider shortcutProvider, string application)
    {
        ArgumentNullException.ThrowIfNull(shortcutProvider);

        Application = application;
        Shortcuts = new ObservableCollection<ShortcutItemViewModel>(
            shortcutProvider.GetShortcutsFor(application).Select(shortcut => new ShortcutItemViewModel(shortcut)));
    }

    /// <summary>The application the listed shortcuts belong to.</summary>
    public string Application { get; }

    public ObservableCollection<ShortcutItemViewModel> Shortcuts { get; }

    /// <summary>How solid the panel is. 1.0 is fully opaque; lower values let the desktop show through.</summary>
    public double PanelOpacity
    {
        get => _panelOpacity;
        set
        {
            var clamped = Math.Clamp(value, MinimumOpacity, MaximumOpacity);
            if (SetProperty(ref _panelOpacity, clamped))
            {
                OnPropertyChanged(nameof(OpacityPercentText));
            }
        }
    }

    public string OpacityPercentText => $"{Math.Round(PanelOpacity * 100):0}%";

    public string ShortcutCountText => Shortcuts.Count == 1 ? "1 shortcut" : $"{Shortcuts.Count} shortcuts";

    public bool HasShortcuts => Shortcuts.Count > 0;
}
