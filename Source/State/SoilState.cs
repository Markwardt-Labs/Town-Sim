namespace Markwardt.TownSim;

/// <summary>A tilled tile and what grows on it.</summary>
internal sealed class SoilState
{
    /// <summary>Gets or sets a value indicating whether it was watered today.</summary>
    public bool Watered { get; set; }

    /// <summary>Gets or sets the crop, or null.</summary>
    public string? Crop { get; set; }

    /// <summary>Gets or sets the watered days since planting or the last harvest.</summary>
    public int Days { get; set; }

    /// <summary>Gets or sets a value indicating whether a regrowing crop has been harvested before.</summary>
    public bool Harvested { get; set; }

    /// <summary>Gets or sets whether fertilizer was worked in.</summary>
    public bool Fertilized { get; set; }

    /// <summary>Gets or sets a value indicating whether mulch holds the water in.</summary>
    public bool Mulched { get; set; }

    /// <summary>Gets or sets a value indicating whether this planting has had its bone meal.</summary>
    public bool Fed { get; set; }
}

/// <summary>What the crop in a tilled tile looks like.</summary>
internal static class SoilStateExtensions
{
    extension(SoilState soil)
    {
        /// <summary>Gets whether what grows here is ready to be picked: a regrowing plant is ripe again sooner than it first was.</summary>
        /// <param name="info">The crop that grows here.</param>
        /// <returns>True when it is ripe.</returns>
        public bool Ripe(CropInfo info)
            => soil.Days >= (soil.Harvested ? info.Regrow : info.Days);

        /// <summary>Gets whether a watering would do a plant here any good: it is dry, still growing and, out of doors, in its season.</summary>
        /// <param name="catalog">The catalog of crops.</param>
        /// <param name="season">The season.</param>
        /// <param name="indoors">Whether the plant is under glass, where every season will do.</param>
        /// <returns>True when it is worth watering.</returns>
        public bool Thirsts(ICatalog catalog, Season season, bool indoors)
            => soil is { Watered: false, Crop: { } crop } && !soil.Ripe(catalog.Crops[crop]) && (indoors || catalog.Crops[crop].Seasons.Contains(season));

        /// <summary>Gets the name of the sprite showing the crop as it grows, or null when nothing grows there.</summary>
        /// <param name="catalog">The catalog of crops.</param>
        /// <returns>The sprite name, made of the crop and its stage from 0 (just sown) to 3 (ripe).</returns>
        public string? CropSprite(ICatalog catalog)
        {
            if (soil.Crop is not { } crop)
            {
                return null;
            }

            CropInfo info = catalog.Crops[crop];
            int needed = soil.Harvested ? info.Regrow : info.Days;
            int stage = soil.Days >= needed ? 3 : soil.Harvested ? 2 : soil.Days == 0 ? 0 : soil.Days * 2 < needed ? 1 : 2;
            return $"crop_{crop}_{stage}";
        }
    }
}
