namespace Markwardt.TownSim;

/// <summary>What a neighbor's kindness does.</summary>
internal enum KindnessKind
{
    /// <summary>Hands over an item.</summary>
    Gift,

    /// <summary>Waters every tilled tile on the farm and in the greenhouse.</summary>
    Water,

    /// <summary>Restores health and energy.</summary>
    Heal,

    /// <summary>Adds to the hay store.</summary>
    Hay,

    /// <summary>Brings every working machine a day further on.</summary>
    Hurry,

    /// <summary>Pets every farm animal and pet.</summary>
    Groom,

    /// <summary>Makes weapons hit harder until the day ends.</summary>
    Drill,

    /// <summary>Lets every song already played today be played once more.</summary>
    Encore,

    /// <summary>Lights the headland's beacon for tonight, if it is not lit already.</summary>
    Beacon,

    /// <summary>Draws a hot bath that leaves the glow of a long soak, if it has not been had today.</summary>
    Towel,
}
