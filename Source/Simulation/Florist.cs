namespace Markwardt.TownSim;

/// <summary>Flowers stood in vases: what is put in and taken out, how they dry and what comes of a fine arrangement.</summary>
internal interface IFlorist
{
    /// <summary>Puts the flower in hand into a vase, or with no flower in hand takes the last one back out.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map the vase stands on.</param>
    /// <param name="target">Its tile.</param>
    /// <param name="vase">The vase.</param>
    void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject vase);

    /// <summary>Lets every arrangement stand a day longer.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Florist(ISocial social) : IFlorist
{
    private readonly int enough = 3;
    private readonly float reach = 6;
    private readonly int admiration = 10;
    private readonly int favorite = 25;

    /// <inheritdoc />
    public void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject vase)
    {
        if (!context.Catalog.Vases.TryGetValue(vase.Item, out int room))
        {
            return;
        }

        // A vase set down is given its places the first time it is used.
        if (vase.Contents is null)
        {
            vase.Contents = [.. Enumerable.Repeat<ItemStack?>(null, room)];
            context.Touch(map, target);
        }

        if (player.Held is { } held && context.Catalog.Blooms.ContainsKey(held))
        {
            Put(context, player, map, target, vase, held);
        }
        else
        {
            Take(context, player, map, target, vase);
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject vase) in map.Objects)
            {
                if (vase.Kind == ObjectKind.Placed && context.Catalog.Vases.ContainsKey(vase.Item) && vase.Blooms.Count > 0)
                {
                    vase.Age++;
                    context.Touch(map, map.CellAt(index));
                }
            }
        }
    }

    private void Put(ISimContext context, PlayerState player, MapState map, Cell target, MapObject vase, string bloom)
    {
        List<ItemStack?> held = vase.Contents!;

        // Dried stems make way for fresh ones, and are only ever thrown out for them, so that no stray touch loses a display.
        if (vase.IsDried)
        {
            held.Clear();
            held.AddRange(Enumerable.Repeat<ItemStack?>(null, context.Catalog.Vases[vase.Item]));
            context.Toast(player.Id, "You clear out the dried stems and start afresh.");
        }

        int empty = held.FindIndex(slot => slot is null);

        if (empty < 0)
        {
            context.Toast(player.Id, "There is no room for another stem.");
            return;
        }

        held[empty] = new ItemStack { Item = bloom, Count = 1 };
        ItemStack stack = player.Inventory[player.Selected]!;
        stack.Count--;

        if (stack.Count <= 0)
        {
            player.Inventory[player.Selected] = null;
        }

        vase.Age = 0;
        player.Do(PlayerAct.Using, 0.3f);
        context.Touch(map, target);
        context.Sound("rustle", map.Id, target.X, target.Y);
        context.Effect("leaf", map.Id, target.X + 0.5f, target.Y - 0.2f);

        if (vase.Blooms.Count >= enough)
        {
            Discover(context, map, target, vase);
            Admire(context, player, map, target, vase);
        }
    }

    private void Take(ISimContext context, PlayerState player, MapState map, Cell target, MapObject vase)
    {
        List<ItemStack?> held = vase.Contents!;

        if (vase.IsDried)
        {
            context.Toast(player.Id, "These have dried, and keep as they are. Hold a fresh flower to start again.");
            return;
        }

        int last = held.FindLastIndex(slot => slot is not null);

        if (last < 0)
        {
            context.Toast(player.Id, "Hold a flower to stand it here.");
            return;
        }

        if (!player.Inventory.Add(context.Catalog.Items[held[last]!.Item], 1))
        {
            context.Toast(player.Id, "Your pack is full.");
            return;
        }

        held[last] = null;
        context.Touch(map, target);
        context.Sound("pickup", map.Id, target.X, target.Y);
    }

    // Each named arrangement is paid for once in the life of the settlement, so taking flowers out and back earns nothing.
    private void Discover(ISimContext context, MapState map, Cell target, MapObject vase)
    {
        IReadOnlyList<string> blooms = vase.Blooms;
        WorldFacts world = context.State.World;

        foreach (ArrangementInfo arrangement in context.Catalog.Arrangements.Where(known => !world.Arrangements.Contains(known.Id) && known.Fits(blooms, context.Catalog.Vases[vase.Item], context.Catalog.Blooms)).ToList())
        {
            world.Arrangements.Add(arrangement.Id);
            world.Count("arrangements");
            world.Money += arrangement.Reward;
            context.Announce($"A new arrangement, {arrangement.Name}! Word of it brings {arrangement.Reward}g to the settlement.");
            context.Sound("fanfare", map.Id, target.X, target.Y);
        }
    }

    // The nearest neighbor stops to look, once in a day for each farmer, and more warmly at the flower they love best.
    private void Admire(ISimContext context, PlayerState player, MapState map, Cell target, MapObject vase)
    {
        if (player.Admired == context.State.World.Day)
        {
            return;
        }

        if (context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == map.Id && Away(target, villager.X, villager.Y) <= reach)
            .OrderBy(villager => Away(target, villager.X, villager.Y))
            .FirstOrDefault() is not { } neighbor)
        {
            return;
        }

        string fondest = context.Catalog.Villager(neighbor.Id)!.Bloom;
        bool loved = vase.Blooms.Contains(fondest);
        player.Admired = context.State.World.Day;
        social.Befriend(player, neighbor.Id, loved ? favorite : admiration);
        neighbor.Bubble = loved ? $"{context.Catalog.Items[fondest].Name}! My favorite. How did you know?" : "Now that is a lovely arrangement.";
        neighbor.BubbleSeconds = 6;
        context.Effect("heart", map.Id, neighbor.X, neighbor.Y - 1.4f);
    }

    private float Away(Cell target, float x, float y)
        => MathF.Max(MathF.Abs(x - target.X - 0.5f), MathF.Abs(y - target.Y - 0.5f));
}
