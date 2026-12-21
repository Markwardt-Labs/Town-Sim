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

    /// <summary>Hurts are lighter.</summary>
    Guard,

    /// <summary>Health comes back little by little.</summary>
    Vigor,

    /// <summary>Hunger comes on slower.</summary>
    Hearty,

    /// <summary>Rare finds turn up more often.</summary>
    Fortune,

    /// <summary>Heat harms less.</summary>
    Warmth,

    /// <summary>Cold harms less.</summary>
    Coolness,

    /// <summary>The dark harms less.</summary>
    Sight,
}

/// <summary>Questions asked of a lasting effect.</summary>
internal static class BuffKindExtensions
{
    extension(BuffKind buff)
    {
        /// <summary>Gets the name of its picture.</summary>
        public string Icon => "ui_buff_" + buff.ToString().ToLowerInvariant();

        /// <summary>Gets what it does, as the pack and an item's description tell it.</summary>
        public string Telling => buff switch
        {
            BuffKind.Speed => "Quickens your step",
            BuffKind.Might => "Strengthens your blows",
            BuffKind.Angler => "Calms the fish",
            BuffKind.Miner => "Sharpens your eye for ore",
            BuffKind.Guard => "Blows hurt less",
            BuffKind.Vigor => "Mends you over time",
            BuffKind.Hearty => "Hunger comes slower",
            BuffKind.Fortune => "Rare finds turn up more",
            BuffKind.Warmth => "Heat harms less",
            BuffKind.Coolness => "Cold harms less",
            BuffKind.Sight => "The dark harms less",
            _ => "",
        };

        /// <summary>Gets the words shown as the effect sets in.</summary>
        public string Feeling => buff switch
        {
            BuffKind.Speed => "You feel light on your feet.",
            BuffKind.Might => "You feel strong.",
            BuffKind.Angler => "The fish seem less wily.",
            BuffKind.Miner => "Your eyes catch every glint of ore.",
            BuffKind.Guard => "You feel well guarded.",
            BuffKind.Vigor => "You feel your wounds knit.",
            BuffKind.Hearty => "You feel well fed.",
            BuffKind.Fortune => "You feel lucky.",
            BuffKind.Warmth => "A warmth settles in you.",
            BuffKind.Coolness => "A coolness settles in you.",
            BuffKind.Sight => "The dark looks thinner.",
            _ => "",
        };
    }
}
