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

/// <summary>Questions asked of a lasting effect.</summary>
internal static class BuffKindExtensions
{
    extension(BuffKind buff)
    {
        /// <summary>Gets what it does, as the pack and an item's description tell it.</summary>
        public string Telling => buff switch { BuffKind.Speed => "Quickens your step", BuffKind.Might => "Strengthens your blows", BuffKind.Angler => "Calms the fish", BuffKind.Miner => "Sharpens your eye for ore", _ => "" };
    }
}
