namespace Markwardt.TownSim;

/// <summary>The kinds of thing that occupy a tile.</summary>
internal enum ObjectKind
{
    /// <summary>A grown tree.</summary>
    Tree,

    /// <summary>A young tree.</summary>
    Sapling,

    /// <summary>What is left of a felled tree.</summary>
    Stump,

    /// <summary>A bush.</summary>
    Bush,

    /// <summary>A rock.</summary>
    Rock,

    /// <summary>A rock with ore in it; the item says which.</summary>
    Ore,

    /// <summary>Weeds.</summary>
    Weed,

    /// <summary>Something to pick up; the item says which.</summary>
    Forage,

    /// <summary>Something a player placed; the item says what.</summary>
    Placed,

    /// <summary>Furniture and other scenery; the item names the sprite.</summary>
    Scenery,

    /// <summary>A place to sleep.</summary>
    Bed,

    /// <summary>The way down to the next mine floor.</summary>
    LadderDown,

    /// <summary>The bin that buys what is dropped in.</summary>
    ShippingBin,

    /// <summary>The board with the neighbors' requests.</summary>
    Board,

    /// <summary>A chest of finds that opens once.</summary>
    Treasure,

    /// <summary>Part of an obstacle; the item says which.</summary>
    Obstacle,

    /// <summary>A planted fruit tree; the item is its fruit.</summary>
    FruitTree,

    /// <summary>Disturbed earth hiding something, for a hoe.</summary>
    DigSpot,

    /// <summary>Part of a crop grown enormous over nine tiles; the item is the crop.</summary>
    GiantCrop,
}
