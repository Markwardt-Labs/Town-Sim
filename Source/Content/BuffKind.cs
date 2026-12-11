namespace Markwardt.TownSim;

/// <summary>The lasting effects a meal can give.</summary>
internal enum BuffKind
{
    /// <summary>No effect.</summary>
    None,

    /// <summary>Walking is faster.</summary>
    Speed,

    /// <summary>The sword hits harder.</summary>
    Might,

    /// <summary>Fish put up less of a fight.</summary>
    Angler,

    /// <summary>Rock breaks faster and gives up more ore and gems.</summary>
    Miner,
}
