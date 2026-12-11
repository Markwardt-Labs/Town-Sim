namespace Markwardt.TownSim;

/// <summary>How far a courtship between a player and a villager has gone.</summary>
internal enum RelationshipStatus
{
    /// <summary>Neighbors or friends.</summary>
    None,

    /// <summary>Courting.</summary>
    Dating,

    /// <summary>Married.</summary>
    Married,
}
