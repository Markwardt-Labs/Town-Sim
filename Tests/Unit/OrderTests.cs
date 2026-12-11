namespace Markwardt.TownSim;

/// <summary>Tests of the weekly orders the settlement fills together.</summary>
internal sealed class OrderTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private PlayerState friend = null!;

    /// <summary>Starts a game of two.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        friend = game.State.Players.Values.Last();
    }

    /// <summary>Every order names a villager, an item and a project that exist, and pays more than shipping would.</summary>
    [Test]
    public void OrdersHangTogether()
    {
        Catalog catalog = game.Services.Catalog;
        WorldFacts rich = new() { Projects = ["market"], Boons = ["plenty"] };

        catalog.Orders.Select(order => order.Id).ShouldBeUnique();

        foreach (OrderInfo order in catalog.Orders)
        {
            catalog.Villager(order.Villager).ShouldNotBeNull(order.Id);
            catalog.Items.ShouldContainKey(order.Item);
            catalog.Items[order.Item].Stacks.ShouldBeTrue(order.Id);
            catalog.Items[order.Item].Price.ShouldBePositive(order.Id);
            order.Count.ShouldBePositive(order.Id);
            order.Title.ShouldNotBeNullOrWhiteSpace(order.Id);
            order.Text.ShouldNotBeNullOrWhiteSpace(order.Id);
            order.Seasons.ShouldNotBeEmpty(order.Id);
            order.Reward.ShouldBeGreaterThan(catalog.Items[order.Item].Price * order.Count, order.Id);
            order.Reward.ShouldBeGreaterThan(rich.SaleOf(catalog.Items[order.Item].Price) * order.Count, order.Id);

            if (order.Project is not null)
            {
                catalog.Projects.Select(project => project.Id).ShouldContain(order.Project);
            }
        }
    }

    /// <summary>There is something to ask for in every season from the first two neighbors on.</summary>
    [Test]
    public void EverySeasonHasOrders()
    {
        foreach (Season season in Enum.GetValues<Season>())
        {
            game.Services.Catalog.Orders.ShouldContain(order => order.Seasons.Contains(season) && order.Project == null);
        }
    }

    /// <summary>Nothing is posted on the first day of a week until two neighbors have come.</summary>
    [Test]
    public void TwoNeighborsAreNeeded()
    {
        Morning(8);
        game.World.Order.ShouldBeNull();

        game.Arrive("rowan");
        Morning(8);
        game.World.Order.ShouldBeNull();

        game.Arrive("tamsin");
        Morning(8);
        game.World.Order.ShouldNotBeNull();
        game.World.Order!.LastDay.ShouldBe(14);
        game.World.Order.Given.ShouldBe(0);
        game.Messages.ShouldContain(message => message.StartsWith("A settlement order is on the board:", StringComparison.Ordinal));
    }

    /// <summary>Orders are posted only at the start of a week.</summary>
    [Test]
    public void OnlyTheStartOfAWeekPosts()
    {
        game.Arrive("rowan", "tamsin");

        foreach (int day in Enumerable.Range(2, 6))
        {
            Morning(day);
            game.World.Order.ShouldBeNull($"day {day}");
        }

        Morning(15);
        game.World.Order.ShouldNotBeNull();
    }

    /// <summary>Only those who have come ask, in the right season, for what the settlement can raise.</summary>
    [Test]
    public void OnlyFittingOrdersArePosted()
    {
        game.Arrive("marigold", "hazel");

        Posted(8).ShouldBe(["market", "crates"], ignoreOrder: true);
        Posted(36).ShouldBeEmpty();
        Posted(92).ShouldBe(["cellar"]);

        game.World.Projects.Add("coop");
        Posted(92).ShouldBe(["cellar", "eggs"], ignoreOrder: true);

        game.World.Projects.Add("barn");
        Posted(92).ShouldBe(["cellar", "eggs", "dairy"], ignoreOrder: true);
    }

    /// <summary>An open order is left alone until its week is over.</summary>
    [Test]
    public void AnOrderLastsItsWeek()
    {
        game.Arrive("rowan", "tamsin");
        OrderState order = Open("beams");
        order.Given = 10;

        Morning(14);

        game.World.Order.ShouldBeSameAs(order);
    }

    /// <summary>Several players bring parts of it, each only as much as is still wanted.</summary>
    [Test]
    public void PlayersFillItBetweenThem()
    {
        game.Arrive("rowan", "tamsin");
        Open("beams");
        Carry(player, "wood", 100);
        Carry(friend, "wood", 80);
        int money = game.World.Money;

        Give(player);

        game.World.Order!.Given.ShouldBe(100);
        player.Inventory.CountOf("wood").ShouldBe(0);
        game.World.Money.ShouldBe(money);
        game.Messages.ShouldContain("Ada brought 100 Wood for Beams for the Valley (100/150).");

        Give(friend);

        game.World.Order.ShouldBeNull();
        friend.Inventory.CountOf("wood").ShouldBe(30);
        game.World.Money.ShouldBe(money + 1000);
        game.World.Total("orders").ShouldBe(1);
    }

    /// <summary>Filling an order wins friendship for everyone, a letter with a decoration and a memory.</summary>
    [Test]
    public void FillingItIsRewarded()
    {
        game.Arrive("rowan", "tamsin");
        int mine = player.Relationship("rowan").Points;
        int theirs = friend.Relationship("rowan").Points;
        Open("beams");
        Carry(player, "wood", 150);

        Give(player);

        player.Relationship("rowan").Points.ShouldBe(mine + 100);
        friend.Relationship("rowan").Points.ShouldBe(theirs + 100);
        Letter letter = game.World.Letters[^1];
        letter.Gift.ShouldBe("fountain");
        letter.Read.ShouldBeFalse();
        letter.From.ShouldBe(game.Services.Catalog.Villager("rowan")!.Name);
        game.State.Villagers["rowan"].Memories.ShouldContain(memory => memory.Contains("filled my order for wood", StringComparison.Ordinal));

        game.Send(friend, CommandKind.ReadMail);
        friend.Inventory.CountOf("fountain").ShouldBe(1);
    }

    /// <summary>The prizes take turns, each a thing to set down.</summary>
    [Test]
    public void ThePrizesTakeTurns()
    {
        game.Arrive("rowan", "tamsin");
        List<string> prizes = [];

        for (int order = 0; order < 4; order++)
        {
            Open("beams");
            Carry(player, "wood", 150);
            Give(player);
            prizes.Add(game.World.Letters[^1].Gift!);
        }

        prizes.ShouldBe(["fountain", "weathervane", "founder_statue", "fountain"]);
        prizes.ShouldAllBe(prize => game.Services.Catalog.Items[prize].Kind == ItemKind.Placeable);
    }

    /// <summary>Nothing is taken from a pack without what is wanted, or when no order is open.</summary>
    [Test]
    public void NothingIsTakenForNothing()
    {
        Carry(player, "wood", 20);
        Give(player);
        player.Inventory.CountOf("wood").ShouldBe(20);

        Open("sap");
        Give(player);

        player.Inventory.CountOf("wood").ShouldBe(20);
        game.World.Order!.Given.ShouldBe(0);
        game.Messages.ShouldContain("You are carrying no sap.");
    }

    /// <summary>An order that runs out pays the ordinary price of what was brought, market and all.</summary>
    [Test]
    public void ALapsedOrderPaysForWhatCame()
    {
        game.Arrive("rowan");
        game.World.Projects.Add("market");
        Open("beams").Given = 40;
        int money = game.World.Money;
        int price = game.Services.Catalog.Items["wood"].Price;

        Morning(15);

        game.World.Order.ShouldBeNull();
        game.World.Money.ShouldBe(money + (game.World.SaleOf(price) * 40));
        game.World.Total("orders").ShouldBe(0);
        game.World.Letters.ShouldNotContain(letter => letter.Gift == "fountain");
        game.Messages.ShouldContain($"Beams for the Valley ran out of time. What was brought fetched {game.World.SaleOf(price) * 40}g.");
    }

    /// <summary>A lapsed order with nothing brought pays nothing, and the next goes up the same morning.</summary>
    [Test]
    public void TheNextFollowsALapse()
    {
        game.Arrive("rowan", "tamsin");
        OrderState old = Open("beams");
        int money = game.World.Money;

        Morning(15);

        game.World.Money.ShouldBe(money);
        game.World.Order.ShouldNotBeNull();
        game.World.Order.ShouldNotBeSameAs(old);
        game.World.Order!.LastDay.ShouldBe(21);
        game.Messages.ShouldContain("Beams for the Valley ran out of time.");
    }

    /// <summary>An order the game no longer knows is dropped without a fuss.</summary>
    [Test]
    public void AnUnknownOrderIsDropped()
    {
        Open("gone").Given = 5;
        int money = game.World.Money;

        Give(player);
        Morning(15);

        game.World.Order.ShouldBeNull();
        game.World.Money.ShouldBe(money);
    }

    /// <summary>The day cycle posts the order, once a week of sleeping has passed.</summary>
    [Test]
    public void SleepingBringsTheOrder()
    {
        game.Arrive("rowan", "tamsin");
        game.World.Day = 7;

        game.Sleep();

        game.World.Day.ShouldBe(8);
        game.World.Order.ShouldNotBeNull();
    }

    /// <summary>The open order, the totals and the kinds of fish landed come back from a save.</summary>
    [Test]
    public void TheOrderIsSaved()
    {
        Open("beams").Given = 55;
        game.World.Count("orders", 3);
        game.World.Fish.Add("tidewarden");
        player.Boots = "ember_boots";

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.World.Order.ShouldNotBeNull();
        read.World.Order!.Id.ShouldBe("beams");
        read.World.Order.Given.ShouldBe(55);
        read.World.Order.LastDay.ShouldBe(14);
        read.World.Total("orders").ShouldBe(3);
        read.World.Fish.ShouldBe(["tidewarden"]);
        read.Players[player.Id].Boots.ShouldBe("ember_boots");

        game.Services.Json.Read<GameState>("{\"World\":{\"Day\":3}}").World.Order.ShouldBeNull();
    }

    /// <summary>The eighth order filled earns the achievement.</summary>
    [Test]
    public void EightOrdersEarnTheAchievement()
    {
        game.World.Count("orders", 7);
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldNotContain("orders");

        game.World.Count("orders");
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("orders");
    }

    private void Morning(int day)
    {
        game.World.Day = day;
        game.Services.Orders.NewDay(game.Context);
    }

    // Every roll in turn, so that each order that fits comes up.
    private List<string> Posted(int day)
    {
        HashSet<string> posted = [];
        game.World.Day = day;

        foreach (int roll in Enumerable.Range(0, game.Services.Catalog.Orders.Count))
        {
            game.World.Order = null;
            game.Services.Orders.NewDay(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(roll)));

            if (game.World.Order is { } order)
            {
                posted.Add(order.Id);
            }
        }

        game.World.Order = null;
        return [.. posted];
    }

    private OrderState Open(string id)
        => game.World.Order = new OrderState { Id = id, LastDay = 14 };

    private void Carry(PlayerState who, string item, int count)
        => who.Inventory[15] = new ItemStack { Item = item, Count = count };

    private void Give(PlayerState who)
        => game.Send(who, CommandKind.GiveOrder);
}
