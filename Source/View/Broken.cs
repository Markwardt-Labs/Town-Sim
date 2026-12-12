namespace Markwardt.TownSim;

/// <summary>Something that was felled, broken or struck since the map was last looked at.</summary>
internal sealed record Broken
{
    /// <summary>Gets the number of its tile.</summary>
    public required int Index { get; init; }

    /// <summary>Gets what happened to it.</summary>
    public required BreakKind Kind { get; init; }

    /// <summary>Gets what stood there before.</summary>
    public required ObjectKind Was { get; init; }
}
