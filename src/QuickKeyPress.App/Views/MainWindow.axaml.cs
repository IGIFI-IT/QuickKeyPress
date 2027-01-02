using Avalonia.Controls;
using Avalonia.Interactivity;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Views;

/// <summary>The main application window. It opens the floating shortcut panel.</summary>
public partial class MainWindow : Window
{
    private FloatingPanelWindow? _panel;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnOpenPanelClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (_panel is { IsVisible: true })
        {
            _panel.Activate();
            return;
        }

        var panel = new FloatingPanelWindow { DataContext = viewModel.Panel };
        panel.Closed += (_, _) =>
        {
            if (ReferenceEquals(_panel, panel))
            {
                _panel = null;
            }
        };

        _panel = panel;
        panel.Show();
    }
}
