namespace Markwardt.TownSim;

/// <summary>A flower or sprig that can stand in a vase.</summary>
internal sealed record BloomInfo
{
    /// <summary>Gets the identifier, which is the item and also names its picture in a vase.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the season it belongs to, for arrangements that gather seasons, or null for one that is at home in none.</summary>
    public Season? Season { get; init; }
}
