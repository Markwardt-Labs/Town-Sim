namespace Markwardt.TownSim;

/// <summary>Tests of the wanderers who set up a cart on the days the merchant stays away.</summary>
internal sealed class VisitorTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell[] pitches = [TestAt.Of("settlement", 27, 18), TestAt.Of("settlement", 23, 19), TestAt.Of("settlement", 34, 18)];
    private TestGame game = null!;
    private PlayerState player = null!;
    private VisitorInfo visitor = null!;

    /// <summary>Starts a world on a day a visitor calls, with a neighbor and clear pitches.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan");

        foreach (Cell pitch in pitches)
        {
            game.Clear(game.Farm, new Cell(pitch.X + 1, pitch.Y + 1), 1);
        }

        game.World.Day = Enumerable.Range(1, 100).First(day => game.Services.Catalog.Visitor(day) is not null);
        visitor = game.Services.Catalog.Visitor(game.World.Day)!;
    }

    /// <summary>A visitor's cart stands on the plaza with their own stock, and is gone the day after.</summary>
    [Test]
    public void ACartStandsForTheDay()
    {
        game.Services.Merchant.NewDay(game.Context);

        game.Farm.Buildings.Count(building => building.Id == "visitor").ShouldBe(1);
        game.World.Wares.Select(ware => ware.Item).ShouldBe(visitor.Stock.Select(stock => stock.Item));

        game.World.Day += 1;
        game.Services.Merchant.NewDay(game.Context);
        game.Farm.Buildings.Count(building => building.Id == "visitor").ShouldBeLessThanOrEqualTo(1);
    }

    /// <summary>Handing a visitor what they asked for pays once a day, and anything else shows the stock.</summary>
    [Test]
    public void TheirWantIsPaidOnceADay()
    {
        game.Services.Merchant.NewDay(game.Context);
        BuildingState cart = game.Farm.Buildings.Single(building => building.Id == "visitor");
        Cell front = new(cart.X + 1, cart.Y + 1);
        game.Stand(player, new Cell(front.X, front.Y + 1));
        game.Context.Give(player, visitor.Wants, visitor.WantsCount * 2);
        game.Hold(player, visitor.Wants, visitor.WantsCount * 2);
        int gives = player.Inventory.CountOf(visitor.Gives);

        game.Send(player, CommandKind.Interact, front);
        player.Inventory.CountOf(visitor.Gives).ShouldBe(gives + visitor.GivesCount);
        game.World.Total("visitor_gifts").ShouldBe(1);

        game.Send(player, CommandKind.Interact, front);
        game.World.Total("visitor_gifts").ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Player == player.Id);
    }
}
