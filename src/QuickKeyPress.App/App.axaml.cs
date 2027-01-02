using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.ViewModels;
using QuickKeyPress.App.Views;

namespace QuickKeyPress.App;

public partial class App : Application
{
    /// <summary>The services created at startup, so windows can reach the saved settings.</summary>
    public static AppServices? Services { get; private set; }

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Temporary sample data for the prototype. A Core-backed IShortcutProvider replaces
            // this single line once src/QuickKeyPress.Core is available (issue #2).
            Services = AppServices.CreateDefault();

            var viewModel = new MainWindowViewModel(Services);
            desktop.MainWindow = new MainWindow { DataContext = viewModel };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
