namespace Markwardt.TownSim;

/// <summary>The kind of country an area is, which decides what grows wild there, so that everything natural in one area belongs together.</summary>
internal sealed record BiomeInfo
{
    /// <summary>Gets the name of the kind of country.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the one kind of tree that grows wild there, walls the area in and comes up there by itself.</summary>
    public required string Tree { get; init; }

    /// <summary>Gets what walls the area in where that is not its tree, such as the cacti round a desert.</summary>
    public string? Wall { get; init; }

    /// <summary>Gets the low things, besides bushes, that stand between the trees of the woods' edge where they are not mostly stones, with a stump here and there.</summary>
    public IReadOnlyList<string>? Underwood { get; init; }
}
