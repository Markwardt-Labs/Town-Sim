namespace Markwardt.TownSim;

/// <summary>Tests of planting, growing, picking and felling fruit trees.</summary>
internal sealed class OrchardTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 4);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Hold(player, "cherry_sapling", 3);
    }

    /// <summary>A sapling goes into free ground with room around it.</summary>
    [Test]
    public void ASaplingNeedsFreeGround()
    {
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState();
        Use(spot);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.Farm.Soil.Remove(game.Farm.Index(spot));

        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 1, spot.Y + 1))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak" };
        Use(spot);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == "A fruit tree needs room around it.");
        game.Farm.Objects.Remove(game.Farm.Index(new Cell(spot.X + 1, spot.Y + 1)));

        game.Farm.Objects[game.Farm.Index(new Cell(spot.X - 1, spot.Y + 1))] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling_oak" };
        Use(spot);
        game.Farm.ObjectAt(spot).ShouldBeNull("a seedling counts as a tree for room");
        game.Farm.Objects.Remove(game.Farm.Index(new Cell(spot.X - 1, spot.Y + 1)));

        Use(new Cell(spot.X - 1, spot.Y));
        game.Farm.ObjectAt(new Cell(spot.X - 1, spot.Y)).ShouldBeNull("nobody is planted in");
        player.Inventory.CountOf("cherry_sapling").ShouldBe(3);

        Use(spot);
        MapObject tree = game.Farm.ObjectAt(spot)!;
        tree.Kind.ShouldBe(ObjectKind.FruitTree);
        tree.Item.ShouldBe("cherry");
        tree.Health.ShouldBe(6);
        player.Inventory.CountOf("cherry_sapling").ShouldBe(2);

        Use(new Cell(spot.X, spot.Y + 1));
        game.Farm.ObjectAt(new Cell(spot.X, spot.Y + 1)).ShouldBeNull("the first tree is in the way");

        game.Stand(player, new Cell(2, 4), "home");
        Use(TestAt.Of("settlement", 3, 4));
        game.State.Maps["home"].ObjectAt(new Cell(3, 4)).ShouldBeNull("only the settlement has orchards");
    }

    /// <summary>No tree goes in over a neighbor's head, as nothing else solid does.</summary>
    [Test]
    public void ASaplingIsNotPlantedOnANeighbor()
    {
        game.Arrive("marigold");
        VillagerState neighbor = game.State.Villagers["marigold"];
        neighbor.X = spot.X + 0.5f;
        neighbor.Y = spot.Y + 0.6f;

        Use(spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("cherry_sapling").ShouldBe(3);
    }

    /// <summary>A grown tree bears up to three fruit in its season and none outside it.</summary>
    [Test]
    public void TreesBearInTheirSeason()
    {
        Use(spot);
        MapObject tree = game.Farm.ObjectAt(spot)!;

        Interact();
        game.Messages.ShouldContain("The young tree needs 6 more days.");

        for (int day = 1; day <= 5; day++)
        {
            game.Services.Orchard.NewDay(game.Context);
        }

        tree.Fruit.ShouldBe(0);
        Interact();
        game.Messages.ShouldContain("The young tree needs 1 more day.");

        for (int day = 0; day < 5; day++)
        {
            game.Services.Orchard.NewDay(game.Context);
        }

        tree.Fruit.ShouldBe(3);

        List<ItemStack?> pack = player.Inventory;
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => (ItemStack?)new ItemStack { Item = "axe", Count = 1 })];
        Interact();
        tree.Fruit.ShouldBe(3);
        game.Messages.ShouldContain("Your pack is full.");

        player.Inventory = pack;
        Interact();
        tree.Fruit.ShouldBe(0);
        player.Inventory.CountOf("cherry").ShouldBe(3);
        game.World.Total("fruit").ShouldBe(3);
        player.Practice[SkillKind.Foraging].ShouldBe(9);

        Interact();
        game.Messages.ShouldContain("It bears in spring.");

        game.World.Day = 29;
        tree.Fruit = 2;
        game.Services.Orchard.NewDay(game.Context);
        tree.Fruit.ShouldBe(2, "fruit waits on the tree after its season ends");

        tree.Age = 100;
        game.Services.Orchard.NewDay(game.Context);
        tree.Age.ShouldBe(100);
    }

    /// <summary>Sleeping ages the trees.</summary>
    [Test]
    public void TreesGrowOvernight()
    {
        Use(spot);

        game.Sleep();

        game.Farm.ObjectAt(spot)!.Age.ShouldBe(1);
    }

    /// <summary>An axe fells a fruit tree for its wood.</summary>
    [Test]
    public void AnAxeFellsAFruitTree()
    {
        Use(spot);
        game.Hold(player, "axe");

        for (int blow = 0; blow < 5; blow++)
        {
            game.Use(player, spot);
        }

        game.Farm.ObjectAt(spot)!.Health.ShouldBe(1);
        game.Use(player, spot);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.World.Total("wood").ShouldBe(6);
    }

    private void Use(Cell cell)
    {
        player.Activity = PlayerActivity.Idle;
        game.Send(player, CommandKind.Use, cell);
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);

    /// <summary>Felling a tree in fruit drops the fruit along with the wood.</summary>
    [Test]
    public void FellingATreeDropsItsFruit()
    {
        TestGame felling = new();
        PlayerState farmer = felling.Player;
        Cell spot = TestAt.Of("settlement", 14, 34);
        felling.Clear(felling.Farm, spot);
        felling.Stand(farmer, new Cell(spot.X - 1, spot.Y));
        felling.Farm.Objects[felling.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.FruitTree, Item = "cherry", Age = 99, Fruit = 3, Health = 1 };
        felling.Hold(farmer, "axe");

        felling.Use(farmer, spot);
        felling.Run(2);

        felling.Farm.ObjectAt(spot).ShouldBeNull();
        (farmer.Inventory.CountOf("cherry") + felling.State.Drops.Where(drop => drop.Item == "cherry").Sum(drop => drop.Count)).ShouldBe(3);
    }
}
