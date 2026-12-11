namespace Markwardt.TownSim;

/// <summary>What a child takes after their villager parent in doing, once old enough to help.</summary>
internal sealed record ChoreInfo
{
    /// <summary>Gets the villager parent.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the kind of help.</summary>
    public required ChoreKind Kind { get; init; }

    /// <summary>Gets what the child did, as the parent is told it.</summary>
    public required string Deed { get; init; }

    /// <summary>Gets how many crops are watered, or how many of a find are brought.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the things one of which may be brought home.</summary>
    public IReadOnlyList<string> Finds { get; init; } = [];

    /// <summary>Gets the money brought home, when it is money.</summary>
    public int Money { get; init; }

    /// <summary>Gets the percent of mornings anything comes of it.</summary>
    public int Chance { get; init; } = 100;
}
