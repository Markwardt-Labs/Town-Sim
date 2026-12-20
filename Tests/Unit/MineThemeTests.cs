namespace Markwardt.TownSim;

/// <summary>Tests of the themed floors of the mine and the weathervane.</summary>
internal sealed class MineThemeTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a settlement.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>The first floor and the fifths are always plain, each theme starts at its depth, and most floors are plain.</summary>
    [Test]
    public void ThemesKeepToTheirDepths()
    {
        List<(int Floor, string Theme)> made = [.. Enumerable.Range(1, 20).SelectMany(floor => Enumerable.Range(0, 200).Select(seed => (floor, game.Services.Generator.Mine(floor, seed).Theme)))];

        made.Where(entry => entry.Floor == 1 || entry.Floor % 5 == 0).ShouldAllBe(entry => entry.Theme.Length == 0);
        made.Where(entry => entry.Theme == "infested").ShouldAllBe(entry => entry.Floor >= 3);
        made.Where(entry => entry.Theme == "flooded").ShouldAllBe(entry => entry.Floor >= 3);
        made.Where(entry => entry.Theme == "clockwork").ShouldAllBe(entry => entry.Floor >= 4);
        made.Where(entry => entry.Theme == "crystal").ShouldAllBe(entry => entry.Floor >= 6);
        made.Select(entry => entry.Theme).Distinct().Order().ShouldBe(["", "clockwork", "crystal", "flooded", "fossil", "grotto", "infested"]);
        made.Count(entry => entry.Theme.Length == 0).ShouldBeGreaterThan(made.Count / 2);
    }

    /// <summary>Each theme furnishes its floor.</summary>
    [Test]
    public void EachThemeFurnishesItsFloor()
    {
        MapState plain = Generated("");
        MapState grotto = Generated("grotto");
        MapState crystal = Generated("crystal");
        MapState fossil = Generated("fossil");

        grotto.Objects.Values.Count(found => found.Item is "glowcap" or "wild_mushroom").ShouldBeGreaterThan(0);
        grotto.Objects.Values.Count(found => found.Kind == ObjectKind.Rock).ShouldBeLessThan(plain.Objects.Values.Count(found => found.Kind == ObjectKind.Rock));
        crystal.Objects.Values.Count(found => found.Item == "ore_crystal").ShouldBeGreaterThanOrEqualTo(8);
        fossil.Objects.Values.Count(found => found.Kind == ObjectKind.DigSpot).ShouldBeGreaterThan(0);
        plain.Objects.Values.ShouldNotContain(found => found.Kind == ObjectKind.DigSpot);

        MapState clockwork = Generated("clockwork");
        clockwork.Objects.Values.Count(found => found.Item == "ore_cogs").ShouldBeGreaterThan(0);
        clockwork.Objects.Values.Count(found => found.Item == "salvage").ShouldBeGreaterThan(0);

        MapState flooded = Generated("flooded");
        Water(flooded).ShouldBeGreaterThan(Water(plain));
    }

    private int Water(MapState map)
        => Enumerable.Range(0, map.Width * map.Height).Count(index => map.GroundAt(map.CellAt(index)) == Ground.Water);

    /// <summary>The same world lays out the same floor on the same day, and another day another.</summary>
    [Test]
    public void AFloorIsTheSameAllDay()
    {
        TestGame twin = new();
        string today = Layout(game.Services.Actions.Map(game.Context, "mine4"));

        Layout(twin.Services.Actions.Map(twin.Context, "mine4")).ShouldBe(today);
        twin.State.Maps.Remove("mine4");
        twin.World.Day = 2;
        Layout(twin.Services.Actions.Map(twin.Context, "mine4")).ShouldNotBe(today);
    }

    /// <summary>Going into a themed floor says what it is.</summary>
    [Test]
    public void EnteringNamesTheTheme()
    {
        foreach ((string theme, string words) in (ReadOnlySpan<(string, string)>)[("grotto", ": a mushroom grotto"), ("crystal", ": a crystal hollow"), ("fossil", ": an old fossil bed"), ("infested", ": it is crawling! Clear it out"), ("flooded", ": a flooded gallery"), ("clockwork", ": the Aurel's clockwork breaks through the rock"), ("", "")])
        {
            int floor = Seek(theme);
            game.Context.Events.Clear();

            game.Services.Actions.Travel(game.Context, player, $"mine{floor}", null);

            game.Messages.ShouldContain(message => message.StartsWith($"Mine floor {floor}{words}", StringComparison.Ordinal));
        }
    }

    /// <summary>A cog vein gives whole cogs, and the scrap heaps beside it are picked over as they are in the Undervault.</summary>
    [Test]
    public void ClockworkGivesUpItsParts()
    {
        MapState mine = game.Services.Actions.Map(game.Context, $"mine{Seek("clockwork")}");
        game.State.Enemies.Clear();
        Cell vein = new Cell(15, 12);
        game.Stand(player, new Cell(vein.X, vein.Y + 1), mine.Id);
        mine.Objects[mine.Index(vein)] = new MapObject { Kind = ObjectKind.Ore, Item = "ore_cogs", Health = 1 };
        game.Hold(player, "pickaxe");

        game.Use(player, vein);

        (player.Inventory.CountOf("brass_cog") + game.State.Drops.Count(drop => drop.Item == "brass_cog")).ShouldBeGreaterThan(0);

        mine.Objects[mine.Index(vein)] = new MapObject { Kind = ObjectKind.Urn, Item = "salvage", Health = 1 };
        game.Services.Combat.Smash(game.Context, player, mine, vein);

        mine.ObjectAt(vein).ShouldBeNull();
        game.World.Total("urns").ShouldBe(1);
    }

    /// <summary>The monsters of an infested floor can all be walked to, once the rocks are out of the way.</summary>
    [Test]
    public void InfestedMonstersCanBeReached()
    {
        int checkedFloors = 0;

        for (int day = 1; day <= 400 && checkedFloors < 12; day++)
        {
            game.World.Day = day;

            for (int floor = 3; floor <= 14; floor++)
            {
                game.State.Maps.Remove($"mine{floor}");
                game.State.Enemies.Clear();
                MapState mine = game.Services.Actions.Map(game.Context, $"mine{floor}");

                if (mine.Theme != "infested" || floor == 12 || game.Services.FloorEvents.Rolled(game.Context, mine) is not null)
                {
                    continue;
                }

                checkedFloors++;
                HashSet<Cell> reached = Reached(mine);
                game.State.Enemies.Count.ShouldBe(Math.Min(8, 2 + (floor / 2)) + 5);
                game.State.Enemies.ShouldAllBe(enemy => reached.Contains(new Cell((int)enemy.X, (int)enemy.Y)));
            }
        }

        checkedFloors.ShouldBeGreaterThanOrEqualTo(12);
    }

    /// <summary>Rocks give no ladder while anything lives there, and the last sword blow opens the way with a chest.</summary>
    [Test]
    public void ASwordClearsAnInfestedFloor()
    {
        MapState mine = Infested();
        BreakEveryRock(mine);
        mine.Objects.Values.ShouldNotContain(found => found.Kind == ObjectKind.LadderDown);
        EnemyState last = LeaveOne(mine);
        game.Stand(player, new Cell(15, 15), mine.Id);
        player.Facing = Direction.Up;
        last.X = player.X;
        last.Y = player.Y - 1;
        last.Health = 1;

        game.Services.Combat.Strike(game.Context, player, 50);

        Rewarded(mine);
    }

    /// <summary>An arrow that fells the last monster opens the way too.</summary>
    [Test]
    public void AnArrowClearsAnInfestedFloor()
    {
        MapState mine = Infested();
        EnemyState last = LeaveOne(mine);
        game.Stand(player, new Cell(15, 15), mine.Id);
        game.Clear(mine, new Cell(15, 13), 2);
        game.State.Enemies.Add(last);
        last.X = player.X;
        last.Y = player.Y - 3;
        last.Health = 1;
        player.Inventory.Add(game.Services.Catalog.Items["arrow"], 1);

        game.Services.Archery.Loose(game.Context, player, new Cell(15, 12));
        game.Services.Archery.Update(game.Context, 0.5f);

        Rewarded(mine);
    }

    /// <summary>A bomb that fells the last monsters opens the way once.</summary>
    [Test]
    public void ABombClearsAnInfestedFloor()
    {
        MapState mine = Infested();

        foreach (EnemyState enemy in game.State.Enemies)
        {
            enemy.X = 15.5f;
            enemy.Y = 10.5f;
            enemy.Health = 1;
        }

        game.Services.Combat.Blast(game.Context, null, mine.Id, 15.5f, 10.5f, 2);

        Rewarded(mine);
        BreakEveryRock(mine);
        mine.Objects.Values.Count(found => found.Kind == ObjectKind.LadderDown).ShouldBe(1);
    }

    /// <summary>Monsters set on a floor already cleared do not pay for it a second time.</summary>
    [Test]
    public void AFloorPaysOnlyOnce()
    {
        MapState mine = Infested();

        foreach (EnemyState enemy in game.State.Enemies.ToList())
        {
            game.Services.Combat.Wound(game.Context, player, enemy, 10000);
        }

        mine.Objects.Remove(mine.Index(new Cell(14, 18)));
        game.Services.Combat.Spawn(game.Context, "slime", mine, new Cell(15, 12));
        game.Services.Combat.Wound(game.Context, player, game.State.Enemies.Single(), 10000);

        game.World.Total("cleared_floors").ShouldBe(1);
        mine.ObjectAt(new Cell(14, 18)).ShouldBeNull();
    }

    /// <summary>Five cleared floors earn the milestone.</summary>
    [Test]
    public void FiveClearedFloorsEarnAMilestone()
    {
        game.World.Count("cleared_floors", 4);
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldNotContain("cleared");

        game.World.Count("cleared_floors");
        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldContain("cleared");
    }

    /// <summary>A weathervane tells what tomorrow brings.</summary>
    [Test]
    public void AWeathervaneForetells()
    {
        Cell cell = TestAt.Of("settlement", 30, 26);
        game.Clear(game.Farm, cell);
        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "weathervane", Health = 1 };
        game.Stand(player, TestAt.Of("settlement", 29, 26));

        foreach ((Weather weather, string words) in (ReadOnlySpan<(Weather, string)>)[(Weather.Sunny, "a clear sky"), (Weather.Rain, "rain"), (Weather.Storm, "a storm"), (Weather.Snow, "snow")])
        {
            game.World.Forecast = weather;

            game.Send(player, CommandKind.Interact, cell);

            game.Messages.ShouldContain(message => message.StartsWith($"The vane swings round: {words} tomorrow.", StringComparison.Ordinal));
        }

        game.Farm.ObjectAt(cell).ShouldNotBeNull();
    }

    private static string Layout(MapState map)
        => map.Theme + Convert.ToHexString(map.Tiles) + string.Join(';', map.Objects.OrderBy(pair => pair.Key).Select(pair => $"{pair.Key}:{pair.Value.Item}"));

    private MapState Generated(string theme)
        => Enumerable.Range(0, 1000).Select(seed => game.Services.Generator.Mine(7, seed)).First(map => map.Theme == theme);

    // Searches days for a floor of a theme, leaving the world on that day with the floor not yet made.
    private int Seek(string theme)
    {
        for (int day = 1; day <= 400; day++)
        {
            game.World.Day = day;

            for (int floor = 6; floor <= 9; floor++)
            {
                game.State.Maps.Remove($"mine{floor}");
                game.State.Enemies.Clear();
                MapState mine = game.Services.Actions.Map(game.Context, $"mine{floor}");

                if (mine.Theme == theme)
                {
                    return floor;
                }
            }
        }

        throw new InvalidOperationException($"No floor of theme '{theme}' was found.");
    }

    private MapState Infested()
        => game.State.Maps[$"mine{Seek("infested")}"];

    private HashSet<Cell> Reached(MapState map)
    {
        HashSet<Cell> reached = [map.Places["spawn"]];
        Queue<Cell> next = new(reached);

        while (next.TryDequeue(out Cell cell))
        {
            foreach (Cell side in (Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)])
            {
                if (map.GroundAt(side) == Ground.Cave && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached;
    }

    private void BreakEveryRock(MapState mine)
    {
        foreach ((int index, MapObject rock) in mine.Objects.Where(pair => pair.Value.Kind is ObjectKind.Rock or ObjectKind.Ore).ToList())
        {
            game.Services.Quarry.Break(game.Context, player, mine, mine.CellAt(index), rock);
        }
    }

    private EnemyState LeaveOne(MapState mine)
    {
        foreach (EnemyState enemy in game.State.Enemies.Where(enemy => enemy.Map == mine.Id).Skip(1).ToList())
        {
            game.Services.Combat.Wound(game.Context, player, enemy, 10000);
        }

        game.World.Total("cleared_floors").ShouldBe(0);
        return game.State.Enemies.Single(enemy => enemy.Map == mine.Id);
    }

    private void Rewarded(MapState mine)
    {
        game.State.Enemies.ShouldNotContain(enemy => enemy.Map == mine.Id);
        mine.ObjectAt(new Cell(14, 18))!.Kind.ShouldBe(ObjectKind.Treasure);
        mine.ObjectAt(new Cell(16, 18))!.Kind.ShouldBe(ObjectKind.LadderDown);
        game.World.Total("cleared_floors").ShouldBe(1);
        game.Messages.Count(message => message == "The floor is clear! A chest and a ladder wait by the way in.").ShouldBe(1);
    }
}
