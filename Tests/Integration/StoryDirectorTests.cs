namespace Markwardt.TownSim;

/// <summary>Tests of the AI directing and voicing the world through a fake AI.</summary>
internal sealed class StoryDirectorTests(Node testScene) : TestClass(testScene)
{
    private readonly string talkReply = """{"line":"Well met.","choices":["Hello","Bye"],"mood":"merry","affinity":5,"memory":"They said hello."}""";

    private TestGame game = null!;
    private PlayerState player = null!;
    private FakePrompter prompter = null!;
    private TempFolder folder = null!;
    private StoryDirector director = null!;
    private Func<FakePrompt, string> answer = null!;

    /// <summary>Makes a director over a fake AI.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        folder = new TempFolder();
        answer = prompt => prompt.Schema is null ? "Done." : talkReply;
        prompter = new FakePrompter { OnCreate = session => session.ReplyWith(prompt => [new PromptMessageEvent { Text = answer(prompt) }]) };
        director = Make(new AiSettings());
    }

    /// <summary>Closes the director.</summary>
    [Cleanup]
    public async Task Cleanup()
    {
        await director.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>A new day is planned once by a Claude session in the game's own folder.</summary>
    [Test]
    public async Task ANewDayIsPlannedOnce()
    {
        await Planned();

        FakePromptSession session = prompter.Sessions.ShouldHaveSingleItem();
        session.Prompts.ShouldHaveSingleItem().Text.ShouldContain("A new day begins");
        session.Configuration.Capability.ShouldBe(PromptCapability.Balanced);
        session.Configuration.Instructions.ShouldNotBeNull().ShouldContain("director");
        prompter.Created[0].ShouldBeOfType<ClaudeSetup>().WorkspacePath.ShouldBe(Path.Combine(folder.Root, "director"));
        game.World.DirectorSessionId.ShouldBe(session.Id);
        game.World.PlannedDay.ShouldBe(1);

        director.Update(game.Simulation, 0);
        session.Prompts.Count.ShouldBe(1);
    }

    /// <summary>Every tool the director has changes the world through the same rules.</summary>
    [Test]
    public async Task ThePlanningSessionActsThroughItsTools()
    {
        game.Arrive("rowan", "marigold");
        await Planned();
        game.World.Day = 2;
        game.NewsDay();
        IList<PromptTool> tools = prompter.Sessions[0].Transient.Tools;

        (await Call(tools, "get_world", new { })).ShouldContain("Fernhollow");
        (await Call(tools, "set_schedule", new { villager = "rowan", entries = (object[])[new { phase = "Morning", place = "pond", activity = "fishing" }, new { phase = "noon", place = "plaza", activity = "x" }] })).ShouldBe("Planned 1 entries.");
        (await Call(tools, "set_schedule", new { villager = "rowan", entries = new object?[] { null } })).ShouldStartWith("No entry was valid.");
        (await Call(tools, "say", new { villager = "rowan", text = "Fine day." })).ShouldBe("Said.");
        (await Call(tools, "send_letter", new { from = "Rowan", text = "For you.", gift = "bread" })).ShouldBe("Sent.");
        // The new day puts up requests by chance, which would leave no room for the director's.
        game.World.Requests.Clear();
        (await Call(tools, "post_request", new { villager = "rowan", item = "wood", count = 4, text = "Wood please." })).ShouldBe("Posted.");
        game.World.Cleared.Add("log");
        (await Call(tools, "start_encounter", new { kind = "forage", map = "forest", count = 2, text = "Look!" })).ShouldBe("It happened.");
        (await Call(tools, "start_festival", new { name = "Fair", invitation = "Come!" })).ShouldStartWith("Declared.");
        (await Call(tools, "set_forecast", new { weather = "rain" })).ShouldBe("Tomorrow will be Rain.");
        (await Call(tools, "set_forecast", new { weather = "frogs" })).ShouldBe("Unknown weather.");
        (await Call(tools, "set_forecast", new { weather = "42" })).ShouldBe("Unknown weather.");
        (await Call(tools, "welcome_villager", new { villager = "finn" })).ShouldStartWith("Only a villager the players have recruited");
        (await Call(tools, "announce", new { text = "Hear ye." })).ShouldBe("Announced.");
        (await Call(tools, "remember", new { text = "A thread to follow." })).ShouldBe("Noted.");

        game.State.Villagers["rowan"].Schedule.ShouldContain(entry => entry.Phase == DayPhase.Morning && entry.Place == "pond");
        game.State.Villagers["rowan"].Bubble.ShouldBe("Fine day.");
        game.World.Forecast.ShouldBe(Weather.Rain);
        game.World.Requests.ShouldHaveSingleItem().Item.ShouldBe("wood");
        game.World.Festival.ShouldBe("Fair");
    }

    /// <summary>A villager is voiced by a fast session of their own, with a structured answer.</summary>
    [Test]
    public async Task AVillagerIsVoicedByTheAi()
    {
        await Planned();
        TalkTo("rowan");
        player.Conversation!.Thinking.ShouldBeTrue();

        await Until(() => !player.Conversation!.Thinking);

        player.Conversation!.Line.ShouldBe("Well met.");
        player.Conversation.Choices.ShouldBe(["Hello", "Bye"]);
        game.State.Villagers["rowan"].Mood.ShouldBe("merry");
        game.State.Villagers["rowan"].Memories.ShouldHaveSingleItem().ShouldContain("They said hello.");
        FakePromptSession voice = prompter.Sessions[1];
        voice.Configuration.Capability.ShouldBe(PromptCapability.Fast);
        voice.Configuration.Instructions.ShouldNotBeNull().ShouldContain("You are Rowan");
        voice.Prompts.ShouldHaveSingleItem().Schema.ShouldNotBeNull();
        voice.Prompts[0].Text.ShouldContain("Ada");
        game.State.Villagers["rowan"].SessionId.ShouldBe(voice.Id);

        // The same session carries the talk on.
        game.Send(player, CommandKind.Reply, text: "Hello");
        await Until(() => !player.Conversation!.Thinking);
        prompter.Sessions.Count.ShouldBe(2);
        prompter.Sessions[1].Prompts.Count.ShouldBe(2);
    }

    /// <summary>Only three voices stay open, and a closed one is loaded again where it left off.</summary>
    [Test]
    public async Task OnlyAFewVoicesStayOpen()
    {
        await Planned();
        game.Arrive("rowan", "marigold", "bram", "sable");

        foreach (string villager in (string[])["rowan", "marigold", "bram", "sable"])
        {
            TalkTo(villager);
            await Until(() => !player.Conversation!.Thinking);
        }

        prompter.Sessions.Skip(1).Count(session => session.IsDisposed).ShouldBe(1);
        string rowan = game.State.Villagers["rowan"].SessionId!;

        TalkTo("rowan");
        await Until(() => !player.Conversation!.Thinking);

        game.State.Villagers["rowan"].SessionId.ShouldBe(rowan);
        prompter.Created.Count.ShouldBe(5);
        prompter.Sessions.Skip(1).Count(session => session.IsDisposed).ShouldBe(1);
    }

    /// <summary>A stored conversation that is gone is replaced by a new one.</summary>
    [Test]
    public async Task ALostSessionIsStartedAfresh()
    {
        game.World.DirectorSessionId = "gone";

        await Planned();

        game.World.DirectorSessionId.ShouldBe(prompter.Sessions.ShouldHaveSingleItem().Id);
    }

    /// <summary>Each provider gets the setup of its own tool.</summary>
    [Test]
    public async Task TheHostChoosesTheTool()
    {
        foreach (AiProvider provider in (AiProvider[])[AiProvider.Codex, AiProvider.Local])
        {
            await director.DisposeAsync();
            director = Make(new AiSettings { Provider = provider, LocalServer = "http://models:1/v1", LocalModel = "tiny" });
            game.World.PlannedDay = 0;
            game.World.DirectorSessionId = null;
            await Planned();
        }

        prompter.Created[0].ShouldBeOfType<CodexSetup>();
        prompter.Created[1].ShouldBeOfType<LocalSetup>();
    }

    /// <summary>A talk walked away from while it waited its turn is never put to the AI.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task AStaleTalkIsNotAsked()
    {
        game.Arrive("rowan");
        StoryWorld world = new();
        await using IAiStoryteller storyteller = new IAiStoryteller.Factory(prompter, game.Services.Director, game.Services.Digest)
            .Create(world, new AiSettings(), folder.Root)!;
        player.Conversation = new Conversation { Villager = "rowan", Ticket = 2 };

        Task<DialogueReply> talk = storyteller.Talk(new TalkRequest { Player = player.Id, Villager = "rowan", Ticket = 1 });
        for (int attempt = 0; attempt < 600 && !talk.IsCompleted; attempt++)
        {
            world.Pump(game.Context);
            await Task.Delay(5);
        }

        talk.IsCompleted.ShouldBeTrue();
        (await talk).Line.ShouldBeEmpty();
        prompter.Created.ShouldBeEmpty();
    }

    /// <summary>A turn still running when the day ends was planned from the day before, and its tools do nothing to the new one.</summary>
    /// <returns>A task for the turn.</returns>
    [Test]
    public async Task AToolCalledAfterTheDayEndedDoesNothing()
    {
        game.Arrive("rowan");
        StoryWorld world = new();
        await using IAiStoryteller storyteller = new IAiStoryteller.Factory(prompter, game.Services.Director, game.Services.Digest)
            .Create(world, new AiSettings(), folder.Root)!;
        await Pumped(world, storyteller.PlanDay());
        PromptTool say = prompter.Sessions[0].Transient.Tools.Single(tool => tool.Name == "say");
        game.World.Day++;

        Task<string> answered = say.Handler(JsonSerializer.SerializeToElement(new { villager = "rowan", text = "Late." }), CancellationToken.None);
        await Pumped(world, answered);

        (await answered).ShouldStartWith("That day is over");
        game.State.Villagers["rowan"].Bubble.ShouldNotBe("Late.");
    }

    private async Task Pumped(StoryWorld world, Task task)
    {
        for (int attempt = 0; attempt < 600 && !task.IsCompleted; attempt++)
        {
            world.Pump(game.Context);
            await Task.Delay(5);
        }

        task.IsCompleted.ShouldBeTrue();
        await task;
    }

    /// <summary>A conversation still opening when the game closes is closed as soon as it opens.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ASessionOpenedAfterClosingIsDisposed()
    {
        TaskCompletionSource<IPromptSession> opening = new();
        bool asked = false;
        Mock<IPrompter> slow = new Mock<IPrompter>();
        slow.Setup(known => known.Create(The<PromptSetup>.IsAnyValue, The<CancellationToken>.IsAnyValue))
            .Returns<PromptSetup, CancellationToken>((_, _) =>
            {
                asked = true;
                return opening.Task;
            });
        StoryWorld world = new();
        IAiStoryteller storyteller = new IAiStoryteller.Factory(slow.Object, game.Services.Director, game.Services.Digest)
            .Create(world, new AiSettings(), folder.Root)!;
        Task planning = storyteller.PlanDay();

        for (int attempt = 0; attempt < 600 && !asked; attempt++)
        {
            world.Pump(game.Context);
            await Task.Delay(5);
        }

        asked.ShouldBeTrue();
        await storyteller.DisposeAsync();
        IPromptSession late = await prompter.Create(new ClaudeSetup { WorkspacePath = folder.Root });
        opening.SetResult(late);

        for (int attempt = 0; attempt < 600 && !planning.IsCompleted; attempt++)
        {
            world.Pump(game.Context);
            await Task.Delay(5);
        }

        planning.IsCanceled.ShouldBeTrue();
        ((FakePromptSession)late).IsDisposed.ShouldBeTrue();
    }

    /// <summary>When the AI fails, the authored line is used and the reason shown.</summary>
    [Test]
    public async Task AFailureFallsBackToTheScript()
    {
        await Planned();
        answer = _ => throw new PromptSessionException("boom\nwith details");
        TalkTo("rowan");

        await Until(() => !player.Conversation!.Thinking);

        player.Conversation!.Line.ShouldNotBeEmpty();
        player.Conversation.Choices.Count.ShouldBe(3);
        director.Status.ShouldBe("AI unavailable: boom");

        answer = _ => talkReply;
        TalkTo("rowan");
        await Until(() => !player.Conversation!.Thinking);
        director.Status.ShouldBe("AI ready");
    }

    /// <summary>A villager who takes too long answers from the script.</summary>
    [Test]
    public async Task ASlowAnswerTimesOut()
    {
        await Planned();
        prompter.OnCreate = session => session.Hang();
        director.TalkPatience = TimeSpan.FromMilliseconds(50);
        TalkTo("rowan");

        await Until(() => !player.Conversation!.Thinking);

        player.Conversation!.Line.ShouldNotBeEmpty();
        director.Status.ShouldBe("AI unavailable: it took too long");
    }

    /// <summary>After three failures the AI is left alone for a while, then tried again.</summary>
    [Test]
    public async Task RepeatedFailuresOpenTheBreaker()
    {
        await Planned();
        answer = _ => throw new PromptSessionException("down");

        for (int attempt = 0; attempt < 3; attempt++)
        {
            TalkTo("rowan");
            await Until(() => !player.Conversation!.Thinking);
        }

        int asked = prompter.Sessions.Sum(session => session.Prompts.Count);
        TalkTo("rowan");
        director.Update(game.Simulation, 0);
        player.Conversation!.Thinking.ShouldBeFalse("answered at once");
        prompter.Sessions.Sum(session => session.Prompts.Count).ShouldBe(asked);

        answer = _ => talkReply;
        director.Update(game.Simulation, 601);
        TalkTo("rowan");
        await Until(() => !player.Conversation!.Thinking);
        player.Conversation!.Line.ShouldBe("Well met.");
    }

    /// <summary>News in the journal gets a reaction after a quiet spell, and a long silence a nudge.</summary>
    [Test]
    public async Task TheDirectorReactsToNews()
    {
        await Planned();
        FakePromptSession session = prompter.Sessions[0];
        game.World.Record("The cat climbed the well.");
        director.Update(game.Simulation, 0);
        director.Update(game.Simulation, 151);

        await Until(() => session.Prompts.Count == 2 && director.Status == "AI ready");
        session.Prompts[1].Text.ShouldContain("This just happened: Spring 1: The cat climbed the well.");

        director.Update(game.Simulation, 121);
        await Until(() => session.Prompts.Count == 3 && director.Status == "AI ready");
        session.Prompts[2].Text.ShouldContain("The players are still going about their day");
    }

    /// <summary>What the AI writes in the journal itself is not news it answers.</summary>
    [Test]
    public async Task TheDirectorDoesNotAnswerItself()
    {
        await Planned();
        FakePromptSession session = prompter.Sessions[0];

        await Call(session.Transient.Tools, "remember", new { text = "The well is humming." });
        director.Update(game.Simulation, 151);
        director.Update(game.Simulation, 0);

        game.World.Journal[^1].ShouldContain("The well is humming.");
        session.Prompts.Count.ShouldBe(1);
    }

    /// <summary>A failed plan is reported but does not stop the game.</summary>
    [Test]
    public async Task AFailedPlanIsReported()
    {
        answer = _ => throw new PromptSessionException(new string('e', 200));

        director.Update(game.Simulation, 0);
        await Until(() => director.Status.StartsWith("AI unavailable", StringComparison.Ordinal));

        director.Status.Length.ShouldBe("AI unavailable: ".Length + 90);
    }

    /// <summary>With the AI off the story is authored and nothing is asked of anyone.</summary>
    [Test]
    public async Task WithTheAiOffEverythingIsAuthored()
    {
        await director.DisposeAsync();
        director = Make(new AiSettings { Provider = AiProvider.Off });
        director.Update(game.Simulation, 0);
        TalkTo("rowan");
        director.Update(game.Simulation, 0);

        director.Status.ShouldBe("AI off: authored story");
        player.Conversation!.Thinking.ShouldBeFalse();
        player.Conversation.Line.ShouldNotBeEmpty();
        game.World.PlannedDay.ShouldBe(1);
        prompter.Created.ShouldBeEmpty();
    }

    /// <summary>The director can put a bounty on the board.</summary>
    [Test]
    public async Task TheDirectorPostsBounties()
    {
        game.Arrive("rowan");
        await Planned();
        game.World.Requests.Clear();

        (await Call(prompter.Sessions[0].Transient.Tools, "post_bounty", new { villager = "rowan", enemy = "slime", text = "Slimes!" })).ShouldBe("Posted.");

        RequestState bounty = game.World.Requests.ShouldHaveSingleItem();
        bounty.Enemy.ShouldBe("slime");
        bounty.Count.ShouldBe(4);
    }

    /// <summary>The director is told of every monster a bounty can name.</summary>
    [Test]
    public async Task TheBountyToolNamesEveryPrey()
    {
        game.Arrive("rowan");
        await Planned();
        game.World.Cleared.UnionWith(game.Services.Catalog.Obstacles.Select(obstacle => obstacle.Id));
        game.World.Count("depth", 20);
        game.Player.Inventory.Add(game.Services.Catalog.Items["diving_helmet"]);
        string told = prompter.Sessions[0].Transient.Tools.Single(tool => tool.Name == "post_bounty").Description;

        foreach (string prey in new DirectorActions(game.Services.Settlement, game.Services.Combat, game.Services.Festivals, game.Services.Merchant, game.Services.Provisions).Prey(game.Context))
        {
            told.ShouldContain(prey);
        }
    }

    /// <summary>A conversation whose folder is gone is replaced by a new one rather than failing for good.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task AConversationWithoutItsFolderStartsOver()
    {
        Mock<IPrompter> broken = new Mock<IPrompter>();
        broken.Setup(known => known.Load("gone", The<CancellationToken>.IsAnyValue)).Throws(() => new DirectoryNotFoundException("The workspace folder no longer exists."));
        broken.Setup(known => known.Create(The<PromptSetup>.IsAnyValue, The<CancellationToken>.IsAnyValue))
            .Returns<PromptSetup, CancellationToken>((setup, cancellation) => prompter.Create(setup, cancellation));
        await director.DisposeAsync();
        IStoryDirector.Factory factory = new(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(broken.Object, game.Services.Director, game.Services.Digest));
        director = (StoryDirector)factory.Create(new AiSettings(), folder.Root);
        game.World.AiSignature = "Claude";
        game.World.DirectorSessionId = "gone";

        director.Update(game.Simulation, 0);
        await Until(() => director.Status != "AI is planning");

        director.Status.ShouldBe("AI ready");
        game.World.DirectorSessionId.ShouldNotBe("gone");
    }

    private StoryDirector Make(AiSettings settings)
    {
        IStoryDirector.Factory factory = new(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(prompter, game.Services.Director, game.Services.Digest));
        return (StoryDirector)factory.Create(settings, folder.Root);
    }

    private async Task Planned()
    {
        director.Update(game.Simulation, 0);
        await Until(() => director.Status == "AI ready" && game.World.DirectorSessionId is not null && prompter.Sessions.Count > 0 && prompter.Sessions[0].Prompts.Count > 0);
    }

    private void TalkTo(string villager)
    {
        Cell cell = game.Meet(player, villager);
        player.Conversation = null;
        game.Hold(player, null);

        foreach (VillagerState other in game.State.Villagers.Values.Where(other => other.Id != villager))
        {
            other.X = 2;
        }

        game.Send(player, CommandKind.Interact, cell);
        player.Conversation.ShouldNotBeNull();
        director.Update(game.Simulation, 0);
    }

    private async Task Until(Func<bool> done)
    {
        for (int attempt = 0; attempt < 600; attempt++)
        {
            director.Update(game.Simulation, 0);

            if (done())
            {
                return;
            }

            await Task.Delay(5);
        }

        throw new TimeoutException($"It never happened; the storyteller says '{director.Status}'.");
    }

    private async Task<string> Call(IList<PromptTool> tools, string name, object arguments)
    {
        PromptTool tool = tools.Single(known => known.Name == name);
        Task<string> answered = tool.Handler(JsonSerializer.SerializeToElement(arguments), CancellationToken.None);
        await Until(() => answered.IsCompleted);
        return await answered;
    }
}
