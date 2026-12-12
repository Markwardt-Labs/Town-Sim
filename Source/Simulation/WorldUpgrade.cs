namespace Markwardt.TownSim;

/// <summary>Adds to an older save what the game has gained since it was made.</summary>
internal interface IWorldUpgrade
{
    /// <summary>Brings a world up to date; one that already is stays as it was.</summary>
    /// <param name="state">The world.</param>
    void Apply(GameState state);
}

/// <inheritdoc />
internal sealed class WorldUpgrade(ICatalog catalog, IMapGenerator generator) : IWorldUpgrade
{
    /// <inheritdoc />
    public void Apply(GameState state)
    {
        if (!state.Maps.TryGetValue("settlement", out MapState? farm))
        {
            return;
        }

        foreach ((string name, Cell cell) in generator.Settlement(state.World.Seed).Places)
        {
            farm.Places.TryAdd(name, cell);
        }

        // The tavern's dining room came with its supper service.
        if (!state.Maps.ContainsKey("tavern_room"))
        {
            state.Maps["tavern_room"] = generator.TavernRoom(farm.Places["tavern"]);
        }

        // A game table was set by the dining room's far wall.
        MapState dining = state.Maps["tavern_room"];
        foreach ((int column, string piece) in (ReadOnlySpan<(int, string)>)[(16, "tavern_chair"), (17, "game_table"), (18, "tavern_chair")])
        {
            Cell spot = new(column, 7);

            if (dining.ObjectAt(spot) is null)
            {
                dining.Objects[dining.Index(spot)] = new MapObject { Kind = ObjectKind.Scenery, Item = piece, Health = 1 };
            }
        }

        // The star shard joined the collection with Ione: a save from before them that holds all the rest has had its reward.
        if (!state.Villagers.ContainsKey("ione") && catalog.Collectibles.All(item => item is "star_shard" or "pearl" or "doubloon" || state.World.Collection.Contains(item)))
        {
            state.World.Count("collection_paid");
        }

        foreach (VillagerInfo info in catalog.Villagers.Where(info => !state.Villagers.ContainsKey(info.Id)))
        {
            state.Villagers[info.Id] = new VillagerState { Id = info.Id, Map = "settlement" };
            Tidy(farm, generator.DoorOf(info.Id));
        }

        if (!state.Maps.ContainsKey("coast"))
        {
            state.Maps["coast"] = generator.Coast(state.World.Seed);
            Open(state);
        }

        if (!state.Maps.ContainsKey("highlands"))
        {
            state.Maps["highlands"] = generator.Highlands(state.World.Seed);
            Climb(state);
        }

        Dress(state);
        Consecrate(state);

        if (!state.Maps.ContainsKey("marsh"))
        {
            state.Maps["marsh"] = generator.Marsh(state.World.Seed);
            Drain(state);
        }

        if (!state.Maps.ContainsKey("dunes"))
        {
            state.Maps["dunes"] = generator.Dunes(state.World.Seed);
            Unbury(state);
        }

        Unearth(state);

        if (!state.Maps.ContainsKey("isle"))
        {
            state.Maps["isle"] = generator.Isle(state.World.Seed);
            Launch(state);
        }

        if (!state.Maps.ContainsKey("frostpeak"))
        {
            state.Maps["frostpeak"] = generator.Frostpeak(state.World.Seed);
            Ascend(state);
        }

        // The sea's pearl and doubloon joined the collection with the reef, in the same way.
        if (!state.Maps.ContainsKey("reef"))
        {
            if (state.World.Total("collection_paid") == 0 && catalog.Collectibles.All(item => item is "pearl" or "doubloon" || state.World.Collection.Contains(item)))
            {
                state.World.Count("collection_paid");
            }

            state.Maps["reef"] = generator.Reef(state.World.Seed);
        }

        Moor(state);
        Remember(state);

        if (!state.Maps.ContainsKey("volcano"))
        {
            state.Maps["volcano"] = generator.Volcano(state.World.Seed);
        }

        Pave(state);
        Overlook(state);
        Unwind(state);
        Thin(state);
        Muster(state);
        Furnish(state);
        ClearBedFeet(state);

        // Scenery once could wall in a corner of these for good, along with whatever came up there.
        foreach (string id in (string[])["dunes", "isle", "reef"])
        {
            generator.Unwall(state.Maps[id]);
        }

        // Skills mastered before masteries were tallied still count towards the achievement.
        int mastered = state.Players.Values.Sum(player => Enum.GetValues<SkillKind>().Count(skill => player.Level(skill) >= 10));

        if (state.World.Total("masteries") == 0 && mastered > 0)
        {
            state.World.Count("masteries", mastered);
        }

        // Reeds once stood solid, and could seal a corner of the marsh off for good.
        foreach (MapObject reeds in state.Maps["marsh"].Objects.Values.Where(found => found is { Kind: ObjectKind.Scenery, Item: "reeds" }))
        {
            reeds.Kind = ObjectKind.Weed;
        }
    }

    // Beds once stood on a single tile, so that something may have been set down where the foot of one now lies.
    private void ClearBedFeet(GameState state)
    {
        foreach (MapState room in state.Maps.Values.Where(map => map.Id.IsRoom))
        {
            foreach (int head in room.Objects.Where(pair => pair.Value.Kind == ObjectKind.Bed).Select(pair => pair.Key).ToList())
            {
                Cell foot = new(room.CellAt(head).X, room.CellAt(head).Y + 1);

                if (room.ObjectAt(foot) is { } under)
                {
                    room.Objects.Remove(room.Index(foot));
                    MoveAside(room, under, foot, free => !room.Warps.Any(warp => Math.Abs(warp.From.X - free.X) + Math.Abs(warp.From.Y - free.Y) < 2));
                }
            }
        }
    }

    // Neighbors' homes once had nothing of their own in them; a home lacking the most telling piece is from then.
    private void Furnish(GameState state)
    {
        foreach (VillagerInfo info in catalog.Villagers)
        {
            if (!state.Maps.TryGetValue("house_" + info.Id, out MapState? room) || room.Objects.Values.Any(found => found.Kind == ObjectKind.Scenery && found.Item == info.Furniture[0]))
            {
                continue;
            }

            List<Cell> taken = [.. state.Players.Values.Where(player => player.Map == room.Id).Select(player => new Cell((int)player.X, (int)player.Y))
                .Concat(state.Villagers.Values.Where(villager => villager.Map == room.Id).Select(villager => new Cell((int)villager.X, (int)villager.Y)))];
            generator.Furnish(room, info.Furniture, cell => !taken.Contains(cell));
        }
    }

    // Characters made before appearances took the look nearest to the one they wore, and a child the looks of their parents.
    private void Dress(GameState state)
    {
        foreach (PlayerState player in state.Players.Values.Where(player => !player.Dressed))
        {
            player.Appearance = Appearances.Farmer(player.Look);
        }

        foreach (ChildState child in state.World.Children.Where(child => !child.Dressed))
        {
            Appearance parent = state.Players.TryGetValue(child.Player, out PlayerState? raiser) ? raiser.Appearance : Appearances.Farmer(child.Look);
            child.Appearance = Appearances.Child(child.Look == 1, parent, catalog.Villager(child.Villager)?.Look, child.Id);
        }

        foreach (DinerState diner in state.Supper.Diners.Where(diner => diner.Villager is null && !diner.Dressed))
        {
            diner.Appearance = Appearances.Diner(catalog.SupperGuests.FirstOrDefault(guest => guest.Sprite == diner.Sprite)?.Look ?? Appearances.Plain, diner.Id);
        }
    }

    // The crown handed out before it was noted is noted from where it can still be found.
    private void Remember(GameState state)
    {
        // Done once: a crown stored from now on says nothing about whom else one was ever handed to.
        if (state.World.Total("crowns_noted") > 0)
        {
            return;
        }

        state.World.Count("crowns_noted");
        bool stored = state.Maps.Values.SelectMany(map => map.Objects.Values)
            .Any(found => (found.Contents?.CountOf("crown") ?? 0) > 0 || found is { Item: "pedestal", Text: "crown" });

        foreach (PlayerState player in state.Players.Values)
        {
            player.Crowned |= player.Hat == "crown" || player.Inventory.CountOf("crown") > 0
                || (stored && catalog.Errands.All(errand => errand.Villager is "odile" or "teasel" || player.Errands.Contains(errand.Villager)));
        }
    }

    // Woods that were left to seed themselves without end are cut back, sparing any tree something was put beside.
    private void Thin(GameState state)
    {
        // Done once, so that trees the players sow afterwards are theirs to keep.
        if (state.World.Total("thinned") > 0)
        {
            return;
        }

        state.World.Count("thinned");

        foreach (MapState map in state.Maps.Values.Where(map => map.Woodland > 0 && map.Woods > map.Woodland + 60))
        {
            Random random = new(state.World.Seed);
            List<int> wild = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Tree && !Tended(map, map.CellAt(pair.Key))).Select(pair => pair.Key).Order()];

            for (int excess = map.Woods - map.Woodland; excess > 0 && wild.Count > 0; excess--)
            {
                int chosen = random.Next(wild.Count);
                map.Objects.Remove(wild[chosen]);
                wild.RemoveAt(chosen);
            }
        }
    }

    private bool Tended(MapState map, Cell at)
        => ((Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)]).Any(cell => map.ObjectAt(cell)?.Kind == ObjectKind.Placed);

    // The way south from the forest did not exist yet.
    private void Drain(GameState state)
    {
        if (!state.Maps.TryGetValue("forest", out MapState? forest) || forest.Warps.Any(warp => warp.Map == "marsh"))
        {
            return;
        }

        MapState fresh = generator.Forest(state.World.Seed);
        forest.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "marsh"));

        foreach (Cell cell in from y in Enumerable.Range(21, 19) from x in Enumerable.Range(34, 2) select new Cell(x, y))
        {
            // Whatever the players put or planted in the way is set down beside it.
            if (forest.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree } kept)
            {
                MoveAside(forest, kept, cell, free => free.X is < 34 or > 35);
            }

            forest.Objects.Remove(forest.Index(cell));
            forest.SetGround(cell, Ground.Path);

            if (fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                forest.Objects[forest.Index(cell)] = barrier;
            }
        }
    }

    // The way south from the coast did not exist yet.
    private void Unbury(GameState state)
    {
        if (!state.Maps.TryGetValue("coast", out MapState? coast) || coast.Warps.Any(warp => warp.Map == "dunes"))
        {
            return;
        }

        MapState fresh = generator.Coast(state.World.Seed);
        coast.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "dunes"));
        bool Road(Cell cell) => cell.X is 6 or 7 && cell.Y >= 17;

        foreach (Cell cell in from y in Enumerable.Range(17, 15) from x in Enumerable.Range(6, 2) select new Cell(x, y))
        {
            // Whatever the players put or planted in the way is set down beside it, and a crab pot stays in the water.
            if (coast.ObjectAt(cell) is { Kind: ObjectKind.Placed, Item: "crab_pot" } pot)
            {
                Refloat(coast, pot, cell, Road);
            }
            else if (coast.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Sapling } kept)
            {
                MoveAside(coast, kept, cell, free => !Road(free));
            }

            if (coast.Soil.Remove(coast.Index(cell), out SoilState? soil))
            {
                Cell bed = Enumerable.Range(0, coast.Width * coast.Height)
                    .Select(coast.CellAt)
                    .Where(free => !Road(free) && coast.GroundAt(free) == Ground.Grass && coast.ObjectAt(free) is null && coast.SoilAt(free) is null)
                    .MinBy(free => ((free.X - cell.X) * (free.X - cell.X)) + ((free.Y - cell.Y) * (free.Y - cell.Y)));
                coast.Soil[coast.Index(bed)] = soil;
            }

            coast.Objects.Remove(coast.Index(cell));
            coast.SetGround(cell, Ground.Path);

            if (fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                coast.Objects[coast.Index(cell)] = barrier;
            }
        }
    }

    // The barrow beneath the dunes had not been found yet.
    private void Unearth(GameState state)
    {
        if (!state.Maps.TryGetValue("dunes", out MapState? dunes) || dunes.Buildings.Any(building => building.Id == "barrow"))
        {
            return;
        }

        MapState fresh = generator.Dunes(state.World.Seed);
        BuildingState gate = fresh.Buildings.Single(building => building.Id == "barrow");
        List<Cell> road = [.. from y in Enumerable.Range(8, 2) from x in Enumerable.Range(23, 14) select new Cell(x, y), .. from x in Enumerable.Range(34, 3) select new Cell(x, 7)];
        List<Cell> seal = [.. from x in Enumerable.Range(34, 3) select new Cell(x, 6)];
        bool Taken(Cell cell) => gate.Covers(cell) || road.Contains(cell) || seal.Contains(cell);

        foreach (Cell cell in road.Concat(seal).Concat(from y in Enumerable.Range(gate.Y, gate.Height) from x in Enumerable.Range(gate.X, gate.Width) select new Cell(x, y)))
        {
            // Whatever the players put in the way is set down beside it.
            if (dunes.ObjectAt(cell) is { Kind: ObjectKind.Placed } kept)
            {
                dunes.Objects.Remove(dunes.Index(cell));
                MoveAside(dunes, kept, cell, free => !Taken(free));
            }

            dunes.Objects.Remove(dunes.Index(cell));
            dunes.SetGround(cell, road.Contains(cell) ? Ground.Path : Ground.Dune);

            if (fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                dunes.Objects[dunes.Index(cell)] = barrier;
            }
        }

        // A treasure marked where the doorway now stands could never be dug up.
        foreach (TreasureState hunt in state.Players.Values.Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == "dunes" && Taken(new Cell(hunt.X, hunt.Y))))
        {
            Cell open = Enumerable.Range(0, dunes.Width * dunes.Height)
                .Select(dunes.CellAt)
                .Where(free => !Taken(free) && dunes.GroundAt(free) == Ground.Dune && dunes.ObjectAt(free) is null)
                .MinBy(free => ((free.X - hunt.X) * (free.X - hunt.X)) + ((free.Y - hunt.Y) * (free.Y - hunt.Y)));
            (hunt.X, hunt.Y) = (open.X, open.Y);
        }

        dunes.Buildings.Add(gate);
    }

    // The way to the island did not exist yet.
    private void Launch(GameState state)
    {
        if (!state.Maps.TryGetValue("coast", out MapState? coast) || coast.Warps.Any(warp => warp.Map == "isle"))
        {
            return;
        }

        MapState fresh = generator.Coast(state.World.Seed);
        coast.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "isle"));
        bool Landing(Cell cell) => cell.X is 20 or 21 && cell.Y >= 22;

        foreach (Cell cell in from y in Enumerable.Range(26, 3) from x in Enumerable.Range(20, 2) select new Cell(x, y))
        {
            // Whatever the players put on the end of the jetty, or in the water beyond it, is set down elsewhere.
            if (coast.ObjectAt(cell) is { Kind: ObjectKind.Placed, Item: "crab_pot" } pot)
            {
                Refloat(coast, pot, cell, Landing);
            }
            else if (coast.ObjectAt(cell) is { Kind: ObjectKind.Placed } placed)
            {
                MoveAside(coast, placed, cell, free => !Landing(free));
            }

            coast.Objects.Remove(coast.Index(cell));
            coast.SetGround(cell, Ground.Bridge);

            if (fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                coast.Objects[coast.Index(cell)] = barrier;
            }
        }
    }

    // The dive raft had not been moored off the island yet.
    private void Moor(GameState state)
    {
        if (!state.Maps.TryGetValue("isle", out MapState? isle) || isle.Buildings.Any(building => building.Id == "dive_raft"))
        {
            return;
        }

        MapState fresh = generator.Isle(state.World.Seed);
        BuildingState raft = fresh.Buildings.Single(building => building.Id == "dive_raft");
        bool Taken(Cell cell) => cell.X is >= 1 and <= 7 && cell.Y is 19 or 20;

        foreach (Cell cell in from y in Enumerable.Range(19, 2) from x in Enumerable.Range(1, 7) select new Cell(x, y))
        {
            // Whatever the players put or were sent in the way is set down elsewhere, and a crab pot stays in the water.
            if (isle.ObjectAt(cell) is { Kind: ObjectKind.Placed, Item: "crab_pot" } pot)
            {
                Refloat(isle, pot, cell, Taken);
            }
            else if (isle.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.Treasure or ObjectKind.Keepsake or ObjectKind.Forage } kept)
            {
                MoveAside(isle, kept, cell, free => !Taken(free));
            }

            isle.Objects.Remove(isle.Index(cell));

            if (fresh.GroundAt(cell) == Ground.Bridge)
            {
                isle.SetGround(cell, Ground.Bridge);
            }
        }

        // A lost keepsake is looked for where it is noted to lie.
        if (state.World.LostMap == isle.Id && isle.Objects.Where(pair => pair.Value.Kind == ObjectKind.Keepsake).Select(pair => (int?)pair.Key).FirstOrDefault() is { } lost)
        {
            state.World.LostCell = lost;
        }

        // A treasure marked under the planks could never be dug up.
        foreach (TreasureState hunt in state.Players.Values.Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == "isle" && Taken(new Cell(hunt.X, hunt.Y))))
        {
            Cell open = Enumerable.Range(0, isle.Width * isle.Height)
                .Select(isle.CellAt)
                .Where(free => !Taken(free) && isle.GroundAt(free) == Ground.Sand && isle.ObjectAt(free) is null && isle.BuildingAt(free) is null)
                .MinBy(free => ((free.X - hunt.X) * (free.X - hunt.X)) + ((free.Y - hunt.Y) * (free.Y - hunt.Y)));
            (hunt.X, hunt.Y) = (open.X, open.Y);
        }

        isle.Buildings.Add(raft);
        isle.Places["pier"] = fresh.Places["pier"];
        isle.Places["surface"] = fresh.Places["surface"];
    }

    // The warden's arena had not been opened in the forest yet.
    private void Muster(GameState state)
    {
        if (!state.Maps.ContainsKey("arena"))
        {
            state.Maps["arena"] = generator.Arena();
        }

        if (!state.Maps.TryGetValue("forest", out MapState? forest) || forest.Buildings.Any(building => building.Id == "arena_gate"))
        {
            return;
        }

        BuildingState gate = generator.Forest(state.World.Seed).Buildings.Single(building => building.Id == "arena_gate");
        List<Cell> road = [.. from x in Enumerable.Range(40, 3) select new Cell(x, 18)];
        bool Taken(Cell cell) => gate.Covers(cell) || road.Contains(cell);

        foreach (Cell cell in road.Concat(from y in Enumerable.Range(gate.Y, gate.Height) from x in Enumerable.Range(gate.X, gate.Width) select new Cell(x, y)))
        {
            // Whatever the players put, planted or were sent in the way is set down beside it.
            if (forest.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Treasure or ObjectKind.Keepsake or ObjectKind.Forage } kept)
            {
                forest.Objects.Remove(forest.Index(cell));
                MoveAside(forest, kept, cell, free => !Taken(free));
            }

            forest.Objects.Remove(forest.Index(cell));
            forest.SetGround(cell, road.Contains(cell) ? Ground.Path : Ground.Grass);
        }

        // Anyone saved where the walls now stand would wake inside them.
        foreach (PlayerState player in state.Players.Values.Where(player => player.Map == forest.Id && Taken(new Cell((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y - 0.1f)))))
        {
            (player.X, player.Y) = (gate.Door.X + 0.5f, gate.Door.Y + 1.6f);
        }

        // A lost keepsake is looked for where it is noted to lie.
        if (state.World.LostMap == forest.Id && forest.Objects.Where(pair => pair.Value.Kind == ObjectKind.Keepsake).Select(pair => (int?)pair.Key).FirstOrDefault() is { } lost)
        {
            state.World.LostCell = lost;
        }

        // A treasure marked under the walls could never be dug up.
        foreach (TreasureState hunt in state.Players.Values.Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == forest.Id && Taken(new Cell(hunt.X, hunt.Y))))
        {
            Cell open = Enumerable.Range(0, forest.Width * forest.Height)
                .Select(forest.CellAt)
                .Where(free => !Taken(free) && forest.GroundAt(free) == Ground.Grass && forest.ObjectAt(free) is null && forest.BuildingAt(free) is null)
                .MinBy(free => ((free.X - hunt.X) * (free.X - hunt.X)) + ((free.Y - hunt.Y) * (free.Y - hunt.Y)));
            (hunt.X, hunt.Y) = (open.X, open.Y);
        }

        // Courses laid across the spot are laid anew.
        state.World.Courses.Clear();
        forest.Buildings.Add(gate);
    }

    // The causeway to the volcano had not been found off the island's east shore yet.
    private void Pave(GameState state)
    {
        if (!state.Maps.TryGetValue("isle", out MapState? isle) || isle.Warps.Any(warp => warp.Map == "volcano"))
        {
            return;
        }

        MapState fresh = generator.Isle(state.World.Seed);
        isle.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "volcano"));
        bool Road(Cell cell) => cell.X is >= 39 and <= 45 && cell.Y is 18 or 19;

        foreach (Cell cell in from y in Enumerable.Range(18, 2) from x in Enumerable.Range(39, 7) select new Cell(x, y))
        {
            // Whatever the players put, planted or were sent in the way is set down elsewhere, and a crab pot stays in the water.
            if (isle.ObjectAt(cell) is { Kind: ObjectKind.Placed, Item: "crab_pot" } pot)
            {
                Refloat(isle, pot, cell, Road);
            }
            else if (isle.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Sapling or ObjectKind.Treasure or ObjectKind.Keepsake or ObjectKind.Forage } kept)
            {
                MoveAside(isle, kept, cell, free => !Road(free));
            }

            isle.Objects.Remove(isle.Index(cell));
            isle.SetGround(cell, Ground.Basalt);

            if (fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                isle.Objects[isle.Index(cell)] = barrier;
            }
        }

        // Anyone saved on the east edge of the beach would wake inside the boulders, or be set down past them.
        foreach (PlayerState player in state.Players.Values.Where(player => player.Map == isle.Id && (player.Stands(new Cell(42, 18)) || player.Stands(new Cell(42, 19)))))
        {
            (player.X, player.Y) = (41.5f, player.Y < 19 ? 18.6f : 19.6f);
        }

        // A lost keepsake is looked for where it is noted to lie.
        if (state.World.LostMap == isle.Id && isle.Objects.Where(pair => pair.Value.Kind == ObjectKind.Keepsake).Select(pair => (int?)pair.Key).FirstOrDefault() is { } lost)
        {
            state.World.LostCell = lost;
        }

        // A treasure marked where the boulders now stand could never be dug up.
        foreach (TreasureState hunt in state.Players.Values.Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == "isle" && Road(new Cell(hunt.X, hunt.Y))))
        {
            Cell open = Enumerable.Range(0, isle.Width * isle.Height)
                .Select(isle.CellAt)
                .Where(free => !Road(free) && isle.GroundAt(free) == Ground.Sand && isle.ObjectAt(free) is null && isle.BuildingAt(free) is null)
                .MinBy(free => ((free.X - hunt.X) * (free.X - hunt.X)) + ((free.Y - hunt.Y) * (free.Y - hunt.Y)));
            (hunt.X, hunt.Y) = (open.X, open.Y);
        }
    }

    // The headland, its sea cave and the track up to it from the coast had not been found yet.
    private void Overlook(GameState state)
    {
        if (!state.Maps.ContainsKey("headland"))
        {
            state.Maps["headland"] = generator.Headland(state.World.Seed);
        }

        if (!state.Maps.ContainsKey("seacave"))
        {
            state.Maps["seacave"] = generator.SeaCave(state.World.Seed);
        }

        if (!state.Maps.TryGetValue("coast", out MapState? coast) || coast.Warps.Any(warp => warp.Map == "headland"))
        {
            return;
        }

        MapState fresh = generator.Coast(state.World.Seed);
        coast.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "headland"));
        List<Cell> road = [.. from y in Enumerable.Range(0, 15) from x in Enumerable.Range(20, 2) select new Cell(x, y), .. from y in Enumerable.Range(15, 2) from x in Enumerable.Range(14, 8) select new Cell(x, y)];
        bool Road(Cell cell) => road.Contains(cell);

        foreach (Cell cell in road)
        {
            // Whatever the players put, planted or were sent in the way is set down beside it.
            if (coast.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Sapling or ObjectKind.Treasure or ObjectKind.Keepsake or ObjectKind.Forage } kept)
            {
                coast.Objects.Remove(coast.Index(cell));
                MoveAside(coast, kept, cell, free => !Road(free));
            }

            coast.Objects.Remove(coast.Index(cell));
            coast.SetGround(cell, Ground.Path);

            if (!state.World.Cleared.Contains("seastair") && fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                coast.Objects[coast.Index(cell)] = barrier;
            }
        }

        // Anyone saved where the stair now stands would wake inside it.
        foreach (PlayerState player in state.Players.Values.Where(player => player.Map == coast.Id && (player.Stands(new Cell(20, 1)) || player.Stands(new Cell(21, 1)) || player.Stands(new Cell(20, 0)) || player.Stands(new Cell(21, 0)))))
        {
            player.Y = 2.6f;
        }

        // A lost keepsake is looked for where it is noted to lie.
        if (state.World.LostMap == coast.Id && coast.Objects.Where(pair => pair.Value.Kind == ObjectKind.Keepsake).Select(pair => (int?)pair.Key).FirstOrDefault() is { } lost)
        {
            state.World.LostCell = lost;
        }

        // A treasure marked on the track could never be dug up.
        foreach (TreasureState hunt in state.Players.Values.Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == coast.Id && Road(new Cell(hunt.X, hunt.Y))))
        {
            Cell open = Enumerable.Range(0, coast.Width * coast.Height)
                .Select(coast.CellAt)
                .Where(free => !Road(free) && coast.GroundAt(free) == Ground.Sand && coast.ObjectAt(free) is null && coast.BuildingAt(free) is null)
                .MinBy(free => ((free.X - hunt.X) * (free.X - hunt.X)) + ((free.Y - hunt.Y) * (free.Y - hunt.Y)));
            (hunt.X, hunt.Y) = (open.X, open.Y);
        }
    }

    // The steaming hollow and the road to it from the highlands had not been found yet.
    private void Unwind(GameState state)
    {
        if (!state.Maps.ContainsKey("hollow"))
        {
            state.Maps["hollow"] = generator.Hollow(state.World.Seed);
        }

        if (!state.Maps.TryGetValue("highlands", out MapState? highlands) || highlands.Warps.Any(warp => warp.Map == "hollow"))
        {
            return;
        }

        MapState fresh = generator.Highlands(state.World.Seed);
        highlands.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "hollow"));
        List<Cell> road = [.. from y in Enumerable.Range(20, 2) from x in Enumerable.Range(23, 21) select new Cell(x, y)];
        bool Road(Cell cell) => road.Contains(cell);

        foreach (Cell cell in road)
        {
            // Whatever the players put, planted or were sent in the way is set down beside it.
            if (highlands.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Sapling or ObjectKind.Treasure or ObjectKind.Keepsake or ObjectKind.Forage } kept)
            {
                highlands.Objects.Remove(highlands.Index(cell));
                MoveAside(highlands, kept, cell, free => !Road(free));
            }

            highlands.Objects.Remove(highlands.Index(cell));
            highlands.SetGround(cell, Ground.Path);

            if (!state.World.Cleared.Contains("hollowfall") && fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                highlands.Objects[highlands.Index(cell)] = barrier;
            }
        }

        // Anyone saved where the rockfall now lies would wake inside it.
        foreach (PlayerState player in state.Players.Values.Where(player => player.Map == highlands.Id && (player.Stands(new Cell(42, 20)) || player.Stands(new Cell(42, 21)))))
        {
            player.X = 41.5f;
        }

        // A lost keepsake is looked for where it is noted to lie.
        if (state.World.LostMap == highlands.Id && highlands.Objects.Where(pair => pair.Value.Kind == ObjectKind.Keepsake).Select(pair => (int?)pair.Key).FirstOrDefault() is { } lost)
        {
            state.World.LostCell = lost;
        }

        // A treasure marked on the road could never be dug up.
        foreach (TreasureState hunt in state.Players.Values.Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == highlands.Id && Road(new Cell(hunt.X, hunt.Y))))
        {
            Cell open = Enumerable.Range(0, highlands.Width * highlands.Height)
                .Select(highlands.CellAt)
                .Where(free => !Road(free) && highlands.GroundAt(free) is Ground.Alpine or Ground.Scree && highlands.ObjectAt(free) is null && highlands.BuildingAt(free) is null)
                .MinBy(free => ((free.X - hunt.X) * (free.X - hunt.X)) + ((free.Y - hunt.Y) * (free.Y - hunt.Y)));
            (hunt.X, hunt.Y) = (open.X, open.Y);
        }
    }

    private void Refloat(MapState map, MapObject pot, Cell near, Func<Cell, bool> taken)
    {
        Cell water = Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Where(free => !taken(free) && map.GroundAt(free) == Ground.Water && map.ObjectAt(free) is null && Banked(map, free))
            .MinBy(free => ((free.X - near.X) * (free.X - near.X)) + ((free.Y - near.Y) * (free.Y - near.Y)));
        map.Objects[map.Index(water)] = pot;
    }

    private bool Banked(MapState map, Cell at)
        => ((Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)]).Any(cell => map.Contains(cell) && !map.IsBlocked(cell));

    // The way east from the river did not exist yet.
    private void Open(GameState state)
    {
        if (!state.Maps.TryGetValue("river", out MapState? river) || river.Warps.Any(warp => warp.Map == "coast"))
        {
            return;
        }

        MapState fresh = generator.River(state.World.Seed);
        river.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "coast"));

        foreach (Cell cell in from y in Enumerable.Range(8, 5) from x in Enumerable.Range(43, 5) select new Cell(x, y))
        {
            // The new corner of the river is laid out as in a new world, around anything the players put there.
            if (river.ObjectAt(cell) is { Kind: ObjectKind.Placed } placed)
            {
                if (fresh.ObjectAt(cell) is not { Kind: ObjectKind.Obstacle })
                {
                    continue;
                }

                // Nothing may stand in for the washed-out way, so it is set down nearby.
                MoveAside(river, placed, new Cell(42, 10), free => free.X < 43);
            }

            river.Objects.Remove(river.Index(cell));

            if (fresh.ObjectAt(cell) is { } found)
            {
                river.Objects[river.Index(cell)] = found;
            }
        }
    }

    // The way north from the forest did not exist yet.
    private void Climb(GameState state)
    {
        if (!state.Maps.TryGetValue("forest", out MapState? forest) || forest.Warps.Any(warp => warp.Map == "highlands"))
        {
            return;
        }

        MapState fresh = generator.Forest(state.World.Seed);
        forest.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "highlands"));

        foreach (Cell cell in from y in Enumerable.Range(0, 19) from x in Enumerable.Range(24, 2) select new Cell(x, y))
        {
            // Whatever the players put or planted in the way is set down beside it.
            if (forest.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree } kept)
            {
                MoveAside(forest, kept, cell, free => free.X is < 24 or > 25);
            }

            forest.Objects.Remove(forest.Index(cell));
            forest.SetGround(cell, Ground.Path);

            if (fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                forest.Objects[forest.Index(cell)] = barrier;
            }
        }
    }

    // The way up from the highlands did not exist yet.
    private void Ascend(GameState state)
    {
        if (!state.Maps.TryGetValue("highlands", out MapState? highlands) || highlands.Warps.Any(warp => warp.Map == "frostpeak"))
        {
            return;
        }

        MapState fresh = generator.Highlands(state.World.Seed);
        highlands.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "frostpeak"));
        bool Road(Cell cell) => cell.X is 21 or 22 && cell.Y <= 9;

        foreach (Cell cell in from y in Enumerable.Range(0, 10) from x in Enumerable.Range(21, 2) select new Cell(x, y))
        {
            // Whatever the players put or planted in the way is set down beside it.
            if (highlands.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree } kept)
            {
                MoveAside(highlands, kept, cell, free => !Road(free));
            }

            highlands.Objects.Remove(highlands.Index(cell));
            highlands.SetGround(cell, Ground.Path);

            if (fresh.ObjectAt(cell) is { Kind: ObjectKind.Obstacle } barrier)
            {
                highlands.Objects[highlands.Index(cell)] = barrier;
            }
        }

        // A treasure marked where the ice now stands could never be dug up.
        foreach (TreasureState hunt in state.Players.Values.Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == "highlands" && Road(new Cell(hunt.X, hunt.Y))))
        {
            Cell open = Enumerable.Range(0, highlands.Width * highlands.Height)
                .Select(highlands.CellAt)
                .Where(free => !Road(free) && highlands.GroundAt(free) == Ground.Alpine && highlands.ObjectAt(free) is null && highlands.BuildingAt(free) is null)
                .MinBy(free => ((free.X - hunt.X) * (free.X - hunt.X)) + ((free.Y - hunt.Y) * (free.Y - hunt.Y)));
            (hunt.X, hunt.Y) = (open.X, open.Y);
        }
    }

    // The shrine and the way to it did not exist yet.
    private void Consecrate(GameState state)
    {
        if (!state.Maps.TryGetValue("forest", out MapState? forest) || forest.Buildings.Any(building => building.Id == "shrine"))
        {
            return;
        }

        BuildingState shrine = generator.Forest(state.World.Seed).Buildings.Single(building => building.Id == "shrine");
        List<Cell> path = [.. from y in Enumerable.Range(19, 2) from x in Enumerable.Range(10, 8) select new Cell(x, y), .. from y in Enumerable.Range(10, 9) from x in Enumerable.Range(10, 2) select new Cell(x, y)];
        bool Taken(Cell cell) => shrine.Covers(cell) || path.Contains(cell);

        foreach (Cell cell in path.Concat(from y in Enumerable.Range(shrine.Y, shrine.Height) from x in Enumerable.Range(shrine.X, shrine.Width) select new Cell(x, y)))
        {
            if (forest.ObjectAt(cell) is { Kind: ObjectKind.Placed or ObjectKind.FruitTree } kept)
            {
                forest.Objects.Remove(forest.Index(cell));
                MoveAside(forest, kept, cell, free => !Taken(free));
            }

            forest.Objects.Remove(forest.Index(cell));
            forest.SetGround(cell, shrine.Covers(cell) ? Ground.Grass : Ground.Path);
        }

        forest.Buildings.Add(shrine);
    }

    private void MoveAside(MapState map, MapObject placed, Cell near, Func<Cell, bool> allowed)
    {
        Cell free = Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Where(cell => !map.IsBlocked(cell) && map.ObjectAt(cell) is null && allowed(cell))
            .MinBy(cell => ((cell.X - near.X) * (cell.X - near.X)) + ((cell.Y - near.Y) * (cell.Y - near.Y)));
        map.Objects[map.Index(free)] = placed;
    }

    // Wild growth is cleared where a newcomer will pitch camp.
    private void Tidy(MapState farm, Cell door)
    {
        foreach (Cell cell in from y in Enumerable.Range(door.Y - 4, 7) from x in Enumerable.Range(door.X - 4, 9) select new Cell(x, y))
        {
            if (farm.ObjectAt(cell) is { Kind: ObjectKind.Tree or ObjectKind.Stump or ObjectKind.Rock or ObjectKind.Weed or ObjectKind.Bush or ObjectKind.Sapling })
            {
                farm.Objects.Remove(farm.Index(cell));
            }
        }
    }
}
