namespace Markwardt.TownSim;

/// <summary>Tests that what is new reaches a joined player, and that their character stays theirs.</summary>
internal sealed class SharedTownTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private TempFolder folder = null!;
    private FakeNetwork network = null!;
    private HostSession host = null!;
    private readonly List<ClientSession> clients = [];

    /// <summary>Hosts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Simulation.Leave("ada");
        folder = new TempFolder();
        network = new FakeNetwork();
        clients.Clear();
        host = new HostSession(game.Simulation, new FakeDirector(), network.Host, game.Services.Wire, game.Services.Json,
            new SaveStore(game.Services.Json, folder.Data), "town", "Ada", "ada-key");
    }

    /// <summary>Closes every end.</summary>
    /// <returns>A task for the closing.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        foreach (ClientSession client in clients)
        {
            await client.DisposeAsync();
        }

        await host.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>A lit bomb, a ring and a ride are all seen by the other player.</summary>
    [Test]
    public void BombsRingsAndRidingReachClients()
    {
        ClientSession client = Join("bo-key");
        PlayerState bo = game.State.Players["bo"];
        game.World.Projects.Add("stable");
        game.Stand(bo, TestAt.Of("settlement", 20, 25));
        bo.Inventory[20] = new ItemStack { Item = "emerald_ring", Count = 1 };
        Pump();

        client.Send(new PlayerCommand { Kind = CommandKind.Equip, Number = 20 });
        client.Send(new PlayerCommand { Kind = CommandKind.Mount });
        game.State.Bombs.Add(new BombState { Id = 950, Map = "overworld", X = TestAt.Of("settlement", 3, 3).X, Y = TestAt.Of("settlement", 3, 3).Y, Fuse = 60, Owner = "bo" });
        Pump();

        client.State!.Players["bo"].Mounted.ShouldBeTrue();
        client.State.Players["bo"].Ring.ShouldBe("emerald_ring");
        client.State.Bombs.ShouldHaveSingleItem().Id.ShouldBe(950);

        client.Send(new PlayerCommand { Kind = CommandKind.Mount });
        game.State.Bombs.Clear();
        Pump();
        client.State.Players["bo"].Mounted.ShouldBeFalse();
        client.State.Bombs.ShouldBeEmpty();
    }

    /// <summary>A name typed on another machine does not hand over the character.</summary>
    /// <returns>A task for the closing.</returns>
    [Test]
    public async Task TheKeyKeepsACharacter()
    {
        ClientSession first = Join("bo-key");
        first.PlayerId.ShouldBe("bo");
        await first.DisposeAsync();
        clients.Remove(first);
        Pump();

        Join("stranger-key").PlayerId.ShouldBe("bo 2");
        Join("bo-key").PlayerId.ShouldBe("bo");
        game.State.Players["ada"].Key.ShouldNotBeNull();
    }

    /// <summary>A neighbor's room thrown away for a bigger one leaves no phantom waystone behind for a joined player.</summary>
    [Test]
    public void ARoomThrownAwayIsGoneForClientsToo()
    {
        game.Arrive("rowan", "marigold");
        game.World.Day += 2;
        ClientSession client = Join("bo-key");
        MapState room = game.Services.Actions.Map(game.Context, "house_rowan");
        room.Objects[room.Index(new Cell(4, 4))] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };
        game.Context.Touch(room);
        Pump();
        client.State!.Waystones().ShouldHaveSingleItem().Map.ShouldBe("house_rowan");

        game.World.HomeTier = 1;
        game.Services.Settlement.Grow(game.Context);
        Pump();

        client.State!.Maps.ShouldNotContainKey("house_rowan");
        client.State!.Waystones().ShouldHaveSingleItem().Map.ShouldBe("overworld");
    }

    private ClientSession Join(string key)
    {
        ClientSession client = new(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", key);
        clients.Add(client);
        Pump();
        return client;
    }

    private void Pump()
    {
        for (int step = 0; step < 5; step++)
        {
            host.Update(0.1f);

            foreach (ClientSession client in clients)
            {
                client.Update(0.1f);
            }
        }
    }
}
