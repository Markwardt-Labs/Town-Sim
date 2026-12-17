namespace Markwardt.TownSim;

/// <summary>Tests of sessions against a stand-in connection and storyteller and a mocked store, and of starting games.</summary>
internal sealed class SessionEdgeTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>The host saves when the day ends and when it closes, and closes its storyteller.</summary>
    [Test]
    public async Task TheHostSavesAtDayEndAndOnClosing()
    {
        TestGame game = new();
        game.Simulation.Leave("ada");
        FakeDirector director = new();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        HostSession host = new(game.Simulation, director, null, services.Wire, services.Json, saves.Object, "alone", "Ada", "ada-key");

        host.Update(0.1f);
        host.Status.ShouldStartWith("Playing alone.");
        director.Updates.ShouldBe([0.1f]);
        saves.Assert(store => store.Save("alone", game.State), Invoked.Never);

        game.State.Phase = DayPhase.Evening;
        game.State.Players.Values.Single().Activity = PlayerActivity.Sleeping;
        host.Update(0.1f);
        saves.Assert(store => store.Save("alone", game.State), Invoked.Once);

        await host.DisposeAsync();
        saves.Assert(store => store.Save("alone", game.State), Invoked.Exactly(2));
        director.Disposed.ShouldBeTrue();
    }

    /// <summary>A client gives up on a host that never answers, and says when it could not reach one.</summary>
    [Test]
    public async Task AClientGivesUpOnASilentHost()
    {
        FakeTransport silent = new();
        ClientSession client = new(silent, services.Wire, services.Movement, "Bo", "bo-key");
        client.Update(10).ShouldBeEmpty();
        client.Failure.ShouldBeNull();
        client.Status.ShouldBe("Connecting to the host...");
        client.Update(6);
        client.Failure.ShouldBe("The host did not answer.");
        client.State.ShouldBeNull();
        client.PlayerId.ShouldBeEmpty();
        await client.DisposeAsync();
        silent.Closed.ShouldBeTrue();

        FakeTransport lost = new();
        lost.Pending.Add(new TransportEvent(TransportEventKind.Disconnected, 1, []));
        ClientSession refused = new(lost, services.Wire, services.Movement, "Bo", "bo-key");
        refused.Update(0.1f);
        refused.Failure.ShouldBe("Could not reach the host.");

        FakeTransport rejecting = new();
        rejecting.Pending.Add(new TransportEvent(TransportEventKind.Data, 1, services.Wire.Pack(new NetMessage { Rejected = "no" })));
        rejecting.Pending.Add(new TransportEvent(TransportEventKind.Data, 1, services.Wire.Pack(new NetMessage { World = new WorldFacts() })));
        ClientSession turnedAway = new(rejecting, services.Wire, services.Movement, "Bo", "bo-key");
        turnedAway.Update(0.1f);
        turnedAway.Failure.ShouldBe("no");
    }

    /// <summary>A game is hosted new or saved, open or closed, and the reason is given when it cannot be.</summary>
    [Test]
    public void TheLauncherHosts()
    {
        using TempFolder folder = new();
        Mock<ISimulation.IFactory> simulations = new Mock<ISimulation.IFactory>();
        Mock<IStoryDirector.IFactory> directors = new Mock<IStoryDirector.IFactory>();
        Mock<ITransport.IFactory> transports = new Mock<ITransport.IFactory>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        FakeDirector director = new();
        GameState state = services.Simulations.NewWorld(1);
        TestGame game = new();
        Settings open = new();
        directors.Setup(factory => factory.Create(open.Ai, Path.Combine(folder.Root, "ai", "name"))).Returns(director);
        simulations.Setup(factory => factory.NewWorld(The<int>.IsAnyValue)).Returns(state);
        simulations.Setup(factory => factory.Create(state)).Returns(game.Simulation);
        saves.Setup(store => store.List()).Returns(["fernhollow", "Fernhollow 2"]);
        GameLauncher launcher = new(simulations.Object, directors.Object, transports.Object, services.Wire, services.Json, saves.Object, services.Movement, folder.Data);

        launcher.Port.ShouldBe(24680);
        launcher.FreshName().ShouldBe("Fernhollow 3");
        launcher.Host("missing", false, open, null).Problem.ShouldBe("The save 'missing' could not be read.");

        (IGameSession? alone, _) = launcher.Host("name", true, open, null);
        alone.ShouldBeOfType<HostSession>().Status.ShouldStartWith("Playing alone");
        alone.IsShared.ShouldBeFalse();
        transports.Assert(factory => factory.Host(The<int>.IsAnyValue), Invoked.Never);

        alone.Share(24680, "").ShouldBe("Port 24680 is in use.");
        alone.IsShared.ShouldBeFalse();

        transports.Setup(factory => factory.Host(24680)).Returns(new FakeTransport());
        saves.Setup(store => store.Load("name")).Returns(state);
        (IGameSession? shared, string problem) = launcher.Host("name", false, open, null);
        problem.ShouldBeEmpty();
        shared.ShouldBeOfType<HostSession>().IsShared.ShouldBeFalse();
        shared.Share(24680, "").ShouldBeNull();
        shared.IsShared.ShouldBeTrue();
        shared.ShouldBeOfType<HostSession>().Status.ShouldStartWith("Hosting, 0 joined.");
        shared.Unshare();
        shared.IsShared.ShouldBeFalse();
    }

    /// <summary>A campaign knows whose character it holds; one from another machine needs a character made, and one from before claims hands over its first.</summary>
    [Test]
    public void TheLauncherKnowsWhoseCharacterIsSaved()
    {
        using TempFolder folder = new();
        SaveStore store = new(services.Json, folder.Data);
        GameLauncher launcher = new(services.Simulations, new Mock<IStoryDirector.IFactory>().Object, new Mock<ITransport.IFactory>().Object, services.Wire, services.Json, store, services.Movement, folder.Data);
        Settings mine = new() { Key = "mine" };
        TestGame game = new();
        store.Save("unclaimed", game.State);
        game.State.Players.Clear();
        game.Simulation.Join("Bo", "mine");
        store.Save("claimed", game.State);

        launcher.Knows("unclaimed", mine).ShouldBeTrue();
        launcher.Knows("claimed", mine).ShouldBeTrue();
        launcher.Knows("claimed", new Settings { Key = "theirs" }).ShouldBeFalse();
        launcher.Knows("missing", mine).ShouldBeTrue("hosting it says what is wrong");
    }

    /// <summary>An address may carry a port; nonsense is refused.</summary>
    [Test]
    public async Task TheLauncherJoins()
    {
        Mock<ITransport.IFactory> transports = new Mock<ITransport.IFactory>();
        transports.Setup(factory => factory.Join("host", 24680)).Returns(new FakeTransport());
        transports.Setup(factory => factory.Join("host", 99)).Returns(new FakeTransport());
        transports.Setup(factory => factory.Join("::1", 24680)).Returns(new FakeTransport());
        transports.Setup(factory => factory.Join("fe80::2", 7)).Returns(new FakeTransport());
        GameLauncher launcher = new(services.Simulations, new Mock<IStoryDirector.IFactory>().Object, transports.Object, services.Wire, services.Json, new Mock<ISaveStore>().Object, services.Movement, new DataFolder { Root = "unused" });

        foreach (string address in (string[])["", "  ", "host:port", "a:1:2", ":5", "host:0", "host:70000", "[::1]:"])
        {
            (IGameSession? none, string why) = launcher.Join(address, "", new Settings(), null);
            none.ShouldBeNull(address);
            why.ShouldBe("Enter an address such as 192.168.1.20");
        }

        launcher.Join("elsewhere", "", new Settings(), null).Problem.ShouldBe("That address cannot be reached.");

        foreach (string address in (string[])[" host ", "host:99", "::1", "[::1]", "[fe80::2]:7"])
        {
            (IGameSession? session, string problem) = launcher.Join(address, "", new Settings(), null);
            problem.ShouldBeEmpty();
            await session.ShouldBeOfType<ClientSession>().DisposeAsync();
        }
    }
}
