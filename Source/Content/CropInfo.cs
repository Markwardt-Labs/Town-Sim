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

    /// <summary>Gets a value indicating whether a ripe three by three patch of it can grow into one giant crop.</summary>
    public bool Giant { get; init; }

    /// <summary>Gets the two flowers that must bloom side by side to bring this one up, or none for a crop grown from seed.</summary>
    public IReadOnlyList<string> Parents { get; init; } = [];

    /// <summary>Gets a value indicating whether a cross-bred crop can have its seed kept at a seed maker, and so be sown again.</summary>
    public bool Heirloom { get; init; }

    /// <summary>Gets a value indicating whether it only comes of cross-breeding, and so has no seed unless it is an heirloom.</summary>
    public bool IsHybrid => Parents.Count > 0;

    /// <summary>Gets a value indicating whether it has a seed that can be sown: any crop grown from seed, and a cross-bred heirloom once its seed is kept.</summary>
    public bool HasSeed => Parents.Count == 0 || Heirloom;
}

/// <summary>Questions of a crop and the calendar.</summary>
internal static class CropInfoExtensions
{
    extension(CropInfo crop)
    {
        /// <summary>Tells whether there is still time to grow it from seed: it grows on into the next season, or ripens before this one ends.</summary>
        /// <param name="world">The settlement, for the day.</param>
        /// <returns>True when a seed sown today need not wait for another year.</returns>
        public bool CanStillRipen(WorldFacts world)
            => crop.Seasons.Contains((Season)((((world.Day - 1) / 28) + 1) % 4)) || crop.Days <= 28 - world.DayOfSeason;
    }
}
