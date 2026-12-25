namespace Markwardt.TownSim;

/// <summary>The dangerous islands ships sail to: their laying out, their beasts and chests each day, and which of them a ship can reach.</summary>
internal interface IIslands
{
    /// <summary>Lays out an island for the first time, with its beasts about.</summary>
    /// <param name="context">The game.</param>
    /// <param name="island">The island.</param>
    /// <returns>The island's map.</returns>
    MapState Make(ISimContext context, IslandInfo island);

    /// <summary>Sets the beasts out on every island that has been laid out, and fills what regrows or was looted a week ago; rouses the bosses of the wild areas, whose lairs are never laid out afresh.</summary>
    /// <param name="context">The game.</param>
    void Populate(ISimContext context);

    /// <summary>Rouses the boss that lairs on a map if it is due: one that has not fallen in the last week.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">An island, or a floor of the mine.</param>
    void Guard(ISimContext context, MapState map);

    /// <summary>Raises an island's outpost by a level where a farmer stands before its camp site, taking the level's materials and gold from the packs and the purse: a waystone and a campfire, then a hut, then a hall.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who raises it.</param>
    /// <param name="map">The island.</param>
    /// <param name="site">The camp site.</param>
    void Raise(ISimContext context, PlayerState player, MapState map, Cell site);

    /// <summary>Lays out the open sea, with its serpents and raiders about.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The sea's map.</returns>
    MapState MakeSea(ISimContext context);

    /// <summary>Notes a farmer's arrival on an island or at a dock of the sea, which is what counts for the landings and the visits.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who arrived.</param>
    /// <param name="map">The map arrived on.</param>
    /// <param name="from">The map left.</param>
    void Arrived(ISimContext context, PlayerState player, MapState map, string from);

    /// <summary>Tells whether the deep lift may take a farmer down to a floor: it stops only at every fifth floor, and only as far as they have been.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who rides.</param>
    /// <param name="floor">The floor.</param>
    /// <returns>True when it may.</returns>
    bool Lower(ISimContext context, PlayerState player, int floor);

    /// <summary>Lists the islands whose ship has been built.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The islands.</returns>
    IReadOnlyList<IslandInfo> Moored(ISimContext context);

    /// <summary>Gets a farmer ready to sail from a ship at the coast: to the open sea once any ship is built, or straight to an island whose dock they have already reached.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who sails.</param>
    /// <param name="island">The island's identifier, or sea.</param>
    /// <returns>True when they may go.</returns>
    bool Sail(ISimContext context, PlayerState player, string island);
}

/// <inheritdoc />
internal sealed class Islands(IMapGenerator generator, ICombat combat, ISettlement settlement, IFleet fleet, ISea encounters) : IIslands
{
    private readonly string[] names = ["A camp", "A hut", "A hall"];

    /// <inheritdoc />
    public MapState Make(ISimContext context, IslandInfo island)
    {
        MapState made = generator.Island(island, context.State.World.Seed);
        Muster(context, made, island);
        Guard(context, made);
        return made;
    }

    /// <inheritdoc />
    public void Guard(ISimContext context, MapState map)
    {
        foreach (BossInfo boss in context.Catalog.Bosses.Where(known => known.Place == map.Id))
        {
            if (Due(context, boss) && !context.State.Enemies.Any(enemy => enemy.Map == map.Id && enemy.Kind == boss.Kind))
            {
                combat.Spawn(context, boss.Kind, map, map.Places.TryGetValue("boss", out Cell lair) ? lair : new Cell(15, 7));
            }
        }
    }

    /// <inheritdoc />
    public void Raise(ISimContext context, PlayerState player, MapState map, Cell site)
    {
        if (context.Catalog.Islands.FirstOrDefault(known => known.Id == map.Id) is not { } island)
        {
            return;
        }

        WorldFacts world = context.State.World;
        int level = world.Total("outpost_" + island.Id);

        if (level >= island.Outpost.Count)
        {
            context.Refuse(player, $"{island.Name} has its hall.");
            return;
        }

        OutpostInfo next = island.Outpost[level];

        if (!settlement.Pay(context, player, next.Materials, next.Gold))
        {
            context.Refuse(player, $"{names[level]} takes {settlement.Price(context, next.Materials, next.Gold)}.");
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenNeeds, Player = player.Id, Map = player.Map, Text = "camp:" + island.Id });
            return;
        }

        world.Count("outpost_" + island.Id);

        if (next.Level == 1)
        {
            Cell fire = new(site.X, site.Y - 1);
            Cell stone = new(site.X, site.Y + 1);
            settlement.Vacate(context, map, stone);
            settlement.Vacate(context, map, fire);
            map.Objects[map.Index(stone)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };
            map.Objects[map.Index(fire)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
            context.Touch(map, stone);
            context.Touch(map, fire);
        }
        else
        {
            string kind = next.Level == 2 ? "hut" : "hall";
            Cell at = map.Places[kind];
            settlement.Stand(context, map, new BuildingState { Id = "outpost_" + kind, Sprite = "outpost_" + kind, X = at.X, Y = at.Y, Width = next.Level == 2 ? 2 : 3, Height = 2 });
            context.Touch(map, at);
        }

        if (next.Level == island.Outpost.Count)
        {
            world.Count("outposts");
        }

        context.Touch(map);
        context.Sound("build", map.Id, site.X, site.Y);
        context.Announce($"{names[level]} stands at {island.Name}.");
    }

    /// <inheritdoc />
    public MapState MakeSea(ISimContext context)
    {
        MapState made = generator.Sea(context.State.World.Seed);
        Wash(context, made);
        Rove(context, made);
        encounters.Roll(context, made);
        return made;
    }

    /// <inheritdoc />
    public void Arrived(ISimContext context, PlayerState player, MapState map, string from)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Islands.FirstOrDefault(known => known.Id == map.Id) is { } island)
        {
            context.Toast(player.Id, island.Name);

            if (world.Total("visited_" + island.Id) == 0)
            {
                world.Count("visited_" + island.Id);
                world.Count("islands");
            }

            if (from == "sea" && world.Total("dock_" + island.Id) == 0)
            {
                world.Count("dock_" + island.Id);
                world.Count("docks");
            }

            if (from == "sea")
            {
                world.Count("landings");
            }
        }
    }

    /// <inheritdoc />
    public void Populate(ISimContext context)
    {
        fleet.NewDay(context);

        if (context.State.Maps.TryGetValue("sea", out MapState? sea))
        {
            Wash(context, sea);
            Rove(context, sea);
            encounters.Roll(context, sea);
            Restock(context, sea);
            context.Touch(sea);
        }

        foreach (IslandInfo island in context.Catalog.Islands.Where(island => context.State.Maps.ContainsKey(island.Id)))
        {
            MapState map = context.State.Maps[island.Id];
            Muster(context, map, island);
            Guard(context, map);
            Regrow(context, map, island);
            WorldFacts world = context.State.World;
            int looted = world.Total($"looted_{island.Id}");

            if (map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure) < island.Chests && (looted == 0 || world.Day - looted >= 7))
            {
                generator.Bury(map, island.Chests - map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure), unchecked(world.Seed + (world.Day * 104729)));
            }

            context.Touch(map);
        }

        Haunt(context);
    }

    /// <inheritdoc />
    public bool Lower(ISimContext context, PlayerState player, int floor)
        => context.State.World.Works.Contains("lift") && player.Activity == PlayerActivity.Idle && floor >= 5 && floor % 5 == 0 && floor <= context.State.World.Total("depth");

    /// <inheritdoc />
    public IReadOnlyList<IslandInfo> Moored(ISimContext context)
        => [.. context.Catalog.Islands.Where(island => context.State.World.Cleared.Contains(island.Hull))];

    /// <inheritdoc />
    public bool Sail(ISimContext context, PlayerState player, string island)
    {
        if (player.Activity != PlayerActivity.Idle || context.State.AreaOf(player) != "coast")
        {
            return false;
        }

        if (island == "sea" ? !Moored(context).Any() : !Moored(context).Any(known => known.Id == island) || context.State.World.Total("dock_" + island) == 0)
        {
            return false;
        }

        player.Mounted = false;
        return true;
    }

    // Each week a drift isle rises out of the sea somewhere new, with a champion raider on guard, and the last one is gone. Yesterday's sailors leave first and today's put out only afterwards (Rove), so that none is left standing on an isle that rose under it.
    private void Wash(ISimContext context, MapState sea)
    {
        context.State.Enemies.RemoveAll(enemy => enemy.Map == "sea");
        WorldFacts world = context.State.World;
        int week = world.Week + 1;

        if (world.Total("drift_week") != week)
        {
            List<Cell> held = [.. sea.Places.Values];

            if (sea.Places.TryGetValue("drift", out Cell old))
            {
                generator.Drift(sea, old, false);
            }

            Random random = new(unchecked((world.Seed * 17) + week));

            for (int attempt = 0; attempt < 200; attempt++)
            {
                Cell center = new(random.Next(10, sea.Width - 10), random.Next(8, sea.Height - 12));

                if (held.All(place => Math.Abs(place.X - center.X) + Math.Abs(place.Y - center.Y) >= 18))
                {
                    generator.Drift(sea, center, true);
                    world.Count("drift_week", week - world.Total("drift_week"));
                    break;
                }
            }
        }

        if (sea.Places.TryGetValue("drift", out Cell isle) && !context.State.Enemies.Any(enemy => enemy.Map == "sea" && enemy.Champion && enemy.Kind == "raider"))
        {
            combat.Spawn(context, "raider", sea, new Cell(isle.X, isle.Y - 5));
            combat.Promote(context.State.Enemies[^1]);
        }
    }

    // The bosses that lair in a wild area of a larger map: a week after one falls it is back at its lair, or at some open spot of the area when the area has no lair marked.
    private void Haunt(ISimContext context)
    {
        foreach (BossInfo boss in context.Catalog.Bosses)
        {
            if (context.State.ZoneOf(boss.Place) is not { } zone || zone.Map.Id == boss.Place || !Due(context, boss) || (context.Catalog.ScriptOf(boss.Kind) is { } script && !script.Unlocked(context.State.World)) || context.State.Enemies.Any(enemy => enemy.Map == zone.Map.Id && enemy.Kind == boss.Kind))
            {
                continue;
            }

            Cell? lair = zone.Map.TryPlace(zone.Id, "boss", out Cell marked) ? marked : zone.Pick(context.Random, 2);

            if (lair is { } cell)
            {
                zone.Map.Places[$"{zone.Id}:boss"] = cell;
                combat.Spawn(context, boss.Kind, zone.Map, cell);
            }
        }
    }

    private bool Due(ISimContext context, BossInfo boss)
    {
        int felled = context.State.World.Total("boss_day_" + boss.Kind);
        return felled == 0 || context.State.World.Day - felled >= 7;
    }

    // Serpents and raiders put to sea each morning and flotsam drifts in.
    private void Rove(ISimContext context, MapState sea)
    {
        List<Cell> water = [.. Enumerable.Range(0, sea.Tiles.Length).Select(sea.CellAt).Where(cell => sea.GroundAt(cell) == Ground.Water && sea.ObjectAt(cell) is null && cell.X > 1 && cell.Y > 1 && cell.X < sea.Width - 2 && cell.Y < sea.Height - 2)];
        Cell home = sea.Places["spawn"];
        List<Cell> open = [.. water.Where(cell => Math.Abs(cell.X - home.X) + Math.Abs(cell.Y - home.Y) > 14)];

        foreach ((string kind, int count) in (ReadOnlySpan<(string, int)>)[("sea_serpent", 6), ("raider", 5)])
        {
            for (int placed = 0; placed < count; placed++)
            {
                combat.Spawn(context, kind, sea, open[context.Random.Next(open.Count)]);
            }
        }

        string[] drift = [.. context.Catalog.DriftFinds[(int)context.State.World.Season]];
        int afloat = sea.Objects.Values.Count(found => found.Kind == ObjectKind.Forage);

        for (int cast = afloat; cast < 16 && drift.Length > 0; cast++)
        {
            Cell cell = water[context.Random.Next(water.Count)];
            sea.Objects[sea.Index(cell)] = new MapObject { Kind = ObjectKind.Forage, Item = drift[context.Random.Next(drift.Length)], Health = 1 };
        }
    }

    // The chests on the sandbars are laid again a week after any was opened.
    private void Restock(ISimContext context, MapState sea)
    {
        int looted = context.State.World.Total("looted_sea");

        if (looted != 0 && context.State.World.Day - looted < 7)
        {
            return;
        }

        foreach (Cell bar in sea.Places.Where(place => place.Key.StartsWith("bar", StringComparison.Ordinal) && int.Parse(place.Key[3..]) % 3 != 2).Select(place => place.Value))
        {
            if (sea.ObjectAt(bar) is null)
            {
                sea.Objects[sea.Index(bar)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1 };
            }
        }
    }

    private void Muster(ISimContext context, MapState map, IslandInfo island)
    {
        foreach (HappeningBeast beast in island.Beasts)
        {
            if (combat.Scatter(context, beast.Kind, map, beast.Count, map.Id) > 0 && beast.Champion)
            {
                combat.Promote(context.State.Enemies[^1]);
            }
        }
    }

    // What was gathered or quarried is back in places by morning, in a little of every kind the island grows.
    private void Regrow(ISimContext context, MapState map, IslandInfo island)
    {
        int land = map.Tiles.Count(tile => (Ground)tile == island.Land.Land);

        foreach (GrowthScatter scatter in island.Land.Scatter.Where(scatter => scatter.Kind is ObjectKind.Forage or ObjectKind.Weed or ObjectKind.Rock or ObjectKind.Ore or ObjectKind.DigSpot))
        {
            int present = map.Objects.Values.Count(found => found.Kind == scatter.Kind && scatter.Items.Contains(found.Item));
            int wanted = Math.Min(Math.Max(1, scatter.Per * land / 1000 / 10), (scatter.Per * land / 1000) - present);
            Ground on = scatter.On ?? island.Land.Land;

            for (int attempt = 0; attempt < wanted * 12 && wanted > 0; attempt++)
            {
                Cell cell = new(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2));

                if (map.GroundAt(cell) == on && map.ObjectAt(cell) is null && Math.Abs(cell.X - map.Places["spawn"].X) + Math.Abs(cell.Y - map.Places["spawn"].Y) >= 6)
                {
                    map.Objects[map.Index(cell)] = new MapObject { Kind = scatter.Kind, Item = scatter.Items[context.Random.Next(scatter.Items.Count)], Health = scatter.Health };
                    wanted--;
                }
            }
        }
    }
}
