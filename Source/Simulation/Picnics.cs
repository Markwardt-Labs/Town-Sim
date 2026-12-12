namespace Markwardt.TownSim;

/// <summary>Picnics: dishes set out on a blanket for whoever sits down to it, and better for being shared.</summary>
internal interface IPicnics
{
    /// <summary>Sets the dish in a farmer's hand out on a blanket.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map they are on.</param>
    /// <param name="target">The blanket's tile.</param>
    /// <param name="blanket">What stands there.</param>
    /// <returns>True when a dish was set out; false when this is no blanket, there is no dish in hand or no room left for one.</returns>
    bool Lay(ISimContext context, PlayerState player, MapState map, Cell target, MapObject blanket);

    /// <summary>Gives whoever has settled on a blanket one helping of what is set out.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map they are on.</param>
    /// <param name="target">The blanket's tile.</param>
    /// <param name="blanket">What stands there.</param>
    void Help(ISimContext context, PlayerState player, MapState map, Cell target, MapObject blanket);
}

/// <inheritdoc />
internal sealed class Picnics(IEating eating, ISocial social) : IPicnics
{
    private readonly int places = 4;
    private readonly float near = 3;
    private readonly int companionable = 150;
    private readonly int friendship = 10;
    private readonly float savoring = 2.4f;

    /// <inheritdoc />
    public bool Lay(ISimContext context, PlayerState player, MapState map, Cell target, MapObject blanket)
    {
        if (blanket.Item != "picnic_blanket" || player.Held is not { } held || context.Catalog.Items[held].Kind != ItemKind.Food)
        {
            return false;
        }

        blanket.Contents ??= [.. Enumerable.Repeat<ItemStack?>(null, places)];
        int empty = blanket.Contents.FindIndex(dish => dish is null);

        if (empty < 0)
        {
            context.Toast(player.Id, "There is no more room on the blanket.");
            return false;
        }

        blanket.Contents[empty] = new ItemStack { Item = held, Count = 1 };
        ItemStack stack = player.Inventory[player.Selected]!;
        stack.Count--;

        if (stack.Count <= 0)
        {
            player.Inventory[player.Selected] = null;
        }

        context.Touch(map, target);
        context.Sound("pick", map.Id, target.X, target.Y);
        return true;
    }

    /// <inheritdoc />
    public void Help(ISimContext context, PlayerState player, MapState map, Cell target, MapObject blanket)
    {
        if (blanket.Item != "picnic_blanket" || blanket.Contents is not { } dishes || dishes.All(dish => dish is null))
        {
            return;
        }

        int slot = dishes.FindLastIndex(dish => dish is not null && eating.Wants(context, player, context.Catalog.Items[dish.Item]));

        if (slot < 0)
        {
            context.Toast(player.Id, "You are too full for the picnic just now.");
            return;
        }

        ItemInfo food = context.Catalog.Items[dishes[slot]!.Item];
        bool friend = context.Active.Any(other => other != player && other.Map == player.Map && other.Activity != PlayerActivity.Downed && Away(player, other.X, other.Y) <= near);
        VillagerState? neighbor = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == player.Map && Away(player, villager.X, villager.Y) <= near)
            .OrderBy(villager => Away(player, villager.X, villager.Y))
            .FirstOrDefault();
        bool company = friend || neighbor is not null;

        dishes[slot] = null;
        context.Touch(map, target);
        eating.Swallow(context, player, food, company ? companionable : 100);
        // A picnic is not bolted down.
        player.Do(PlayerAct.Eating, savoring, food.Id);
        context.Toast(player.Id, company ? $"Food is better shared: you enjoy the {food.Name.ToLowerInvariant()}." : $"You help yourself to the {food.Name.ToLowerInvariant()}.");

        if (neighbor is null || player.Picnicked == context.State.World.Day)
        {
            return;
        }

        player.Picnicked = context.State.World.Day;
        social.Befriend(player, neighbor.Id, friendship);
        neighbor.Bubble = "What a spread! This is the life.";
        neighbor.BubbleSeconds = 6;
        context.Effect("heart", player.Map, neighbor.X, neighbor.Y - 1.4f);
    }

    private float Away(PlayerState player, float x, float y)
        => MathF.Max(MathF.Abs(x - player.X), MathF.Abs(y - player.Y));
}
