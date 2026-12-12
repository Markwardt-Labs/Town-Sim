namespace Markwardt.TownSim;

/// <summary>A shape that may be made out by whoever sits looking at the sky: a cloud by day, or a figure of stars in the evening.</summary>
internal sealed record DaydreamInfo
{
    /// <summary>Gets the identifier, which also names its picture.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what is said on making it out.</summary>
    public required string Line { get; init; }

    /// <summary>Gets the season whose evenings show it, for a figure of stars; a cloud has none and may pass at any time of year.</summary>
    public Season? Season { get; init; }

    /// <summary>Gets a value indicating whether it is a figure of stars rather than a cloud.</summary>
    public bool Stars => Season is not null;
}
