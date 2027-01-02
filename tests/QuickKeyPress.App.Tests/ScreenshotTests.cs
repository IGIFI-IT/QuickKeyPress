using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using QuickKeyPress.App.Hotkeys;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;
using QuickKeyPress.App.ViewModels;
using QuickKeyPress.App.Views;

namespace QuickKeyPress.App.Tests;

/// <summary>
/// Renders the real windows and writes the images used in the pull requests.
/// Run <c>dotnet test</c> and look in <c>artifacts/screenshots</c>.
/// </summary>
public class ScreenshotTests
{
    [AvaloniaFact]
    public void Captures_panel_and_main_window_screenshots()
    {
        var directory = Path.Combine(RepositoryRoot(), "artifacts", "screenshots");
        Directory.CreateDirectory(directory);

        var store = new SettingsStore(Path.Combine(Path.GetTempPath(), "qkp-screenshot-" + Guid.NewGuid().ToString("N"), "settings.json"));
        var services = new AppServices(new SampleShortcutProvider(), store, store.Load(), new NullHoldKeyWatcher());
        services.Favourites.SetFavourite("Ctrl + S", true);
        services.Favourites.SetFavourite("Ctrl + T", true);
        var viewModel = new MainWindowViewModel(services);

        var mainWindow = new MainWindow { DataContext = viewModel };
        mainWindow.Show();
        Dispatcher.UIThread.RunJobs();
        CaptureMainWindow(mainWindow, Path.Combine(directory, "main-window.png"));

        foreach (var section in new[]
                 {
                     (Name: "search", Page: "Search"),
                     (Name: "favorites", Page: "Favorites"),
                     (Name: "categories", Page: "Categories"),
                     (Name: "settings", Page: "Settings")
                 })
        {
            viewModel.NavigateTo(section.Page);
            Dispatcher.UIThread.RunJobs();
            CaptureMainWindow(mainWindow, Path.Combine(directory, $"{section.Name}-window.png"));
        }

        mainWindow.Close();

        foreach (var opacity in new[] { 1.0, 0.55 })
        {
            var panel = new FloatingPanelWindow { DataContext = viewModel.Panel };
            panel.Show();
            Dispatcher.UIThread.RunJobs();

            viewModel.Panel.PanelOpacity = opacity;
            Dispatcher.UIThread.RunJobs();

            using var frame = panel.CaptureRenderedFrame();
            Assert.NotNull(frame);
            var name = $"floating-panel-opacity-{(int)Math.Round(opacity * 100)}.png";
            SavePng(frame!, Path.Combine(directory, name));

            panel.Close();
        }

        Assert.True(File.Exists(Path.Combine(directory, "main-window.png")));
        Assert.True(File.Exists(Path.Combine(directory, "search-window.png")));
        Assert.True(File.Exists(Path.Combine(directory, "favorites-window.png")));
        Assert.True(File.Exists(Path.Combine(directory, "categories-window.png")));
        Assert.True(File.Exists(Path.Combine(directory, "settings-window.png")));
        Assert.True(File.Exists(Path.Combine(directory, "floating-panel-opacity-100.png")));
        Assert.True(File.Exists(Path.Combine(directory, "floating-panel-opacity-55.png")));
    }

    private static void CaptureMainWindow(MainWindow window, string path)
    {
        using var frame = window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        SavePng(frame!, path);
    }

    private static void SavePng(Avalonia.Media.Imaging.WriteableBitmap bitmap, string path)
        => bitmap.Save(path, new Avalonia.Media.Imaging.PngBitmapEncoderOptions());

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null
               && !File.Exists(Path.Combine(directory.FullName, "QuickKeyPress.slnx"))
               && !File.Exists(Path.Combine(directory.FullName, "QuickKeyPress.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? AppContext.BaseDirectory;
    }
}
