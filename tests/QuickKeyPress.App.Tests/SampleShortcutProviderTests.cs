using QuickKeyPress.App.Services;

namespace QuickKeyPress.App.Tests;

public class SampleShortcutProviderTests
{
    [Fact]
    public void Returns_the_four_prototype_shortcuts()
    {
        var shortcuts = new SampleShortcutProvider().GetShortcutsFor(SampleShortcutProvider.SampleApplication);

        Assert.Equal(4, shortcuts.Count);
        Assert.Equal(
            ["Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + S"],
            shortcuts.Select(shortcut => shortcut.Combination));
        Assert.Equal(
            ["Copy", "Paste", "Undo", "Save"],
            shortcuts.Select(shortcut => shortcut.Description));
    }

    [Fact]
    public void Every_shortcut_carries_the_agreed_data_fields()
    {
        var shortcuts = new SampleShortcutProvider().GetShortcutsFor(SampleShortcutProvider.SampleApplication);

        Assert.All(shortcuts, shortcut =>
        {
            Assert.Equal("Google Chrome", shortcut.Application);
            Assert.Equal("Windows", shortcut.Platform);
            Assert.False(string.IsNullOrWhiteSpace(shortcut.Category));
            Assert.False(string.IsNullOrWhiteSpace(shortcut.Combination));
            Assert.False(string.IsNullOrWhiteSpace(shortcut.Description));
        });
    }
}
