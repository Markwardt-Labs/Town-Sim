namespace Markwardt.TownSim;

/// <summary>One piece of a landmark: what stands on a tile of it.</summary>
internal sealed record LandmarkPart
{
    /// <summary>Gets the kind of object.</summary>
    public required ObjectKind Kind { get; init; }

    /// <summary>Gets the item.</summary>
    public required string Item { get; init; }

    /// <summary>Gets how much it takes to clear.</summary>
    public int Health { get; init; } = 1;
}
