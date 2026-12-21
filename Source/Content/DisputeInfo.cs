namespace Markwardt.TownSim;

/// <summary>A quarrel between two villagers, with each side's say and the ways the players may settle it.</summary>
internal sealed record DisputeInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the first villager.</summary>
    public required string A { get; init; }

    /// <summary>Gets the second villager.</summary>
    public required string B { get; init; }

    /// <summary>Gets the name it has as a small task.</summary>
    public required string Title { get; init; }

    /// <summary>Gets what the first says of it.</summary>
    public required string SideA { get; init; }

    /// <summary>Gets what the second says of it.</summary>
    public required string SideB { get; init; }

    /// <summary>Gets the ways to settle it.</summary>
    public required IReadOnlyList<ResolutionInfo> Resolutions { get; init; }

    /// <summary>Gets what must hold for it to come up.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the rumor it starts when it breaks out, or empty for none.</summary>
    public string Gossip { get; init; } = "";
}
