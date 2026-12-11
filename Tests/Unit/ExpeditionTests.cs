namespace Markwardt.TownSim;

/// <summary>Tests of the trade runs that carry goods abroad.</summary>
internal sealed class ExpeditionTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with two players and empty packs.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Ben");
        player = game.Player;

        foreach (PlayerState other in game.State.Players.Values)
        {
            other.Inventory = [.. Enumerable.Repeat<ItemStack?>(null, 36)];
        }
    }

    /// <summary>Nothing goes out before there is someone to lead it.</summary>
    [Test]
    public void NeedsTheCaravanMaster()
    {
        Pack(player, "potato", 20);
        Send("market_round");

        game.World.Expedition.ShouldBeNull();
        player.Inventory.CountOf("potato").ShouldBe(20);
    }

    /// <summary>The sender's goods go first and the others make up the rest.</summary>
    [Test]
    public void LoadsFromEveryonesPacks()
    {
        PlayerState friend = game.State.Players.Values.Last();
        game.Arrive("samira");
        Pack(player, "potato", 15);
        Pack(friend, "potato", 10);
        Send("market_round");

        game.World.Expedition.ShouldNotBeNull().Back.ShouldBe(game.World.Day + 2);
        player.Inventory.CountOf("potato").ShouldBe(0);
        friend.Inventory.CountOf("potato").ShouldBe(5);
    }

    /// <summary>Too little takes nothing, and only one run is out at a time.</summary>
    [Test]
    public void RefusesWhatItCannotCarry()
    {
        game.Arrive("samira");
        Pack(player, "potato", 19);
        Send("market_round");
        game.World.Expedition.ShouldBeNull();
        player.Inventory.CountOf("potato").ShouldBe(19);

        Pack(player, "potato", 40);
        Send("market_round");
        Send("market_round");
        player.Inventory.CountOf("potato").ShouldBe(20);
        game.Messages.ShouldContain("The wagons are already out.");

        Send("nowhere");
        game.World.Expedition.ShouldNotBeNull().Route.ShouldBe("market_round");
    }

    /// <summary>A run comes home on its day with money, a find in the mail and a tally.</summary>
    [Test]
    public void ComesHomeOnItsDay()
    {
        game.Arrive("samira");
        Pack(player, "potato", 20);
        Send("market_round");

        game.Sleep();
        game.World.Expedition.ShouldNotBeNull();

        int money = game.World.Money;
        game.Sleep();

        game.World.Expedition.ShouldBeNull();
        game.World.Money.ShouldBeGreaterThanOrEqualTo(money + 2600);
        game.World.Total("expeditions").ShouldBe(1);
        Letter letter = game.World.Letters.Last(sent => sent.Text.StartsWith("Back from", StringComparison.Ordinal));
        game.Services.Catalog.Routes.Single(route => route.Id == "market_round").Finds.ShouldContain(letter.Gift.ShouldNotBeNull());
    }

    /// <summary>A route that has since been dropped is simply forgotten.</summary>
    [Test]
    public void ForgetsAnUnknownRoute()
    {
        game.World.Expedition = new ExpeditionState { Route = "gone", Back = 1 };
        int money = game.World.Money;
        game.Services.Expeditions.NewDay(game.Context);

        game.World.Expedition.ShouldBeNull();
        game.World.Money.ShouldBe(money);
        game.World.Total("expeditions").ShouldBe(0);
    }

    /// <summary>Every route asks for and brings back things that exist, and is worth more than selling.</summary>
    [Test]
    public void RoutesPayBetterThanTheCounter()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (RouteInfo route in catalog.Routes)
        {
            route.Finds.ShouldAllBe(find => catalog.Items.ContainsKey(find));
            route.Pay.ShouldBeGreaterThan(route.Needs.Sum(need => catalog.Items[need.Key].Price * need.Value), route.Id);
        }
    }

    private void Pack(PlayerState owner, string item, int count)
    {
        owner.Inventory.Remove(item, owner.Inventory.CountOf(item));
        owner.Inventory.Add(game.Services.Catalog.Items[item], count);
    }

    private void Send(string route)
        => game.Send(player, CommandKind.Expedition, text: route);
}
