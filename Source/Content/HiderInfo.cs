namespace Markwardt.TownSim;

/// <summary>A neighbor who likes a game of hide and seek, and what they say at one.</summary>
internal sealed record HiderInfo
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what they call out when they would like a game.</summary>
    public required string Invite { get; init; }

    /// <summary>Gets what they say as the count begins.</summary>
    public required string Start { get; init; }

    /// <summary>Gets what they say on being found.</summary>
    public required string Found { get; init; }

    /// <summary>Gets what they say when the game ends without their being found.</summary>
    public required string Unfound { get; init; }

    /// <summary>Gets the small presents one of which whoever finds them is handed.</summary>
    public required IReadOnlyList<string> Presents { get; init; }
}
