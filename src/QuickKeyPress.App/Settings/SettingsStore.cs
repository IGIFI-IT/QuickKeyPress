using System.Text.Json;

namespace QuickKeyPress.App.Settings;

/// <summary>Loads and saves <see cref="AppSettings"/> as JSON, so the panel comes back where it was left.</summary>
public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _path;

    public SettingsStore(string path)
    {
        _path = path;
    }

    /// <summary>
    /// The settings file location. Uses the platform's application data folder and falls back to
    /// the user profile when the platform does not report one, so settings never land in the
    /// current working directory.
    /// </summary>
    public static string DefaultPath
    {
        get
        {
            var root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (string.IsNullOrWhiteSpace(root))
            {
                var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                root = string.IsNullOrWhiteSpace(profile)
                    ? System.IO.Path.GetTempPath()
                    : System.IO.Path.Combine(profile, ".config");
            }

            return System.IO.Path.Combine(root, "QuickKeyPress", "settings.json");
        }
    }

    public string FilePath => _path;

    /// <summary>Reads the settings, falling back to defaults when the file is missing or unreadable.</summary>
    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_path))
            {
                return new AppSettings();
            }

            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // A broken or unreadable settings file must not stop the application from starting.
            return new AppSettings();
        }
    }

    /// <summary>Writes the settings, creating the folder when needed.</summary>
    public void Save(AppSettings settings)
    {
        var directory = System.IO.Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(_path, JsonSerializer.Serialize(settings, JsonOptions));
    }
}
