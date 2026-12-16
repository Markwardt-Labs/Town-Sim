namespace Markwardt.TownSim;

/// <summary>How the settlement grows: newcomers, obstacles, shared projects and homes.</summary>
internal interface ISettlement
{
    /// <summary>Gets whether what a villager is waiting for has happened.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True when they could move in.</returns>
    bool IsEligible(ISimContext context, string villager);

    /// <summary>Moves a villager in.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>False when they are not eligible or already live here.</returns>
    bool Welcome(ISimContext context, string villager);

    /// <summary>Moves in at most one villager who has waited since an earlier day.</summary>
    /// <param name="context">The game.</param>
    void CheckArrivals(ISimContext context);

    /// <summary>Clears an obstacle, paid for from what the players on hand carry.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked.</param>
    /// <param name="obstacle">The obstacle.</param>
    void Clear(ISimContext context, PlayerState player, string obstacle);

    /// <summary>Builds a shared project.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked.</param>
    /// <param name="project">The project.</param>
    void Build(ISimContext context, PlayerState player, string project);

    /// <summary>Takes money from the purse and materials from whoever is playing, if between them they have enough.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked, whose pack is drawn on first.</param>
    /// <param name="materials">The items wanted.</param>
    /// <param name="gold">The money wanted.</param>
    /// <returns>False, with nothing taken, when something is short.</returns>
    bool Pay(ISimContext context, PlayerState player, IReadOnlyDictionary<string, int> materials, int gold);

    /// <summary>Puts a cost into words.</summary>
    /// <param name="context">The game.</param>
    /// <param name="materials">The items.</param>
    /// <param name="gold">The money.</param>
    /// <returns>The words.</returns>
    string Price(ISimContext context, IReadOnlyDictionary<string, int> materials, int gold);

    /// <summary>Stands a building on a map, clearing wild growth from its ground and setting what farmers put there down beside it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="building">The building.</param>
    void Erect(ISimContext context, MapState map, BuildingState building);

    /// <summary>Raises the settlement and the homes to match what has been achieved.</summary>
    /// <param name="context">The game.</param>
    void Grow(ISimContext context);

    /// <summary>Gets what players can do next, for the journal and the director.</summary>
    /// <param name="context">The game.</param>
    /// <returns>One line per open goal.</returns>
    IReadOnlyList<string> Goals(ISimContext context);
}

/// <inheritdoc />
internal sealed class Settlement(IMapGenerator generator) : ISettlement
{
    /// <inheritdoc />
    public bool IsEligible(ISimContext context, string villager)
    {
        WorldFacts world = context.State.World;
        bool Here(string id) => context.State.Villagers[id].Arrived;

        return villager switch
        {
            "pell" => world.Day <= 1,
            "rowan" => world.Total("wood") >= 20,
            "marigold" => world.Total("harvest") >= 4,
            "bram" => Here("rowan") && world.Total("stone") >= 40,
            "sable" => world.Cleared.Contains("log"),
            "finn" => world.Cleared.Contains("bridge"),
            "elowen" => world.Cleared.Contains("log") && world.Total("forage") >= 8,
            "juniper" => context.State.Villagers.Values.Count(other => other.Arrived && other.Id != "pell") >= 4 && world.Projects.Contains("well"),
            "cassius" => world.Total("depth") >= 5,
            "hazel" => Here("marigold") && world.Total("harvest") >= 12,
            "tamsin" => Here("bram") && world.Total("bars") >= 3,
            "wren" => Here("hazel") && world.Total("animal_goods") >= 5,
            "orrin" => Here("bram") && world.Total("depth") >= 8,
            "samira" => world.Cleared.Contains("dunegate"),
            "ione" => world.Tier >= 3 && Here("cassius"),
            "lark" => world.Projects.Contains("tavern") && Here("juniper"),
            "odile" => Here("elowen") && world.Total("depth") >= 6,
            "teasel" => Here("tamsin") && world.Total("woven") >= 3,
            "halvard" => world.Cleared.Contains("seastair"),
            "yarrow" => world.Cleared.Contains("hollowfall"),
            _ => false,
        };
    }

    /// <inheritdoc />
    public bool Welcome(ISimContext context, string villager)
    {
        if (!context.State.Villagers.TryGetValue(villager, out VillagerState? state) || state.Arrived || !IsEligible(context, villager))
        {
            return false;
        }

        VillagerInfo info = context.Catalog.Villager(villager)!;
        Cell door = generator.DoorOf(villager);
        state.Arrived = true;
        state.ArrivalDay = context.State.World.Day;
        state.HomeTier = 0;
        state.Map = "settlement";
        state.X = door.X + 0.5f;
        state.Y = door.Y + 1.5f;
        MapState map = context.State.MapOf("settlement")!;
        Raise(context, map, generator.House("house_" + villager, "house_" + villager, 0, door));
        context.Announce($"{info.Name} the {info.Role.ToLowerInvariant()} has moved to {context.State.World.Name}!");
        Mail(context, info.Name, $"I have pitched my tent. Come and say hello. {info.Offers}");
        Grow(context);
        return true;
    }

    /// <inheritdoc />
    public void CheckArrivals(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (VillagerInfo info in context.Catalog.Villagers)
        {
            VillagerState state = context.State.Villagers[info.Id];

            if (!state.Arrived && state.EligibleDay == 0 && IsEligible(context, info.Id))
            {
                state.EligibleDay = world.Day;
            }
        }

        if (context.State.Villagers.Values.Any(state => state.Arrived && state.ArrivalDay == world.Day))
        {
            return;
        }

        VillagerInfo? waiting = context.Catalog.Villagers.FirstOrDefault(info => context.State.Villagers[info.Id] is { Arrived: false, EligibleDay: > 0 } state && state.EligibleDay < world.Day);

        if (waiting is not null)
        {
            Welcome(context, waiting.Id);
        }
    }

    /// <inheritdoc />
    public void Clear(ISimContext context, PlayerState player, string obstacle)
    {
        ObstacleInfo info = context.Catalog.Obstacles.First(known => known.Id == obstacle);
        VillagerInfo helper = context.Catalog.Villager(info.Helper)!;

        if (!context.State.Villagers[info.Helper].Arrived)
        {
            context.Toast(player.Id, $"{info.Name}. You will need {helper.Role.ToLowerInvariant().WithArticle} for this.");
            return;
        }

        if (!Pay(context, player, info.Materials, info.Gold))
        {
            context.Toast(player.Id, $"{helper.Name} needs {Price(context, info.Materials, info.Gold)}.");
            return;
        }

        context.State.World.Cleared.Add(obstacle);

        foreach (MapState map in context.State.Maps.Values)
        {
            List<int> barriers = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Obstacle && pair.Value.Item == obstacle).Select(pair => pair.Key)];

            foreach (int index in barriers)
            {
                map.Objects.Remove(index);
            }

            if (barriers.Count > 0)
            {
                context.Touch(map);
            }
        }

        // The mended boat is left riding beside the landing.
        if (obstacle == "skiff")
        {
            MapState coast = context.State.MapOf("coast")!;
            coast.Objects[coast.Index(coast.At("coast", 23, 28))] = new MapObject { Kind = ObjectKind.Scenery, Item = "boat", Health = 1 };
            context.Touch(coast);
        }

        context.Sound("build", player.Map, player.X, player.Y);
        context.Announce($"{helper.Name} helped deal with the {info.Name.ToLowerInvariant()}. A new area is open!");
    }

    /// <inheritdoc />
    public void Build(ISimContext context, PlayerState player, string project)
    {
        WorldFacts world = context.State.World;
        ProjectInfo? info = context.Catalog.Projects.FirstOrDefault(known => known.Id == project);

        if (info is null || world.Projects.Contains(project) || !context.State.Villagers["rowan"].Arrived)
        {
            return;
        }

        if (info.Requires is not null && !world.Projects.Contains(info.Requires))
        {
            context.Toast(player.Id, $"Build the {context.Catalog.Projects.First(known => known.Id == info.Requires).Name.ToLowerInvariant()} first.");
            return;
        }

        if (info.Needs is not null && !context.State.Villagers[info.Needs].Arrived)
        {
            context.Toast(player.Id, $"That has to wait for {context.Catalog.Villager(info.Needs)!.Role.ToLowerInvariant().WithArticle}.");
            return;
        }

        if (!Pay(context, player, info.Materials, info.Gold))
        {
            context.Toast(player.Id, $"You need {Price(context, info.Materials, info.Gold)}.");
            return;
        }

        world.Projects.Add(project);
        MapState map = context.State.MapOf("settlement")!;

        switch (project)
        {
            case "home_1" or "home_2" or "home_3":
                world.HomeTier = project[^1] - '0';
                Raise(context, map, generator.House("home", "house_player", world.HomeTier, generator.DoorOf("player")));
                Remodel(context);
                break;
            case "well":
                Raise(context, map, new BuildingState { Id = "well", Sprite = "well", X = map.Origin("settlement").X + 27, Y = map.Origin("settlement").Y + 26, Width = 2, Height = 2 });
                break;
            case "coop":
                Raise(context, map, new BuildingState { Id = "coop", Sprite = "coop", X = map.Origin("settlement").X + 51, Y = map.Origin("settlement").Y + 39, Width = 4, Height = 3 });
                Sweep(context, map, 50, 42, 13, 5);
                break;
            case "barn":
                Raise(context, map, new BuildingState { Id = "barn", Sprite = "barn", X = map.Origin("settlement").X + 56, Y = map.Origin("settlement").Y + 39, Width = 5, Height = 3 });
                Sweep(context, map, 50, 42, 13, 5);
                break;
            case "hutch":
                Raise(context, map, new BuildingState { Id = "hutch", Sprite = "hutch", X = map.Origin("settlement").X + 34, Y = map.Origin("settlement").Y + 31, Width = 5, Height = 3 });
                Sweep(context, map, 33, 34, 8, 6);
                break;
            case "greenhouse":
                Raise(context, map, new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = map.Origin("settlement").X + 2, Y = map.Origin("settlement").Y + 28, Width = 5, Height = 3 });
                Sweep(context, map, 1, 28, 8, 5);
                break;
            case "stable":
                Raise(context, map, new BuildingState { Id = "stable", Sprite = "stable", X = map.Origin("settlement").X + 2, Y = map.Origin("settlement").Y + 36, Width = 4, Height = 3 });
                Sweep(context, map, 1, 35, 8, 6);
                break;
            case "workshop":
                Raise(context, map, new BuildingState { Id = "workshop", Sprite = "workshop", X = map.Origin("settlement").X + 57, Y = map.Origin("settlement").Y + 18, Width = 5, Height = 3 });
                break;
            case "tavern":
                Raise(context, map, new BuildingState { Id = "tavern", Sprite = "tavern", X = map.Origin("settlement").X + 41, Y = map.Origin("settlement").Y + 29, Width = 7, Height = 4 });
                break;
            case "market":
                foreach (int column in (int[])[35, 38])
                {
                    Raise(context, map, new BuildingState { Id = "market" + column, Sprite = "market_stall", X = map.Origin("settlement").X + column, Y = map.Origin("settlement").Y + 28, Width = 3, Height = 2 });
                }

                break;
        }

        context.Sound("build", map.Id, player.X, player.Y);
        context.Announce($"The {info.Name.ToLowerInvariant()} is built!");
        Grow(context);
    }

    /// <inheritdoc />
    public void Erect(ISimContext context, MapState map, BuildingState building)
        => Raise(context, map, building);

    /// <inheritdoc />
    public void Grow(ISimContext context)
    {
        WorldFacts world = context.State.World;
        int here = context.State.Villagers.Values.Count(villager => villager.Arrived);
        int tier = here >= 6 && world.Projects.Contains("market") ? 4
            : here >= 4 && world.Projects.Contains("well") ? 3
            : here >= 2 && world.HomeTier >= 1 ? 2
            : 1;
        MapState map = context.State.MapOf("settlement")!;

        if (tier > world.Tier)
        {
            for (int reached = world.Tier + 1; reached <= tier; reached++)
            {
                Decorate(context, map, reached);
            }

            world.Tier = tier;
            context.Announce($"{world.Name} has grown into a {(tier == 2 ? "hamlet" : tier == 3 ? "village" : "town")}!");
        }

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
        {
            // A newcomer lives in a tent for a couple of days before building up to the settlement's standard.
            int home = world.Day - villager.ArrivalDay >= 2 ? world.Tier - 1 : 0;

            if (home > villager.HomeTier)
            {
                villager.HomeTier = home;
                Raise(context, map, generator.House("house_" + villager.Id, "house_" + villager.Id, home, generator.DoorOf(villager.Id)));
                Vacate(context, map, villager.Id);
            }
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Goals(ISimContext context)
    {
        WorldFacts world = context.State.World;
        List<string> goals = [];

        foreach (VillagerInfo info in context.Catalog.Villagers)
        {
            VillagerState state = context.State.Villagers[info.Id];

            if (!state.Arrived)
            {
                goals.Add(state.EligibleDay > 0 || IsEligible(context, info.Id) ? $"{info.Role.ToLowerInvariant().OpeningWithArticle} is on the way." : $"{info.Role}: {info.ArrivalHint}");

                if (goals.Count == 3)
                {
                    break;
                }
            }
        }

        foreach (ObstacleInfo obstacle in context.Catalog.Obstacles)
        {
            if (!world.Cleared.Contains(obstacle.Id) && (obstacle.After is null || world.Cleared.Contains(obstacle.After)) && context.State.Villagers[obstacle.Helper].Arrived)
            {
                goals.Add($"Deal with the {obstacle.Name.ToLowerInvariant()}: {Price(context, obstacle.Materials, obstacle.Gold)}.");
            }
        }

        // The next great work, once the hatch is open and there is somewhere to build it.
        if (world.Cleared.Contains("vaultdoor") && world.Projects.Contains("workshop") && world.Underway.Length == 0
            && context.Catalog.Works.FirstOrDefault(work => !world.Works.Contains(work.Id)) is { } wanted)
        {
            goals.Add(wanted.Refusal(context.State, context.Catalog) is { } refusal
                ? $"{wanted.Name}: {refusal}"
                : $"{wanted.Name} can be built: {Price(context, wanted.Materials, wanted.Gold)}.");
        }

        if (world.Cleared.Contains("skiff") && !context.State.CanDive && context.State.Villagers["finn"].Arrived)
        {
            goals.Add("Make a diving helmet at a workbench and dive off Gull Isle.");
        }

        if (context.State.Villagers["rowan"].Arrived && context.Catalog.Projects.FirstOrDefault(project => !world.Projects.Contains(project.Id)
            && (project.Needs is null || context.State.Villagers[project.Needs].Arrived)) is { } next)
        {
            goals.Add($"Build the {next.Name.ToLowerInvariant()}: {Price(context, next.Materials, next.Gold)}.");
        }

        return goals;
    }

    // Clears the wild growth from a yard or a way in, leaving whatever the players put there.
    private void Sweep(ISimContext context, MapState map, int left, int top, int width, int height)
    {
        foreach (Cell cell in from y in Enumerable.Range(map.Origin("settlement").Y + top, height) from x in Enumerable.Range(map.Origin("settlement").X + left, width) select new Cell(x, y))
        {
            if (map.ObjectAt(cell) is { Kind: ObjectKind.Tree or ObjectKind.Stump or ObjectKind.Rock or ObjectKind.Weed or ObjectKind.Bush or ObjectKind.Sapling or ObjectKind.Forage or ObjectKind.DigSpot or ObjectKind.Keepsake or ObjectKind.RainbowEnd or ObjectKind.FairyRing })
            {
                Refund(context, map, map.ObjectAt(cell)!, cell);
                map.Objects.Remove(map.Index(cell));
            }
        }

        context.Touch(map);
    }

    // A sapling somebody sowed gives its seed back when the builders pull it up; one that came up by itself does not.
    private void Refund(ISimContext context, MapState map, MapObject found, Cell at)
    {
        if (found.Sown is { } seed)
        {
            context.Drop(seed, 1, map.Id, at.X + 0.5f, at.Y + 0.5f);
        }
    }

    /// <inheritdoc />
    public string Price(ISimContext context, IReadOnlyDictionary<string, int> materials, int gold)
        => string.Join(", ", materials.Select(cost => $"{context.Catalog.Items[cost.Key].Name.ToLowerInvariant()} x{cost.Value}").Concat(gold > 0 ? [$"{gold}g"] : []));

    /// <inheritdoc />
    public bool Pay(ISimContext context, PlayerState player, IReadOnlyDictionary<string, int> materials, int gold)
    {
        List<PlayerState> givers = [player, .. context.Active.Where(other => other != player)];

        if (context.State.World.Money < gold || materials.Any(cost => givers.Sum(giver => giver.Inventory.CountOf(cost.Key)) < cost.Value))
        {
            return false;
        }

        foreach ((string item, int count) in materials)
        {
            int left = count;

            foreach (PlayerState giver in givers)
            {
                int share = Math.Min(left, giver.Inventory.CountOf(item));
                giver.Inventory.Remove(item, share);
                left -= share;
            }
        }

        context.State.World.Money -= gold;
        return true;
    }

    // The old room is thrown away, to be laid out anew on the next visit, so whoever and whatever was put in it moves outside.
    private void Vacate(ISimContext context, MapState outside, string owner)
    {
        string room = "house_" + owner;
        Cell door = outside.PlaceOf("settlement", "door_" + owner);

        foreach (PlayerState player in context.State.Players.Values.Where(player => player.Map == room))
        {
            player.Map = outside.Id;
            player.X = door.X + 0.5f;
            player.Y = door.Y + 0.6f;
        }

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Map == room))
        {
            villager.Map = outside.Id;
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 0.6f;
            villager.Path = [];
            villager.Goal = default;
        }

        foreach (DropState drop in context.State.Drops.Where(drop => drop.Map == room))
        {
            (drop.Map, drop.X, drop.Y) = (outside.Id, door.X + 0.5f, door.Y + 0.5f);
        }

        if (context.State.Maps.TryGetValue(room, out MapState? inside))
        {
            foreach (MapObject placed in inside.Objects.Values.Where(found => found.Kind == ObjectKind.Placed))
            {
                // A painting would not last out of doors, so it is left by the door to be picked up.
                if (context.Catalog.Paintings.ContainsKey(placed.Item))
                {
                    context.Drop(placed.Item, 1, outside.Id, door.X + 0.5f, door.Y + 0.5f);
                }
                else
                {
                    Settle(context, outside, door, placed);
                }
            }

            context.State.Maps.Remove(room);

            // Marked though it is gone, so that other players drop their copy of it.
            context.Touch(inside);
            context.Touch(outside);
        }
    }

    // Puts a placed thing, a fruit tree or a treasure chest, with anything in it, on the free tile nearest the one wanted, so growing never destroys it.
    private void Settle(ISimContext context, MapState map, Cell wanted, MapObject placed)
    {
        Cell free = Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Where(cell => (placed.Kind != ObjectKind.FruitTree || map.GroundAt(cell) is Ground.Grass or Ground.Dirt) && !map.IsBlocked(cell) && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null && map.SoilAt(cell) is null
                && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 2)
                && !context.State.IsDoorway(map, cell) && !context.Occupied(map, cell))
            .MinBy(cell => ((cell.X - wanted.X) * (cell.X - wanted.X)) + ((cell.Y - wanted.Y) * (cell.Y - wanted.Y)));
        map.Objects[map.Index(free)] = placed;
    }

    // What hung on the old wall goes up on the free stretch of the new one nearest where it was. A new home is never narrower, so there is room.
    private void Hang(MapState map, Cell wanted, MapObject picture)
    {
        Cell free = Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Where(cell => map.HangsAt(cell) && map.ObjectAt(cell) is null)
            .MinBy(cell => Math.Abs(cell.X - wanted.X));
        map.Objects[map.Index(free)] = picture;
    }

    private void Raise(ISimContext context, MapState map, BuildingState building)
    {
        map.Buildings.RemoveAll(other => other.Id == building.Id);
        map.Buildings.Add(building);

        Dictionary<string, int> saved = [];
        Cell front = new(building.Door.X, building.Door.Y + 1);
        RegionInfo? region = context.Catalog.Region(map.AreaAt(new Cell(building.X, building.Y)));
        (int left, int top, int across, int down) = region is null ? (0, 0, map.Width, map.Height) : (region.X, region.Y, region.Width, region.Height);

        for (int row = building.Y; row <= building.Y + building.Height; row++)
        {
            for (int column = building.X - 1; column <= building.X + building.Width; column++)
            {
                Cell cell = new(column, row);

                if (map.ObjectAt(cell) is { Kind: ObjectKind.GiantCrop } giant)
                {
                    Uproot(context, map, giant, new Cell(column, building.Y + building.Height + 1));
                }

                // The treeline around the map is its wall, and stays whole.
                bool border = column <= left || row <= top || column >= left + across - 1 || row >= top + down - 1;

                if (!border && map.ObjectAt(cell) is { Kind: not (ObjectKind.Board or ObjectKind.Obstacle) } found && found.Item is not "aether_lamp"
                    && (found.Kind is not (ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Treasure) || building.Covers(cell) || (cell == front && map.IsBlocked(cell))))
                {
                    map.Objects.Remove(map.Index(cell));

                    Refund(context, map, found, front);

                    // A snowman is built over, but its hat is not lost with it.
                    if (found is { Kind: ObjectKind.Figure, Text: { } worn })
                    {
                        context.Drop(worn, 1, map.Id, front.X + 0.5f, front.Y + 0.5f);
                    }

                    // A chest nobody has opened yet keeps what is in it until somebody does.
                    if (found.Kind is ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Treasure)
                    {
                        Settle(context, map, new Cell(building.X - 1, building.Y + building.Height), found);
                    }
                }

                Rescue(context, map, cell, saved);
                map.Soil.Remove(map.Index(cell));
            }
        }

        foreach ((string item, int count) in saved)
        {
            context.Drop(item, count, map.Id, building.X + 0.5f, building.Y + building.Height + 0.5f);
        }

        if (saved.Count > 0)
        {
            context.Toast(null, "The builders dug up what was planted in their way and left it by the door.");
        }

        context.Touch(map);
    }

    // What the builders find growing is not thrown away: a ripe plant is picked, a young one gives back its seed, if its kind has one.
    private void Rescue(ISimContext context, MapState map, Cell cell, Dictionary<string, int> saved)
    {
        if (map.SoilAt(cell) is { Crop: { } crop } soil && (soil.Ripe(context.Catalog.Crops[crop]) || (!soil.Harvested && !context.Catalog.Crops[crop].IsHybrid)))
        {
            string item = soil.Ripe(context.Catalog.Crops[crop]) ? crop : crop + "_seeds";
            saved[item] = saved.GetValueOrDefault(item) + 1;
        }
    }

    // A giant crop the builders cut into comes up whole, and what it was is left in front of the new walls.
    private void Uproot(ISimContext context, MapState map, MapObject giant, Cell beside)
    {
        foreach (int index in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.GiantCrop && pair.Value.Yield == giant.Yield).Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(index);
        }

        context.Drop(giant.Item, 15, map.Id, beside.X + 0.5f, beside.Y + 0.5f);
        context.State.World.Count("harvest", 15);
    }

    private void Remodel(ISimContext context)
    {
        if (!context.State.Maps.TryGetValue("home", out MapState? old))
        {
            return;
        }

        Cell door = generator.DoorOf("player");
        MapState fresh = generator.Interior("home", context.State.World.HomeTier, new Cell(door.X, door.Y + 1));

        // The new room's empty chest makes way for what the old room held; the old starting chest takes its place.
        int spot = fresh.Objects.First(pair => pair.Value.Contents is not null).Key;
        int start = old.Index(new Cell(old.Width - 2, 2));
        fresh.Objects.Remove(spot);

        foreach ((int index, MapObject placed) in old.Objects.Where(pair => pair.Value.Kind == ObjectKind.Placed).OrderByDescending(pair => pair.Key == start))
        {
            if (old.HangsAt(old.CellAt(index)))
            {
                Hang(fresh, old.CellAt(index), placed);
            }
            else
            {
                Settle(context, fresh, index == start ? fresh.CellAt(spot) : old.CellAt(index), placed);
            }
        }

        context.State.Maps["home"] = fresh;
        context.Touch(fresh);

        // What lay on the old floor is not left inside the new walls and furniture.
        foreach (DropState drop in context.State.Drops.Where(drop => drop.Map == "home" && fresh.IsBlocked(new Cell((int)MathF.Floor(drop.X), (int)MathF.Floor(drop.Y)))))
        {
            Cell open = fresh.OpenNear(new Cell((int)MathF.Floor(drop.X), (int)MathF.Floor(drop.Y)));
            (drop.X, drop.Y) = (open.X + 0.5f, open.Y + 0.5f);
        }

        foreach (PlayerState player in context.State.Players.Values.Where(player => player.Map == "home"))
        {
            player.X = fresh.Places["spawn"].X + 0.5f;
            player.Y = fresh.Places["spawn"].Y + 0.5f;
        }

        // Whoever else is indoors is not left standing in the new furniture.
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Map == "home"))
        {
            Cell stand = context.State.StandingRoom(fresh, villager.Id);
            villager.X = stand.X + 0.5f;
            villager.Y = stand.Y + 0.6f;
        }

        foreach (ChildState child in context.State.World.Children.Where(child => fresh.IsBlocked(new Cell((int)child.X, (int)child.Y))))
        {
            Cell open = fresh.OpenNear(new Cell((int)child.X, (int)child.Y));
            child.X = open.X + 0.5f;
            child.Y = open.Y + 0.6f;
        }
    }

    private void Decorate(ISimContext context, MapState map, int tier)
    {
        (string Item, Cell[] Cells)[] sets = tier switch
        {
            2 => [("torch", [new(30, 20), new(34, 20), new(30, 28), new(33, 28)])],
            3 => [("flower_pot", [new(27, 21), new(37, 21)]), ("bench", [new(29, 21), new(35, 27)]), ("torch", [new(15, 24), new(48, 20), new(30, 38), new(32, 9)])],
            _ => [("flower_pot", [new(26, 27), new(38, 27)]), ("torch", [new(6, 23), new(57, 22), new(30, 44), new(33, 4)])],
        };

        foreach ((string item, Cell[] local) in sets)
        {
            Cell[] cells = [.. local.Select(cell => map.At("settlement", cell.X, cell.Y))];

            // A snowman is no reason to go without, though its hat is left where it stood.
            foreach (Cell cell in cells.Where(cell => map.ObjectAt(cell) is null or { Kind: ObjectKind.Figure or ObjectKind.RainbowEnd or ObjectKind.FairyRing } && map.BuildingAt(cell) is null && map.SoilAt(cell) is null))
            {
                if (map.ObjectAt(cell) is { Text: { } worn })
                {
                    context.Drop(worn, 1, map.Id, cell.X + 0.5f, cell.Y + 0.7f);
                }

                MapObject piece = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };

                // Whoever is standing on its spot is not walled in: it goes beside them instead.
                if (context.Occupied(map, cell))
                {
                    Settle(context, map, cell, piece);
                }
                else
                {
                    map.Objects[map.Index(cell)] = piece;
                }
            }
        }

        context.Touch(map);
    }

    private void Mail(ISimContext context, string from, string text)
        => context.State.World.Letters.Add(new Letter { Id = context.State.World.NextId++, From = from, Text = text, Day = context.State.World.Day });
}
