namespace Markwardt.TownSim;

/// <summary>One kind of thing that grows or lies about in the country grown round a place.</summary>
internal sealed record GrowthScatter
{
    /// <summary>Gets the kind of object.</summary>
    public required ObjectKind Kind { get; init; }

    /// <summary>Gets the items it may be, one drawn for each.</summary>
    public required IReadOnlyList<string> Items { get; init; }

    /// <summary>Gets how many there are to every thousand tiles it may stand on.</summary>
    public required int Per { get; init; }

    /// <summary>Gets how much it takes to clear.</summary>
    public int Health { get; init; } = 1;

    /// <summary>Gets a value indicating whether it comes up in stands rather than evenly.</summary>
    public bool Clustered { get; init; }

    /// <summary>Gets the ground it stands on, or null for the open ground of the country.</summary>
    public Ground? On { get; init; }

    /// <summary>Gets the ground it must stand beside, or null where that does not matter.</summary>
    public Ground? Near { get; init; }
}
