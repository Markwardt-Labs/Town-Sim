namespace Markwardt.TownSim;

/// <summary>A folder of its own for a test, removed afterwards, so the real user data is never touched.</summary>
internal sealed class TempFolder : IDisposable
{
    /// <summary>Makes the folder.</summary>
    public TempFolder()
        => Directory.CreateDirectory(Root);

    /// <summary>Gets where it is.</summary>
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "townsim-tests-" + Guid.NewGuid().ToString("N"));

    /// <summary>Gets it as the game's data folder.</summary>
    public DataFolder Data => new() { Root = Root };

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(Root))
        {
            Directory.Delete(Root, true);
        }
    }
}
