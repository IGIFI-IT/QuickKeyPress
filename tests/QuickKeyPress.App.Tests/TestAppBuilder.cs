using Avalonia;
using Avalonia.Headless;
using QuickKeyPress.App;

[assembly: AvaloniaTestApplication(typeof(QuickKeyPress.App.Tests.TestAppBuilder))]

namespace QuickKeyPress.App.Tests;

/// <summary>
/// Hosts the real application in the headless test platform, with Skia rendering enabled so the
/// tests can capture the pixels the app actually draws.
/// </summary>
public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseSkia()
        .WithInterFont()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
