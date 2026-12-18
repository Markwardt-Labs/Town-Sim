namespace Markwardt.TownSim;

/// <summary>How many of a kind of enemy roam an area each day.</summary>
internal sealed record PopulationInfo
{
    /// <summary>Gets the area.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the kind of enemy.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets how many.</summary>
    public required int Count { get; init; }
}
