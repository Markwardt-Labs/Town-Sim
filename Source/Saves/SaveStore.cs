namespace Markwardt.TownSim;

/// <summary>The games saved on this machine.</summary>
internal interface ISaveStore
{
    /// <summary>Gets the saved games, the latest first.</summary>
    /// <returns>Their names.</returns>
    IReadOnlyList<string> List();

    /// <summary>Saves a game, replacing the earlier save of the name only once the new one is whole.</summary>
    /// <param name="name">The name.</param>
    /// <param name="state">The game.</param>
    void Save(string name, GameState state);

    /// <summary>Loads a game.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The game, or null when it is missing or damaged.</returns>
    GameState? Load(string name);
}

/// <inheritdoc />
internal sealed class SaveStore(IGameJson json, DataFolder folder) : ISaveStore
{
    private string Folder => Path.Combine(folder.Root, "saves");

    /// <inheritdoc />
    public IReadOnlyList<string> List()
        => Directory.Exists(Folder)
            ? [.. Directory.GetFiles(Folder, "*.json").OrderByDescending(File.GetLastWriteTimeUtc).Select(file => Path.GetFileNameWithoutExtension(file))]
            : [];

    /// <inheritdoc />
    public void Save(string name, GameState state)
    {
        string path = PathOf(name);
        string text = json.Write(state);

        // The save before this one is kept, so that a state that was written but cannot be run does not destroy the only copy.
        if (System.IO.File.Exists(path))
        {
            try
            {
                System.IO.File.Copy(path, path + ".bak", true);
            }
            catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
            {
                GD.PushWarning($"The save '{name}' could not be backed up: {failure.Message}");
            }
        }

        folder.Replace(path, text);
    }

    /// <inheritdoc />
    public GameState? Load(string name)
        => Read(name, PathOf(name)) ?? (System.IO.File.Exists(PathOf(name) + ".bak") ? Read(name, PathOf(name) + ".bak") : null);

    private GameState? Read(string name, string path)
    {
        try
        {
            GameState? state = json.Read<GameState>(System.IO.File.ReadAllText(path));

            // A file can parse and still be no game: whatever has no farm cannot be played.
            if (state.IsWhole)
            {
                return state;
            }

            GD.PushWarning($"The save '{name}' holds no game.");
            return null;
        }
        catch (Exception failure) when (failure is IOException or JsonException or UnauthorizedAccessException)
        {
            GD.PushWarning($"The save '{name}' could not be read: {failure.Message}");
            return null;
        }
    }

    private string PathOf(string name)
        => Path.Combine(Folder, string.Concat(name.Split(Path.GetInvalidFileNameChars())) + ".json");
}
