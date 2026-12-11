namespace Markwardt.TownSim;

/// <summary>Where this machine keeps the game's files.</summary>
internal sealed record DataFolder
{
    /// <summary>Gets the folder.</summary>
    public required string Root { get; init; }
}
