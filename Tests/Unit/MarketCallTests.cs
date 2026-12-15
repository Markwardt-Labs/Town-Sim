#if DEBUG
namespace Markwardt.TownSim;

/// <summary>The crop the open market calls for each week.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class MarketCallTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a new world for each test.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Nothing is called for before the market is built.</summary>
    [Test]
    public void NothingIsCalledForWithoutAMarket()
        => game.World.Called(game.Services.Catalog, 0).ShouldBeNull();

    /// <summary>Every week of a year calls for a crop that grows then and whose seed can be bought, and the same one however often it is asked.</summary>
    [Test]
    public void EveryWeekCallsForSomethingThatCanBeGrown()
    {
        ICatalog catalog = game.Services.Catalog;
        game.World.Projects.Add("market");

        for (int week = 0; week < 16; week++)
        {
            CropInfo? called = game.World.Called(catalog, week);

            called.ShouldNotBeNull($"week {week}");
            called.Seasons.ShouldContain((Season)(week / 4), $"week {week}");
            catalog.Villagers.SelectMany(villager => villager.Stock).ShouldContain(offer => offer.Item == called.Id + "_seeds");
            game.World.Called(catalog, week).ShouldBe(called);
        }
    }

    /// <summary>The crop called for sells for half as much again, out of the bin as at the counter.</summary>
    [Test]
    public void TheCalledPriceIsPaidInTheBin()
    {
        ICatalog catalog = game.Services.Catalog;
        game.World.Projects.Add("market");
        PlayerState player = game.Player;
        string called = game.World.Called(catalog, game.World.Week)!.Id;
        int price = game.World.SaleOf(catalog.Items[called].Price);

        game.Services.Economy.ValueOf(game.Context, player, called).ShouldBe(price * 150 / 100);

        Cell bin = game.Farm.CellAt(game.Farm.Objects.First(pair => pair.Value.Kind == ObjectKind.ShippingBin).Key);
        game.Stand(player, new Cell(bin.X, bin.Y + 1));
        game.Hold(player, called, 2);
        int money = game.World.Money;
        game.Send(player, CommandKind.Interact, bin);

        (game.World.Money - money).ShouldBe(price * 150 / 100 * 2);
    }
}
#endif
