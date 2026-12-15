namespace Markwardt.TownSim;

/// <summary>What a tile is made of.</summary>
internal enum Ground : byte
{
    /// <summary>Grass, which can be tilled.</summary>
    Grass,

    /// <summary>Bare dirt, which can be tilled.</summary>
    Dirt,

    /// <summary>A trodden path.</summary>
    Path,

    /// <summary>Sand.</summary>
    Sand,

    /// <summary>Water, which blocks the way and holds fish.</summary>
    Water,

    /// <summary>A stone floor.</summary>
    Stone,

    /// <summary>A wooden floor.</summary>
    Floor,

    /// <summary>A rug.</summary>
    Rug,

    /// <summary>An interior wall, which blocks the way.</summary>
    Wall,

    /// <summary>The dark outside a room, which blocks the way.</summary>
    Void,

    /// <summary>Cave floor.</summary>
    Cave,

    /// <summary>Cave rock, which blocks the way.</summary>
    CaveWall,

    /// <summary>Bridge planks.</summary>
    Bridge,

    /// <summary>The thin grass of the highlands.</summary>
    Alpine,

    /// <summary>Loose rock on a slope.</summary>
    Scree,

    /// <summary>The soft black ground of the marsh.</summary>
    Mud,

    /// <summary>The rippled sand of the desert.</summary>
    Dune,

    /// <summary>The flagstones of the Sunken Barrow.</summary>
    Sandstone,

    /// <summary>The barrow's walls, which block the way.</summary>
    SandWall,

    /// <summary>The snow of Frostpeak, which no season melts.</summary>
    Snow,

    /// <summary>Thick ice on a frozen lake, which can be walked.</summary>
    Ice,

    /// <summary>The shallow warm water of a hot spring, which can be waded.</summary>
    Spring,

    /// <summary>The weedy floor of the sea, on the sunken reef.</summary>
    Seabed,

    /// <summary>The drop into deep water at the reef, which blocks the way.</summary>
    Chasm,

    /// <summary>A crack in the sea floor that gives off bubbles of air.</summary>
    Vent,

    /// <summary>The warm ash of the volcano's slopes.</summary>
    Ash,

    /// <summary>The volcano's bare cliffs, which block the way.</summary>
    Crag,

    /// <summary>Molten rock, which blocks the way until it is quenched with a watering can.</summary>
    Lava,

    /// <summary>Lava that has been cooled to black stone, which can be walked.</summary>
    Basalt,

    /// <summary>The windswept turf on top of the headland.</summary>
    Heath,

    /// <summary>The pebbles of the headland's shore, which can be walked.</summary>
    Shingle,

    /// <summary>Sea cliff, which blocks the way.</summary>
    Cliff,

    /// <summary>The wet rock floor of a sea cave, which can be walked.</summary>
    Brine,

    /// <summary>The pale, warm rock and turf of the steaming hollow, which can be walked.</summary>
    Tuff,

    /// <summary>The hot water of a bathing pool in the steaming hollow, which can be waded and soaked in.</summary>
    Onsen,

    /// <summary>The rust-stained rock wall round the steaming hollow, which blocks the way.</summary>
    Bluff,

    /// <summary>The brass plate floor of the Undervault.</summary>
    Plating,

    /// <summary>The Undervault's riveted iron walls, which block the way.</summary>
    Bulkhead,
}
