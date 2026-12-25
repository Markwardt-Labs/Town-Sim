namespace Markwardt.TownSim;

/// <summary>An object drawn as part of a pose rather than held as an item.</summary>
internal enum Prop
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>A lute held across the body.</summary>
    Lute,

    /// <summary>A bow held out at arm's length, with its string and an arrow.</summary>
    Bow,

    /// <summary>A gold pan full of water, held at the waist in both hands.</summary>
    Pan,

    /// <summary>A tankard held in the right hand to drink from, seen tipped bottom first at the mouth when the pose's phase is above zero.</summary>
    Mug,

    /// <summary>A painter's palette in the left hand and a brush in the right, whose paint the pose's phase picks.</summary>
    Palette,
}
