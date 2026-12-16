namespace Markwardt.TownSim;

/// <summary>Tests of lavender and of the honeys that taste of the flowers beside the hive.</summary>
internal sealed class FlowerHoneyTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell hive = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a bee house.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, hive);
        game.Stand(player, new Cell(hive.X - 1, hive.Y));
        game.Farm.Objects[game.Farm.Index(hive)] = new MapObject { Kind = ObjectKind.Placed, Item = "bee_house", Health = 1 };
        game.Hold(player, null);
    }

    /// <summary>Each of the three flowers gives its own honey, which can be collected.</summary>
    [Test]
    public void EachFlowerGivesItsOwnHoney()
    {
        foreach (string flower in (string[])["sunflower", "tulip", "lavender"])
        {
            MapObject bees = game.Farm.ObjectAt(hive)!;
            bees.Making = null;
            game.Farm.Soil[game.Farm.Index(new Cell(hive.X + 1, hive.Y))] = new SoilState { Crop = flower };

            game.Services.Machines.NewDay(game.Context);
            bees.Making.ShouldBe(flower + "_honey");
            bees.Age = 0;
            int count = bees.Yield;
            game.Send(player, CommandKind.Interact, hive);

            player.Inventory.CountOf(flower + "_honey").ShouldBe(count);
        }
    }

    /// <summary>Flower honeys sell for more than plain.</summary>
    [Test]
    public void FlowerHoneyIsWorthMore()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string flower in (string[])["sunflower", "tulip", "lavender"])
        {
            catalog.Items[flower + "_honey"].Price.ShouldBeGreaterThan(catalog.Items["honey"].Price);
        }
    }

    /// <summary>Lavender is a summer crop that grows again, sold as seed by the seed seller.</summary>
    [Test]
    public void LavenderGrowsInSummer()
    {
        Catalog catalog = game.Services.Catalog;
        CropInfo lavender = catalog.Crops["lavender"];

        lavender.Seasons.ShouldBe([Season.Summer]);
        lavender.Regrow.ShouldBe(4);
        catalog.Villager("marigold")!.Stock.Select(sale => sale.Item).ShouldContain("lavender_seeds");
        catalog.Villager("elowen")!.Liked.ShouldContain("lavender_honey");
    }
}
