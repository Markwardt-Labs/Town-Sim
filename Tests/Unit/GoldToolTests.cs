namespace Markwardt.TownSim;

/// <summary>Tests of the gold tools.</summary>
internal sealed class GoldToolTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player at the left of a clear stretch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, new Cell(spot.X + 2, spot.Y), 4);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>The smith turns an iron tool into a gold one for gold bars and money.</summary>
    [Test]
    public void IronToolsUpgradeWithGoldBars()
    {
        foreach (string tool in (string[])["hoe", "watering_can", "axe", "pickaxe", "rod", "sword"])
        {
            game.Services.Economy.UpgradeOf(tool + "_2").ShouldBe((tool + "_3", "gold_bar", 5000));
            game.Services.Economy.UpgradeOf(tool + "_3").ShouldBe((tool + "_4", "mythril_bar", 15000));
            game.Services.Economy.UpgradeOf(tool + "_4").ShouldBeNull();
            game.Services.Catalog.Items.ShouldContainKey(tool + "_4");
        }

        game.Arrive("bram");
        game.Hold(player, "hoe_2");
        game.World.Money = 5000;
        player.Inventory.Add(game.Services.Catalog.Items["gold_bar"], 4);
        game.Send(player, CommandKind.Upgrade, number: 11);
        player.Held.ShouldBe("hoe_2");
        game.Messages.ShouldContain("Bram needs gold bar x5 and 5000g.");

        player.Inventory.Add(game.Services.Catalog.Items["gold_bar"], 1);
        game.Send(player, CommandKind.Upgrade, number: 11);

        player.Held.ShouldBe("hoe_3");
        game.World.Money.ShouldBe(0);
        player.Inventory.CountOf("gold_bar").ShouldBe(0);
    }

    /// <summary>Each tier of hoe turns a furrow one tile longer.</summary>
    [Test]
    public void ABetterHoeTurnsALongerFurrow()
    {
        foreach ((string hoe, int length) in (ReadOnlySpan<(string, int)>)[("hoe", 1), ("hoe_1", 2), ("hoe_2", 3), ("hoe_3", 4)])
        {
            game.Farm.Soil.Clear();
            game.Hold(player, hoe);

            game.Use(player, spot);

            game.Farm.Soil.Keys.Order().ShouldBe(Enumerable.Range(0, length).Select(step => game.Farm.Index(new Cell(spot.X + step, spot.Y))), hoe);
        }
    }

    /// <summary>A furrow passes over what is in the way without disturbing it.</summary>
    [Test]
    public void AFurrowSkipsWhatIsInTheWay()
    {
        MapObject torch = new() { Kind = ObjectKind.Placed, Item = "torch" };
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 1, spot.Y))] = torch;
        SoilState planted = new() { Crop = "parsnip", Days = 2 };
        game.Farm.Soil[game.Farm.Index(new Cell(spot.X + 2, spot.Y))] = planted;
        game.Hold(player, "hoe_3");

        game.Use(player, spot);

        game.Farm.SoilAt(spot).ShouldNotBeNull();
        game.Farm.SoilAt(new Cell(spot.X + 1, spot.Y)).ShouldBeNull();
        game.Farm.SoilAt(new Cell(spot.X + 2, spot.Y)).ShouldBeSameAs(planted);
        game.Farm.SoilAt(new Cell(spot.X + 3, spot.Y)).ShouldNotBeNull();
    }

    /// <summary>A gold can waters four in a row.</summary>
    [Test]
    public void AGoldCanWatersFour()
    {
        for (int step = 0; step < 5; step++)
        {
            game.Farm.Soil[game.Farm.Index(new Cell(spot.X + step, spot.Y))] = new SoilState();
        }

        game.Hold(player, "watering_can_3");

        game.Use(player, spot);

        game.Farm.Soil.Values.Count(soil => soil.Watered).ShouldBe(4);
        game.Farm.SoilAt(new Cell(spot.X + 4, spot.Y))!.Watered.ShouldBeFalse();
    }

    /// <summary>A gold rod makes the same fish no harder to land than an iron one does.</summary>
    [Test]
    public void AGoldRodBeatsAnIronOne()
    {
        int iron = Difficulty("rod_2");
        int gold = Difficulty("rod_3");

        gold.ShouldBeLessThanOrEqualTo(iron);
    }

    private int Difficulty(string rod)
    {
        TestGame fresh = new();
        PlayerState angler = fresh.Player;
        fresh.Hold(angler, rod);
        angler.Map = "overworld";
        angler.Activity = PlayerActivity.Casting;
        angler.ActivitySeconds = 0;
        fresh.Services.Fishing.Update(fresh.Context, angler, 0.1f);
        return (int)fresh.Context.Events.Single(happened => happened.Kind == SimEventKind.FishBite).Value;
    }
}
