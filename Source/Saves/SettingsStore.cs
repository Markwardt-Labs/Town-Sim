namespace Markwardt.TownSim;

/// <summary>Keeps this machine's settings.</summary>
internal interface ISettingsStore
{
    /// <summary>Reads the settings.</summary>
    /// <returns>The settings, or the defaults when there are none to read.</returns>
    Settings Load();

    /// <summary>Writes the settings.</summary>
    /// <param name="settings">The settings.</param>
    void Save(Settings settings);
}

/// <inheritdoc />
internal sealed class SettingsStore(IGameJson json, DataFolder folder) : ISettingsStore
{
    private string Path => System.IO.Path.Combine(folder.Root, "settings.json");

    /// <inheritdoc />
    public Settings Load()
    {
        Settings settings = Read();

        if (settings.Key.Length > 0)
        {
            return settings;
        }

        // The first run makes the secret this machine's characters are claimed with.
        Settings keyed = settings with { Key = Guid.NewGuid().ToString("N") };

        try
        {
            Save(keyed);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"The settings could not be written: {failure.Message}");
        }

        return keyed;
    }

    private Settings Read()
    {
        try
        {
            return File.Exists(Path) ? json.Read<Settings>(File.ReadAllText(Path)) : new Settings();
        }
        catch (Exception failure) when (failure is IOException or JsonException or UnauthorizedAccessException)
        {
            GD.PushWarning($"The settings could not be read: {failure.Message}");
            return new Settings();
        }
    }

    /// <inheritdoc />
    public void Save(Settings settings)
    {
        Directory.CreateDirectory(folder.Root);
        File.WriteAllText(Path, json.Write(settings));
    }
}
