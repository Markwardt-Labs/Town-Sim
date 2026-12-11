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
