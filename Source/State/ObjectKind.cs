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

    /// <summary>The way down to the next floor of the mine or the barrow.</summary>
    LadderDown,

    /// <summary>The message board.</summary>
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

    /// <summary>A floor trap that springs in turn; the item names the kind.</summary>
    Trap,

    /// <summary>A jar that breaks for what is inside.</summary>
    Urn,

    /// <summary>Something a villager has lost, whose item names the villager.</summary>
    Keepsake,

    /// <summary>A snowman or a sandcastle, whose item says which and whose health how far it has been built.</summary>
    Figure,

    /// <summary>The foot of a rainbow, holding something until it is reached or the rainbow goes.</summary>
    RainbowEnd,

    /// <summary>The middle tile of a ring of toadstools, a tile across each way, to be danced in until the day ends.</summary>
    FairyRing,

    /// <summary>A pool the tide left behind, with something living in it.</summary>
    TidePool,

    /// <summary>The box outside a neighbor's home where their daily meal is left; the item is the box and the text the neighbor.</summary>
    Supplies,

    /// <summary>A fixed thing of a dungeon floor, such as a stele, a shrine or a hermit's pack, named by its item and read or used by interacting.</summary>
    Fixture,
}
