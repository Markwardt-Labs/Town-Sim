namespace Markwardt.TownSim;

/// <summary>Tests of the Undervault, the sketching of its machines and the great works built from them.</summary>
internal sealed class InventionsTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Whatever the seed and depth, the way down, the chests, the machines and the ways out can all be walked to.</summary>
    [Test]
    public void EveryFloorOfTheUndervaultCanBeCrossed()
    {
        for (int seed = 0; seed < 10; seed++)
        {
            for (int floor = 1; floor <= 10; floor++)
            {
                MapState map = game.Services.Generator.Vault(floor, seed);
                HashSet<Cell> reached = Reach(map, map.Places["spawn"]);
                string where = $"floor {floor}, seed {seed}";

                map.Warps.Count.ShouldBe(2, where);
                map.Warps.ShouldAllBe(warp => warp.Map == "overworld" && reached.Contains(warp.From), where);
                map.Objects.Values.Count(found => found.Kind == ObjectKind.LadderDown).ShouldBe(floor == 10 ? 0 : 1, where);
                map.Objects.Values.Count(found => found.Item.StartsWith("relic_", StringComparison.Ordinal)).ShouldBe(game.Services.Catalog.Studies.Count(study => study.Floor == floor), where);

                if (floor < 10)
                {
                    Cell[] cells = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt)];
                    cells.Count(cell => map.GroundAt(cell) == Ground.Water).ShouldBe(4, where);
                    cells.ShouldAllBe(cell => map.IsBlocked(cell) || reached.Contains(cell), where);
                }

                foreach ((int index, MapObject found) in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.LadderDown or ObjectKind.Treasure || pair.Value.Item.StartsWith("relic_", StringComparison.Ordinal)))
                {
                    Beside(map.CellAt(index)).ShouldContain(cell => reached.Contains(cell), $"{found.Item} {where}");
                }
            }
        }
    }

    /// <summary>The hatch leads below once worked loose, and two stairs are barred until a great work has dealt with them.</summary>
    [Test]
    public void TheStairsWaitOnTheDrillAndThePump()
    {
        game.Services.Actions.Descend(game.Context, player, "vault2");
        player.Map.ShouldBe("vault3");

        game.Services.Actions.Descend(game.Context, player, "vault3");
        player.Map.ShouldBe("vault3");
        game.Messages.ShouldContain(message => message.Contains("steam drill"));

        game.World.Works.Add("drill");
        game.Services.Actions.Descend(game.Context, player, "vault3");
        player.Map.ShouldBe("vault4");

        game.Services.Actions.Descend(game.Context, player, "vault6");
        player.Map.ShouldBe("vault4");
        game.Messages.ShouldContain(message => message.Contains("Black water"));

        game.World.Works.Add("pump");
        game.Services.Actions.Descend(game.Context, player, "vault6");
        player.Map.ShouldBe("vault7");

        game.Services.Actions.Travel(game.Context, player, "vault", null);
        player.Map.ShouldBe("vault7");
    }

    /// <summary>A machine sketched and the workshop raised, a villager builds it anew over the days it takes, and it does its work.</summary>
    [Test]
    public void ASketchBecomesAGreatWork()
    {
        WorkInfo lamps = game.Services.Catalog.Works.First(work => work.Id == "lamps");
        lamps.Refusal(game.State, game.Services.Catalog).ShouldNotBeNull().ShouldContain("workshop");

        game.Arrive("rowan", "tamsin");
        game.World.Projects.Add("workshop");
        lamps.Refusal(game.State, game.Services.Catalog).ShouldNotBeNull().ShouldContain("Sketch first");

        MapState floor = game.Services.Actions.Map(game.Context, "vault1");
        Cell relic = floor.CellAt(floor.Objects.First(pair => pair.Value.Item == "relic_filament").Key);
        game.Stand(player, new Cell(relic.X, relic.Y + 1), "vault1");
        game.State.Enemies.Clear();
        game.Send(player, CommandKind.Interact, relic);
        game.World.Studies.ShouldContain("filament");

        game.Send(player, CommandKind.Commission, text: "lamps");
        game.World.Underway.ShouldBeEmpty();
        game.Messages.ShouldContain(message => message.Contains("You need"));

        game.World.Money = lamps.Gold;
        int slot = 0;

        foreach ((string item, int count) in lamps.Materials)
        {
            player.Inventory[slot++] = new ItemStack { Item = item, Count = count };
        }

        game.Send(player, CommandKind.Commission, text: "lamps");
        game.World.Underway.ShouldBe("lamps");
        game.World.Money.ShouldBe(0);
        // Somebody has sown a pinecone where a lamp is to stand.
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 6))] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1, Yield = 2 };

        game.Sleep();

        game.World.Works.ShouldContain("lamps");
        game.World.Underway.ShouldBeEmpty();
        game.Farm.Objects.Values.Count(found => found.Item == "aether_lamp").ShouldBeGreaterThan(6);
        game.State.Drops.ShouldContain(drop => drop.Item == "pinecone");
    }

    /// <summary>Each great work that stands in the settlement finds room for its structure on a fresh farm.</summary>
    [Test]
    public void EveryGreatWorkStandsInTheSettlement()
    {
        game.Arrive("rowan", "tamsin", "bram", "finn", "orrin", "cassius");

        foreach (WorkInfo work in game.Services.Catalog.Works.Where(work => work.Id != "lamps"))
        {
            game.World.Underway = work.Id;
            game.World.UnderwayDue = game.World.Day;
            game.Services.Inventions.NewDay(game.Context);

            game.Farm.Buildings.ShouldContain(building => building.Id == "work_" + work.Id, work.Id);
        }

        game.World.Heated.ShouldBeTrue();
        game.World.Letters.ShouldContain(letter => letter.Gift == "aviator_cap");

        BuildingState[] works = [.. game.Farm.Buildings.Where(building => building.Id.StartsWith("work_", StringComparison.Ordinal))];

        foreach (BuildingState built in works)
        {
            game.Farm.Buildings.Where(other => other != built).ShouldAllBe(other =>
                built.X + built.Width <= other.X || other.X + other.Width <= built.X || built.Y + built.Height <= other.Y || other.Y + other.Height <= built.Y, built.Id);
        }

        int money = game.World.Money;
        game.World.Day += 7;
        game.Services.Inventions.NewDay(game.Context);
        game.World.Money.ShouldBeGreaterThan(money);
    }

    /// <summary>The airship flies the course set for her, and brings home what that place has.</summary>
    [Test]
    public void TheAirshipBringsHomeWhatHerCourseHas()
    {
        game.Send(player, CommandKind.Steer, text: "isles");
        game.World.Voyage.ShouldBe("cities");

        game.World.Works.Add("airship");
        game.Send(player, CommandKind.Steer, text: "nowhere");
        game.World.Voyage.ShouldBe("cities");
        game.Send(player, CommandKind.Steer, text: "isles");
        game.World.Voyage.ShouldBe("isles");

        game.World.Day += 7;
        int money = game.World.Money;
        game.Services.Inventions.NewDay(game.Context);

        game.World.Money.ShouldBeGreaterThan(money);
        game.World.Total("flights").ShouldBe(1);
        Letter home = game.World.Letters.Last(letter => letter.Gift is not null);
        game.Services.Catalog.Voyages.First(voyage => voyage.Id == "isles").Cargo.Keys.ShouldContain(home.Gift!);
        home.Count.ShouldBe(5);
    }

    /// <summary>Parts of the old makers are not asked for before anyone can get at them.</summary>
    [Test]
    public void SalvageIsOnlyAskedForOnceTheHatchIsOpen()
    {
        game.Services.Provisions.Requestable(game.Context, "scrap_brass").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "aurel_heart").ShouldBeFalse();

        game.World.Cleared.Add("vaultdoor");

        game.Services.Provisions.Requestable(game.Context, "scrap_brass").ShouldBeTrue();
        game.Services.Provisions.Requestable(game.Context, "aether_cell").ShouldBeFalse();
    }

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
