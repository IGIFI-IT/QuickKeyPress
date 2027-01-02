using QuickKeyPress.App.Models;
using QuickKeyPress.App.Services;

namespace QuickKeyPress.App.Tests;

public class SampleShortcutProviderTests
{
    [Fact]
    public void Returns_twelve_prototype_shortcuts_across_four_categories()
    {
        var shortcuts = new SampleShortcutProvider().GetShortcutsFor(SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform, ShortcutContext.General);

        Assert.Equal(12, shortcuts.Count);
        Assert.Equal(
            ["Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + S", "Ctrl + T", "Ctrl + W", "Ctrl + Shift + T", "Ctrl + L", "Alt + Left", "Alt + Right", "Ctrl + F", "Ctrl + P"],
            shortcuts.Select(shortcut => shortcut.Combination));
        Assert.Equal(
            ["Copy", "Paste", "Undo", "Save", "Open a new tab", "Close the current tab", "Reopen the last closed tab", "Focus the address bar", "Go back one page", "Go forward one page", "Find text on this page", "Print this page"],
            shortcuts.Select(shortcut => shortcut.Description));
        Assert.Equal(["Editing", "Tabs", "Navigation", "Pages"], shortcuts.Select(shortcut => shortcut.Category).Distinct());
    }

    [Fact]
    public void The_text_editing_context_has_its_own_set()
    {
        var shortcuts = new SampleShortcutProvider()
            .GetShortcutsFor(SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform, ShortcutContext.TextEditing);

        Assert.Equal(
            ["Ctrl + X", "Ctrl + C", "Ctrl + V", "Ctrl + Z", "Ctrl + A", "Delete"],
            shortcuts.Select(shortcut => shortcut.Combination));
        Assert.Contains(shortcuts, shortcut => shortcut.Description == "Cut");
        Assert.Contains(shortcuts, shortcut => shortcut.Description == "Select all");
    }

    [Fact]
    public void Filters_by_application_and_platform()
    {
        var provider = new SampleShortcutProvider();

        Assert.Empty(provider.GetShortcutsFor("Visual Studio Code", SampleShortcutProvider.SamplePlatform, ShortcutContext.General));
        Assert.Empty(provider.GetShortcutsFor(SampleShortcutProvider.SampleApplication, "macOS", ShortcutContext.General));
    }

    [Fact]
    public void Core_shortcuts_use_the_verified_stable_ids_and_prototype_only_items_have_none()
    {
        var shortcuts = new SampleShortcutProvider().GetShortcutsFor(SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform, ShortcutContext.General);

        Assert.Equal("chrome.windows.copy", shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + C").Id);
        Assert.Equal("chrome.windows.paste", shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + V").Id);
        Assert.Null(shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + S").Id);
        Assert.Null(shortcuts.Single(shortcut => shortcut.Combination == "Ctrl + Z").Id);
    }

    [Fact]
    public void Returns_no_shortcuts_for_a_different_platform()
    {
        Assert.Empty(new SampleShortcutProvider().GetShortcutsFor(SampleShortcutProvider.SampleApplication, "Linux", ShortcutContext.General));
    }

    [Fact]
    public void Every_shortcut_carries_the_agreed_data_fields()
    {
        var shortcuts = new SampleShortcutProvider().GetShortcutsFor(SampleShortcutProvider.SampleApplication, SampleShortcutProvider.SamplePlatform, ShortcutContext.General);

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
