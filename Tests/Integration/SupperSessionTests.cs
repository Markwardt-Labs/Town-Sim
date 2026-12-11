namespace Markwardt.TownSim;

/// <summary>Tests that a joined player opens and serves a supper through the host and sees all of it.</summary>
internal sealed class SupperSessionTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private TempFolder folder = null!;
    private HostSession host = null!;
    private ClientSession client = null!;

    /// <summary>Hosts a game with a tavern in the evening and joins it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive("rowan", "juniper");
        game.World.Projects.Add("tavern");
        game.State.Minutes = 1030;
        game.State.Supper.MenuDay = game.World.Day;
        game.State.Supper.Menu = ["salad"];
        game.Simulation.Leave("ada");
        folder = new TempFolder();
        FakeNetwork network = new();
        IStoryDirector director = new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(new FakePrompter(), game.Services.Director, game.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, folder.Root);
        host = new HostSession(game.Simulation, director, network.Host, game.Services.Wire, game.Services.Json, new SaveStore(game.Services.Json, folder.Data), "coop", "Ada", "ada-key");
        client = new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", "bo-key");
        Pump(4);
    }

    /// <summary>Closes both.</summary>
    [Cleanup]
    public async Task Cleanup()
    {
        await client.DisposeAsync();
        await host.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>A joined player rings for supper, sees the diner's order and is paid for carrying it over.</summary>
    [Test]
    public void TheClientServesADiner()
    {
        PlayerState bo = host.State.Players["bo"];
        MapState room = host.State.Maps["tavern_room"];
        game.Stand(bo, new Cell(9, 11), "tavern_room");
        bo.Inventory.Add(game.Services.Catalog.Items["salad"]);
        Pump(4);

        client.Send(new PlayerCommand { Kind = CommandKind.Supper });

        for (int step = 0; step < 60 && host.State.Supper.Diners.Count == 0; step++)
        {
            Pump(1);
        }

        Pump(2);
        client.State!.Supper.Running.ShouldBeTrue();
        client.State.Supper.Menu.ShouldBe(["salad"]);
        DinerState diner = client.State.Supper.Diners.ShouldHaveSingleItem();
        diner.Dish.ShouldBe("salad");
        diner.Patience.ShouldBeGreaterThan(0);
        client.State.Maps["tavern_room"].Places.ShouldContainKey("seat_" + diner.Seat);

        Cell seat = room.Places["seat_" + diner.Seat];
        game.Stand(bo, new Cell(seat.X, seat.Y + 1), "tavern_room");
        Pump(4);
        int money = host.State.World.Money;
        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = seat.X, Y = seat.Y });
        Pump(4);

        host.State.World.Money.ShouldBeGreaterThan(money);
        client.State.World.Money.ShouldBe(host.State.World.Money);
        client.State.Supper.Served.ShouldBe(1);
        client.State.Supper.Streak.ShouldBe(1);
        client.State.Players["bo"].Inventory.CountOf("salad").ShouldBe(0);
    }

    private void Pump(int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            host.Update(0.1f);
            client.Update(0.1f);
        }
    }
}
