namespace Markwardt.TownSim;

/// <summary>The lasting effects a brew out of the cauldron can give.</summary>
internal enum BrewKind
{
    /// <summary>No effect.</summary>
    None,

    /// <summary>Monsters, ore veins and wild finds often give extra.</summary>
    Fortune,

    /// <summary>Hurts are lighter.</summary>
    Stoneskin,

    /// <summary>Energy trickles back.</summary>
    Wellspring,

    /// <summary>Swimming under the sea is almost as quick as walking.</summary>
    Gills,

    /// <summary>Quenching lava takes next to no effort.</summary>
    Coldfire,

    /// <summary>Fish bite sooner.</summary>
    Lure,

    /// <summary>Walking is much faster.</summary>
    Quicksilver,

    /// <summary>Weapons and arrows hit much harder.</summary>
    Ogre,
}
