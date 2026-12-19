namespace Markwardt.TownSim;

/// <summary>A named monster that holds an island or a floor of the deep mine, comes back a week after it falls and leaves a trophy.</summary>
internal sealed record BossInfo
{
    /// <summary>Gets the kind of enemy it is, whose name is the boss's own.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the map it lairs on: an island's, or a floor of the mine.</summary>
    public required string Place { get; init; }

    /// <summary>Gets the trophy each player who stood against it is given, once.</summary>
    public required string Trophy { get; init; }

    /// <summary>Gets the purse of gold it leaves, shared out to the purse of the settlement.</summary>
    public required int Purse { get; init; }
}
