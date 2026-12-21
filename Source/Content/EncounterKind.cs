namespace Markwardt.TownSim;

/// <summary>The kinds of wayfarer, find or trouble that an area can have on a given day, each with a look of its own.</summary>
internal enum EncounterKind
{
    /// <summary>A traveling seller with the stock of the country.</summary>
    Pedlar,

    /// <summary>An animal that has strayed from where it belongs.</summary>
    Stray,

    /// <summary>A traveler who needs a hand.</summary>
    Wounded,

    /// <summary>Armed strangers across the road.</summary>
    Ambush,

    /// <summary>A strange stone, shrine or obelisk.</summary>
    Obelisk,

    /// <summary>A ring where something small bargains.</summary>
    Fairy,

    /// <summary>A pack of beasts, with a hard one among them.</summary>
    Pack,

    /// <summary>Something the weather has brought.</summary>
    Omen,

    /// <summary>A ruined room with something left in it.</summary>
    Ruin,

    /// <summary>A hunter's or traveler's camp.</summary>
    Camp,

    /// <summary>A hermit with a riddle.</summary>
    Hermit,

    /// <summary>A circle of toadstools or a patch of strange growth.</summary>
    Circle,

    /// <summary>A bottle with a message.</summary>
    Bottle,
}
