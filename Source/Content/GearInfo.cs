namespace Markwardt.TownSim;

/// <summary>What a piece of gear does, in data: one effect and how much of it.</summary>
internal sealed record GearInfo
{
    /// <summary>Gets the item that is worn.</summary>
    public required string Item { get; init; }

    /// <summary>Gets what it does.</summary>
    public required GearEffect Effect { get; init; }

    /// <summary>Gets how much of it, in the unit the effect names.</summary>
    public required int Amount { get; init; }

    /// <summary>Gets what it does, in a few words, as the pack tells it.</summary>
    public required string Telling { get; init; }
}

/// <summary>Questions asked of what a farmer wears.</summary>
internal static class GearInfoExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Adds up what the ring, hat, boots, armor and tackle worn give of one effect.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="effect">The effect.</param>
        /// <returns>The amount, or 0 when nothing worn gives it.</returns>
        public int Worn(PlayerState player, GearEffect effect)
            => new[] { player.Ring, player.Hat, player.Boots, player.Armor, player.Tackle }.OfType<string>().Sum(item => catalog.Gear.TryGetValue(item, out GearInfo? gear) && gear.Effect == effect ? gear.Amount : 0);
    }
}
