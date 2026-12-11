namespace Markwardt.TownSim;

/// <summary>Neighbors losing what they treasure, for the farmers to find and bring back.</summary>
internal interface IKeepsakes
{
    /// <summary>Lets someone lose their keepsake, or one long missing turn up again.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Picks a lost keepsake up off the ground.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The finder.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile it lies on.</param>
    void Find(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Gives a found keepsake back to its owner, who is being talked to.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who hands it over.</param>
    /// <param name="villager">The owner.</param>
    void Return(ISimContext context, PlayerState player, string villager);
}

/// <inheritdoc />
internal sealed class Keepsakes(IPathfinder pathfinder) : IKeepsakes
{
    private readonly int patience = 7;

    private readonly int reward = 150;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.LostBy is { } owner)
        {
            // One already picked up is no longer missing, so it waits for its finder however long they take.
            if (world.LostFound)
            {
                return;
            }

            if (world.Day - world.LostDay >= patience)
            {
                Remove(context);
                world.LostBy = null;
                context.Toast(null, $"{context.Catalog.Villager(owner)!.Name} turned up their {Thing(context, owner)} after all.");
            }
            else if (Lying(context) is null)
            {
                // Something has since been built or put where it lay, so it has been kicked elsewhere.
                Drop(context, owner);
            }

            return;
        }

        List<string> owners = [.. context.Catalog.Keepsakes.Select(keepsake => keepsake.Villager).Where(id => context.State.Villagers[id].Arrived)];

        if (world.Day < 3 || owners.Count == 0 || context.Random.Next(4) != 0)
        {
            return;
        }

        string loser = owners[context.Random.Next(owners.Count)];

        if (!Drop(context, loser))
        {
            return;
        }

        world.LostBy = loser;
        world.LostDay = world.Day;
        world.LostFound = false;
        context.Announce($"{context.Catalog.Villager(loser)!.Name} has lost their {Thing(context, loser)} somewhere {Where(world.LostMap)}.");
    }

    /// <inheritdoc />
    public void Find(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map.ObjectAt(target) is not { Kind: ObjectKind.Keepsake } found)
        {
            return;
        }

        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);

        if (context.State.World.LostBy != found.Item)
        {
            return;
        }

        context.State.World.LostFound = true;
        context.Sound("pick", map.Id, target.X, target.Y);
        context.Toast(null, $"{player.Name} found {context.Catalog.Villager(found.Item)!.Name}'s {Thing(context, found.Item)}. Take it back to them.");
    }

    /// <inheritdoc />
    public void Return(ISimContext context, PlayerState player, string villager)
    {
        WorldFacts world = context.State.World;

        if (player.Conversation?.Villager != villager || world.LostBy != villager || !world.LostFound
            || context.Catalog.Keepsakes.FirstOrDefault(known => known.Villager == villager) is not { } keepsake)
        {
            return;
        }

        VillagerState owner = context.State.Villagers[villager];
        Relationship bond = player.Relationship(villager);
        bond.Points = Math.Min(2500, bond.Points + 125);
        world.Money += reward;
        world.Count("keepsakes");
        world.LostBy = null;
        owner.Remember($"{player.Name} brought back your {keepsake.Name} when you had lost it.");
        owner.Bubble = keepsake.Thanks;
        owner.BubbleSeconds = 6;
        context.Sound("catch", player.Map, player.X, player.Y);
        context.Effect("heart", player.Map, owner.X, owner.Y - 1.6f);
        context.Toast(null, $"{player.Name} returned the {keepsake.Name}: {context.Catalog.Villager(villager)!.Name} presses {reward}g on you.");
    }

    private string Thing(ISimContext context, string villager)
        => context.Catalog.Keepsakes.First(keepsake => keepsake.Villager == villager).Name;

    private string Where(string map)
        => map switch
        {
            "settlement" => "around the farm",
            "isle" => "on Gull Isle",
            "coast" => "on the coast",
            "river" => "by the river",
            "frostpeak" => "on Frostpeak",
            "volcano" => "on the volcano",
            "headland" => "on Gannet Head",
            "seacave" => "in the sea cave",
            "hollow" => "in the steaming hollow",
            _ => $"in the {map}",
        };

    private MapObject? Lying(ISimContext context)
        => context.State.Maps.TryGetValue(context.State.World.LostMap, out MapState? map) && map.ObjectAt(map.CellAt(context.State.World.LostCell)) is { Kind: ObjectKind.Keepsake } found ? found : null;

    private void Remove(ISimContext context)
    {
        if (Lying(context) is not null)
        {
            MapState map = context.State.Maps[context.State.World.LostMap];
            map.Objects.Remove(context.State.World.LostCell);
            context.Touch(map, map.CellAt(context.State.World.LostCell));
        }
    }

    // Somewhere out of doors that the farmers have opened up and can walk to.
    private bool Drop(ISimContext context, string owner)
    {
        List<string> open = [.. context.State.World.Cleared
            .Select(id => context.Catalog.Obstacles.First(obstacle => obstacle.Id == id).Area)
            .Where(area => !area.IsUnderground && context.State.Maps.ContainsKey(area))
            .Append("settlement")
            .Order(StringComparer.Ordinal)];
        MapState map = context.State.Maps[open[context.Random.Next(open.Count)]];
        Cell start = map.Places.TryGetValue("spawn", out Cell spawn) ? spawn : map.Places["plaza"];

        for (int attempt = 0; attempt < 60; attempt++)
        {
            Cell cell = new(context.Random.Next(1, map.Width - 1), context.Random.Next(1, map.Height - 1));

            if (map.IsBlocked(cell) || map.GroundAt(cell) is Ground.Ice or Ground.Spring or Ground.Basalt or Ground.Onsen || map.ObjectAt(cell) is not null || map.BuildingAt(cell) is not null
                || map.SoilAt(cell) is not null || pathfinder.Find(map, start, cell).Count == 0)
            {
                continue;
            }

            map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Keepsake, Item = owner, Health = 1 };
            context.Touch(map, cell);
            context.State.World.LostMap = map.Id;
            context.State.World.LostCell = map.Index(cell);
            return true;
        }

        return false;
    }
}
