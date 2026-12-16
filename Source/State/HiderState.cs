namespace Markwardt.TownSim;

/// <summary>One neighbor hiding in a game of hide and seek.</summary>
internal sealed class HiderState
{
    /// <summary>Gets or sets the villager.</summary>
    public string Villager { get; set; } = "";

    /// <summary>Gets or sets the map they hide on.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the area they hide in.</summary>
    public string Area { get; set; } = "";

    /// <summary>Gets or sets the tile of what they hide behind.</summary>
    public Cell Cover { get; set; }

    /// <summary>Gets or sets the open tile they stand on.</summary>
    public Cell Spot { get; set; }

    /// <summary>Gets or sets which side of the cover they lean out from, -1 for the left and 1 for the right, or 0 when they peek over the top.</summary>
    public int Side { get; set; }

    /// <summary>Gets or sets what they hide behind: "tree", "bush", "rock", "stump" or "building".</summary>
    public string Place { get; set; } = "";

    /// <summary>Gets or sets the building they hide behind, or null when it is something on a tile.</summary>
    public string? Building { get; set; }

    /// <summary>Gets or sets a value indicating whether they have been found.</summary>
    public bool Found { get; set; }

    /// <summary>Gets or sets the seconds one who has been found still stands where they hid.</summary>
    public float Linger { get; set; }
}
