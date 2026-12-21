namespace Markwardt.TownSim;

/// <summary>A named monster that holds an island, a floor of the deep mine or a wild area, or roams the open sea, comes back a week after it falls and leaves a trophy.</summary>
internal sealed record BossInfo
{
    /// <summary>Gets the kind of enemy it is, whose name is the boss's own.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets where it lairs: an island's map, a floor of the mine, a wild area of a larger map, or the sea, where a sea event of its own name brings it.</summary>
    public required string Place { get; init; }

    /// <summary>Gets the trophy each player who stood against it is given, once.</summary>
    public required string Trophy { get; init; }

    /// <summary>Gets the purse of gold it leaves, shared out to the purse of the settlement.</summary>
    public required int Purse { get; init; }

    /// <summary>Gets the kind that joins the fight when it falls to half its health, or null when it has no second phase.</summary>
    public string? Phase { get; init; }
}
