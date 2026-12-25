namespace Markwardt.TownSim;

/// <summary>Tests of world generation.</summary>
internal sealed class MapGeneratorTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [1, 7, 42, 1234, 99999];
    private readonly MapGenerator generator = new(new Catalog(), new MapStitcher(new Catalog(), new MapGrower(new Catalog())));
    private readonly Pathfinder pathfinder = new();
    private readonly Catalog catalog = new();

    /// <summary>The same seed always makes the same world, and another seed another.</summary>
    [Test]
    public void WorldsAreDeterminedByTheSeed()
    {
        GameJson json = new();

        json.Write(generator.Settlement(5)).ShouldBe(json.Write(generator.Settlement(5)));
        json.Write(generator.Forest(5)).ShouldBe(json.Write(generator.Forest(5)));
        json.Write(generator.River(5)).ShouldBe(json.Write(generator.River(5)));
        json.Write(generator.Ruins(5)).ShouldBe(json.Write(generator.Ruins(5)));
        json.Write(generator.Mine(3, 5)).ShouldBe(json.Write(generator.Mine(3, 5)));
        json.Write(generator.Settlement(5)).ShouldNotBe(json.Write(generator.Settlement(6)));
    }

    /// <summary>The river wanders between its two lakes, yet its bridge spans it where it always did and the dock stands at the water.</summary>
    [Test]
    public void TheWanderingRiverKeepsItsCrossings()
    {
        Catalog catalog = new();
        MapState map = generator.Overworld(7);

        Enumerable.Range(11, 11).Select(y => map.GroundAt(catalog.Spot("river", 23, y))).Distinct().ShouldBe([Ground.Bridge]);
        map.GroundAt(catalog.Spot("river", 18, 13)).ShouldBe(Ground.Water);
        Enumerable.Range(-6, 52).Select(x => Enumerable.Range(6, 22).Count(y => map.GroundAt(catalog.Spot("river", x, y)) is Ground.Water or Ground.Bridge)).ShouldAllBe(wide => wide >= 3);
        Enumerable.Range(30, 20).Select(x => Enumerable.Range(6, 22).First(y => map.GroundAt(catalog.Spot("river", x, y)) == Ground.Water)).Distinct().Count().ShouldBeGreaterThan(3);
    }

    /// <summary>Obstacles close the four ways out until their tiles are cleared.</summary>
    [Test]
    public void ObstaclesBlockEveryExitUntilCleared()
    {
        foreach (int seed in seeds)
        {
            MapState map = generator.Settlement(seed);
            Cell home = map.Places["home"];
            HashSet<Cell> before = Reach(map, home);
            map.Warps.Select(Destination).Distinct().Count().ShouldBe(4);
            map.Warps.ShouldAllBe(warp => !before.Contains(warp.From));

            foreach (int index in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Obstacle).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
            }

            HashSet<Cell> after = Reach(map, home);
            map.Warps.ShouldAllBe(warp => after.Contains(warp.From), $"seed {seed}");
        }
    }

    /// <summary>Every tree that grows wild in an area, and every one walling it in, is the one kind of its country, so that no area mixes oaks with pines or palms with firs.</summary>
    [Test]
    public void EachAreaGrowsOnlyItsOwnTree()
    {
        Catalog catalog = new();

        foreach (int seed in seeds)
        {
            foreach (MapState map in (MapState[])[generator.Settlement(seed), generator.Forest(seed), generator.River(seed), generator.Ruins(seed), generator.Coast(seed), generator.Highlands(seed), generator.Marsh(seed), generator.Dunes(seed), generator.Isle(seed), generator.Frostpeak(seed)])
            {
                BiomeInfo biome = catalog.Biomes[map.Id];
                List<string> trees = [.. map.Objects.Values.Where(found => found.Kind is ObjectKind.Tree or ObjectKind.Scenery && found.Item.StartsWith("tree_", StringComparison.Ordinal)).Select(found => found.Item)];
                trees.ShouldNotBeEmpty(map.Id);
                trees.ShouldAllBe(tree => tree == biome.Tree, $"{map.Id} with seed {seed}");
            }
        }
    }

    /// <summary>A tree's crown is three tiles across, so two keep three tiles apart, while something low may stand right by a trunk.</summary>
    [Test]
    public void CrownsKeepTreesApartButNotWhatIsLow()
    {
        MapState map = new() { Id = "test", Width = 12, Height = 12, Tiles = [.. Enumerable.Repeat((byte)Ground.Grass, 144)] };
        MapObject oak = new() { Kind = ObjectKind.Tree, Item = "tree_oak" };
        map.Objects[map.Index(new Cell(4, 4))] = oak;

        map.Fits(new Cell(6, 4), oak).ShouldBeFalse();
        map.Fits(new Cell(6, 6), oak).ShouldBeFalse();
        map.Fits(new Cell(7, 4), oak).ShouldBeTrue();
        map.Fits(new Cell(4, 7), oak).ShouldBeTrue();
        map.Fits(new Cell(5, 4), new MapObject { Kind = ObjectKind.Rock }).ShouldBeTrue();
        map.Fits(new Cell(5, 4), new MapObject { Kind = ObjectKind.Bush }).ShouldBeTrue();
        map.Fits(new Cell(2, 5), new MapObject { Kind = ObjectKind.Bush }).ShouldBeTrue();
        map.Fits(new Cell(3, 4), new MapObject { Kind = ObjectKind.Bush }).ShouldBeFalse();

        map.Buildings.Add(new BuildingState { Id = "shed", Sprite = "shed", X = 9, Y = 8, Width = 2, Height = 2 });
        map.Fits(new Cell(8, 8), oak).ShouldBeFalse();
        map.Fits(new Cell(7, 8), oak).ShouldBeTrue();
        map.Fits(new Cell(8, 8), new MapObject { Kind = ObjectKind.Rock }).ShouldBeTrue();
    }

    /// <summary>No wild tree or bush of a world fills space another thing or a building does.</summary>
    [Test]
    public void NothingWildFillsAnothersSpace()
    {
        foreach (int seed in seeds)
        {
            foreach (MapState map in (MapState[])[generator.Overworld(seed), generator.Isles(seed), .. catalog.Islands.Select(island => generator.Island(island, seed))])
            {
                foreach ((int index, MapObject thing) in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Bush).ToList())
                {
                    map.Objects.Remove(index);
                    map.Fits(map.CellAt(index), thing).ShouldBeTrue($"{map.Id} {thing.Item} at {map.CellAt(index)} with seed {seed}");
                    map.Objects[index] = thing;
                }
            }

            MapState overworld = generator.Overworld(seed);
            overworld.Objects.Values.Count(found => found.Kind == ObjectKind.Bush).ShouldBeGreaterThan(50);
            overworld.Objects.Values.Count(found => found.Kind == ObjectKind.Tree).ShouldBeGreaterThan(200);
        }
    }

    /// <summary>The trees that wall the land keep the room any other tree does, and lower growth stands between them, so that no way opens through the wall.</summary>
    [Test]
    public void TheWoodsEdgeSpacesItsTreesAndStaysClosed()
    {
        MapStitcher stitcher = new(catalog, new MapGrower(catalog));

        foreach (int seed in seeds)
        {
            MapState map = generator.Overworld(seed);
            MapState packed = stitcher.Stitch("overworld", [generator.Settlement(seed), generator.Forest(seed), generator.River(seed), generator.Ruins(seed), generator.Coast(seed), generator.Highlands(seed), generator.Marsh(seed), generator.Dunes(seed), generator.Frostpeak(seed), generator.Headland(seed), generator.Hollow(seed)], seed);
            List<Rect2I> cleared = [.. catalog.TownGrounds.Select(ground => new Rect2I(catalog.Spot("settlement", ground.X, ground.Y).X - 3, catalog.Spot("settlement", ground.X, ground.Y).Y - 3, ground.Width + 6, ground.Height + 6))];

            // All but what is cleared for the town with the three tiles its ground may run on past it, or its lanes.
            foreach (Cell cell in packed.Objects.Where(pair => pair.Value.Kind == ObjectKind.Scenery && pair.Value.IsTree).Select(pair => packed.CellAt(pair.Key)).Where(cell => map.GroundAt(cell) != Ground.Path && !cleared.Any(ground => ground.HasPoint(new Vector2I(cell.X, cell.Y)))))
            {
                map.IsBlocked(cell).ShouldBeTrue($"{cell} with seed {seed}");
            }

            List<(int Index, MapObject Thing)> edge = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Scenery && pair.Value.IsTree).Select(pair => (pair.Key, pair.Value))];
            edge.ShouldNotBeEmpty();

            foreach ((int index, MapObject thing) in edge)
            {
                map.Objects.Remove(index);
                map.Headroom(map.CellAt(index), thing).ShouldBeTrue($"{thing.Item} at {map.CellAt(index)} with seed {seed}");
                map.Objects[index] = thing;
            }

            map.Objects.Values.Count(found => found.Kind == ObjectKind.Scenery && found.Item == "bush").ShouldBeGreaterThan(edge.Count / 2);
        }
    }

    /// <summary>Nothing grows on the ridge, no crown or bush hangs over its rock, and the rock comes right up to the road in the pass, so nothing stands beside the rockslide either.</summary>
    [Test]
    public void TheRidgeIsBareRock()
    {
        foreach (int seed in seeds)
        {
            MapState map = generator.Settlement(seed);

            foreach ((int index, MapObject found) in map.Objects.Where(pair => map.Tall(pair.Value) || pair.Value.Kind == ObjectKind.Bush))
            {
                Cell cell = map.CellAt(index);
                int above = found.Kind == ObjectKind.Bush ? 1 : 4;
                bool over = Enumerable.Range(-above, above + 1).Any(dy => Enumerable.Range(-1, 3).Any(dx => map.GroundAt(new Cell(cell.X + dx, cell.Y + dy)) == Ground.Cliff));
                over.ShouldBeFalse($"{found.Item} at {cell} with seed {seed}");
            }

            foreach (int y in Enumerable.Range(0, 3))
            {
                map.GroundAt(new Cell(30, y)).ShouldBe(Ground.Cliff, $"seed {seed}");
                map.GroundAt(new Cell(33, y)).ShouldBe(Ground.Cliff, $"seed {seed}");
            }
        }
    }

    /// <summary>The roads and the green they meet at are trodden earth all through, with no patch of paving in the middle of them.</summary>
    [Test]
    public void TheRoadsAreUnpaved()
    {
        foreach (int seed in seeds)
        {
            MapState map = generator.Settlement(seed);
            Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).ShouldNotContain(cell => map.GroundAt(cell) == Ground.Stone, $"seed {seed}");
            map.GroundAt(new Cell(32, 24)).ShouldBe(Ground.Path);
        }
    }

    /// <summary>Every door and shared place can be walked to once trees, rocks and weeds are cleared away.</summary>
    [Test]
    public void DoorsAndPlacesAreReachable()
    {
        foreach (int seed in seeds)
        {
            MapState map = generator.Settlement(seed);

            foreach (int index in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Bush or ObjectKind.Weed).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
            }

            HashSet<Cell> reached = Reach(map, map.Places["home"]);

            foreach ((string name, Cell place) in map.Places.Where(pair => pair.Value.X >= 0 && pair.Value.Y >= 0 && pair.Value.X < map.Width && pair.Value.Y < map.Height))
            {
                reached.ShouldContain(place, $"{name} with seed {seed}");
            }
        }
    }

    /// <summary>The ridge, the water and the treeline leave every plot that may one day be built on as open ground, and every villager's plot and doorstep as grass.</summary>
    [Test]
    public void BuildingPlotsAreLeftOpen()
    {
        Rect2I[] projects = [new(27, 26, 2, 2), new(51, 39, 4, 3), new(56, 39, 5, 3), new(34, 31, 5, 3), new(2, 28, 5, 3), new(2, 36, 4, 3), new(41, 29, 7, 4), new(35, 28, 3, 2), new(38, 28, 3, 2), new(27, 18, 3, 2), new(23, 19, 3, 2), new(34, 18, 3, 2)];

        foreach (int seed in seeds)
        {
            MapState map = generator.Settlement(seed);
            IEnumerable<Rect2I> homes = map.Places.Where(place => place.Key.StartsWith("door_") && place.Key != "door_player" && place.Value.X >= 4 && place.Value.Y >= 4 && place.Value.X < map.Width - 4 && place.Value.Y < map.Height - 4).Select(place => new Rect2I(place.Value.X - 3, place.Value.Y - 4, 6, 5));

            foreach ((Rect2I plot, bool home) in projects.Select(plot => (plot, false)).Concat(homes.Select(plot => (plot, true))))
            {
                foreach (Cell cell in Enumerable.Range(plot.Position.X, plot.Size.X).SelectMany(x => Enumerable.Range(plot.Position.Y, plot.Size.Y).Select(y => new Cell(x, y))))
                {
                    map.GroundAt(cell).ShouldBeOneOf(home ? [Ground.Grass] : [Ground.Grass, Ground.Dirt, Ground.Path], $"{plot} {cell} with seed {seed}");
                    map.ObjectAt(cell)?.Kind.ShouldNotBe(ObjectKind.Scenery, $"{plot} with seed {seed}");
                }
            }
        }
    }

    /// <summary>The wild areas are walkable from their entrance and lead back to the settlement.</summary>
    [Test]
    public void WildMapsAreConnectedToTheirExits()
    {
        foreach (int seed in seeds)
        {
            foreach (MapState map in (MapState[])[generator.Forest(seed), generator.River(seed), generator.Ruins(seed), generator.Coast(seed), generator.Highlands(seed), generator.Marsh(seed), generator.Dunes(seed), generator.Isle(seed), generator.Frostpeak(seed), generator.Reef(seed), generator.Volcano(seed), generator.Headland(seed), generator.SeaCave(seed), generator.Hollow(seed)])
            {
                map.IsBlocked(map.Places["spawn"]).ShouldBeFalse();
                HashSet<Cell> reached = Reach(map, map.Places["spawn"]);
                map.Warps.ShouldNotBeEmpty();
                // The ways to the coast and the highlands are shut until cleared; every other way out is open.
                map.Warps.Where(warp => Destination(warp) is not ("coast" or "highlands" or "marsh" or "dunes" or "isle" or "frostpeak" or "volcano" or "headland" or "hollow")).ShouldAllBe(warp => reached.Contains(warp.From), $"{map.Id} seed {seed}");
            }

            MapState marsh = generator.Marsh(seed);
            HashSet<Cell> waded = Reach(marsh, marsh.Places["spawn"]);
            waded.ShouldContain(new Cell(40, 31), $"the far chest can be reached, seed {seed}");

            MapState river = generator.River(seed);
            Reach(river, river.Places["spawn"]).ShouldContain(new Cell(23, 15), "the bridge crosses the river");
        }
    }

    /// <summary>Every warp arrives on a tile one can stand on, and not on another warp.</summary>
    [Test]
    public void WarpsArriveOnFreeGround()
    {
        foreach (int seed in seeds)
        {
            Dictionary<string, MapState> maps = new MapState[] { generator.Overworld(seed), generator.Isles(seed), generator.Reef(seed), generator.SeaCave(seed) }.ToDictionary(map => map.Id);

            foreach (Warp warp in maps.Values.SelectMany(map => map.Warps).Where(warp => maps.ContainsKey(warp.Map)))
            {
                MapState target = maps[warp.Map];
                target.IsBlocked(warp.To).ShouldBeFalse($"{warp.Map} {warp.To}");
                target.Warps.ShouldNotContain(other => other.From == warp.To);
            }
        }
    }

    /// <summary>Every mine floor has a way from the entrance to the way out, whatever the seed.</summary>
    [Test]
    public void MineFloorsAreNeverSealed()
    {
        for (int floor = 1; floor <= 12; floor++)
        {
            foreach (int seed in seeds)
            {
                MapState map = generator.Mine(floor, seed);
                HashSet<Cell> reached = Reach(map, map.Places["spawn"]);
                map.Warps.ShouldAllBe(warp => reached.Contains(warp.From));
                pathfinder.Find(map, map.Places["spawn"], map.Warps[0].From).ShouldNotBeEmpty();
                map.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Rock);
                map.Objects.Values.Any(found => found.Kind == ObjectKind.Treasure).ShouldBe(floor % 5 == 0);
            }
        }
    }

    /// <summary>Nothing on a mine floor is left standing in its pool, and the chest is never buried in the rock.</summary>
    [Test]
    public void MinePoolsAndChestsAreClear()
    {
        foreach (int seed in Enumerable.Range(0, 60))
        {
            MapState map = generator.Mine(5, seed);

            map.Objects.Keys.ShouldAllBe(index => map.GroundAt(new Cell(index % map.Width, index / map.Width)) != Ground.Water, $"seed {seed}");
            map.GroundAt(new Cell(15, 5)).ShouldBe(Ground.Cave, $"seed {seed}");
        }
    }

    /// <summary>Deeper floors hold richer ore.</summary>
    [Test]
    public void OreGetsRicherWithDepth()
    {
        List<string> Ores(int floor) => [.. Enumerable.Range(0, 20).SelectMany(seed => generator.Mine(floor, seed).Objects.Values)
            .Where(found => found.Kind == ObjectKind.Ore).Select(found => found.Item).Distinct().Order()];

        Ores(1).ShouldBe(["ore_copper"]);
        Ores(5).ShouldBe(["ore_copper", "ore_iron"]);
        Ores(10).ShouldContain("ore_crystal");
        Ores(10).ShouldContain("ore_gold");
    }

    /// <summary>Homes grow with their tier and keep a bed and a way out that can be walked to.</summary>
    [Test]
    public void InteriorsGrowWithTheTier()
    {
        int width = generator.Interior("home", 0, new Cell(22, 17)).Width;

        for (int tier = 1; tier <= 3; tier++)
        {
            MapState home = generator.Interior("home", tier, new Cell(22, 17));
            home.Width.ShouldBeGreaterThan(width);
            width = home.Width;
            home.IsIndoors.ShouldBeTrue();
            home.Objects.Values.Count(found => found.Kind == ObjectKind.Bed).ShouldBe(2);
            home.Objects.Values.Count(found => found.Contents is not null).ShouldBe(1);
            HashSet<Cell> reached = Reach(home, home.Places["spawn"]);
            reached.ShouldContain(home.Warps.ShouldHaveSingleItem().From);
            reached.ShouldContain(new Cell(1, 4), "there is room at the foot of the bed");
            home.IsBlocked(new Cell(1, 3)).ShouldBeTrue("a bed is two tiles deep");

            MapState house = generator.Interior("house_finn", tier, new Cell(10, 10));
            house.Objects.Values.Count(found => found.Kind == ObjectKind.Bed).ShouldBe(1);
            house.Objects.Values.ShouldNotContain(found => found.Contents != null);
        }
    }

    /// <summary>A house stands on its door tile whatever its size.</summary>
    [Test]
    public void HousesStandOnTheirDoor()
    {
        for (int tier = 0; tier <= 3; tier++)
        {
            Cell door = generator.DoorOf("rowan");
            BuildingState house = generator.House("house_rowan", "house_rowan", tier, door);

            house.Sprite.ShouldBe($"house_rowan_{tier}");
            house.Door.ShouldBe(door);
            house.Covers(door).ShouldBeTrue();
        }
    }

    /// <summary>The lowest home level is a small tent with nothing but a bedroll, and later ones are rooms with beds.</summary>
    [Test]
    public void TheFirstHomeIsATent()
    {
        foreach (string id in (string[])["house_finn", "home"])
        {
            MapState tent = generator.Interior(id, 0, new Cell(5, 5));
            tent.Tent.ShouldBeTrue();
            (tent.Width, tent.Height).ShouldBe((5, 6));
            tent.Objects.Values.Select(found => found.Item).ShouldBe(["sleeping_bag"]);
            HashSet<Cell> reached = Reach(tent, tent.Places["spawn"]);
            reached.ShouldContain(tent.Warps.ShouldHaveSingleItem().From);
            reached.ShouldContain(new Cell(2, 4), "the bedroll can be reached from its foot");
            tent.IsBlocked(new Cell(2, 3)).ShouldBeTrue("a bedroll is two tiles deep");
            tent.IsBlocked(tent.Places["middle"]).ShouldBeFalse();
        }

        MapState house = generator.Interior("house_finn", 1, new Cell(5, 5));
        house.Tent.ShouldBeFalse();
        house.Objects.Values.ShouldContain(found => found.Item == "bed");
    }

    /// <summary>Planks that only clip the edge of a pool are paved over, and those that cross water, either way, are left.</summary>
    [Test]
    public void StrayDecksArePaved()
    {
        string[] rows =
        [
            "~~~......",
            "~~BPP....",
            ".........",
            "..~......",
            "PPBPP....",
            "..~......",
            "...P.....",
            "..~B~....",
            "...P.....",
        ];
        MapState map = new() { Id = "overworld", Width = rows[0].Length, Height = rows.Length, Tiles = new byte[rows[0].Length * rows.Length] };

        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                map.SetGround(new Cell(x, y), rows[y][x] switch { 'B' => Ground.Bridge, 'P' => Ground.Path, '~' => Ground.Water, _ => Ground.Grass });
            }
        }

        map.PaveStrayDecks().ShouldBe(1);
        map.GroundAt(new Cell(2, 1)).ShouldBe(Ground.Path);
        map.GroundAt(new Cell(2, 4)).ShouldBe(Ground.Bridge);
        map.GroundAt(new Cell(3, 7)).ShouldBe(Ground.Bridge);
    }

    /// <summary>A sliver of water against rock and a puddle under planks are filled in, a pool and a hole in the ice are left.</summary>
    [Test]
    public void WaterThatMakesNoPoolIsDrained()
    {
        MapState map = new() { Id = "a", Width = 12, Height = 8, Tiles = [.. Enumerable.Repeat((byte)Ground.Grass, 96)] };
        map.SetGround(new Cell(1, 1), Ground.Cliff);
        map.SetGround(new Cell(2, 1), Ground.Water);
        map.SetGround(new Cell(5, 1), Ground.Water);
        map.SetGround(new Cell(6, 1), Ground.Bridge);
        map.SetGround(new Cell(7, 1), Ground.Water);
        map.SetGround(new Cell(9, 2), Ground.Ice);
        map.SetGround(new Cell(10, 2), Ground.Water);

        for (int y = 4; y < 7; y++)
        {
            for (int x = 1; x < 5; x++)
            {
                map.SetGround(new Cell(x, y), Ground.Water);
            }
        }

        map.DrainPuddles();
        map.PaveStrayDecks();

        map.GroundAt(new Cell(2, 1)).ShouldBe(Ground.Grass);
        map.GroundAt(new Cell(5, 1)).ShouldBe(Ground.Grass);
        map.GroundAt(new Cell(6, 1)).ShouldBe(Ground.Path);
        map.GroundAt(new Cell(10, 2)).ShouldBe(Ground.Water);
        map.GroundAt(new Cell(1, 4)).ShouldBe(Ground.Water);
    }

    /// <summary>The woods that wall the land in grow no tree out of the water.</summary>
    [Test]
    public void NoTreeStandsInTheSea()
    {
        MapState map = generator.Overworld(7);

        map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Scenery && pair.Value.IsTree && map.GroundAt(map.CellAt(pair.Key)) == Ground.Water).ShouldBeEmpty();
    }

    private static HashSet<Cell> Reach(MapState map, Cell start)
    {
        HashSet<Cell> seen = [start];
        Queue<Cell> open = new([start]);

        while (open.TryDequeue(out Cell at))
        {
            foreach (Cell next in (Cell[])[new(at.X + 1, at.Y), new(at.X - 1, at.Y), new(at.X, at.Y + 1), new(at.X, at.Y - 1)])
            {
                if (map.Contains(next) && !map.IsBlocked(next) && seen.Add(next))
                {
                    open.Enqueue(next);
                }
            }
        }

        return seen;
    }

    private string Destination(Warp warp)
        => catalog.Regions.FirstOrDefault(region => warp.To.X >= region.AreaX && warp.To.X < region.AreaX + region.AreaWidth && warp.To.Y >= region.AreaY && warp.To.Y < region.AreaY + region.AreaHeight && region.Map == warp.Map)?.Area ?? warp.Map;
}
