using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.ViewModels;
using QuickKeyPress.App.Views;

namespace QuickKeyPress.App;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Temporary sample data for the prototype. A Core-backed IShortcutProvider replaces
            // this single line once src/QuickKeyPress.Core is available (issue #2).
            var shortcutProvider = new SampleShortcutProvider();
            var viewModel = new MainWindowViewModel(shortcutProvider);

            desktop.MainWindow = new MainWindow { DataContext = viewModel };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
