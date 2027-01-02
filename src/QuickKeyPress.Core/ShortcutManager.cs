using System.Text.Json;

namespace QuickKeyPress.Core;

/// <summary>Stores shortcuts and returns them to the Desktop application.</summary>
public sealed class ShortcutManager
{
    private readonly IReadOnlyList<Shortcut> _shortcuts;
    private readonly KeyboardManager _keyboard = new();

    /// <summary>Loads the sample data built into Core.</summary>
    public ShortcutManager() : this(LoadBuiltIn()) { }

    /// <summary>Uses the given shortcuts. Ids must be unique.</summary>
    public ShortcutManager(IEnumerable<Shortcut> shortcuts)
    {
        var list = shortcuts.ToList();
        var duplicate = list.GroupBy(s => s.Id).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
            throw new ArgumentException($"Duplicate shortcut id: {duplicate.Key}", nameof(shortcuts));

        _shortcuts = list.AsReadOnly();
    }

    public IReadOnlyList<Shortcut> GetAll() => _shortcuts;

    /// <summary>Shortcuts for an application on the running system.</summary>
    public IReadOnlyList<Shortcut> GetShortcutsFor(string application) =>
        GetShortcutsFor(application, _keyboard.CurrentPlatform);

    /// <summary>Shortcuts for an application and platform. Returns an empty list if none match.</summary>
    public IReadOnlyList<Shortcut> GetShortcutsFor(string application, string platform) =>
        _shortcuts
            .Where(s => s.Application.Equals(application, StringComparison.OrdinalIgnoreCase)
                     && s.Platform.Equals(platform, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();

    private static List<Shortcut> LoadBuiltIn()
    {
        using var stream = typeof(ShortcutManager).Assembly.GetManifestResourceStream("shortcuts.json")
            ?? throw new InvalidOperationException("shortcuts.json is missing from the assembly.");

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            RespectRequiredConstructorParameters = true,
        };

        return JsonSerializer.Deserialize<List<Shortcut>>(stream, options) ?? [];
    }
}
