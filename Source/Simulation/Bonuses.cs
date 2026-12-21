namespace Markwardt.TownSim;

/// <summary>Adds up everything that gives a farmer one effect: the gear worn, the sets it completes, the perks chosen and what the settlement has built.</summary>
internal static class BonusExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Counts the pieces of a set that are worn.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="set">The set.</param>
        /// <returns>How many of its pieces are worn.</returns>
        public int Worn(PlayerState player, GearSet set)
            => new[] { player.Ring, player.Hat, player.Boots, player.Armor, player.Tackle }.OfType<string>().Count(set.Pieces.Contains);

        /// <summary>Adds up what a farmer's own gear, sets and perks give of one effect.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="effect">The effect.</param>
        /// <returns>The amount, or 0 when nothing gives it.</returns>
        public int Bonus(PlayerState player, GearEffect effect)
            => catalog.Worn(player, effect)
                + player.Perks.Sum(perk => catalog.Bonuses.TryGetValue(perk, out IReadOnlyList<BonusInfo>? given) ? given.Where(bonus => bonus.Effect == effect).Sum(bonus => bonus.Amount) : 0)
                + catalog.Enchants.Where(enchant => player.Enchanted(enchant.Id)).Sum(enchant => catalog.Bonuses.TryGetValue(enchant.Id, out IReadOnlyList<BonusInfo>? given) ? given.Where(bonus => bonus.Effect == effect).Sum(bonus => bonus.Amount) : 0)
                + catalog.GearSets.Where(set => set.Bonus.Effect == effect && catalog.Worn(player, set) >= set.Needed).Sum(set => set.Bonus.Amount);

        /// <summary>Adds up what the settlement's great works, buildings and finished shared projects give of one effect.</summary>
        /// <param name="world">The settlement.</param>
        /// <param name="effect">The effect.</param>
        /// <returns>The amount, or 0 when nothing built gives it.</returns>
        public int Civic(WorldFacts world, GearEffect effect)
            => world.Works.Concat(world.Projects).Concat(world.Crew.Values.Where(crew => crew.Finished > 0).Select(crew => "crew:" + crew.Id))
                .Concat(world.Furnished.Select(set => "set:" + set)).Concat(world.Rooms.SelectMany(room => Enumerable.Range(1, room.Value).Select(level => $"room:{room.Key}_{level}")))
                .Sum(source => catalog.Bonuses.TryGetValue(source, out IReadOnlyList<BonusInfo>? given) ? given.Where(bonus => bonus.Effect == effect).Sum(bonus => bonus.Amount) : 0);
    }

    extension(ISimContext context)
    {
        /// <summary>Adds up everything that gives a farmer one effect.</summary>
        /// <param name="player">The farmer, or null for none.</param>
        /// <param name="effect">The effect.</param>
        /// <returns>The amount.</returns>
        public int Bonus(PlayerState? player, GearEffect effect)
            => (player is null ? 0 : context.Catalog.Bonus(player, effect)) + context.Catalog.Civic(context.State.World, effect);

        /// <summary>Works out how much more a farmer's gear and perks, and the settlement's works, fetch for a kind of item, in hundredths.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="item">The item sold.</param>
        /// <returns>The premium.</returns>
        public int Premium(PlayerState player, ItemInfo item)
            => item.Kind switch
            {
                ItemKind.Produce => context.Bonus(player, GearEffect.CropPrice),
                ItemKind.Fish => context.Bonus(player, GearEffect.FishPrice),
                ItemKind.Forage => context.Bonus(player, GearEffect.ForagePrice),
                ItemKind.Gem or ItemKind.Artifact => context.Bonus(player, GearEffect.GemPrice),
                ItemKind.Food => context.Bonus(player, GearEffect.FoodPrice),
                ItemKind.Artisan or ItemKind.AnimalGood => context.Bonus(player, GearEffect.ArtisanPrice),
                _ => 0,
            };

        /// <summary>Takes a chance that one effect gives, in hundredths.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="effect">The effect.</param>
        /// <returns>True when luck was with them.</returns>
        public bool Chance(PlayerState player, GearEffect effect)
            => context.Bonus(player, effect) is > 0 and int chance && context.Random.Next(100) < chance;
    }
}
