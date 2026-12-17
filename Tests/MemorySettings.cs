namespace Markwardt.TownSim;

/// <summary>Settings kept in memory, for screens that remember what a player chose.</summary>
internal sealed class MemorySettings : ISettingsStore
{
    private Settings settings = new();

    /// <inheritdoc />
    public Settings Load()
        => settings;

    /// <inheritdoc />
    public void Save(Settings settings)
        => this.settings = settings;
}
