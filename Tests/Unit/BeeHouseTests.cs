namespace Markwardt.TownSim;

/// <summary>Tests of bee houses next to flowers and fruit trees.</summary>
internal sealed class BeeHouseTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell hive = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;

    /// <summary>Sets a bee house in a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Clear(game.Farm, hive, 5);
        game.Farm.Objects[game.Farm.Index(hive)] = new MapObject { Kind = ObjectKind.Placed, Item = "bee_house" };
    }

    /// <summary>Without flowers the comb fills as the recipe says.</summary>
    [Test]
    public void ABareHiveGivesTheUsualAmount()
    {
        Fill().ShouldBe(Usual());
    }

    /// <summary>A flower bed, flower pot or sunflower within two tiles doubles the honey.</summary>
    [Test]
    public void FlowersCloseByDoubleTheHoney()
    {
        foreach (string flower in (string[])["flower_bed", "flower_pot"])
        {
            int index = game.Farm.Index(new Cell(hive.X + 2, hive.Y - 2));
            game.Farm.Objects[index] = new MapObject { Kind = ObjectKind.Placed, Item = flower };

            Fill().ShouldBe(Usual() * 2, flower);

            game.Farm.Objects.Remove(index);
        }

        game.Farm.Soil[game.Farm.Index(new Cell(hive.X - 2, hive.Y + 2))] = new SoilState { Crop = "sunflower" };
        Fill("sunflower_honey").ShouldBe(Usual() * 2);

        game.Farm.Soil[game.Farm.Index(new Cell(hive.X - 2, hive.Y + 2))] = new SoilState { Crop = "lavender" };
        Fill("lavender_honey").ShouldBe(Usual() * 2);
    }

    /// <summary>Flowers three tiles off are too far.</summary>
    [Test]
    public void DistantFlowersDoNothing()
    {
        game.Farm.Objects[game.Farm.Index(new Cell(hive.X + 3, hive.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "flower_bed" };

        Fill().ShouldBe(Usual());
    }

    /// <summary>The doubled comb is what the player collects, and the next one is doubled too.</summary>
    [Test]
    public void TheDoubledCombIsCollected()
    {
        PlayerState player = game.Player;
        game.Farm.Objects[game.Farm.Index(new Cell(hive.X + 1, hive.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "flower_bed" };
        Fill();
        MapObject bees = game.Farm.ObjectAt(hive)!;
        bees.Age = 0;
        game.Stand(player, new Cell(hive.X - 1, hive.Y));
        game.Hold(player, null);

        game.Send(player, CommandKind.Interact, hive);

        player.Inventory.CountOf("honey").ShouldBe(Usual() * 2);
        bees.Yield.ShouldBe(Usual() * 2);
    }

    /// <summary>A fruit tree bearing close by doubles the comb and flavors it, unless a flower flavors it first.</summary>
    [Test]
    public void AFruitTreeInSeasonGivesBlossomHoney()
    {
        game.World.Day = 1;
        Cell beside = new(hive.X + 2, hive.Y);
        MapObject tree = new() { Kind = ObjectKind.FruitTree, Item = "cherry", Age = 20 };
        game.Farm.Objects[game.Farm.Index(beside)] = tree;

        Fill("blossom_honey").ShouldBe(Usual() * 2);

        game.Farm.Soil[game.Farm.Index(new Cell(hive.X - 2, hive.Y))] = new SoilState { Crop = "tulip" };
        Fill("tulip_honey").ShouldBe(Usual() * 2);
        game.Farm.Soil.Clear();

        tree.Age = 2;
        Fill().ShouldBe(Usual(), "a sapling feeds nobody");
        (tree.Item, tree.Age) = ("apple", 20);
        Fill().ShouldBe(Usual(), "an apple tree is bare in spring");
        tree.Item = "tea";
        Fill().ShouldBe(Usual(), "tea is a bush, not an orchard");
    }

    /// <summary>Bees close by set a second fruit now and then, and never more than three hang.</summary>
    [Test]
    public void BeesHelpAFruitTreeBear()
    {
        game.World.Day = 1;
        MapObject tree = new() { Kind = ObjectKind.FruitTree, Item = "cherry", Age = 20 };
        game.Farm.Objects[game.Farm.Index(new Cell(hive.X + 2, hive.Y))] = tree;
        List<int> set = [];

        for (int day = 0; day < 40; day++)
        {
            tree.Fruit = 0;
            game.Services.Orchard.NewDay(game.Context);
            set.Add(tree.Fruit);
        }

        set.Distinct().Order().ShouldBe([1, 2]);
        tree.Fruit = 2;
        game.Services.Orchard.NewDay(game.Context);
        tree.Fruit.ShouldBe(3);

        game.Farm.Objects.Remove(game.Farm.Index(hive));

        for (int day = 0; day < 20; day++)
        {
            tree.Fruit = 0;
            game.Services.Orchard.NewDay(game.Context);
            tree.Fruit.ShouldBe(1);
        }
    }

    private int Usual()
        => game.Services.Catalog.Machines.First(recipe => recipe.Machine == "bee_house").Count;

    private int Fill(string honey = "honey")
    {
        MapObject bees = game.Farm.ObjectAt(hive)!;
        bees.Making = null;
        game.Services.Machines.NewDay(game.Context);
        bees.Making.ShouldBe(honey);
        return bees.Yield;
    }
}
