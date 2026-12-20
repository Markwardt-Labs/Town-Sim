namespace Markwardt.TownSim;

/// <summary>Tests that villagers only speak up unasked about business outstanding with a player who comes near.</summary>
internal sealed class OutstandingTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private VillagerState pell = null!;

    /// <summary>Puts the courier beside the farmer, standing still.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(3, "Ada", "Bo");
        game.Arrive("pell");
        game.State.Enemies.Clear();
        game.World.Letters.Clear();
        pell = game.State.Villagers["pell"];
        pell.Schedule = [];
        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        Beside(game.Player);
        game.State.Players.Values.Last().Connected = false;
    }

    /// <summary>Somebody walking up to a villager with nothing between them is not spoken to.</summary>
    [Test]
    public void NothingOutstandingMeansNoBubble()
    {
        Update(120);

        pell.Bubble.ShouldBeEmpty();
        game.Services.Outstanding.Business(game.Context, pell, game.Player).ShouldBeNull();
    }

    /// <summary>Post waiting for a player has the courier call out when they come near.</summary>
    [Test]
    public void PostWaitingMakesThemCall()
    {
        game.World.Letters.Add(new Letter { Id = 1, From = "Mum", Text = "Hello", Day = 1 });

        Update(1);

        game.Services.Outstanding.Business(game.Context, pell, game.Player).ShouldBe("post");
        game.Services.Catalog.Callouts["post"].ShouldContain(pell.Bubble);
    }

    /// <summary>A call stops once the player starts talking, and once the business is dealt with.</summary>
    [Test]
    public void TheCallStopsOnceTalkedToOrDealtWith()
    {
        Letter letter = new() { Id = 1, From = "Mum", Text = "Hello", Day = 1 };
        game.World.Letters.Add(letter);
        Update(1);
        pell.Bubble.ShouldNotBeEmpty();

        game.Player.Conversation = new Conversation { Villager = "pell" };
        Update(0.2f);
        pell.Bubble.ShouldBeEmpty();

        game.Player.Conversation = null;
        Update(41);
        pell.Bubble.ShouldNotBeEmpty();

        letter.Read = true;
        Update(0.2f);
        pell.Bubble.ShouldBeEmpty();
    }

    /// <summary>A call is not repeated for a while, so that standing about does not have them shout.</summary>
    [Test]
    public void ACallRestsBeforeItIsRepeated()
    {
        game.World.Letters.Add(new Letter { Id = 1, From = "Mum", Text = "Hello", Day = 1 });
        Update(1);
        pell.Bubble.ShouldNotBeEmpty();

        Update(20);
        pell.Bubble.ShouldBeEmpty();
        Update(15);
        pell.Bubble.ShouldBeEmpty();
        Update(5);
        pell.Bubble.ShouldNotBeEmpty();
    }

    /// <summary>Nobody near means nobody called to.</summary>
    [Test]
    public void ACallNeedsSomeoneNear()
    {
        game.World.Letters.Add(new Letter { Id = 1, From = "Mum", Text = "Hello", Day = 1 });
        game.Stand(game.Player, TestAt.Of("settlement", 45, 26));

        Update(5);

        pell.Bubble.ShouldBeEmpty();
    }

    /// <summary>Of two players it is enough for one near to have something outstanding, and post for the other is not theirs.</summary>
    [Test]
    public void AnyPlayerNearWithBusinessWillDo()
    {
        PlayerState other = game.State.Players.Values.Last();
        other.Connected = true;
        game.Stand(other, TestAt.Of("settlement", 30, 26));
        game.World.Letters.Add(new Letter { Id = 1, From = "Mum", Text = "Hello", Day = 1, To = other.Id });

        game.Services.Outstanding.Business(game.Context, pell, game.Player).ShouldBeNull();
        game.Services.Outstanding.Business(game.Context, pell, other).ShouldBe("post");
        Update(1);

        pell.Bubble.ShouldNotBeEmpty();
    }

    /// <summary>A finished task is called about by whoever asked for it, and not once it is told.</summary>
    [Test]
    public void AFinishedTaskIsCalledAbout()
    {
        VillagerState asker = game.State.Villagers["rowan"];
        asker.Arrived = true;
        TaskInfo task = game.Services.Settlement.Asked(game.Context, "rowan").First();
        game.World.Ready.Add(task.Id);

        game.Services.Outstanding.Business(game.Context, asker, game.Player).ShouldBe("task");

        game.World.Ready.Remove(task.Id);
        game.Services.Outstanding.Business(game.Context, asker, game.Player).ShouldNotBe("task");
    }

    private void Beside(PlayerState player)
        => (pell.Map, pell.X, pell.Y) = (player.Map, player.X + 1.5f, player.Y);

    private void Update(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.1f)
        {
            game.Services.Villagers.Update(game.Context, 0.1f);
        }
    }
}
