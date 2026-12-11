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

    /// <summary>Something that restores energy or health.</summary>
    Food,

    /// <summary>An object that can be placed in the world.</summary>
    Placeable,

    /// <summary>A courtship token or other special item.</summary>
    Special,
}
