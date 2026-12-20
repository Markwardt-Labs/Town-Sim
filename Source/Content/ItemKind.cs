namespace Markwardt.TownSim;

/// <summary>The broad category of an item, which decides how it can be used.</summary>
internal enum ItemKind
{
    /// <summary>A tool or weapon.</summary>
    Tool,

    /// <summary>A seed that is planted in tilled soil.</summary>
    Seed,

    /// <summary>A harvested crop.</summary>
    Produce,

    /// <summary>A building or crafting material.</summary>
    Resource,

    /// <summary>Something gathered from the wild.</summary>
    Forage,

    /// <summary>A caught fish.</summary>
    Fish,

    /// <summary>Something that fills the stomach or restores health.</summary>
    Food,

    /// <summary>An object that can be placed in the world.</summary>
    Placeable,

    /// <summary>A courtship token or other special item.</summary>
    Special,

    /// <summary>A young fruit tree to plant.</summary>
    Sapling,

    /// <summary>Something an animal gave.</summary>
    AnimalGood,

    /// <summary>Something made in a machine.</summary>
    Artisan,

    /// <summary>A cut or raw gemstone.</summary>
    Gem,

    /// <summary>An old thing dug out of the ground.</summary>
    Artifact,

    /// <summary>A ring, of which one can be worn.</summary>
    Ring,

    /// <summary>A netted insect.</summary>
    Bug,

    /// <summary>A hat, of which one can be worn.</summary>
    Hat,

    /// <summary>Something tied to a fishing line, of which one can be fitted.</summary>
    Tackle,

    /// <summary>Boots, of which one pair can be worn.</summary>
    Boots,

    /// <summary>Armor for the body, of which one piece can be worn.</summary>
    Armor,

    /// <summary>Something bottled out of a cauldron, which is drunk.</summary>
    Brew,

    /// <summary>A landscape painted at an easel, which is hung indoors, given or sold.</summary>
    Painting,
}
