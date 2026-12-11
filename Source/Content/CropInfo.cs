namespace Markwardt.TownSim;

/// <summary>The fixed description of a crop.</summary>
internal sealed record CropInfo
{
    /// <summary>Gets the identifier, which is also the produce item.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the watered days from planting to ripe.</summary>
    public required int Days { get; init; }

    /// <summary>Gets the watered days to ripen again after a harvest, or zero when harvesting removes the plant.</summary>
    public int Regrow { get; init; }

    /// <summary>Gets the seasons it grows in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets the price of its seed.</summary>
    public required int SeedPrice { get; init; }

    /// <summary>Gets the sale price of the produce.</summary>
    public required int Price { get; init; }
}
