namespace Markwardt.TownSim;

/// <summary>Tests that what is said in a talk or a scene is shown as speech balloons, and the panel at the foot of the screen holds only what a player can answer with.</summary>
internal sealed class SpeechScreenTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private GameScreen screen = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        game = null!;
        session = null!;
        player = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a game whose session the test controls.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.World.Cleared.Add("bridge");
        game.Arrive("marigold", "rowan");
        game.Stand(player, TestAt.Of("settlement", 55, 43));
        (game.State.Villagers["marigold"].X, game.State.Villagers["marigold"].Y) = (player.X + 1.5f, player.Y);
        (game.State.Villagers["rowan"].X, game.State.Villagers["rowan"].Y) = (player.X - 1.5f, player.Y);
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true, IsShared = true };
        screen = new GameScreen(screens, session, true) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        Tick();
        session.Sent.Clear();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A neighbor gone hungry helps with nothing, but a finished task of theirs can still be told of.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AFinishedTaskIsOfferedByAHungryNeighbor()
    {
        game.State.Villagers["rowan"].Neglect = VillagerState.UnhappyAfter;
        TaskInfo task = screens.Catalog.Tasks.First(known => known.Villager == "rowan" && known.After.Count == 0 && known.Home == 0);
        game.World.Tasks.Remove(task.Id);
        game.World.Ready.Add(task.Id);
        player.Conversation = new Conversation { Villager = "rowan", Line = "Hm.", Choices = ["Goodbye"], Ticket = 2 };
        Tick();
        await TestScene.Frames();

        screen.All<DialoguePanel>().Single().Press(task.Title);

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Tell && command.Text == task.Id);
    }

    /// <summary>A villager's line is a balloon with their name, and the panel holds the answers alone.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ALineIsABalloonAndThePanelHoldsOnlyAnswers()
    {
        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 2 };
        Tick();
        await TestScene.Frames();

        SpeechBalloon balloon = screen.All<SpeechBalloon>().Single();
        balloon.Words.ShouldBe("Seeds today?");
        balloon.Speaker.ShouldBe("Marigold");
        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        panel.All<Label>().ShouldBeEmpty();
        panel.All<TextureRect>().ShouldNotContain(picture => picture.Texture == screens.Art.Get("portrait_marigold"));
        panel.All<Button>().Where(button => button.ThemeTypeVariation != "Close").Select(button => button.Text).ShouldContain("1. Yes");
        panel.Words().ShouldNotContain("Seeds today?");
        panel.Words().ShouldNotContain("Marigold");
    }

    /// <summary>The balloon sits above the speaker, and moves on to the next speaker with the line.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBalloonIsOverWhoeverSpeaks()
    {
        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes"], Ticket = 2 };
        Tick();
        await TestScene.Frames();
        SpeechBalloon first = screen.All<SpeechBalloon>().Single();
        screen.All<WorldView>().Single().Locate("marigold", out Vector2 head, out Vector2 feet).ShouldBeTrue();
        first.Place.Box.End.Y.ShouldBeLessThanOrEqualTo(head.Y);
        first.Place.TailX.ShouldBeInRange(head.X - 8, head.X + 8);
        feet.Y.ShouldBeGreaterThan(head.Y);

        player.Conversation = new Conversation { Villager = "marigold", Speaker = "rowan", Staged = true, Line = "Well met.", Choices = ["Continue"], Ticket = 3 };
        Tick();
        await TestScene.Frames();

        SpeechBalloon second = screen.All<SpeechBalloon>().Single(known => known.Words == "Well met.");
        second.Speaker.ShouldBe("Rowan");
        second.More.ShouldBeTrue();
        screen.All<DialoguePanel>().Single().Visible.ShouldBeFalse("a line with nothing to answer has no panel, and no button");

        for (int step = 0; step < 20; step++)
        {
            Tick();
        }

        screen.All<SpeechBalloon>().Select(known => known.Words).ShouldBe(["Well met."]);
    }

    /// <summary>A scene with nobody speaking holds no balloons and no panel, and the narration of a notice is the notice at the top.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AQuietMomentOfASceneShowsNothing()
    {
        player.Conversation = new Conversation { Villager = "marigold", Staged = true, Line = "Hello.", Choices = ["Continue"], Ticket = 2 };
        Tick();
        await TestScene.Frames();
        screen.All<SpeechBalloon>().Count().ShouldBe(1);

        player.Conversation = new Conversation { Villager = "marigold", Staged = true, Ticket = 3 };

        for (int step = 0; step < 20; step++)
        {
            Tick();
        }

        screen.All<SpeechBalloon>().ShouldBeEmpty();
        screen.All<DialoguePanel>().Single().Visible.ShouldBeFalse();
    }

    /// <summary>What a player picks is said over their own head while the answer is awaited.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task WhatIsChosenIsSaidOverThePlayer()
    {
        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 2 };
        Tick();
        await TestScene.Frames();

        screen.All<DialoguePanel>().Single().Press("1. Yes");
        player.Conversation = new Conversation { Villager = "marigold", Thinking = true, Ticket = 3 };
        Tick();

        screen.All<SpeechBalloon>().Select(known => known.Words).ShouldContain("Yes");
        screen.All<SpeechBalloon>().Single(known => known.Words == "Yes").Speaker.ShouldBe(player.Name);
    }

    /// <summary>Many answers make the panel scroll instead of grow: it stays within two fifths of the screen, every answer is there, and focus brings the last into view.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ManyAnswersScroll()
    {
        screen._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        List<string> choices = [.. Enumerable.Range(1, 25).Select(number => $"Option {number}")];
        player.Conversation = new Conversation { Villager = "marigold", Line = "Which?", Choices = choices, Ticket = 2 };
        Tick();
        await TestScene.Frames(4);

        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        ScrollContainer scroll = panel.All<ScrollContainer>().Single();
        panel.Covering.ShouldBeLessThanOrEqualTo((panel.Size.Y * 0.4f) + 9);
        panel.Covering.ShouldBeGreaterThan(40);
        scroll.GetVScrollBar().Visible.ShouldBeTrue();
        scroll.FollowFocus.ShouldBeTrue();

        foreach (string choice in choices)
        {
            panel.Buttons($"{choices.IndexOf(choice) + 1}. {choice}").Count.ShouldBe(1);
        }

        Button last = panel.Buttons("25. Option 25")[0];
        last.GrabFocus();
        await TestScene.Frames(6);
        scroll.GetGlobalRect().Grow(2).Encloses(last.GetGlobalRect()).ShouldBeTrue("the focused answer is scrolled into view");
        panel.Buttons("1. Option 1")[0].GrabFocus();
        await TestScene.Frames(6);
        scroll.ScrollVertical.ShouldBe(0);
    }

    /// <summary>At the largest text the panel takes the room under the line being spoken, so that three answers show and the line stays clear.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThreeAnswersShowAtLargeText()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        player.Conversation = new Conversation { Villager = "marigold", Line = "The beans are up and the frost is gone. What brings you by this morning?", Choices = ["I only stopped by to say hello to you.", "How are the beans coming along this year?", "Is there anything I can lend a hand with?", "Goodbye."], Ticket = 2 };

        for (int frame = 0; frame < 6; frame++)
        {
            Tick();
            await TestScene.Frames(2);
        }

        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        ScrollContainer scroll = panel.All<ScrollContainer>().Single();
        int seen = panel.All<Button>().Count(button => button.IsVisibleInTree() && button.Text.Length > 0 && scroll.GetGlobalRect().Grow(1).Encloses(button.GetGlobalRect()));
        SpeechBalloon balloon = screen.All<SpeechLayer>().Single().Balloons["marigold"].Balloon;
        Rect2 line = balloon.GetGlobalRect();
        float top = panel.Size.Y - panel.Covering;
        screens.Art.Access.Apply(new Settings());

        seen.ShouldBeGreaterThanOrEqualTo(3);
        line.Position.Y.ShouldBeGreaterThanOrEqualTo(0);
        line.End.Y.ShouldBeLessThanOrEqualTo(top + 1);
    }

    /// <summary>A panel with a single answer is only as tall as it needs.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task APanelIsAsTallAsItsAnswers()
    {
        player.Conversation = new Conversation { Villager = "marigold", Staged = true, Line = "Hello.", Choices = ["Continue"], Ticket = 2 };
        Tick();
        await TestScene.Frames(4);
        Tick();

        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        panel.Covering.ShouldBeLessThan(panel.Size.Y * 0.2f);
        screen.All<SpeechLayer>().Single().Floor.ShouldBe(panel.Covering);
    }

    /// <summary>Walking up to a villager with nothing between them draws no balloon, and with a letter waiting the courier calls out until spoken to.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task OnlyOutstandingBusinessCallsOut()
    {
        game.World.Letters.Clear();
        game.Arrive("pell");
        VillagerState pell = game.State.Villagers["pell"];
        pell.Schedule = [];
        (pell.Map, pell.X, pell.Y) = (player.Map, player.X, player.Y + 1.5f);
        game.Services.Villagers.Update(game.Context, 0.1f);
        pell.Bubble.ShouldBeEmpty();

        game.World.Letters.Add(new Letter { Id = 1, From = "Mum", Text = "Hello", Day = 1 });
        game.Services.Villagers.Update(game.Context, 0.1f);
        pell.Bubble.ShouldNotBeEmpty();
        Tick();
        await TestScene.Frames();
        screen.All<ActorSprite>().ShouldNotBeEmpty();

        player.Conversation = new Conversation { Villager = "pell", Line = "Post for you.", Choices = ["Thanks"], Ticket = 2 };
        game.Services.Villagers.Update(game.Context, 0.1f);
        pell.Bubble.ShouldBeEmpty();
    }

    private void Tick()
        => screen._Process(0.05);
}
