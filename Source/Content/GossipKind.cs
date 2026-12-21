namespace Markwardt.TownSim;

/// <summary>What a rumor is about, which decides how it begins and who it touches.</summary>
internal enum GossipKind
{
    /// <summary>Something the players did.</summary>
    Deed,

    /// <summary>Something that happened in the world.</summary>
    News,

    /// <summary>Something about two villagers' feelings for one another.</summary>
    Romance,

    /// <summary>Something about a quarrel or a rivalry.</summary>
    Quarrel,

    /// <summary>Something a villager would rather keep to themselves.</summary>
    Secret,
}
