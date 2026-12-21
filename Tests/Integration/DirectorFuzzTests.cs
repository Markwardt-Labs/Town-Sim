namespace Markwardt.TownSim;

/// <summary>Tests that nothing a model can hand the director's tools, or answer a talk with, breaks a game. No AI and no network are involved.</summary>
internal sealed class DirectorFuzzTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private TempFolder folder = null!;
    private Random random = null!;
    private List<string> ids = null!;

    /// <summary>A settlement with everyone in it and everything opened.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(3, "Ada", "Bo");
        folder = new TempFolder();
        random = new(int.TryParse(OS.GetEnvironment("SOAK_FIRST"), out int seed) ? seed : 1);
        ICatalog catalog = game.Services.Catalog;
        game.Arrive([.. catalog.Villagers.Select(villager => villager.Id)]);
        game.World.Cleared.UnionWith(catalog.Obstacles.Select(obstacle => obstacle.Id));
        ids =
        [
            .. catalog.Villagers.Select(villager => villager.Id), .. catalog.Villagers.Select(villager => villager.Name), .. catalog.Items.Keys, .. catalog.Enemies.Keys, .. game.State.Maps.Keys,
            "mine1", "mine99", "barrow3", "home", "work", "plaza", "pond", "farm", "tavern", "forest_edge", "player_home", "nowhere", "morning", "Afternoon", "evening", "noon", "0", "2", "7", "-1", "morning, evening",
            "Sunny", "rain", "STORM", "Snow", "monsters", "treasure", "forage", "meteor", "Lantern Night", "Blossom Dance", "Egg Hunt",
        ];
    }

    /// <summary>Removes the storyteller's folder.</summary>
    [Cleanup]
    public void Cleanup()
        => folder.Dispose();

    /// <summary>The director's tools are called with arguments of every shape, days pass, and the game stays one that can be saved, sent, described and played.</summary>
    [Test]
    [Timeout(600000)]
    public async Task ToolsTakeAnythingWithoutHarm()
    {
        FakePrompter prompter = new() { OnCreate = session => session.ReplyWith(_ => [new PromptMessageEvent { Text = "Done." }]) };
        StoryWorld world = new();
        IAiStoryteller storyteller = new IAiStoryteller.Factory(prompter, game.Services.Director, game.Services.Digest).Create(world, new AiSettings(), folder.Root)!;
        await Pumped(world, storyteller.PlanDay());
        IList<PromptTool> tools = prompter.Sessions[0].Transient.Tools;
        Dictionary<string, string> faults = [];
        Dictionary<string, string> answers = [];
        int calls = int.TryParse(OS.GetEnvironment("FUZZ_CALLS"), out int many) ? many : 400;

        for (int call = 0; call < calls; call++)
        {
            PromptTool tool = tools[random.Next(tools.Count)];
            string arguments = Arguments(tool.Name);

            try
            {
                using JsonDocument document = JsonDocument.Parse(arguments);
                answers[tool.Name] = (string)(await Pumped(world, tool.Handler(document.RootElement, CancellationToken.None)));
            }
            catch (JsonException)
            {
                // What cannot be read as the tool's input is told to the model, and nothing is done.
            }
            catch (Exception failure)
            {
                faults.TryAdd(tool.Name + failure.GetType().Name, $"{tool.Name} {Clip(arguments)}: {failure.GetType().Name}: {failure.Message}");
            }

            try
            {
                Audit(call);
            }
            catch (Exception failure)
            {
                faults.TryAdd("after " + tool.Name + failure.GetType().Name, $"after {tool.Name} {Clip(arguments)}: {Clip(failure.ToString())}");
            }

            if (faults.Count > 8)
            {
                break;
            }
        }

        await storyteller.DisposeAsync();
        GD.Print($"Fuzzed the director with {calls} calls: {faults.Count} faults.");
        faults.Values.ShouldBeEmpty(string.Join("\n", faults.Values));
        answers.Count.ShouldBe(tools.Count, "every tool was really reached");
    }

    /// <summary>A villager's answer of any shape ends the talk or falls back to the authored line, and keeps the game sound.</summary>
    [Test]
    [Timeout(120000)]
    public async Task RepliesOfAnyShapeAreTakenSafely()
    {
        string answer = "";
        FakePrompter prompter = new() { OnCreate = session => session.ReplyWith(_ => [new PromptMessageEvent { Text = answer }]) };
        StoryDirector director = (StoryDirector)new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(prompter, game.Services.Director, game.Services.Digest)).Create(new AiSettings(), folder.Root);
        // The day is taken as planned, so that only talks are asked of the model.
        game.World.PlannedDay = game.World.Day;
        PlayerState player = game.Player;
        string huge = new('w', 100_000);
        string[] replies =
        [
            "", "null", "[]", "42", "not json at all", "{}", """{"line":null,"choices":null,"mood":null,"affinity":null,"memory":null}""",
            """{"line":null,"choices":[null,"",null],"mood":null,"affinity":-2147483648,"memory":null}""",
            """{"line":"   \n\n ","choices":["\n"],"affinity":2147483647}""",
            """{"line":"Hi","affinity":1e30}""",
            """{"line":17,"choices":"none"}""",
            $$"""{"line":"{{huge}}","choices":["{{huge}}","b","c","d","e"],"mood":"{{huge}}","affinity":15,"memory":"{{huge}}"}""",
            """{"line":"😀😀","mood":"😀😀😀😀😀😀😀😀😀😀😀😀😀","memory":"a\nb"}""",
        ];
        List<string> faults = [];

        for (int turn = 0; turn < replies.Length * 3; turn++)
        {
            answer = replies[turn % replies.Length];
            string villager = game.Services.Catalog.Villagers[turn % game.Services.Catalog.Villagers.Count].Id;
            player.Conversation = new Conversation { Villager = villager, Ticket = turn + 1, Thinking = true, Turns = 2 };
            game.Context.Talks.Add(new TalkRequest { Player = player.Id, Villager = villager, Ticket = turn + 1, Said = turn % 2 == 0 ? huge[..200] : "" });

            for (int attempt = 0; attempt < 600 && player.Conversation.Thinking; attempt++)
            {
                director.Update(game.Simulation, 0);
                await Task.Delay(2);
            }

            Conversation talk = player.Conversation;

            if (talk.Thinking || talk.Line.Length is 0 or > 400 || talk.Choices.Count > 3 || talk.Choices.Any(choice => choice.Length is 0 or > 80))
            {
                faults.Add($"{Clip(answer)}: thinking {talk.Thinking}, line {talk.Line.Length}, choices {talk.Choices.Count}, {director.Status}");
            }

            VillagerState state = game.State.Villagers[villager];

            if (state.Mood.Length > 24 || state.Memories.Count > 14 || state.Memories.Any(memory => memory.Length > 200))
            {
                faults.Add($"{Clip(answer)}: mood {state.Mood.Length}, memories {state.Memories.Count}");
            }

            // After three failures the model is rested; it is brought back for the next reply.
            director.Update(game.Simulation, 601);
            Audit(turn);
        }

        await director.DisposeAsync();
        faults.ShouldBeEmpty(string.Join("\n", faults));
    }

    private void Audit(int call)
    {
        GameState state = game.State;
        WorldFacts world = state.World;

        world.Letters.ShouldAllBe(letter => letter.Text.Length <= 500 && letter.From.Length > 0);
        world.Festival.Length.ShouldBeLessThanOrEqualTo(40);
        state.Villagers.Values.ShouldAllBe(villager => villager.Bubble.Length <= 120 && !villager.Bubble.Contains('\n') && villager.Schedule.Count <= 24);
        state.Enemies.Count.ShouldBeLessThanOrEqualTo(400);

        if (call % 25 != 24)
        {
            game.Simulation.Step(0.1f);
            return;
        }

        // The model's own view of it, and a friend's, and the save's.
        game.Services.Digest.World(game.Context).ShouldNotBeEmpty();
        VillagerInfo asked = game.Services.Catalog.Villagers[random.Next(game.Services.Catalog.Villagers.Count)];
        JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = game.Player.Id, Villager = asked.Id, Ticket = 1 })).ShouldNotBeEmpty();
        string saved = game.Services.Json.Write(state);
        game.Services.Json.Write(game.Services.Json.Read<GameState>(saved)).ShouldBe(saved);
        game.Services.Wire.Unpack(game.Services.Wire.Pack(new NetMessage { State = state }), 8_000_000).ShouldNotBeNull();

        if (call % 100 == 99)
        {
            // Morning, afternoon, evening and night, so that festivals, plans and counts come round.
            foreach (PlayerState player in game.Context.Active)
            {
                game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.MoveOn });
            }
        }

        for (int step = 0; step < 5; step++)
        {
            game.Simulation.Step(0.2f);
        }

        game.Context.Events.Clear();
        game.Context.Talks.Clear();
    }

    private string Arguments(string tool)
    {
        // Sometimes something that is not an object at all.
        if (random.Next(60) == 0)
        {
            return Any(["null", "[]", "7", "\"text\"", "{}", "true"]);
        }

        if (tool == "seed_rumor" && random.Next(3) > 0)
        {
            return "{\"text\":" + JsonSerializer.Serialize(Any<string>(["list", .. game.Services.Catalog.Folk.Gossip.Select(info => info.Id)])) + "}";
        }

        string[] names = tool switch
        {
            "set_schedule" => ["villager", "entries"],
            "say" or "welcome_villager" => ["villager", "text"],
            "send_letter" => ["from", "text", "gift"],
            "start_encounter" => ["kind", "map", "count", "text"],
            "start_happening" => ["id"],
            "start_festival" => ["name", "invitation"],
            "set_forecast" => ["weather"],
            "nudge_bond" or "open_quarrel" => ["villager", "other", "how"],
            _ => ["text"],
        };
        List<string> members = [];

        foreach (string name in names)
        {
            if (random.Next(25) > 0)
            {
                members.Add($"\"{name}\":{(name == "entries" && random.Next(8) > 0 ? Entries() : Value(name))}");
            }
        }

        return "{" + string.Join(',', members) + "}";
    }

    private string Entries()
        => "[" + string.Join(',', Enumerable.Range(0, random.Next(20) == 0 ? 500 : random.Next(8)).Select(_ => random.Next(12) == 0 ? Value("entry") : $"{{\"phase\":{Value("phase")},\"place\":{Value("place")},\"activity\":{Value("activity")}}}")) + "]";

    private string Value(string name)
    {
        if (name == "count" && random.Next(8) > 0)
        {
            return Any(["-2147483648", "-1", "0", "1", "2", "5", "8", "15", "2147483647"]);
        }

        // Mostly what belongs there, so that deeds are really done.
        ICatalog catalog = game.Services.Catalog;
        string? fitting = random.Next(4) == 0 ? null : name switch
        {
            "villager" or "other" => Any<string>([.. catalog.Villagers.Select(villager => villager.Id)]),
            "how" => Any(["warm", "cool", "reconcile", "spark"]),
            "gift" => Any<string>([.. catalog.Items.Keys]),
            "kind" => Any(["monsters", "treasure", "forage", "meteor"]),
            "map" => Any<string>([.. game.State.Maps.Keys]),
            "phase" => Any(["morning", "afternoon", "evening"]),
            "place" => Any(["home", "work", "plaza", "pond", "farm", "tavern", "well", "market"]),
            "weather" => Any(["Sunny", "Rain", "Storm", "Snow"]),
            "id" => Any<string>(["list", .. game.Services.Catalog.Happenings.Select(happening => happening.Id)]),
            _ => null,
        };

        if (fitting is not null)
        {
            return JsonSerializer.Serialize(fitting);
        }

        return random.Next(12) switch
        {
            0 => "null",
            1 => Any(["-1", "0", "1.5", "1e30", "99999999999999999999"]),
            2 => Any(["true", "[]", "{}", "[null]", "[1,2]"]),
            3 => Any(["\"\"", "\"   \"", "\"\\n\\n\\t\"", "\"a\\u0000b\"", "\"two\\nlines\\n\\nhere\""]),
            4 => JsonSerializer.Serialize(new string(Any(['w', ' ', '\n']), random.Next(100, 6000))),
            5 => JsonSerializer.Serialize(string.Concat(Enumerable.Repeat("😀", random.Next(1, 300)))),
            _ => JsonSerializer.Serialize(Any<string>(ids)),
        };
    }

    private T Any<T>(IReadOnlyList<T> list)
        => list[random.Next(list.Count)];

    private string Clip(string text)
        => text.Length > 400 ? text[..400] + "..." : text;

    private async Task<object> Pumped<T>(StoryWorld world, Task<T> task)
    {
        await Pumped(world, (Task)task);
        return (await task)!;
    }

    private async Task Pumped(StoryWorld world, Task task)
    {
        for (int attempt = 0; attempt < 6000 && !task.IsCompleted; attempt++)
        {
            world.Pump(game.Context);

            if (!task.IsCompleted)
            {
                await Task.Delay(1);
            }
        }

        task.IsCompleted.ShouldBeTrue("the tool answered");
        await task;
    }
}
