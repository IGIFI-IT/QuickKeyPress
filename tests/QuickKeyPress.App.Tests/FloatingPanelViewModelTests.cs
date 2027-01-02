using QuickKeyPress.App.Services;
using QuickKeyPress.App.ViewModels;

namespace QuickKeyPress.App.Tests;

public class FloatingPanelViewModelTests
{
    private static FloatingPanelViewModel CreateViewModel()
        => new(new SampleShortcutProvider(), SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform);

    [Fact]
    public void Lists_the_shortcuts_it_gets_from_the_provider()
    {
        var viewModel = CreateViewModel();

        Assert.Equal(12, viewModel.Shortcuts.Count);
        Assert.Equal("Google Chrome", viewModel.Application);
        Assert.Equal("12 shortcuts", viewModel.ShortcutCountText);
        Assert.True(viewModel.HasShortcuts);
    }

    [Fact]
    public void Starts_partly_transparent_but_readable()
    {
        var viewModel = CreateViewModel();

        Assert.InRange(viewModel.PanelOpacity, FloatingPanelViewModel.MinimumOpacity, FloatingPanelViewModel.MaximumOpacity);
        Assert.Equal("92%", viewModel.OpacityPercentText);
    }

    [Theory]
    [InlineData(0.0, 0.4)]
    [InlineData(0.25, 0.4)]
    [InlineData(0.7, 0.7)]
    [InlineData(1.0, 1.0)]
    [InlineData(3.0, 1.0)]
    public void Opacity_is_kept_inside_the_readable_range(double requested, double expected)
    {
        var viewModel = CreateViewModel();

        viewModel.PanelOpacity = requested;

        Assert.Equal(expected, viewModel.PanelOpacity, 3);
    }

    [Fact]
    public void Changing_opacity_notifies_the_view()
    {
        var viewModel = CreateViewModel();
        var changed = new List<string?>();
        viewModel.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        viewModel.PanelOpacity = 0.6;

        Assert.Contains(nameof(FloatingPanelViewModel.PanelOpacity), changed);
        Assert.Contains(nameof(FloatingPanelViewModel.OpacityPercentText), changed);
        Assert.Equal("60%", viewModel.OpacityPercentText);
    }
}
