namespace Markwardt.TownSim;

/// <summary>A wild find that comes up in one place in some seasons.</summary>
internal sealed record GleaningInfo
{
    /// <summary>Gets the item that can be picked.</summary>
    public required string Item { get; init; }

    /// <summary>Gets the area it comes up in.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the seasons it comes up in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }
}
