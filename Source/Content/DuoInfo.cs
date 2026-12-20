namespace Markwardt.TownSim;

/// <summary>A deed that two farmers do side by side, paying both, or one alone at a smaller reward.</summary>
internal sealed record DuoInfo
{
    /// <summary>Gets the identifier, which is also the kind of deed it is.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what is told of the pair, after their names.</summary>
    public required string Done { get; init; }

    /// <summary>Gets the game minutes one has to follow the other.</summary>
    public int Window { get; init; } = 15;

    /// <summary>Gets how many tiles apart they may be.</summary>
    public int Reach { get; init; } = 8;

    /// <summary>Gets the item each of a pair is given.</summary>
    public required string Item { get; init; }

    /// <summary>Gets how many of it, for a pair; one alone has one.</summary>
    public int Count { get; init; } = 2;

    /// <summary>Gets the money a pair adds to the shared purse.</summary>
    public required int Money { get; init; }
}
