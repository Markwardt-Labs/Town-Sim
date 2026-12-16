namespace Markwardt.TownSim;

/// <summary>Tests that clearing, building and felling lose or leave behind only what they should.</summary>
internal sealed class LeftBehindTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A chest the storyteller hid is moved out of the builders' way with its treasure still in it.</summary>
    [Test]
    public void BuildersMoveAChestOutOfTheWay()
    {
        game.Arrive("rowan");
        game.World.Money = 100000;
        game.Stand(player, TestAt.Of("settlement", 20, 20));

        foreach ((string item, int count) in game.Services.Catalog.Projects.First(project => project.Id == "well").Materials)
        {
            game.Context.Give(player, item, count);
        }

        Cell spot = TestAt.Of("settlement", 27, 26);
        MapObject hidden = new() { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 2 };
        game.Farm.Objects[game.Farm.Index(spot)] = hidden;

        game.Send(player, CommandKind.Build, text: "well");

        game.World.Projects.ShouldContain("well");
        KeyValuePair<int, MapObject> chest = game.Farm.Objects.Single(pair => ReferenceEquals(pair.Value, hidden));
        chest.Value.Age.ShouldBe(2);
        game.Farm.BuildingAt(game.Farm.CellAt(chest.Key)).ShouldBeNull();
    }

    /// <summary>A tapper gives nothing once the last tree beside it is felled.</summary>
    [Test]
    public void AFelledTreeTakesItsSapWithIt()
    {
        Cell tapper = TestAt.Of("settlement", 20, 20);
        Cell tree = TestAt.Of("settlement", 21, 20);
        game.Clear(game.Farm, tapper);
        game.Stand(player, TestAt.Of("settlement", 20, 21));
        MapObject machine = new() { Kind = ObjectKind.Placed, Item = "tapper", Health = 1, Making = "maple_syrup", Yield = 1 };
        game.Farm.Objects[game.Farm.Index(tapper)] = machine;
        game.Farm.Objects[game.Farm.Index(tree)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 1 };
        game.Stand(player, TestAt.Of("settlement", 21, 21));
        game.Hold(player, "axe");

        game.Use(player, tree);

        game.Farm.ObjectAt(tree)!.Kind.ShouldBe(ObjectKind.Stump);
        machine.Making.ShouldBeNull();
    }

    /// <summary>A tapper whose tree went some other way is empty when it is next looked in.</summary>
    [Test]
    public void ATapperWithNoTreeGivesNothing()
    {
        Cell tapper = TestAt.Of("settlement", 20, 20);
        game.Clear(game.Farm, tapper);
        MapObject machine = new() { Kind = ObjectKind.Placed, Item = "tapper", Health = 1, Making = "maple_syrup", Yield = 1 };
        game.Farm.Objects[game.Farm.Index(tapper)] = machine;
        game.Stand(player, TestAt.Of("settlement", 20, 21));
        int syrup = player.Inventory.CountOf("maple_syrup");

        game.Send(player, CommandKind.Interact, tapper);

        player.Inventory.CountOf("maple_syrup").ShouldBe(syrup);
        machine.Making.ShouldBeNull();
    }

    /// <summary>Tall grass blown apart leaves hay, as cutting it does.</summary>
    [Test]
    public void ABombMowsTallGrassIntoHay()
    {
        Cell middle = TestAt.Of("settlement", 20, 20);
        Cell grass = TestAt.Of("settlement", 21, 20);
        game.Clear(game.Farm, middle);
        game.Stand(player, TestAt.Of("settlement", 10, 10));
        game.Farm.Objects[game.Farm.Index(grass)] = new MapObject { Kind = ObjectKind.Weed, Item = "tall_grass", Health = 1 };
        game.State.Bombs.Add(new BombState { Map = game.Farm.Id, X = middle.X, Y = middle.Y, Fuse = 0.1f, Owner = player.Id });
        int mown = game.World.Total("mown");

        game.Run(0.3f);

        game.Farm.ObjectAt(grass).ShouldBeNull();
        game.State.Drops.ShouldContain(drop => drop.Item == "hay");
        game.State.Drops.ShouldNotContain(drop => drop.Item == "fiber");
        game.World.Total("mown").ShouldBe(mown + 1);
    }

    /// <summary>No settlement order asks for a crop nobody sells the seed of.</summary>
    [Test]
    public void OrdersAskOnlyForWhatCanBeHad()
    {
        game.Arrive("juniper", "rowan");

        List<string> before = Posted();

        before.ShouldContain("beams");
        before.ShouldNotContain("flour");
        before.ShouldNotContain("sauce");

        game.Arrive("marigold");

        List<string> after = Posted();

        after.ShouldContain("flour");
        after.ShouldContain("sauce");
    }

    // Every order that can go up on the first morning of a summer, one for each way the draw can fall.
    private List<string> Posted()
    {
        List<string> posted = [];

        for (int roll = 0; roll < game.Services.Catalog.Orders.Count; roll++)
        {
            game.World.Day = 29;
            game.World.Order = null;
            game.World.SetAside.Clear();
            game.Services.Orders.NewDay(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(roll)));

            if (game.World.Order is { } order)
            {
                posted.Add(order.Id);
            }
        }

        return posted;
    }

    /// <summary>Forage and ore in the hollow can be walked to, whatever bamboo came up around them.</summary>
    [Test]
    public void NothingIsWalledInDownTheHollow()
    {
        foreach (int seed in (int[])[19, 45, 49, 68, 69])
        {
            MapState map = game.Services.Simulations.NewWorld(seed).MapOf("hollow")!;
            HashSet<Cell> reached = [map.PlaceOf("hollow", "spawn")];
            Queue<Cell> next = new(reached);

            while (next.TryDequeue(out Cell cell))
            {
                foreach (Cell side in (Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)])
                {
                    if (map.GroundAt(side) is not (Ground.Water or Ground.Void or Ground.Bluff) && map.BuildingAt(side) is null && map.ObjectAt(side) is not { Kind: ObjectKind.Scenery } && reached.Add(side))
                    {
                        next.Enqueue(side);
                    }
                }
            }

            foreach (int index in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Forage or ObjectKind.Ore && map.AreaAt(map.CellAt(pair.Key)) == "hollow").Select(pair => pair.Key))
            {
                reached.ShouldContain(map.CellAt(index), $"seed {seed}");
            }
        }
    }

    /// <summary>The sewing circle asks for no color whose flowers nobody sells the seed of.</summary>
    [Test]
    public void ACommissionAsksOnlyForWhatCanBeGrown()
    {
        game.Arrive("teasel");

        Asked().ShouldNotContain("red");

        game.Arrive("marigold");

        Asked().ShouldContain("red");
    }

    // The colors asked for over many summers' weeks.
    private HashSet<string> Asked()
    {
        HashSet<string> dyes = [];

        for (int time = 0; time < 100; time++)
        {
            game.World.Day = 32;
            game.World.Commission = null;
            game.Services.Orders.NewDay(game.Context);

            if (game.World.Commission is { } commission)
            {
                dyes.Add(commission.Dye);
            }
        }

        return dyes;
    }
}
