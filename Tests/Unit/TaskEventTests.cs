namespace Markwardt.TownSim;

/// <summary>Tests of what happens once a task is complete: the villager is talked to and tells of it in an event, and the box where their supplies are left.</summary>
internal sealed class TaskEventTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState bo = null!;

    private ICatalog Catalog
        => game.Services.Catalog;

    /// <summary>Starts a world of two players with Rowan's bridge ready to be told of.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        ada = game.Player;
        bo = game.State.Players.Values.Last();
        game.Meet(ada, "rowan");
        game.Stand(bo, new Cell((int)ada.X, (int)ada.Y + 1));
        game.World.Tasks.Remove("rowan_bridge");
        game.World.Ready.Add("rowan_bridge");
    }

    /// <summary>Nothing is told of a task that is not complete, and nothing is changed by completing it.</summary>
    [Test]
    public void ATaskNotCompleteIsNotToldOf()
    {
        game.World.Ready.Clear();
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");
        game.State.Scene.ShouldBeNull();
        game.World.Tasks.ShouldNotContain("rowan_bridge");
    }

    /// <summary>The event waits for every player who is not resting in bed, and says so.</summary>
    [Test]
    public void TheEventWaitsForEveryoneButThoseResting()
    {
        game.Stand(bo, new Cell(10, 10));
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");
        game.State.Scene.ShouldBeNull();
        game.Messages.ShouldContain(text => text.Contains("waits for everyone", StringComparison.Ordinal));
        game.World.Ready.ShouldContain("rowan_bridge");

        bo.Activity = PlayerActivity.Sleeping;
        bo.Resting = true;
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");
        game.State.Scene.ShouldNotBeNull();
        bo.Conversation.ShouldBeNull();
    }

    /// <summary>Everyone present is shown the same lines, any of them moves it on, and after the last the task is done and what it opens is open.</summary>
    [Test]
    public void TheEventIsToldToEveryoneAndThenTheTaskIsDone()
    {
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");
        game.State.Scene.ShouldNotBeNull();
        ada.Conversation!.Staged.ShouldBeTrue();
        bo.Conversation!.Staged.ShouldBeTrue();

        while (ada.Conversation is { Choices.Count: 0 })
        {
            game.Run(0.2f);
        }

        bo.Conversation.Line.ShouldBe(ada.Conversation.Line);
        ada.Conversation.Choices.ShouldBe(["Continue"]);
        game.World.Tasks.ShouldNotContain("rowan_bridge");

        game.Send(bo, CommandKind.Reply, text: "Continue");
        game.Watch(ada);

        game.State.Scene.ShouldBeNull();
        ada.Conversation.ShouldBeNull();
        bo.Conversation.ShouldBeNull();
        game.World.Ready.ShouldNotContain("rowan_bridge");
        game.World.Tasks.ShouldContain("rowan_bridge");
    }

    /// <summary>Everyone in a scene walks to stand by the villager first.</summary>
    [Test]
    public void EveryoneGathersByTheVillager()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        (float x, float y) = (rowan.X, rowan.Y);
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");

        game.Run(3f);

        MathF.Abs(ada.X - x).ShouldBeLessThan(3f);
        MathF.Abs(bo.X - x).ShouldBeLessThan(3f);
    }

    /// <summary>An event nobody is left in is dropped, and the task stays complete to be told of again.</summary>
    [Test]
    public void AnEventEveryoneLeavesIsDropped()
    {
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");
        game.Send(ada, CommandKind.EndTalk);
        game.Send(bo, CommandKind.EndTalk);
        game.Run(0.2f);
        game.State.Scene.ShouldBeNull();
        game.World.Ready.ShouldContain("rowan_bridge");
        game.World.Tasks.ShouldNotContain("rowan_bridge");
    }

    /// <summary>Every task names what it unlocks, every villager has small talk, and every neighbor who can be recruited introduces themselves.</summary>
    [Test]
    public void EveryTaskUnlocksSomethingAndEveryVillagerHasWords()
    {
        foreach (TaskInfo task in Catalog.Tasks)
        {
            game.Services.Settlement.Unlocks(game.Context, task).ShouldNotBeEmpty(task.Id);
        }

        foreach (VillagerInfo info in Catalog.Villagers)
        {
            Catalog.Chats.ShouldContain(chat => chat.Villager == info.Id && chat.Opening.Length > 0 && chat.Closing.Length > 0, info.Id);
        }

        Catalog.Recruits.ShouldAllBe(recruit => recruit.Intro.Length > 0);
    }

    /// <summary>A neighbor who moves in gets a supply box near their door, and using it asks to fill it.</summary>
    [Test]
    public void AMovedInNeighborGetsASupplyBox()
    {
        game.Services.Settlement.Welcome(game.Context, "odile").ShouldBeTrue();
        KeyValuePair<int, MapObject> box = game.Farm.Objects.Single(pair => pair.Value is { Kind: ObjectKind.Supplies, Text: "odile" });
        box.Value.Item.ShouldBe("supply_box");

        Cell spot = game.Farm.CellAt(box.Key);
        game.Stand(ada, new Cell(spot.X, spot.Y + 1));
        game.Context.Events.Clear();
        game.Send(ada, CommandKind.Interact, spot);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenSupplies && happened.Text == "odile");
    }
}
