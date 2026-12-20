namespace Markwardt.TownSim;

/// <summary>Tests of the authored storyteller, the world digest and the door between threads.</summary>
internal sealed class ScriptedStorytellerTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>With nobody living here there is nothing to plan.</summary>
    [Test]
    public void AnEmptyTownGetsNoPlan()
    {
        int letters = game.World.Letters.Count;

        game.Services.Scripted.PlanDay(game.Context);

        game.World.Letters.Count.ShouldBe(letters);
        game.Context.Events.ShouldBeEmpty();
    }

    /// <summary>Over many days neighbors speak, ask, write and things happen, all within the limits.</summary>
    [Test]
    public void ResidentsBringTheDayToLife()
    {
        game.Arrive("rowan", "marigold");
        VillagerState[] residents = [game.State.Villagers["rowan"], game.State.Villagers["marigold"]];
        int letters = game.World.Letters.Count;

        for (int day = 0; day < 60; day++)
        {
            game.NewsDay();
            game.Services.Scripted.PlanDay(game.Context);
        }

        residents.ShouldContain(villager => villager.Bubble.Length > 0);
        game.World.Letters.Count.ShouldBeGreaterThan(letters);
        game.World.Journal.ShouldContain(entry => entry.Contains("falling star") || entry.Contains("morning dew"));
    }

    /// <summary>A gift is answered by how it is liked, and questions by what was asked.</summary>
    [Test]
    public void LinesFitWhatWasSaid()
    {
        game.Arrive("rowan");
        string Say(string said = "", string? gift = null)
            => game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "rowan", Said = said, Gift = gift, Ticket = 1 }).Line;

        Say(gift: "bouquet").ShouldContain("Yes");
        Say(gift: "lantern_pendant").ShouldContain("I will");
        Say(gift: "iron_bar").ShouldContain("favorite");
        Say(gift: "wood").ShouldContain("like this very much");
        Say(gift: "old_boot").ShouldContain("thought");
        Say(gift: "carp").ShouldContain("kind of you");
        Say("Do you need anything?").ShouldContain("home upgrades");
        Say("How are you settling in?").ShouldStartWith("One day at a time");
        player.Relationship("rowan").Points = 1000;
        player.Relationship("rowan").Level = 2;
        Say("How are you settling in?").ShouldStartWith("Honestly?");
        Say("bye").ShouldBe("Take care out there.");
        player.Relationship("rowan").Status = RelationshipStatus.Married;
        Say().ShouldStartWith("Good to see you, love.");
    }

    /// <summary>A greeting offers three answers, a question answered offers the other question and a farewell, and anything else ends the talk, so that a player is never left typing.</summary>
    [Test]
    public void AnswersLeadOnToTheRestOnOffer()
    {
        game.World.Weather = Weather.Rain;
        List<string> lines = [];

        for (int index = 0; index < 150; index++)
        {
            DialogueReply reply = game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "finn", Ticket = 1 });
            reply.Choices.Count.ShouldBe(3);
            lines.Add(reply.Line);
        }

        lines.ShouldContain("Wet one today. Good for the fields, at least.");
        game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "finn", Said = "See you around.", Ticket = 1 }).Choices.ShouldBeEmpty();
        game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "finn", Said = "Do you need anything?", Ticket = 1 }).Choices.ShouldBe(["How are you settling in?", "See you around."]);
        game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "finn", Said = "How are you settling in?", Ticket = 1 }).Choices.ShouldBe(["Do you need anything?", "See you around."]);
    }

    /// <summary>The digest tells the director the state of the town.</summary>
    [Test]
    public void TheWorldIsDescribed()
    {
        game.Arrive("rowan", "pell");
        player.Relationship("rowan").Points = 500;
        player.Relationship("rowan").Level = 1;
        player.Relationship("finn").Points = 500;
        player.Relationship("finn").Level = 1;
        game.World.Cleared.Add("log");
        game.World.Recruits.Add("sable");
        game.State.Phase = DayPhase.Evening;

        using JsonDocument read = JsonDocument.Parse(game.Services.Digest.World(game.Context));
        JsonElement root = read.RootElement;

        root.GetProperty("settlement").GetString().ShouldBe("Fernhollow");
        root.GetProperty("phase").GetString().ShouldBe("Evening");
        root.GetProperty("time").GetString().ShouldBe("8:00 pm");
        root.GetProperty("residents")[0].GetProperty("id").GetString().ShouldBe("rowan");
        root.GetProperty("players")[0].GetProperty("bonds").EnumerateObject().Select(pair => pair.Name).ShouldBe(["rowan"]);
        root.GetProperty("cast").EnumerateArray().Select(entry => entry.GetProperty("id").GetString()).ShouldContain("rowan");
        root.GetProperty("canArriveToday").EnumerateArray().Select(entry => entry.GetString()).ShouldBe(["sable"]);
        root.GetProperty("areasOpen")[0].GetString().ShouldBe("forest");
    }

    /// <summary>A villager is told who is talking, what they gave and how they feel about it.</summary>
    [Test]
    public void ATalkIsDescribed()
    {
        game.Arrive("rowan", "finn");
        game.State.Villagers["rowan"].Partner = player.Id;
        string Describe(string said = "", string? gift = null)
            => JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "rowan", Said = said, Gift = gift, Ticket = 1 }));

        Describe().ShouldContain("walks up to you");
        Describe("Nice day").ShouldContain("says to you");
        Describe(gift: "iron_bar").ShouldContain("you love it");
        Describe(gift: "wood").ShouldContain("you like it");
        Describe(gift: "old_boot").ShouldContain("you dislike it");
        Describe(gift: "carp").ShouldContain("you appreciate it");
        Describe().ShouldContain("Finn the Fisher");
        Describe().ShouldContain("\"Partner\":\"Ada\"");
    }

    /// <summary>Work from other threads waits for the game's thread, and errors and giving up come back.</summary>
    [Test]
    public async Task WorkWaitsForTheGameThread()
    {
        StoryWorld world = new();
        Task<int> work = world.Run(context => context.State.World.Day);
        Task<int> failing = world.Run<int>(_ => throw new InvalidOperationException("no"));
        using CancellationTokenSource giveUp = new();
        bool ran = false;
        Task<bool> dropped = world.Run(_ => ran = true, giveUp.Token);
        await giveUp.CancelAsync();
        work.IsCompleted.ShouldBeFalse();

        world.Pump(game.Context);

        (await work).ShouldBe(1);
        await Should.ThrowAsync<InvalidOperationException>(async () => await failing);
        await Should.ThrowAsync<OperationCanceledException>(async () => await dropped);
        ran.ShouldBeFalse();
    }
    /// <summary>Asked what they need, a villager speaks of an open errand or a lost treasure before saying there is nothing.</summary>
    [Test]
    public void ANeedIsSpokenOf()
    {
        TestGame asked = new();
        asked.Arrive("rowan");
        string Say()
            => asked.Services.Scripted.Talk(asked.Context, new TalkRequest { Player = asked.Player.Id, Villager = "rowan", Said = "Do you need anything?", Ticket = 1 }).Line;

        asked.World.LostBy = "rowan";
        Say().ShouldStartWith("I have lost my");

        asked.Player.Relationship("rowan").Points = 1000;

        asked.Player.Relationship("rowan").Level = 2;
        Say().ShouldBe(asked.Services.Catalog.Errands.First(errand => errand.Villager == "rowan").Ask);
    }

}
