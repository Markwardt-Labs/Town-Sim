namespace Markwardt.TownSim;

/// <summary>Tests that how a character looks is sent when joining, kept with the character and kept current for everyone.</summary>
internal sealed class CharacterSessionTests(Node testScene) : TestClass(testScene)
{
    private readonly Appearance wanted = new() { Body = BodyType.Feminine, Skin = 8, Hair = 9, HairChoices = new("2"), HairColor = 13, HairAccent = 4, Eyes = 5, Outfit = 7, OutfitChoices = new("1"), OutfitColor = 15, OutfitColor2 = 2, OutfitColor3 = 19 };
    private TestGame game = null!;
    private TempFolder folder = null!;
    private FakeNetwork network = null!;
    private HostSession host = null!;
    private ClientSession client = null!;

    /// <summary>Hosts a game, which the host's own character joins with a look of their own.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Zed");
        game.Simulation.Leave("zed");
        folder = new TempFolder();
        network = new FakeNetwork();
        IStoryDirector director = new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(new FakePrompter(), game.Services.Director, game.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, folder.Root);
        host = new HostSession(game.Simulation, director, network.Host, game.Services.Wire, game.Services.Json, new SaveStore(game.Services.Json, folder.Data), "coop", "Ada", "ada-key", Appearances.Farmer(2));
    }

    /// <summary>Closes both.</summary>
    /// <returns>A task for the end.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        if (client is not null)
        {
            await client.DisposeAsync();
        }

        await host.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>The host's character looks as the host chose.</summary>
    [Test]
    public void TheHostIsDressedAsChosen()
        => host.State.Players["ada"].Appearance.ShouldBe(Appearances.Farmer(2));

    /// <summary>A player who joins brings their look in the greeting, and both sides see it.</summary>
    [Test]
    public void AJoinerBringsTheirLook()
    {
        Join(wanted with { Child = true });

        host.State.Players["bo"].Appearance.ShouldBe(wanted);
        client.State!.Players["bo"].Appearance.ShouldBe(wanted);
        client.State.Players["ada"].Appearance.ShouldBe(Appearances.Farmer(2));
    }

    /// <summary>A joiner who has made none is given a pleasant one that the others can see.</summary>
    [Test]
    public void AJoinerWithNoLookIsGivenOne()
    {
        Join(null);

        Appearance given = host.State.Players["bo"].Appearance;
        Appearances.Valid(given).ShouldBeTrue();
        host.State.Players["bo"].Dressed.ShouldBeTrue();
        given.ShouldNotBe(host.State.Players["ada"].Appearance);
        client.State!.Players["bo"].Appearance.ShouldBe(given);
    }

    /// <summary>A change made by a joined player reaches the host and everyone else.</summary>
    [Test]
    public void AChangeReachesEveryone()
    {
        Join(wanted);
        Appearance next = wanted with { Hair = 2, HairChoices = Choices.Usual, Beard = 0, Outfit = 1, OutfitChoices = Choices.Usual };

        client.Send(new PlayerCommand { Kind = CommandKind.Customize, Text = Attires.Dressed(next).Code });
        Pump(8);

        host.State.Players["bo"].Appearance.ShouldBe(next);
        client.State!.Players["bo"].Appearance.ShouldBe(next);
    }

    /// <summary>A joined player cannot become a child, and what is not a look is ignored.</summary>
    [Test]
    public void AJoinerCannotBeAChild()
    {
        Join(wanted);

        client.Send(new PlayerCommand { Kind = CommandKind.Customize, Text = Attires.Dressed(wanted with { Child = true, Hair = 1 }).Code });
        Pump(8);
        client.Send(new PlayerCommand { Kind = CommandKind.Customize, Text = "nonsense" });
        Pump(8);

        host.State.Players["bo"].Appearance.Child.ShouldBeFalse();
        host.State.Players["bo"].Appearance.Hair.ShouldBe(1);
        client.State!.Players["bo"].Appearance.ShouldBe(host.State.Players["bo"].Appearance);
    }

    /// <summary>A look is kept in the save, and a player who comes back to the game does not lose it.</summary>
    /// <returns>A task for the end of the session.</returns>
    [Test]
    public async Task ALookIsKeptForNextTime()
    {
        Join(wanted);
        ClientSession leaving = client;
        client = null!;
        await leaving.DisposeAsync();
        Pump(3);
        host.State.Players["bo"].Connected.ShouldBeFalse();

        GameState saved = game.Services.Json.Read<GameState>(game.Services.Json.Write(host.State));
        saved.Players["bo"].Appearance.ShouldBe(wanted);

        ISimulation resumed = game.Services.Simulations.Create(saved);
        resumed.Join("Bo", "bo-key", Appearances.Farmer(0)).Appearance.ShouldBe(wanted);
    }

    /// <summary>What another player is doing, and the tool they hold, reaches a joined player in time to be drawn.</summary>
    [Test]
    public void WhatTheHostDoesIsSeenByTheJoiner()
    {
        Join(wanted);
        PlayerState ada = host.State.Players["ada"];
        ada.Inventory[3] = new ItemStack { Item = "axe", Count = 1 };
        ada.Selected = 3;
        ada.Stowed = false;
        ada.Activity = PlayerActivity.Swinging;
        ada.ActivitySeconds = 0.8f;
        ada.Swings = 5;
        ada.Do(PlayerAct.Eating, 0.9f);
        Pump(1);

        PlayerState seen = client.State!.Players["ada"];
        seen.Held.ShouldBe("axe");
        seen.Activity.ShouldBe(PlayerActivity.Swinging);
        seen.Swings.ShouldBe(5);
        seen.Act.ShouldBe(PlayerAct.Eating);
        seen.ActivitySeconds.ShouldBeGreaterThan(0);
        new ActorStatus { Activity = seen.Activity, Held = seen.Held, Swings = seen.Swings, Act = seen.Act }.Animation.ShouldBe("axe");
    }

    /// <summary>A greeting without a name has a stranger asked to make a character, however long that takes, and finds it again after.</summary>
    /// <returns>A task for the end of the sessions.</returns>
    [Test]
    public async Task AStrangerIsAskedForACharacter()
    {
        client = new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, null, "bo-key");
        Pump(8);

        client.NeedsCharacter.ShouldBeTrue();
        client.State.ShouldBeNull();
        host.State.Players.Keys.ShouldBe(["zed", "ada"], true);
        client.Update(60);
        client.Failure.ShouldBeNull();

        client.Introduce(new Newcomer { Name = "Bo", Look = wanted });
        Pump(8);

        client.NeedsCharacter.ShouldBeFalse();
        client.PlayerId.ShouldBe("bo");
        host.State.Players["bo"].Appearance.ShouldBe(wanted);

        await client.DisposeAsync();
        Pump(3);
        client = new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, null, "bo-key");
        Pump(8);

        client.NeedsCharacter.ShouldBeFalse();
        client.PlayerId.ShouldBe("bo");
        host.State.Players.Count.ShouldBe(3);
    }

    /// <summary>A machine that comes back without a name before it was missed takes its character up again, and never the host's.</summary>
    /// <returns>A task for the end of the sessions.</returns>
    [Test]
    public async Task ComingBackUnnamedTakesUpTheSameCharacter()
    {
        Join(wanted);
        ClientSession again = new(network.Connect(), game.Services.Wire, game.Services.Movement, null, "bo-key");
        ClientSession copy = new(network.Connect(), game.Services.Wire, game.Services.Movement, null, "ada-key");

        for (int step = 0; step < 8; step++)
        {
            Pump(1);
            again.Update(0.1f);
            copy.Update(0.1f);
        }

        again.PlayerId.ShouldBe("bo");
        client.Failure.ShouldBe("You joined again from this computer.");
        copy.NeedsCharacter.ShouldBeTrue();
        await again.DisposeAsync();
        await copy.DisposeAsync();
    }

    /// <summary>Hosting a saved game again takes up the character the host last played.</summary>
    /// <returns>A task for the end of the session.</returns>
    [Test]
    public async Task HostingAgainTakesUpTheSameCharacter()
    {
        GameState saved = game.Services.Json.Read<GameState>(game.Services.Json.Write(host.State));
        saved.World.Host.ShouldBe("ada");
        ISimulation resumed = game.Services.Simulations.Create(saved);
        resumed.Join("Second", "ada-key");
        resumed.Leave("second");
        saved.World.Host = "second";

        await using HostSession again = new(resumed, new FakeDirector(), null, game.Services.Wire, game.Services.Json, new SaveStore(game.Services.Json, folder.Data), "again", null, "ada-key");

        again.PlayerId.ShouldBe("second");
        saved.Players.Count.ShouldBe(3);
    }

    private void Join(Attires? look)
    {
        client = new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", "bo-key", look);
        Pump(8);
    }

    private void Pump(int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            host.Update(0.1f);
            client?.Update(0.1f);
        }
    }
}
