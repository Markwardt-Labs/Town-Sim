namespace Markwardt.TownSim;

/// <summary>Holding a treat on a stick over a campfire or a fireplace until it is done. Nothing ever burns.</summary>
internal interface IRoasting
{
    /// <summary>Starts toasting what is in a farmer's hand, when it is something that can be toasted.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, at a fire.</param>
    /// <returns>False when there is nothing to toast in hand, so that the fire does its other work.</returns>
    bool Start(ISimContext context, PlayerState player);

    /// <summary>Takes the treat off the fire, provided the farmer still holds it and still stands by one.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, whose time over the fire is up.</param>
    void Finish(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Roasting(ISocial social, ISkills skills) : IRoasting
{
    private readonly float time = 3.6f;
    private readonly float near = 3;
    private readonly int friendship = 10;

    /// <inheritdoc />
    public bool Start(ISimContext context, PlayerState player)
    {
        if (player.Held is not { } held || !context.Catalog.Roasts.TryGetValue(held, out string? done))
        {
            return false;
        }

        if (player.Act == PlayerAct.Roasting)
        {
            return true;
        }

        if (player.Inventory[player.Selected]!.Count > 1 && !player.Inventory.HasRoom(context.Catalog.Items[done]))
        {
            context.Toast(player.Id, "Your pack is full.");
            return true;
        }

        player.Mounted = false;
        player.ToastedInCompany = false;
        player.Do(PlayerAct.Roasting, time, held);
        context.Sound("sizzle", player.Map, player.X, player.Y);
        return true;
    }

    /// <inheritdoc />
    public void Finish(ISimContext context, PlayerState player)
    {
        // The hand may have moved on to something else, or the fire been taken up, since it was begun.
        if (player.Activity != PlayerActivity.Idle || player.Held is not { } held || held != player.ActItem
            || !context.Catalog.Roasts.TryGetValue(held, out string? done) || !ByFire(context.State.Maps[player.Map], player))
        {
            return;
        }

        ItemInfo treat = context.Catalog.Items[done];
        ItemStack stack = player.Inventory[player.Selected]!;

        if (stack.Count <= 1 && !player.Inventory.Any(other => other?.Item == done))
        {
            player.Inventory[player.Selected] = new ItemStack { Item = done, Count = 1 };
        }
        else
        {
            if (--stack.Count <= 0)
            {
                player.Inventory[player.Selected] = null;
            }

            if (!player.Inventory.Add(treat))
            {
                // The pack filled up while it cooked: the treat stays raw.
                player.Inventory[player.Selected] = new ItemStack { Item = held, Count = stack.Count + 1 };
                context.Toast(player.Id, "Your pack is full.");
                return;
            }
        }

        context.State.World.Count("roasts");
        List<PlayerState> beside = [.. context.Active.Where(other => other != player && other.Map == player.Map && other.Act == PlayerAct.Roasting && Away(player, other.X, other.Y) <= near)];

        // The first one done is no longer roasting when the others finish, so they are told now that they had company.
        foreach (PlayerState other in beside)
        {
            other.ToastedInCompany = true;
        }

        int practice = 8 + (treat.Price / 40);
        context.Cooked(player, done);
        skills.Practice(context, player, SkillKind.Cooking, player.ToastedInCompany || beside.Count > 0 ? practice * 2 : practice);
        context.Sound("pickup", player.Map, player.X, player.Y);
        context.Effect("steam", player.Map, player.X, player.Y - 1.2f);
        context.Toast(player.Id, $"{treat.Name}, done to a turn.");
        Share(context, player);
    }

    private void Share(ISimContext context, PlayerState player)
    {
        if (player.Toasted == context.State.World.Day)
        {
            return;
        }

        VillagerState? neighbor = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == player.Map && Away(player, villager.X, villager.Y) <= near)
            .OrderBy(villager => Away(player, villager.X, villager.Y))
            .FirstOrDefault();

        if (neighbor is null)
        {
            return;
        }

        player.Toasted = context.State.World.Day;
        social.Befriend(player, neighbor.Id, friendship);
        neighbor.Bubble = "Mmm, that smells wonderful.";
        neighbor.BubbleSeconds = 6;
        context.Effect("heart", player.Map, neighbor.X, neighbor.Y - 1.4f);
    }

    private bool ByFire(MapState map, PlayerState player)
    {
        Cell here = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));

        return Enumerable.Range(-2, 5).Any(y => Enumerable.Range(-2, 5).Any(x => map.ObjectAt(new Cell(here.X + x, here.Y + y)) is { Item: "campfire" or "fireplace" }));
    }

    private float Away(PlayerState player, float x, float y)
        => MathF.Max(MathF.Abs(x - player.X), MathF.Abs(y - player.Y));
}
