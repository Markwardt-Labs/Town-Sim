namespace Markwardt.TownSim;

/// <summary>A deed one farmer has done that a partner may still match, which is forgotten as the clock moves on.</summary>
internal sealed record DeedMark
{
    /// <summary>Gets the farmer.</summary>
    public required string Player { get; init; }

    /// <summary>Gets the kind of deed.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets when it was done, in game minutes since the first day began.</summary>
    public required float At { get; init; }

    /// <summary>Gets the map it was done on.</summary>
    public required string Map { get; init; }

    /// <summary>Gets where on the map.</summary>
    public required float X { get; init; }

    /// <summary>Gets where on the map.</summary>
    public required float Y { get; init; }
}
