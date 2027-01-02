using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using QuickKeyPress.App.Placement;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.Settings;
using QuickKeyPress.App.ViewModels;
using QuickKeyPress.App.Views;

namespace QuickKeyPress.App.Tests;

/// <summary>The panel's remembered position, driven through the real window.</summary>
public class PanelPlacementUiTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "qkp-place-" + Guid.NewGuid().ToString("N"));
    private readonly SettingsStore _store;

    public PanelPlacementUiTests()
    {
        Directory.CreateDirectory(_directory);
        _store = new SettingsStore(Path.Combine(_directory, "settings.json"));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private (FloatingPanelWindow window, PanelPlacementCoordinator placement) ShowPanel(AppSettings settings)
    {
        var placement = new PanelPlacementCoordinator(_store, settings);
        var viewModel = new FloatingPanelViewModel(
            new SampleShortcutProvider(),
            SampleShortcutProvider.SampleApplication,
            SampleShortcutProvider.SamplePlatform);

        var window = new FloatingPanelWindow
        {
            DataContext = viewModel,
            PlacementCoordinator = placement
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (window, placement);
    }

    [AvaloniaFact]
    public void The_panel_opens_where_it_was_left()
    {
        var workArea = PanelPlacementCoordinator.WorkAreaFor(new FloatingPanelWindow());
        var saved = new PixelPoint(
            workArea.X + (workArea.Width / 2) - 190,
            workArea.Y + (workArea.Height / 2) - 130);

        var settings = new AppSettings();
        settings.PanelPlacementByScreen[PanelPlacement.ScreenKey(workArea)] = new SavedPosition(saved.X, saved.Y);

        var (window, _) = ShowPanel(settings);
        try
        {
            Assert.Equal(saved, window.Position);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Dragging_the_panel_saves_the_new_position()
    {
        var settings = new AppSettings();
        var (window, placement) = ShowPanel(settings);
        try
        {
            window.Position = new PixelPoint(200, 200);
            Dispatcher.UIThread.RunJobs();

            window.MouseDown(new Point(120, 20), MouseButton.Left);
            window.MouseMove(new Point(180, 80));
            window.MouseUp(new Point(180, 80), MouseButton.Left);
            Dispatcher.UIThread.RunJobs();

            var expected = window.Position;
            var workArea = PanelPlacementCoordinator.WorkAreaFor(window);
            var key = PanelPlacement.ScreenKey(workArea);

            Assert.Equal(new PixelPoint(260, 260), expected);
            Assert.True(settings.PanelPlacementByScreen.ContainsKey(key));
            Assert.Equal(new SavedPosition(expected.X, expected.Y), settings.PanelPlacementByScreen[key]);

            // The file on disk has it too, so the next launch finds it.
            var reloaded = _store.Load();
            Assert.Equal(new SavedPosition(expected.X, expected.Y), reloaded.PanelPlacementByScreen[key]);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Pinning_saves_the_spot_and_marks_the_panel()
    {
        var settings = new AppSettings();
        var (window, placement) = ShowPanel(settings);
        try
        {
            var viewModel = (FloatingPanelViewModel)window.DataContext!;
            Assert.Equal("Pin here", viewModel.PinLabel);

            window.Position = new PixelPoint(300, 150);
            Dispatcher.UIThread.RunJobs();

            Assert.True(placement.TogglePin(window));
            viewModel.IsPinned = placement.IsPinned;

            Assert.Equal("Pinned", viewModel.PinLabel);
            Assert.True(settings.PanelPinned);
            Assert.Equal(new SavedPosition(300, 150), settings.PanelPlacementByScreen.Values.Single());

            // A new coordinator, as if the application had been restarted.
            var restarted = new PanelPlacementCoordinator(_store, _store.Load());
            Assert.True(restarted.IsPinned);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_favourite_moves_to_the_top_of_the_rendered_panel()
    {
        var settings = new AppSettings();
        var (window, _) = ShowPanel(settings);
        try
        {
            var viewModel = (FloatingPanelViewModel)window.DataContext!;
            var save = viewModel.Shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + S");

            viewModel.ToggleFavourite(save);
            Dispatcher.UIThread.RunJobs();

            var rows = window.GetVisualDescendants()
                .OfType<TextBlock>()
                .Select(text => text.Text)
                .Where(text => text is not null && text.StartsWith("Ctrl +"))
                .ToList();

            Assert.Equal("Ctrl + S", rows.First());
        }
        finally
        {
            window.Close();
        }
    }
}
