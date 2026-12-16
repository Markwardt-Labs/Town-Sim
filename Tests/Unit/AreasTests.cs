namespace Markwardt.TownSim;

/// <summary>Tests of how the maps of the world connect, and which of them are loaded for the players.</summary>
internal sealed class AreasTests(Node testScene) : TestClass(testScene)
{
    private readonly IAreas areas = new Areas();
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>A way out leads both ways: an area is next to where its warps lead and to every area whose warps lead to it.</summary>
    [Test]
    public void WarpsConnectBothWays()
    {
        MapState overworld = game.Farm;

        foreach (Warp warp in overworld.Warps.Where(warp => game.State.Maps.ContainsKey(warp.Map) && warp.Map != overworld.Id))
        {
            string from = overworld.AreaAt(warp.From);
            string to = game.State.Maps[warp.Map].AreaAt(warp.To);
            areas.Neighbors(game.State, from).ShouldContain(to, $"{from} leads to {to}");
            areas.Neighbors(game.State, to).ShouldContain(from, $"{to} leads back to {from}");
        }

        foreach (MapState map in game.State.Maps.Values.Where(map => map != overworld))
        {
            foreach (Warp warp in map.Warps.Where(warp => warp.Map == overworld.Id))
            {
                areas.Neighbors(game.State, overworld.AreaAt(warp.To)).ShouldContain(map.AreaAt(warp.From));
            }
        }
    }

    /// <summary>The areas of a map are walked between with no way out in the way: they border each other, every border is mutual and none is a warp.</summary>
    [Test]
    public void AreasOfOneMapAreJoinedSeamlessly()
    {
        foreach (MapState map in new[] { game.Farm, game.State.Maps["isles"] })
        {
            map.Areas.Count.ShouldBeGreaterThan(1);

            foreach (AreaState area in map.Areas)
            {
                area.Borders.ShouldNotBeEmpty(area.Id);
                area.Borders.ShouldNotContain(area.Id);

                foreach (string border in area.Borders)
                {
                    map.BordersOf(border).ShouldContain(area.Id, $"{border} should border {area.Id}");
                    areas.Neighbors(game.State, area.Id).ShouldContain(border);
                }
            }

            HashSet<string> reached = [map.Areas[0].Id];
            Queue<string> pending = new(reached);

            while (pending.TryDequeue(out string? next))
            {
                foreach (string border in map.BordersOf(next).Where(reached.Add))
                {
                    pending.Enqueue(border);
                }
            }

            reached.Count.ShouldBe(map.Areas.Count, $"every area of {map.Id} can be walked to from the first");
            map.Warps.Where(warp => warp.Map == map.Id).ShouldBeEmpty();
        }
    }

    /// <summary>The areas are cut out of the whole map, so every tile is one area's, and the cuts follow the land rather than a grid.</summary>
    [Test]
    public void EveryTileBelongsToOneArea()
    {
        MapState map = game.Farm;

        map.AreaTiles.Length.ShouldBe(map.Tiles.Length);
        map.AreaTiles.ShouldAllBe(at => at < map.Areas.Count);
        map.Areas.ShouldAllBe(area => map.CellsOf(area.Id).Any());
        map.Areas.Sum(area => map.CellsOf(area.Id).Count()).ShouldBe(map.Tiles.Length);

        foreach (AreaState area in map.Areas)
        {
            Cell home = map.Origin(area.Id);
            map.AreaAt(map.CellsOf(area.Id).First()).ShouldBe(area.Id);
            map.Contains(home).ShouldBeTrue();
        }

        Enumerable.Range(0, map.Width).Select(x => map.AreaAt(new Cell(x, 100))).Distinct().Count().ShouldBeGreaterThan(2);
    }

    /// <summary>Whatever one area is next to has it as a neighbor too, and nothing is its own neighbor or lacks a map.</summary>
    [Test]
    public void ConnectionsAreMutual()
    {
        game.Services.Actions.Map(game.Context, "mine2");
        game.Services.Actions.Map(game.Context, "mine3");
        game.Services.Actions.Map(game.Context, "barrow1");
        game.Services.Actions.Map(game.Context, "house_rowan");

        foreach (string area in game.State.Zones().Select(zone => zone.Id))
        {
            IReadOnlySet<string> next = areas.Neighbors(game.State, area);

            next.ShouldNotContain(area);
            next.Where(other => game.State.MapOf(other) is not null).ShouldBe(next.Where(other => game.State.Zones().Any(zone => zone.Id == other)), ignoreOrder: true);

            foreach (string other in next.Where(other => game.State.MapOf(other) is not null))
            {
                areas.Neighbors(game.State, other).ShouldContain(area, $"{other} should lead back to {area}");
            }
        }
    }

    /// <summary>The floors of a dungeon run one into the next, but only those that exist count.</summary>
    [Test]
    public void FloorsLeadToTheOnesBesideThem()
    {
        game.Services.Actions.Map(game.Context, "mine2");
        game.Services.Actions.Map(game.Context, "mine3");

        areas.Neighbors(game.State, "mine2").ShouldContain("mine3");
        areas.Neighbors(game.State, "mine3").ShouldContain("mine2");
        areas.Neighbors(game.State, "mine3").ShouldNotContain("mine4");
        areas.Neighbors(game.State, "mine3").ShouldNotContain("mine1");
    }

    /// <summary>A building's inside is next to the area it stands in once it has been made, as are the sky isles to the settlement.</summary>
    [Test]
    public void DoorsConnectToWhatIsInside()
    {
        Cell site = game.At("settlement", 10, 10);
        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = site.X, Y = site.Y, Width = 4, Height = 3 });
        game.Services.Actions.Map(game.Context, "greenhouse");
        game.Services.Actions.Map(game.Context, "skyholm");

        areas.Neighbors(game.State, "greenhouse").ShouldContain("settlement");
        areas.Neighbors(game.State, "skyholm").ShouldContain("settlement");
        areas.Neighbors(game.State, "settlement").ShouldContain("skyholm");
    }

    /// <summary>An area is loaded when someone is in it or it is next to one with someone in it, and a far one is not.</summary>
    [Test]
    public void OnlyTheAreasNearAPlayerAreLoaded()
    {
        IReadOnlySet<string> loaded = areas.Loaded(game.State, ["settlement"]);
        List<string> every = [.. game.State.Zones().Select(zone => zone.Id)];

        loaded.ShouldContain("settlement");
        loaded.ShouldBeSubsetOf(every);
        areas.Neighbors(game.State, "settlement").Where(near => game.State.MapOf(near) is not null).ShouldBeSubsetOf(loaded);
        loaded.Count.ShouldBeLessThan(every.Count);
        loaded.ShouldNotContain("frostpeak");

        IReadOnlySet<string> both = areas.Loaded(game.State, ["settlement", "frostpeak"]);

        loaded.ShouldBeSubsetOf(both);
        both.ShouldContain("frostpeak");
        areas.Neighbors(game.State, "frostpeak").Where(near => game.State.MapOf(near) is not null).ShouldBeSubsetOf(both);
        areas.Loaded(game.State, ["nowhere"]).ShouldBeEmpty();
        areas.Loaded(game.State, []).ShouldBeEmpty();
    }

    /// <summary>A waystone in a place a player does not hold is still on their list, from the facts the host keeps, while one they hold is found where it stands.</summary>
    [Test]
    public void WaystonesInPlacesNotHeldAreStillKnown()
    {
        Cell stone = game.At("settlement", 20, 20);
        game.Farm.Objects[game.Farm.Index(stone)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone" };
        game.World.Stones = ["far|3|4", "gone|1|1", "far|2|9"];

        game.State.Waystones().ShouldBe([("far", new Cell(3, 4)), ("far", new Cell(2, 9)), ("gone", new Cell(1, 1)), ("overworld", stone)]);

        MapState held = game.Farm.Slice(["forest"]);
        Cell elsewhere = game.At("settlement", 21, 20);
        game.State.Maps["overworld"] = held;
        game.World.Stones = [$"overworld|{stone.X}|{stone.Y}", $"overworld|{elsewhere.X}|{elsewhere.Y}"];

        game.State.Waystones().Select(found => found.Cell).ShouldBe([stone, elsewhere], ignoreOrder: true);
    }

    /// <summary>News of something lying underground names the place, not the floor.</summary>
    [Test]
    public void UndergroundFloorsAreNamedByTheirPlace()
    {
        new MapState { Id = "mine12" }.Whereabouts("mine12").ShouldBe("in the mine");
        new MapState { Id = "barrow3" }.Whereabouts("barrow3").ShouldBe("in the Sunken Barrow");
        new MapState { Id = "vault2" }.Whereabouts("vault2").ShouldBe("in the Undervault");
    }

    /// <summary>A slice holds only the areas it was cut for and keeps the map whole, a merge adds another area's cells without losing the first, and a drop leaves the area void again.</summary>
    [Test]
    public void ASliceHoldsOnlyItsAreasAndCanGrowAndShrink()
    {
        MapState whole = game.Farm;
        Cell inForest = game.At("forest", 10, 10);
        Cell inSettlement = game.At("settlement", 20, 20);
        whole.Objects[whole.Index(inForest)] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };
        whole.Objects[whole.Index(inSettlement)] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };

        MapState slice = whole.Slice(["settlement"]);

        slice.IsWhole.ShouldBeTrue();
        slice.Held.ShouldBe(["settlement"]);
        slice.AreaAt(inSettlement).ShouldBe("settlement");
        slice.ObjectAt(inSettlement).ShouldNotBeNull();
        slice.ObjectAt(inForest).ShouldBeNull();
        slice.GroundAt(inForest).ShouldBe(Ground.Void);

        slice.Merge(whole.Slice(["forest"]));

        slice.Held.ShouldBe(["settlement", "forest"], ignoreOrder: true);
        slice.ObjectAt(inForest).ShouldNotBeNull();
        slice.ObjectAt(inSettlement).ShouldNotBeNull();
        slice.GroundAt(inForest).ShouldBe(whole.GroundAt(inForest));

        slice.Drop("settlement").ShouldBeTrue();

        slice.Held.ShouldBe(["forest"]);
        slice.ObjectAt(inSettlement).ShouldBeNull();
        slice.GroundAt(inSettlement).ShouldBe(Ground.Void);
        slice.ObjectAt(inForest).ShouldNotBeNull();
        slice.Drop("forest").ShouldBeFalse();
    }

    /// <summary>Something in an area near a player is live and gets simulated, while something far from every player is left as data.</summary>
    [Test]
    public void OnlyWhatIsNearAPlayerIsLive()
    {
        game.Stand(game.Player, game.At("settlement", 30, 26));
        game.Context.Rouse();
        Cell near = game.At("settlement", 32, 26);
        Cell far = game.At("frostpeak", 10, 10);
        EnemyState close = new() { Id = 1, Kind = "slime", Map = game.Farm.Id, X = near.X + 0.5f, Y = near.Y + 0.5f, Health = 3 };
        EnemyState distant = new() { Id = 2, Kind = "slime", Map = game.Farm.Id, X = far.X + 0.5f, Y = far.Y + 0.5f, Health = 3 };

        game.Context.IsLive(close).ShouldBeTrue();
        game.Context.IsLive(distant).ShouldBeFalse();
        game.Context.Live.ShouldContain("settlement");
        game.Context.Live.ShouldNotContain("frostpeak");
    }
}
