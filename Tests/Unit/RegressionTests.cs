namespace Markwardt.TownSim;

/// <summary>Tests that hold fixed faults fixed.</summary>
internal sealed class RegressionTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState bo = null!;

    /// <summary>Starts a world with two players.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        ada = game.State.Players["ada"];
        bo = game.State.Players["bo"];
    }

    /// <summary>A shut door is tried once for each push, not every step it is held.</summary>
    [Test]
    public void AShutDoorIsTriedOncePerPush()
    {
        game.World.Count("wood", 20);
        game.Services.Settlement.Welcome(game.Context, "rowan").ShouldBeTrue();
        game.State.Villagers["rowan"].X = 5;
        Cell door = game.Services.Generator.DoorOf("rowan");
        game.Stand(ada, new Cell(door.X, door.Y + 1));
        ada.Y = door.Y + 1.35f;
        game.State.Phase = DayPhase.Evening;
        game.Context.Events.Clear();

        game.Walk(ada, 0, -1);
        Told(2).ShouldBe(1);
        game.State.AreaOf(ada).ShouldBe("settlement");

        game.Walk(ada, 0, -1);
        Told(1).ShouldBe(1);

        // What was said is sent off after every step, as a host does, so a door tried at every step would be told at every step.
        int Told(float seconds)
        {
            int told = 0;

            for (float left = seconds; left > 0.001f; left -= 0.1f)
            {
                game.Context.Events.Clear();
                game.Run(0.1f);
                told += game.Messages.Count(message => message == "Rowan's door is shut for the night.");
            }

            return told;
        }
    }

    /// <summary>With everyone down, all wake in the same moment rather than one by one.</summary>
    [Test]
    public void EveryoneDownedWakesTogether()
    {
        ada.Activity = bo.Activity = PlayerActivity.Downed;
        ada.ActivitySeconds = bo.ActivitySeconds = 25;

        game.Run(0.1f);

        ada.Activity.ShouldBe(PlayerActivity.Idle);
        bo.Activity.ShouldBe(PlayerActivity.Idle);
        ada.Map.ShouldBe("home");
        bo.Map.ShouldBe("home");
    }

    /// <summary>A friend already asleep counts as ready, so the last one up ending the evening ends the day, and everyone wakes rested.</summary>
    [Test]
    public void AFriendAsleepCountsAsReadyForBed()
    {
        game.Stand(bo, new Cell(2, 3), "home");
        game.Send(bo, CommandKind.Interact, new Cell(2, 2));
        game.Send(bo, CommandKind.Sleep);
        bo.Activity.ShouldBe(PlayerActivity.Sleeping);
        game.State.Phase = DayPhase.Evening;
        ada.Health = 10;

        game.Run(0.2f);
        game.World.Day.ShouldBe(1);

        game.Stand(ada, new Cell(3, 3), "home");
        game.Send(ada, CommandKind.Interact, new Cell(2, 2));
        game.Send(ada, CommandKind.Sleep);
        game.Run(0.2f);

        game.World.Day.ShouldBe(2);
        ada.Health.ShouldBe(ada.MaxHealth);
        ada.Fullness.ShouldBe(ada.MaxFullness - 100);
        bo.Fullness.ShouldBe(bo.MaxFullness - 100);
    }

    /// <summary>What lies outside the mines is still there in the morning, the newest sixty of it.</summary>
    [Test]
    public void DropsOutsideTheMinesSurviveTheNight()
    {
        game.Services.Actions.Map(game.Context, "mine1");

        Cell wood = game.At("forest", 5, 5);

        for (int number = 0; number < 70; number++)
        {
            game.Context.Drop("wood", 1, game.Farm.Id, wood.X, wood.Y);
        }

        game.Context.Drop("stone", 1, "mine1", 5, 5);
        int newest = game.State.Drops[^1].Id;

        game.Sleep();

        game.State.Drops.Count.ShouldBe(60);
        game.State.Drops.Count(drop => game.State.AreaOf(drop) == "forest").ShouldBe(59);
        game.State.Drops[^1].Id.ShouldBe(newest);
        game.State.AreaOf(game.State.Drops[^1]).ShouldBe("settlement", "what lay in the mine is carried out");
    }

    /// <summary>Only three answers a day move a friendship, however often a talk is begun anew.</summary>
    [Test]
    public void ChatFriendshipIsLimitedByDay()
    {
        game.Meet(ada, "rowan");

        for (int talk = 0; talk < 5; talk++)
        {
            game.Context.Talks.Clear();
            game.Services.Social.Talk(game.Context, ada, "rowan");
            game.Services.Social.Deliver(game.Context, game.Context.Talks[^1], new DialogueReply { Line = "Hi.", Affinity = 10, Choices = ["More."] });
            game.Services.Social.Reply(game.Context, ada, "More.");
            game.Services.Social.Deliver(game.Context, game.Context.Talks[^1], new DialogueReply { Line = "Well.", Affinity = 10 });
        }

        ada.Relationship("rowan").Points.ShouldBe(50);

        ada.Conversation = null;
        game.Sleep();
        game.Services.Social.Talk(game.Context, ada, "rowan");
        game.Services.Social.Reply(game.Context, ada, "ignored while thinking");
        game.Services.Social.Deliver(game.Context, game.Context.Talks[^1], new DialogueReply { Line = "Hi.", Choices = ["More."] });
        game.Services.Social.Reply(game.Context, ada, "More.");
        game.Services.Social.Deliver(game.Context, game.Context.Talks[^1], new DialogueReply { Line = "Well.", Affinity = 10 });

        ada.Relationship("rowan").Points.ShouldBe(80);
    }

    /// <summary>Building over a fruit tree replants it instead of destroying it.</summary>
    [Test]
    public void BuildingReplantsFruitTrees()
    {
        MapState farm = game.State.MapOf("settlement")!;
        Cell door = game.Services.Generator.DoorOf("rowan");
        farm.Objects[farm.Index(door)] = new MapObject { Kind = ObjectKind.FruitTree, Item = "apple", Health = 6, Age = 9 };
        game.World.Count("wood", 20);

        game.Services.Settlement.Welcome(game.Context, "rowan").ShouldBeTrue();

        (int index, MapObject tree) = farm.Objects.Single(pair => pair.Value.Kind == ObjectKind.FruitTree);
        tree.Age.ShouldBe(9);
        farm.BuildingAt(farm.CellAt(index)).ShouldBeNull();
        farm.GroundAt(farm.CellAt(index)).ShouldBeOneOf(Ground.Grass, Ground.Dirt);
    }

    /// <summary>The derby still has a winner when everyone turns in before it closes.</summary>
    [Test]
    public void AnEarlyNightStillJudgesTheDerby()
    {
        game.World.Day = 42;
        game.World.Festival = "Fishing Derby";
        game.World.Derby["bo"] = 2;
        int money = game.World.Money;

        game.Services.Days.Advance(game.Context);

        game.World.Money.ShouldBe(money + 600);
        bo.Inventory.CountOf("bait").ShouldBe(10);
    }

    /// <summary>A door is walked into also when each step is long, as on a slow machine.</summary>
    [Test]
    public void ADoorIsEnteredWithLongSteps()
    {
        Cell door = game.Services.Generator.DoorOf("player");
        game.Stand(ada, new Cell(door.X, door.Y + 1));
        ada.Y = door.Y + 2.0f;

        game.Walk(ada, 0, -1);
        game.Run(1);

        ada.Map.ShouldBe("home");
    }
}
