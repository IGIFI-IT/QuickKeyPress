using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using QuickKeyPress.App.Services;
using QuickKeyPress.App.ViewModels;
using QuickKeyPress.App.Views;

namespace QuickKeyPress.App.Tests;

/// <summary>
/// Drives the real floating panel window in the headless platform: the same XAML, layout, input
/// and Skia rendering the desktop app uses.
/// </summary>
public class FloatingPanelWindowTests
{
    private static FloatingPanelWindow ShowPanel(out FloatingPanelViewModel viewModel, double opacity = 0.92)
    {
        viewModel = new FloatingPanelViewModel(new SampleShortcutProvider(), SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform)
        {
            PanelOpacity = opacity
        };

        var window = new FloatingPanelWindow { DataContext = viewModel };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    [AvaloniaFact]
    public void Shows_every_shortcut_in_the_panel()
    {
        var window = ShowPanel(out _);
        try
        {
            var texts = window.GetVisualDescendants().OfType<TextBlock>()
                .Select(textBlock => textBlock.Text)
                .Where(text => !string.IsNullOrEmpty(text))
                .ToList();

            Assert.Contains("Ctrl + C", texts);
            Assert.Contains("Ctrl + V", texts);
            Assert.Contains("Ctrl + Z", texts);
            Assert.Contains("Ctrl + S", texts);
            Assert.Contains("Copy", texts);
            Assert.Contains("Paste", texts);
            Assert.Contains("Undo", texts);
            Assert.Contains("Save", texts);
            Assert.Contains("Google Chrome", texts);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Opacity_slider_drives_the_panel_transparency()
    {
        var window = ShowPanel(out var viewModel, opacity: 1.0);
        try
        {
            var panelRoot = window.FindControl<Border>("PanelRoot");
            var slider = window.FindControl<Slider>("OpacitySlider");
            Assert.NotNull(panelRoot);
            Assert.NotNull(slider);

            Assert.Equal(1.0, panelRoot!.Opacity, 3);

            slider!.Value = 0.55;
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(0.55, viewModel.PanelOpacity, 3);
            Assert.Equal(0.55, panelRoot.Opacity, 3);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Dragging_the_header_moves_the_panel()
    {
        var window = ShowPanel(out _);
        try
        {
            var start = new PixelPoint(400, 300);
            window.Position = start;
            Dispatcher.UIThread.RunJobs();

            window.MouseDown(new Point(120, 20), MouseButton.Left);
            window.MouseMove(new Point(160, 55));
            window.MouseUp(new Point(160, 55), MouseButton.Left);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(new PixelPoint(start.X + 40, start.Y + 35), window.Position);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Rendered_panel_is_translucent_and_rounded()
    {
        var window = ShowPanel(out _, opacity: 0.6);
        try
        {
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);

            // The window background is transparent: the corner outside the rounded panel is clear.
            Assert.Equal(0, AlphaAt(frame!, 1, 1));

            // The panel surface is drawn with alpha, so the desktop shows through.
            var surfaceAlpha = AlphaAt(frame!, frame!.PixelSize.Width / 2, frame.PixelSize.Height / 2);
            Assert.InRange(surfaceAlpha, 1, 254);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_fully_opaque_panel_renders_an_opaque_surface()
    {
        var window = ShowPanel(out _, opacity: 1.0);
        try
        {
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            Assert.Equal(255, AlphaAt(frame!, frame!.PixelSize.Width / 2, frame.PixelSize.Height / 2));
        }
        finally
        {
            window.Close();
        }
    }

    internal static byte AlphaAt(WriteableBitmap bitmap, int x, int y)
    {
        using var buffer = bitmap.Lock();
        var bytesPerPixel = buffer.Format.BitsPerPixel / 8;
        var offset = (y * buffer.RowBytes) + (x * bytesPerPixel);
        unsafe
        {
            var pixel = (byte*)buffer.Address + offset;
            // Both Bgra8888 and Rgba8888 keep alpha in the fourth byte.
            return pixel[3];
        }
    }
}
