namespace Markwardt.TownSim;

/// <summary>What eating or drinking something does for a farmer, whether from their own pack or from a picnic.</summary>
internal interface IEating
{
    /// <summary>Tells whether there is any point in a farmer having something.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="food">What would be eaten.</param>
    /// <returns>False when they are full and it would do nothing else for them.</returns>
    bool Wants(ISimContext context, PlayerState player, ItemInfo food);

    /// <summary>Gives a farmer the good of something eaten; where it came from is for the caller to take it out of.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="food">What is eaten.</param>
    /// <param name="generosity">How much of its usual fill and health it gives, in percent.</param>
    void Swallow(ISimContext context, PlayerState player, ItemInfo food, int generosity = 100);

    /// <summary>Has a farmer with a lunch pail eat the first food in their pack the moment their stomach is empty.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <returns>True when something was eaten.</returns>
    bool Pack(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Eating(ILibrary library, IAlchemy alchemy) : IEating
{
    /// <inheritdoc />
    public bool Wants(ISimContext context, PlayerState player, ItemInfo food)
        => player.Wants(food);

    /// <inheritdoc />
    public void Swallow(ISimContext context, PlayerState player, ItemInfo food, int generosity = 100)
    {
        int percent = (player.Relish(food, context.Catalog.Lore(context.State.World, BookEffect.Meals)) + context.Catalog.Worn(player, GearEffect.MealFill)) * generosity / 100;
        int hungry = player.Fullness;
        player.Fill(food.Fill * percent / 100);
        player.Health = Math.Min(player.MaxHealth, player.Health + (food.Health * percent / 100));

        if (player.Fullness > hungry)
        {
            context.Effect("mend", player.Map, player.X, player.Y - 1.6f, player.Fullness - hungry);
        }

        if (food.Kind == ItemKind.Food)
        {
            library.Seek(context, player, "cookery");
            library.Seek(context, player, "salt");
        }

        context.Sound("eat", player.Map, player.X, player.Y);
        player.Do(PlayerAct.Eating, 2.05f, food.Id);
        alchemy.Drink(context, player, food.Id);

        // More of a boost already running never cuts it short, as one wished for lasts all day.
        float lasts = player.Perks.Contains("gourmet") ? 1560 : context.State.Phase.BoostEnds;

        WorldFacts world = context.State.World;

        int sharper = context.Catalog.Worn(player, GearEffect.MealPotency);

        foreach ((MealBuff buff, int index) in food.Buffs.Select((buff, index) => (buff, index)))
        {
            bool ward = buff.Kind is BuffKind.Warmth or BuffKind.Coolness or BuffKind.Sight;
            float until = ward && player.Perks.Contains("hearthkeeper") ? 1560 : lasts;
            int longer = buff.Kind == BuffKind.Hearty ? context.Catalog.Worn(player, GearEffect.HeartyLong) : ward ? context.Catalog.Worn(player, GearEffect.WardLong) : 0;
            until = longer > 0 && until < 1560 ? Math.Min(1560, context.State.Minutes + ((until - context.State.Minutes) * (100 + longer) / 100)) : until;
            player.Feed(buff.Kind, Math.Min(3, buff.Potency + (index == 0 ? sharper : 0)), until, context.State.Minutes);
            context.Toast(player.Id, buff.Kind.Feeling);
            string tally = "meal_" + buff.Kind.ToString().ToLowerInvariant();

            if (world.Total(tally) == 0)
            {
                world.Count("buff_kinds");
            }

            world.Count(tally);

            if (ward)
            {
                world.Count("meal_wards");
            }
        }

        if (food.Buffs.Count > 0)
        {
            world.Count("buffed_meals");
        }

        if (food.Buffs.Count == 3)
        {
            world.Count("triple_meals");
        }

        if (hungry == 0 && player.Fullness > 0)
        {
            world.Count("starved_fed");
        }
    }

    /// <inheritdoc />
    public bool Pack(ISimContext context, PlayerState player)
    {
        if (player.Fullness > 0 || player.Activity is PlayerActivity.Downed or PlayerActivity.Sleeping || context.Catalog.Worn(player, GearEffect.Pail) <= 0)
        {
            return false;
        }

        ItemInfo? food = player.Inventory.Where(stack => stack is not null).Select(stack => context.Catalog.Items[stack!.Item]).Where(item => item.Kind == ItemKind.Food && item.Fill > 0).OrderByDescending(item => item.Buffs.Count).ThenByDescending(item => item.Fill).FirstOrDefault();

        if (food is null || !player.Inventory.Remove(food.Id, 1))
        {
            return false;
        }

        Swallow(context, player, food);
        context.Toast(player.Id, "The lunch pail is opened.");
        return true;
    }
}
