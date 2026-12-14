namespace Markwardt.TownSim;

/// <summary>Tests that what a screen asks for is granted only to a farmer the host has shown that screen.</summary>
internal sealed class CounterTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with money to spend.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.World.Money = 100000;
    }

    /// <summary>A message out of nowhere buys, sells, upgrades and sends nothing.</summary>
    [Test]
    public void NothingIsDoneAtACounterNeverVisited()
    {
        game.Arrive("juniper", "bram", "samira", "rowan");
        game.World.Cleared.Add("dunegate");
        game.Hold(player, "wood", 5);
        player.Relationship("rowan").Points = 1000;

        foreach ((string item, int count) in game.Services.Catalog.Errands.First(errand => errand.Villager == "rowan").Needs)
        {
            game.Context.Give(player, item, count);
        }

        foreach ((string item, int count) in game.Services.Catalog.Routes[0].Needs)
        {
            game.Context.Give(player, item, count);
        }

        game.World.Letters.Clear();
        game.World.Letters.Add(new Letter { Id = 900, From = "a friend", Text = "Hello.", Gift = "bread", Day = 1 });
        game.World.Requests.Add(new RequestState { Id = 901, Villager = "juniper", Item = "wood", Count = 1, Reward = 50, Text = "Wood, please." });
        string before = game.Services.Json.Fingerprint(game.State);

        Ask(CommandKind.Buy, target: "juniper", text: game.Services.Catalog.Villager("juniper")!.Stock[0].Item);
        Ask(CommandKind.Buy, target: "caravan", text: game.Services.Catalog.Caravan[0].Item);
        Ask(CommandKind.Sell, number: 11, other: 1);
        Ask(CommandKind.Upgrade, number: 0);
        Ask(CommandKind.Errand, text: "rowan");
        Ask(CommandKind.Expedition, text: game.Services.Catalog.Routes[0].Id);
        Ask(CommandKind.Fulfill, number: 901);
        Ask(CommandKind.TakeDown, number: 901);
        Ask(CommandKind.ReadMail);
        Ask(CommandKind.Supper);

        game.Services.Json.Fingerprint(game.State).ShouldBe(before);
    }

    /// <summary>Talking with a shopkeeper is enough, after the talk has ended and wherever they have wandered off to.</summary>
    [Test]
    public void ATalkOpensThatShopOnly()
    {
        game.Arrive("juniper", "hazel");
        Cell cell = game.Meet(player, "juniper");
        Ask(CommandKind.Interact, cell);
        player.Conversation.ShouldNotBeNull();
        Ask(CommandKind.EndTalk);
        Ask(CommandKind.Menu, number: 1);
        game.State.Villagers["juniper"].X += 20;
        ShopItem offer = game.Services.Catalog.Villager("juniper")!.Stock[0];
        int held = player.Inventory.CountOf(offer.Item);

        Ask(CommandKind.Buy, target: "juniper", text: offer.Item);
        Ask(CommandKind.BuyAnimal, text: "chicken");

        player.Inventory.CountOf(offer.Item).ShouldBe(held + offer.Count);
        game.State.Animals.ShouldBeEmpty();
    }

    /// <summary>Closing the menu, falling, leaving the map, leaving the game and a new day each end the visit.</summary>
    [Test]
    public void AVisitEnds()
    {
        game.Arrive("juniper");

        Refused(() => Ask(CommandKind.Menu, number: 0));
        Refused(() => game.Services.Actions.Travel(game.Context, player, "forest", null));
        Refused(() =>
        {
            player.Activity = PlayerActivity.Downed;
            player.ActivitySeconds = 0.1f;
            game.Run(0.3f);
        });
        Refused(() =>
        {
            game.Simulation.Leave(player.Id);
            game.Simulation.Resume(player.Id);
        });
        Refused(game.Sleep);
    }

    /// <summary>The counter, the merchant's cart, the board and the mailbox each open what they are.</summary>
    [Test]
    public void CartsBoardsAndMailboxesStillServe()
    {
        game.World.Wares.Add(new ShopItem { Item = "bread", Price = 10 });
        game.Context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "merchant" });
        int bread = player.Inventory.CountOf("bread");

        Ask(CommandKind.Buy, target: "merchant", text: "bread");

        player.Inventory.CountOf("bread").ShouldBe(bread + 1);

        MapState farm = game.Farm;
        (int index, MapObject _) = farm.Objects.First(pair => pair.Value.Kind == ObjectKind.Board);
        Cell board = farm.CellAt(index);
        game.Stand(player, new Cell(board.X, board.Y + 1));
        game.World.Requests.Add(new RequestState { Id = 901, Villager = "juniper", Item = "wood", Count = 1, Reward = 50, Text = "Wood, please." });
        Ask(CommandKind.Interact, board);

        Ask(CommandKind.TakeDown, number: 901);

        game.World.Requests.ShouldNotContain(request => request.Id == 901);
    }

    // Sent as it comes off the network, with nothing taken to be open.
    private void Ask(CommandKind kind, Cell cell = default, int number = 0, int other = 0, string text = "", string target = "")
        => game.Simulation.Apply(player.Id, new PlayerCommand { Kind = kind, X = cell.X, Y = cell.Y, Number = number, Other = other, Text = text, Target = target });

    private void Refused(Action ends)
    {
        ShopItem offer = game.Services.Catalog.Villager("juniper")!.Stock[0];
        game.Context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "juniper" });
        ends();
        int money = game.World.Money;

        Ask(CommandKind.Buy, target: "juniper", text: offer.Item);

        game.World.Money.ShouldBe(money);
    }
}
