namespace Markwardt.TownSim;

/// <summary>What a found book of the library does for everyone, read from the rule it helps.</summary>
internal enum BookEffect
{
    /// <summary>Felled trees give more wood, by the amount.</summary>
    Timber,

    /// <summary>Breaking rock now and then gives one more stone, one time in the amount.</summary>
    Stone,

    /// <summary>Fish bite sooner, by the amount in percent.</summary>
    Bite,

    /// <summary>Wild things now and then come twice, one time in the amount.</summary>
    Forage,

    /// <summary>Monsters hurt less, by the amount in percent.</summary>
    Guard,

    /// <summary>A harvest now and then comes up double, one time in the amount.</summary>
    Harvest,

    /// <summary>Meals restore more, by the amount in percent.</summary>
    Meals,

    /// <summary>Everyone walks faster, by the amount in tenths of a tile a second.</summary>
    Stride,

    /// <summary>Everyone can hold more food, by the amount.</summary>
    Larder,

    /// <summary>Everyone has more health, by the amount.</summary>
    Health,

    /// <summary>Animals now and then give two of their goods, one time in the amount.</summary>
    Goods,

    /// <summary>Machines now and then yield one more, one time in the amount.</summary>
    Yield,

    /// <summary>One skill takes more practice from every deed, by the amount in percent.</summary>
    Practice,

    /// <summary>A watered crop now and then grows an extra day overnight, one time in the amount.</summary>
    Growth,

    /// <summary>A cracked geode now and then holds two of its find, one time in the amount.</summary>
    Geodes,

    /// <summary>A bite snags a sunken chest more often, by the amount in points of a hundred.</summary>
    Chests,

    /// <summary>Presents warm a neighbor more, by the amount in percent.</summary>
    Courtesy,

    /// <summary>A fussed-over farm animal grows fonder, by the amount more.</summary>
    Fondness,

    /// <summary>A harvested crop now and then leaves a seed to replant, one time in the amount.</summary>
    Seeds,

    /// <summary>Teaches the settlement the recipes it names when it is found.</summary>
    Recipes,
}
