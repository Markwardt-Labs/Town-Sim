namespace Markwardt.TownSim;

/// <summary>What two particular villagers say to one another when they spend a stretch of the day together.</summary>
internal sealed record PairBanter
{
    /// <summary>Gets one of the two.</summary>
    public required string A { get; init; }

    /// <summary>Gets the other.</summary>
    public required string B { get; init; }

    /// <summary>Gets what they trade, each started by one of the two.</summary>
    public required IReadOnlyList<PairExchange> Exchanges { get; init; }

    /// <summary>Tells whether the banter is between two villagers, whichever way round.</summary>
    /// <param name="one">One villager.</param>
    /// <param name="other">Another.</param>
    /// <returns>True when it is.</returns>
    public bool Between(string one, string other)
        => (A == one && B == other) || (A == other && B == one);
}
