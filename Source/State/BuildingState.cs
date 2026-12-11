namespace Markwardt.TownSim;

/// <summary>A building standing on a map.</summary>
internal sealed class BuildingState
{
    /// <summary>Gets or sets the identifier: "home", "house_" and a villager, or a project.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the sprite.</summary>
    public string Sprite { get; set; } = "";

    /// <summary>Gets or sets the left column of the footprint.</summary>
    public int X { get; set; }

    /// <summary>Gets or sets the top row of the footprint.</summary>
    public int Y { get; set; }

    /// <summary>Gets or sets the footprint width.</summary>
    public int Width { get; set; }

    /// <summary>Gets or sets the footprint height.</summary>
    public int Height { get; set; }

    /// <summary>Gets the tile in front of the door.</summary>
    [JsonIgnore]
    public Cell Door => new(X + (Width / 2), Y + Height - 1);

    /// <summary>Gets whether the footprint covers a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when covered.</returns>
    public bool Covers(Cell cell)
        => cell.X >= X && cell.X < X + Width && cell.Y >= Y && cell.Y < Y + Height;
}
