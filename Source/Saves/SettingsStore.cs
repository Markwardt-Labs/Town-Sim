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
        (Settings settings, bool writable) = Read();

        if (settings.Key.Length > 0)
        {
            return settings;
        }

        // The first run makes the secret this machine's characters are claimed with.
        Settings keyed = settings with { Key = Guid.NewGuid().ToString("N") };

        // A file that is there but cannot be read just now is left as it is, with its secret in it.
        try
        {
            if (writable)
            {
                Save(keyed);
            }
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"The settings could not be written: {failure.Message}");
        }

        return keyed;
    }

    private (Settings Settings, bool Writable) Read()
    {
        try
        {
            if (!File.Exists(Path))
            {
                return (new Settings(), true);
            }

            // A hand edit may leave a member null, which is read as though it were left out.
            Settings read = json.Read<Settings>(File.ReadAllText(Path));
            Settings usual = new();
            return (read with { Ai = read.Ai ?? usual.Ai, Address = read.Address ?? usual.Address, Key = read.Key ?? usual.Key }, true);
        }
        catch (JsonException failure)
        {
            // The damaged file is set aside rather than written over, as it may still hold the machine's secret.
            GD.PushWarning($"The settings could not be read: {failure.Message}");
            SetAside();
            return (new Settings(), true);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"The settings could not be read: {failure.Message}");
            return (new Settings(), false);
        }
    }

    /// <inheritdoc />
    public void Save(Settings settings)
    {
        // Written beside and moved into place, so a crash midway cannot cut the file short.
        Directory.CreateDirectory(folder.Root);
        File.WriteAllText(Path + ".tmp", json.Write(settings));
        File.Move(Path + ".tmp", Path, true);
    }

    private void SetAside()
    {
        try
        {
            File.Move(Path, Path + ".damaged", true);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"The damaged settings could not be set aside: {failure.Message}");
        }
    }
}
