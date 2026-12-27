using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using QuickKeyPress.App.Hotkeys;
using QuickKeyPress.App.Models;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Views;

/// <summary>The main application window. It opens the floating shortcut panel and owns the Ctrl hold.</summary>
public partial class MainWindow : Window
{
    private FloatingPanelWindow? _panel;
    private HoldKeyStateMachine? _holdState;

    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;

        // A text field in our own window switches the panel to the text-editing shortcuts.
        ContextTextBox.GotFocus += (_, _) => ViewModel?.Panel.SetContext(ShortcutContext.TextEditing);
        ContextTextBox.LostFocus += (_, _) => ViewModel?.Panel.SetContext(ShortcutContext.General);
    }

    private MainWindowViewModel? ViewModel => DataContext as MainWindowViewModel;

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (ViewModel is not { } viewModel)
        {
            return;
        }

        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        StartHoldKeyWatcher();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.ShowPanelWhileCtrlHeld))
        {
            StartHoldKeyWatcher();
        }
    }

    /// <summary>Starts or stops the Ctrl watcher to match the setting.</summary>
    private void StartHoldKeyWatcher()
    {
        var services = ViewModel?.Services;
        if (services is null)
        {
            return;
        }

        var watcher = services.HoldKeyWatcher;
        if (!watcher.IsSupported)
        {
            return;
        }

        if (ViewModel!.ShowPanelWhileCtrlHeld)
        {
            if (_holdState is null)
            {
                // Our own windows do not need the panel over them, and it must never take focus.
                _holdState = new HoldKeyStateMachine(() => IsActive || _panel?.IsActive == true);
                watcher.CtrlStateChanged += OnCtrlStateChanged;
            }

            watcher.Start();
        }
        else
        {
            var action = _holdState?.Reset() ?? HoldKeyAction.None;
            if (action == HoldKeyAction.HidePanel)
            {
                HidePanelFromHold();
            }

            watcher.Stop();
        }
    }

    private void OnCtrlStateChanged(object? sender, bool isCtrlDown)
    {
        var state = _holdState;
        if (state is null)
        {
            return;
        }

        var action = state.OnCtrlState(isCtrlDown);
        if (action == HoldKeyAction.None)
        {
            return;
        }

        Dispatcher.UIThread.Post(() =>
        {
            if (action == HoldKeyAction.ShowPanel)
            {
                ShowPanelFromHold();
            }
            else
            {
                HidePanelFromHold();
            }
        });
    }

    /// <summary>Shows the panel at its saved spot without taking focus from the current application.</summary>
    private void ShowPanelFromHold()
    {
        if (ViewModel is not { } viewModel)
        {
            return;
        }

        if (_panel is null || !_panel.IsVisible)
        {
            var panel = new FloatingPanelWindow
            {
                DataContext = viewModel.Panel,
                ShowActivated = false
            };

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
        else
        {
            _panel.Show();
        }
    }

    private void HidePanelFromHold()
    {
        if (_panel is { IsVisible: true })
        {
            _panel.Hide();
        }
    }

    private void OnOpenPanelClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not { } viewModel)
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
