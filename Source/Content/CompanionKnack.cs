namespace Markwardt.TownSim;

/// <summary>How a villager helps the farmer they are out with.</summary>
internal enum CompanionKnack
{
    /// <summary>Fights what comes close.</summary>
    Guard,

    /// <summary>Waters dry crops nearby.</summary>
    Water,

    /// <summary>Picks up wild things growing nearby.</summary>
    Forage,

    /// <summary>Gets more wood out of every tree felled.</summary>
    Timber,

    /// <summary>Gets more out of every rock broken.</summary>
    Stone,

    /// <summary>Brings the fish to the line sooner.</summary>
    Angler,

    /// <summary>Hands out food when strength runs low.</summary>
    Cook,

    /// <summary>Makes everything practiced stick better.</summary>
    Study,

    /// <summary>Empties the machines nearby that have finished.</summary>
    Tinker,

    /// <summary>Hums a monster that comes close to sleep for a moment.</summary>
    Lull,

    /// <summary>Makes brews drunk along the way last longer.</summary>
    Distill,

    /// <summary>Carries a lantern, so that monsters hurt less in the evening and underground.</summary>
    Lantern,

    /// <summary>Pours a cup of hot tea when the farmer is worn out or hurt, twice a day at most.</summary>
    Kettle,
}
