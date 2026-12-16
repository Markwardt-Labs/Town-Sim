namespace Markwardt.TownSim;

/// <summary>Tests of skipping stones and the other small touches that came with it.</summary>
internal sealed class SkippingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell water = TestAt.Of("settlement", 38, 41);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player on the bank of the settlement's pond with a few stones.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, TestAt.Of("settlement", 36, 41), 1);
        game.Stand(player, TestAt.Of("settlement", 37, 41));
        player.Facing = Direction.Right;
        game.Hold(player, "stone", 3);
    }

    /// <summary>A stone used on open water is spent, hops and is remembered as the best throw.</summary>
    [Test]
    public void AStoneSkipsAcrossThePond()
    {
        game.Farm.GroundAt(water).ShouldBe(Ground.Water);

        game.Send(player, CommandKind.Use, water);

        player.Inventory.CountOf("stone").ShouldBe(2);
        game.World.Total("best_skips").ShouldBeInRange(1, 9);
        SimEvent flight = game.Context.Events.Single(happened => happened is { Kind: SimEventKind.Effect, Text: "skip" });
        ((int)flight.Value / 4).ShouldBe(game.World.Total("best_skips"));
        ((Direction)((int)flight.Value % 4)).ShouldBe(Direction.Right);
    }

    /// <summary>A second stone cannot be thrown until the first throw is over.</summary>
    [Test]
    public void OneStoneAtATime()
    {
        game.Send(player, CommandKind.Use, water);
        game.Send(player, CommandKind.Use, water);

        player.Inventory.CountOf("stone").ShouldBe(2);
    }

    /// <summary>The longest run of hops counts only as far as it beat the best before it.</summary>
    [Test]
    public void TheBestThrowNeverGoesDown()
    {
        game.World.Count("best_skips", 9);

        game.Use(player, water);

        game.World.Total("best_skips").ShouldBe(9);
    }

    /// <summary>A stone used on land is kept.</summary>
    [Test]
    public void StonesAreNotThrownOnLand()
    {
        game.Use(player, TestAt.Of("settlement", 36, 41));

        player.Inventory.CountOf("stone").ShouldBe(3);
    }

    /// <summary>A dye used on a chest colours it, since interacting would open it instead.</summary>
    [Test]
    public void ADyeUsedOnAChestColoursIt()
    {
        Cell spot = TestAt.Of("settlement", 36, 41);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };
        game.Hold(player, game.Services.Catalog.Dyes[0].Item);

        game.Use(player, spot);

        game.Farm.ObjectAt(spot)!.Dye.ShouldBe("red");
        player.Inventory.CountOf(game.Services.Catalog.Dyes[0].Item).ShouldBe(0);
    }

    /// <summary>The pickaxe pulls up a plant that keeps bearing, once it has borne, and leaves a young one be.</summary>
    [Test]
    public void ASpentPlantCanBePulledUp()
    {
        Cell spot = TestAt.Of("settlement", 36, 41);
        SoilState soil = new() { Crop = "zucchini", Days = 1 };
        game.Farm.Soil[game.Farm.Index(spot)] = soil;
        game.Hold(player, "pickaxe");

        game.Use(player, spot);
        soil.Crop.ShouldBe("zucchini");

        soil.Harvested = true;
        game.Use(player, spot);
        soil.Crop.ShouldBeNull();
        game.Farm.SoilAt(spot).ShouldNotBeNull();
    }

    /// <summary>Aged cheese never fetches more at the stand than the milk it could be made from costs.</summary>
    [Test]
    public void BoughtMilkCannotBeAgedForProfit()
    {
        int milk = game.Services.Catalog.Villagers.SelectMany(villager => villager.Stock).Where(ware => ware.Item == "milk").Min(ware => ware.Price / ware.Count);
        game.World.Cleared.Add("market");

        game.Services.Stand.Offer(game.Context, "aged_cheese", true).ShouldBeLessThanOrEqualTo(milk);
    }

    /// <summary>Nothing comes up beside the way in to a mine floor.</summary>
    [Test]
    public void NothingComesUpByTheWayIn()
    {
        MapState floor = game.Services.Actions.Map(game.Context, "mine3");
        Cell way = floor.Places["spawn"];
        game.State.Enemies.Clear();

        game.Services.Combat.Scatter(game.Context, "slime", floor, 40);

        game.State.Enemies.ShouldNotBeEmpty();
        game.State.Enemies.ShouldAllBe(enemy => Math.Abs((int)enemy.X - way.X) + Math.Abs((int)enemy.Y - way.Y) >= 7);
    }
}
