namespace Markwardt.TownSim;

/// <summary>Tests of the Sunken Barrow: its door, floors, traps, urns, dead and king.</summary>
internal sealed class BarrowTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Whatever the seed and depth, the way down, the chest, the ways out and the throne can all be walked to.</summary>
    [Test]
    public void EveryFloorCanBeCrossed()
    {
        for (int seed = 0; seed < 25; seed++)
        {
            for (int floor = 1; floor <= 10; floor++)
            {
                MapState map = game.Services.Generator.Barrow(floor, seed);
                HashSet<Cell> reached = Reach(map, map.Places["spawn"]);
                string where = $"floor {floor}, seed {seed}";

                map.Warps.Count.ShouldBe(2, where);
                map.Warps.ShouldAllBe(warp => warp.Map == "dunes" && reached.Contains(warp.From), where);
                int stairs = map.Objects.Values.Count(found => found.Kind == ObjectKind.LadderDown);
                stairs.ShouldBe(floor == 10 ? 0 : 1, where);

                foreach ((int index, MapObject found) in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.LadderDown or ObjectKind.Treasure or ObjectKind.Trap or ObjectKind.Urn))
                {
                    Cell at = map.CellAt(index);
                    (reached.Contains(at) || Beside(at).Any(reached.Contains)).ShouldBeTrue($"{found.Item} {where}");

                    if (found.Kind is ObjectKind.LadderDown or ObjectKind.Trap)
                    {
                        (Math.Abs(at.X - map.Places["spawn"].X) + Math.Abs(at.Y - map.Places["spawn"].Y)).ShouldBeGreaterThanOrEqualTo(4, where);
                    }
                }

                // Every tile left open is part of the one floor.
                Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Count(cell => !map.IsBlocked(cell)).ShouldBe(reached.Count, where);
                map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure).ShouldBe(floor == 5 ? 1 : 0, where);
                map.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Trap, where);
                map.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Urn, where);
            }

            game.Services.Generator.Barrow(10, seed).Places.ShouldContainKey("throne");
        }
    }

    /// <summary>The doorway in the dunes can be walked to on every seed, whatever grows there.</summary>
    [Test]
    public void TheDoorwayIsNeverWalledOff()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            MapState dunes = game.Services.Generator.Dunes(seed);
            Reach(dunes, dunes.Places["spawn"]).ShouldContain(new Cell(35, 7), $"seed {seed}");
            dunes.ObjectAt(new Cell(35, 6))!.Item.ShouldBe("barrowdoor");
            dunes.Buildings.Single(building => building.Id == "barrow").Door.ShouldBe(new Cell(35, 5));
        }
    }

    /// <summary>The scholar unseals the door, and walking up into it leads to the first floor and back.</summary>
    [Test]
    public void TheScholarOpensTheWay()
    {
        game.World.Cleared.Add("dunegate");
        game.Stand(player, new Cell(35, 7), "dunes");
        game.State.Enemies.Clear();

        game.Send(player, CommandKind.Interact, new Cell(35, 6));
        game.Messages.ShouldContain(message => message.Contains("You will need"));
        game.Services.Settlement.Goals(game.Context).ShouldNotContain(goal => goal.Contains("barrow door"));

        game.Arrive("cassius");
        game.Services.Settlement.Goals(game.Context).ShouldContain(goal => goal.Contains("barrow door"));
        game.World.Money = 1200;

        foreach ((string item, int count) in (ReadOnlySpan<(string, int)>)[("amethyst", 2), ("topaz", 2), ("ancient_coin", 1)])
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.Send(player, CommandKind.Interact, new Cell(35, 6));

        game.World.Cleared.ShouldContain("barrowdoor");
        game.World.Money.ShouldBe(0);
        game.State.Maps["dunes"].ObjectAt(new Cell(34, 6)).ShouldBeNull();

        game.Walk(player, 0, -1);
        game.Run(0.6f);
        player.Map.ShouldBe("barrow1");
        game.World.Total("barrow_depth").ShouldBe(1);

        game.Walk(player, 0, 1);
        game.State.Enemies.Clear();
        game.Run(0.8f);
        player.Map.ShouldBe("dunes");
        ((int)player.X).ShouldBe(35);
    }

    /// <summary>The stair leads down, and from the fifth floor reached the door leads straight there.</summary>
    [Test]
    public void TheFifthFloorIsACheckpoint()
    {
        game.Services.Actions.Travel(game.Context, player, "barrow", null);
        player.Map.ShouldBe("barrow1");

        for (int floor = 1; floor < 6; floor++)
        {
            MapState map = game.State.Maps[$"barrow{floor}"];
            Cell stair = map.CellAt(map.Objects.Single(pair => pair.Value.Kind == ObjectKind.LadderDown).Key);
            game.Stand(player, stair, map.Id);
            game.State.Enemies.Clear();
            game.Send(player, CommandKind.Interact, stair);
            player.Map.ShouldBe($"barrow{floor + 1}");
        }

        game.Services.Actions.Travel(game.Context, player, "barrow", null);

        player.Map.ShouldBe("barrow5");
        game.World.Total("depth").ShouldBe(0, "the mine keeps its own depth");
    }

    /// <summary>A floor lasts the day: another day lays it out afresh, and the old one is dropped.</summary>
    [Test]
    public void FloorsAreMadeAfreshEachDay()
    {
        MapState today = game.Services.Actions.Map(game.Context, "barrow3");
        string layout = Layout(today);
        game.Context.Drop("khopesh", 1, "barrow3", 5, 5);
        game.Sleep();

        game.State.Maps.ShouldNotContainKey("barrow3");
        game.Context.ChangedMaps.ShouldContain("barrow3");
        game.State.Drops.Single(drop => drop.Item == "khopesh").Map.ShouldBe("settlement");
        Layout(game.Services.Actions.Map(game.Context, "barrow3")).ShouldNotBe(layout);
        game.State.Enemies.ShouldContain(enemy => enemy.Map == "barrow3" && enemy.Kind != "barrow_king");
    }

    /// <summary>A trap hurts only while sprung, and not the wearer of a scarab ring.</summary>
    [Test]
    public void TrapsHurtWhileTheyAreUp()
    {
        MapState map = game.Services.Actions.Map(game.Context, "barrow1");
        Cell trap = map.CellAt(map.Objects.First(pair => pair.Value.Item == "spike_trap").Key);
        game.State.Enemies.Clear();
        game.Stand(player, trap, "barrow1");

        game.State.TrapSeconds = Clock(trap, 1);
        trap.TrapPhaseAt(game.State.TrapSeconds).ShouldBe(TrapPhase.Resting);
        game.Run(0.1f);
        player.Health.ShouldBe(player.MaxHealth);

        game.State.TrapSeconds = Clock(trap, 3);
        trap.TrapPhaseAt(game.State.TrapSeconds).ShouldBe(TrapPhase.Warning);
        game.Run(0.1f);
        player.Health.ShouldBe(player.MaxHealth);

        game.State.TrapSeconds = Clock(trap, 5);
        trap.TrapPhaseAt(game.State.TrapSeconds).ShouldBe(TrapPhase.Sprung);
        game.Run(0.1f);
        player.Health.ShouldBe(player.MaxHealth - 12);

        player.Health = player.MaxHealth;
        player.Invulnerable = 0;
        player.Ring = "scarab_ring";
        game.State.TrapSeconds = Clock(trap, 5);
        game.Run(0.1f);
        player.Health.ShouldBe(player.MaxHealth);
    }

    /// <summary>Traps cycle by real seconds, with a long rest and a plain warning before each spring, and the game clock has no say in it.</summary>
    [Test]
    public void TrapsKeepToRealSecondsAndWarnGenerously()
    {
        MapState map = game.Services.Actions.Map(game.Context, "barrow1");
        Cell trap = map.CellAt(map.Objects.First(pair => pair.Value.Item == "spike_trap").Key);
        float resting = 0;
        float warning = 0;
        float sprung = 0;

        for (float second = 0; second < 6; second += 0.05f)
        {
            TrapPhase phase = trap.TrapPhaseAt(second);
            resting += phase == TrapPhase.Resting ? 0.05f : 0;
            warning += phase == TrapPhase.Warning ? 0.05f : 0;
            sprung += phase == TrapPhase.Sprung ? 0.05f : 0;
        }

        resting.ShouldBeGreaterThan(2.3f);
        warning.ShouldBeGreaterThan(1.8f);
        sprung.ShouldBeLessThan(1.7f);
        trap.TrapPhaseAt(0).ShouldBe(trap.TrapPhaseAt(6));

        game.State.Enemies.Clear();
        game.Stand(player, new Cell(2, 3), "home");
        game.State.TrapSeconds = 0;
        game.Run(2);
        game.State.TrapSeconds.ShouldBe(2, 0.2f);

        game.State.Phase = DayPhase.Afternoon;
        game.State.TrapSeconds.ShouldBe(2, 0.2f);
    }

    /// <summary>Urns break to a blow, a hand or a bomb, and between them give finds, and from floor 4 the odd spirit.</summary>
    [Test]
    public void UrnsBreakForWhatIsInThem()
    {
        MapState map = game.Services.Actions.Map(game.Context, "barrow1");
        game.State.Enemies.Clear();
        Cell urn = new(10, 10);
        map.SetGround(urn, Ground.Sandstone);
        map.SetGround(new Cell(9, 10), Ground.Sandstone);
        map.SetGround(new Cell(9, 11), Ground.Sandstone);
        map.Objects.Remove(map.Index(new Cell(9, 10)));
        map.Objects.Remove(map.Index(new Cell(9, 11)));
        game.Stand(player, new Cell(9, 10), "barrow1");
        player.Invulnerable = 1000;

        foreach (string way in (string[])["", "sword", "pickaxe", "khopesh"])
        {
            map.Objects[map.Index(urn)] = new MapObject { Kind = ObjectKind.Urn, Item = "urn", Health = 1 };

            if (way.Length == 0)
            {
                game.Send(player, CommandKind.Interact, urn);
            }
            else
            {
                game.Hold(player, way);
                game.Use(player, urn);
            }

            map.ObjectAt(urn).ShouldBeNull(way);
        }

        for (int broken = 0; broken < 400; broken++)
        {
            map.Objects[map.Index(urn)] = new MapObject { Kind = ObjectKind.Urn, Item = "urn", Health = 1 };
            game.Services.Combat.Smash(game.Context, player, map, urn);
        }

        game.World.Total("urns").ShouldBe(404);
        game.State.Enemies.ShouldNotContain(enemy => enemy.Kind == "urn_spirit", "none stir in the first floors");

        MapState deep = game.Services.Actions.Map(game.Context, "barrow4");
        deep.SetGround(urn, Ground.Sandstone);

        for (int broken = 0; broken < 400; broken++)
        {
            deep.Objects[deep.Index(urn)] = new MapObject { Kind = ObjectKind.Urn, Item = "urn", Health = 1 };
            game.Services.Combat.Smash(game.Context, player, deep, urn);
        }

        game.State.Enemies.ShouldContain(enemy => enemy.Kind == "urn_spirit");

        foreach (string item in (string[])["coal", "bone", "scarab_shell", "linen_wrap", "ancient_coin"])
        {
            (game.State.Drops.Any(drop => drop.Item == item) || player.Inventory.CountOf(item) > 0).ShouldBeTrue(item);
        }

        map.Objects[map.Index(urn)] = new MapObject { Kind = ObjectKind.Urn, Item = "urn", Health = 1 };
        game.Hold(player, "bomb");
        game.Use(player, new Cell(9, 11));
        game.Run(2.5f);
        map.ObjectAt(urn).ShouldBeNull("bomb");
    }

    /// <summary>The king waits on the tenth floor; felling him leaves his chest and crown, and he is a week in rising.</summary>
    [Test]
    public void TheKingIsLaidToRest()
    {
        game.Services.Actions.Travel(game.Context, player, "barrow10", null);
        game.Messages.ShouldContain("Barrow floor 10: the Barrow King stirs");
        EnemyState king = game.State.Enemies.Single(enemy => enemy.Kind == "barrow_king");
        MapState hall = game.State.Maps["barrow10"];

        game.Services.Combat.Wound(game.Context, player, king, 100000);

        game.World.Total("slain_barrow_king").ShouldBe(1);
        hall.ObjectAt(hall.Places["throne"])!.Kind.ShouldBe(ObjectKind.Treasure);
        player.Inventory.CountOf("barrow_crown").ShouldBe(1);
        game.State.Drops.ShouldContain(drop => drop.Item == "king_seal");

        int money = game.World.Money;
        Cell below = new(hall.Places["throne"].X, hall.Places["throne"].Y + 1);
        game.Stand(player, below, "barrow10");
        game.Send(player, CommandKind.Interact, hall.Places["throne"]);
        (game.World.Money - money).ShouldBeInRange(600, 999);
        player.Inventory.CountOf("diamond").ShouldBe(2);

        game.Sleep();
        game.Services.Actions.Map(game.Context, "barrow10");
        game.State.Enemies.ShouldNotContain(enemy => enemy.Map == "barrow10");

        game.State.Maps.Remove("barrow10");
        game.World.Day += 6;
        game.Services.Actions.Map(game.Context, "barrow10");
        game.State.Enemies.ShouldContain(enemy => enemy.Kind == "barrow_king");
    }

    /// <summary>The chest of the fifth floor fills again only after a week.</summary>
    [Test]
    public void TheLandingChestRefillsWeekly()
    {
        MapState map = game.Services.Actions.Map(game.Context, "barrow5");
        Cell chest = map.CellAt(map.Objects.Single(pair => pair.Value.Kind == ObjectKind.Treasure).Key);
        game.State.Enemies.Clear();
        game.Stand(player, Beside(chest).First(cell => !map.IsBlocked(cell)), "barrow5");
        game.Send(player, CommandKind.Interact, chest);
        game.World.Total("looted_barrow_5").ShouldBe(game.World.Day);
        game.World.Total("looted_5").ShouldBe(0);

        game.State.Maps.Remove("barrow5");
        game.World.Day += 6;
        game.Services.Actions.Map(game.Context, "barrow5").Objects.Values.ShouldNotContain(found => found.Kind == ObjectKind.Treasure);
        game.State.Maps.Remove("barrow5");
        game.World.Day++;
        game.Services.Actions.Map(game.Context, "barrow5").Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Treasure);
    }

    /// <summary>Nothing can be raised down there, the storyteller may send trouble, and bounties wait for the door.</summary>
    [Test]
    public void TheBarrowIsADungeon()
    {
        MapState map = game.Services.Actions.Map(game.Context, "barrow2");
        game.State.Enemies.Clear();
        map.IsIndoors.ShouldBeTrue();
        Cell spawn = map.Places["spawn"];
        game.Stand(player, spawn, "barrow2");
        Cell ahead = new(spawn.X + 1, spawn.Y);
        map.Objects.Remove(map.Index(ahead));
        game.Hold(player, "waystone");
        game.Use(player, ahead);
        player.Inventory.CountOf("waystone").ShouldBe(1);

        game.Services.Director.Prey(game.Context).ShouldNotContain("mummy");
        game.Services.Director.Encounter(game.Context, "monsters", "barrow2", 2, "").ShouldBe("It happened.");
        game.State.Enemies.ShouldContain(enemy => enemy.Map == "barrow2" && enemy.Kind == "scarab_swarm");

        game.World.Cleared.Add("barrowdoor");
        game.Services.Director.Prey(game.Context).ShouldContain("mummy");
        game.Services.Director.Prey(game.Context).ShouldNotContain("urn_spirit");
        game.World.Count("barrow_depth", 4);
        game.Services.Director.Prey(game.Context).ShouldContain("urn_spirit");
    }

    /// <summary>An older save gets the doorway, moving aside what players put where it stands, and only once.</summary>
    [Test]
    public void AnOlderSaveGetsTheDoorway()
    {
        MapState dunes = game.State.Maps["dunes"];
        dunes.Buildings.RemoveAll(building => building.Id == "barrow");

        foreach (int index in dunes.Objects.Where(pair => pair.Value.Item == "barrowdoor").Select(pair => pair.Key).ToList())
        {
            dunes.Objects.Remove(index);
        }

        dunes.SetGround(new Cell(35, 7), Ground.Dune);
        dunes.Objects[dunes.Index(new Cell(35, 4))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1 };
        player.Treasure = new TreasureState { Map = "dunes", X = 34, Y = 4 };

        game.Services.Upgrade.Apply(game.State);

        dunes.Buildings.Count(building => building.Id == "barrow").ShouldBe(1);
        dunes.ObjectAt(new Cell(35, 6))!.Item.ShouldBe("barrowdoor");
        dunes.GroundAt(new Cell(35, 7)).ShouldBe(Ground.Path);
        dunes.Objects.Values.Count(found => found.Item == "chest" && found.Kind == ObjectKind.Placed).ShouldBe(1);
        dunes.BuildingAt(new Cell(player.Treasure!.X, player.Treasure.Y)).ShouldBeNull();
        Reach(dunes, dunes.Places["spawn"]).ShouldContain(new Cell(35, 7));

        string once = game.Services.Json.Write(game.State);
        game.Services.Upgrade.Apply(game.State);
        game.Services.Json.Write(game.State).ShouldBe(once);
    }

    /// <summary>Walls stop arrows, and the storyteller can leave things on the flagstones.</summary>
    [Test]
    public void TheBarrowsWallsAreSolid()
    {
        MapState map = game.Services.Actions.Map(game.Context, "barrow2");
        game.State.Enemies.Clear();
        Cell spawn = map.Places["spawn"];
        game.Stand(player, spawn, "barrow2");
        game.State.Arrows.Add(new ArrowState { Id = 900, Map = "barrow2", X = 0.5f, Y = 0.5f, DriftX = 1, Life = 5, Owner = player.Id });
        game.Run(0.1f);
        game.State.Arrows.ShouldBeEmpty();

        int chests = map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure);
        game.Services.Director.Encounter(game.Context, "treasure", "barrow2", 1, "").ShouldBe("It happened.");
        map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure).ShouldBe(chests + 1);
    }

    // The trap clock at which a trap is a given number of seconds into its turn of six.
    private float Clock(Cell trap, float turn)
        => (((turn - ((trap.X + trap.Y) % 4 * 1.5f)) % 6) + 6) % 6;

    private string Layout(MapState map)
        => Convert.ToBase64String(map.Tiles) + string.Join(',', map.Objects.OrderBy(pair => pair.Key).Select(pair => pair.Key + pair.Value.Item));

    private IEnumerable<Cell> Beside(Cell cell)
        => [new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)];

    private HashSet<Cell> Reach(MapState map, Cell from)
    {
        HashSet<Cell> reached = [from];
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell cell))
        {
            foreach (Cell side in Beside(cell))
            {
                if (!map.IsBlocked(side) && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached;
    }
}
