namespace QuickKeyPress.Core;

/// <summary>Knows which applications are supported.</summary>
public sealed class ApplicationManager
{
    public const string Chrome = "Google Chrome";
    public const string VisualStudioCode = "Visual Studio Code";

    private static readonly string[] Supported = [Chrome, VisualStudioCode];

    public IReadOnlyList<string> SupportedApplications { get; } = Array.AsReadOnly(Supported);

    public bool IsSupported(string application) =>
        Supported.Contains(application, StringComparer.OrdinalIgnoreCase);
}
