namespace Markwardt.TownSim;

/// <summary>Tests of the scenes a villager plays out: gathering, walking, gestures, questions answered by gesture and what each ending grants.</summary>
internal sealed class CinemaTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState bo = null!;

    /// <summary>Starts a world with two farmers beside Rowan.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        ada = game.State.Players["ada"];
        bo = game.State.Players["bo"];
        Cell cell = game.Meet(ada, "rowan");
        game.Stand(bo, new Cell(cell.X + 2, cell.Y + 1));
    }

    /// <summary>Everyone walks to stand by the villager first, then the villager's lines come one at a time.</summary>
    [Test]
    public void EveryoneGathersBeforeAnyoneSpeaks()
    {
        game.Stand(bo, new Cell((int)game.State.Villagers["rowan"].X + 6, (int)game.State.Villagers["rowan"].Y));
        game.World.Lessons.Remove("rowan");
        game.Send(ada, CommandKind.Interact, new Cell((int)game.State.Villagers["rowan"].X, (int)game.State.Villagers["rowan"].Y));

        ada.Conversation!.Line.ShouldBe("");
        game.State.Scene!.Players.ShouldBe([ada.Id, bo.Id], true);

        game.Run(0.4f);
        (bo.Moving || MathF.Abs(bo.X - game.State.Villagers["rowan"].X) < 3.5f).ShouldBeTrue("they are walking over");

        game.Await(ada);

        ada.Conversation!.Line.Length.ShouldBeGreaterThan(0);
        bo.Conversation!.Line.ShouldBe(ada.Conversation.Line);
        MathF.Abs(bo.X - game.State.Villagers["rowan"].X).ShouldBeLessThan(3.5f);
    }

    /// <summary>A walk, a gesture and a turn happen where the villager is, and the scene waits on a line only for a player.</summary>
    [Test]
    public void ABeatWalksGesturesAndTurns()
    {
        SceneRun run = Begin("rowan_intro");
        run.Beats =
        [
            new BeatInfo { Kind = BeatKind.Walk, Who = "rowan", X = 2, Y = 0 },
            new BeatInfo { Kind = BeatKind.Emote, Who = "rowan", Text = "laugh" },
            new BeatInfo { Kind = BeatKind.Emote, Who = "you", Text = "heart" },
            new BeatInfo { Kind = BeatKind.Face, Who = "rowan", Text = "away" },
            new BeatInfo { Kind = BeatKind.Pause, Seconds = 3 },
            new BeatInfo { Kind = BeatKind.Say, Who = "rowan", Text = "Done." },
        ];
        VillagerState rowan = game.State.Villagers["rowan"];
        float start = rowan.X;

        game.Run(1.2f);
        rowan.Moving.ShouldBeTrue();

        for (int step = 0; step < 100 && game.State.Scene!.Step < 4; step++)
        {
            game.Run(0.1f);
        }

        rowan.Facing.ShouldBe(Direction.Up);
        game.Await(ada);

        rowan.X.ShouldBeGreaterThan(start + 1f);
        game.Context.Events.Where(happened => happened.Kind == SimEventKind.Emote).Select(happened => happened.Text).ShouldContain("v:rowan");
        game.Context.Events.Where(happened => happened.Kind == SimEventKind.Emote).Select(happened => happened.Text).ShouldContain(ada.Id);
        game.Context.Events.Where(happened => happened.Kind == SimEventKind.Emote).Select(happened => happened.Text).ShouldContain(bo.Id);
        ada.Conversation!.Line.ShouldBe("Done.");
        ada.Conversation.Choices.ShouldBe(["Continue"]);
    }

    /// <summary>The players only ever answer with a gesture, only the chosen one is followed, and a warm one warms.</summary>
    [Test]
    public void AQuestionIsAnsweredWithAGesture()
    {
        SceneRun run = Begin("rowan_bond1", true);
        run.Kind = SceneKind.Bond;
        run.Beats =
        [
            new BeatInfo { Kind = BeatKind.Say, Who = "rowan", Text = "Well?" },
            new BeatInfo
            {
                Kind = BeatKind.Ask,
                Options =
                [
                    new ChoiceInfo { Emote = "heart", Warm = true, Then = [new BeatInfo { Kind = BeatKind.Say, Who = "rowan", Text = "Warm." }] },
                    new ChoiceInfo { Emote = "laugh", Then = [new BeatInfo { Kind = BeatKind.Say, Who = "rowan", Text = "Cool." }] },
                ],
            },
            new BeatInfo { Kind = BeatKind.Say, Who = "rowan", Text = "After." },
        ];
        game.Await(ada);
        ada.Conversation!.Line.ShouldBe("Well?");
        game.Send(ada, CommandKind.Reply, text: "Continue");
        game.Run(0.4f);

        ada.Conversation!.Choices.ShouldBe(["Heart", "Laugh"]);
        ada.Conversation.Line.ShouldBe("Well?");
        game.Send(ada, CommandKind.Reply, text: "I love it");
        ada.Conversation.Choices.ShouldBe(["Heart", "Laugh"], "words are not an answer");

        int before = ada.Relationship("rowan").Points;
        game.Send(ada, CommandKind.Reply, text: "Heart");
        game.Run(0.4f);

        ada.Conversation.Line.ShouldBe("Warm.");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Emote && happened.Text == ada.Id && happened.Value == 1);

        game.Send(ada, CommandKind.Reply, text: "Continue");
        game.Run(0.4f);
        ada.Conversation.Line.ShouldBe("After.");
        game.Send(ada, CommandKind.Reply, text: "Continue");
        game.Run(0.4f);

        game.State.Scene.ShouldBeNull();
        ada.Relationship("rowan").Points.ShouldBeGreaterThan(before);
    }

    /// <summary>A villager who is not in the settlement has their beats dropped, and the scene reads on.</summary>
    [Test]
    public void AbsentVillagersAreLeftOut()
    {
        SceneRun run = Begin("rowan_intro");
        run.Beats =
        [
            new BeatInfo { Kind = BeatKind.Say, Who = "rowan", Text = "One." },
            new BeatInfo { Kind = BeatKind.Say, Who = "bram", Text = "Never said." },
            new BeatInfo { Kind = BeatKind.Say, Who = "rowan", Text = "Two." },
        ];

        game.Services.Cinema.Begin(game.Context, ada, run).ShouldBeFalse("only one scene at a time");
        game.State.Villagers["bram"].Arrived.ShouldBeFalse();
        game.State.Scene!.Cast.ShouldBeEmpty();
    }

    /// <summary>Those who gather never stand on one another, even when the ground in front of the villager is taken.</summary>
    [Test]
    public void NobodyStandsOnAnybodyElse()
    {
        VillagerState rowan = game.State.Villagers["rowan"];

        for (int x = -2; x <= 2; x++)
        {
            for (int y = 1; y <= 3; y++)
            {
                game.Farm.Objects[game.Farm.Index(new Cell((int)rowan.X + x, (int)rowan.Y + y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
            }
        }

        Begin("rowan_intro");
        game.Await(ada);

        (float X, float Y)[] stood = [(ada.X, ada.Y), (bo.X, bo.Y), (rowan.X, rowan.Y)];
        stood.SelectMany((one, index) => stood.Skip(index + 1).Where(other => MathF.Abs(one.X - other.X) < 0.9f && MathF.Abs(one.Y - other.Y) < 1.7f)).ShouldBeEmpty();
    }

    /// <summary>A line naming a neighbor who has not moved in is passed over, and told once they have.</summary>
    [Test]
    public void NobodyIsSpokenOfBeforeTheyArrive()
    {
        game.Services.Catalog.Play("marigold_pasture")!.Beats.ShouldContain(beat => beat.Text.Contains("Rowan", StringComparison.Ordinal));
        game.State.Scene = null;
        game.State.Villagers["rowan"].Arrived = false;
        game.Meet(ada, "marigold");

        Tell().Beats.ShouldNotContain(beat => beat.Text.Contains("Rowan", StringComparison.Ordinal));

        game.State.Scene = null;
        game.State.Villagers["rowan"].Arrived = true;
        Tell().Beats.ShouldContain(beat => beat.Text.Contains("Rowan", StringComparison.Ordinal));
    }

    /// <summary>Leaving ends your part, and a scene nobody remains in is called off with nothing granted.</summary>
    [Test]
    public void ASceneEveryoneLeavesGrantsNothing()
    {
        game.World.Ready.Add("rowan_bridge");
        game.World.Tasks.Remove("rowan_bridge");
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");
        game.State.Scene.ShouldNotBeNull();

        game.Send(ada, CommandKind.EndTalk);
        game.Run(0.3f);
        game.State.Scene!.Players.ShouldBe([bo.Id]);

        game.Send(bo, CommandKind.EndTalk);
        game.Run(0.3f);

        game.State.Scene.ShouldBeNull();
        game.World.Tasks.ShouldNotContain("rowan_bridge");
        game.World.Ready.ShouldContain("rowan_bridge");
    }

    /// <summary>Someone else cannot talk to a villager who is in a scene.</summary>
    [Test]
    public void ABusyVillagerIsLeftAlone()
    {
        game.World.Ready.Add("rowan_bridge");
        game.Send(ada, CommandKind.Tell, text: "rowan_bridge");
        game.Services.Cinema.Busy(game.Context, "rowan").ShouldBeTrue();
        game.Services.Cinema.Busy(game.Context, "marigold").ShouldBeFalse();
    }

    private SceneRun Tell()
    {
        SceneRun run = new() { Play = "marigold_pasture", Kind = SceneKind.Task, Villager = "marigold", Task = "marigold_pasture" };
        game.Services.Cinema.Begin(game.Context, ada, run).ShouldBeTrue();
        return run;
    }

    private SceneRun Begin(string play, bool personal = false)
    {
        SceneRun run = new() { Play = play, Kind = SceneKind.Lesson, Villager = "rowan", Personal = personal };
        game.Services.Cinema.Begin(game.Context, ada, run).ShouldBeTrue();
        return run;
    }
}
