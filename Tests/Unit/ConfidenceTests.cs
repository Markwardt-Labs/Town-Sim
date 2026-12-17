namespace Markwardt.TownSim;

/// <summary>Tests of the things villagers only tell their friends.</summary>
internal sealed class ConfidenceTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell rowan;
    private SceneInfo first = null!;
    private SceneInfo second = null!;

    /// <summary>Stands a player beside the carpenter, two hearts in.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        rowan = game.Meet(player, "rowan");
        game.Hold(player, null);
        player.Relationship("rowan").Points = 500;
        player.Relationship("rowan").Level = 1;
        List<SceneInfo> told = [.. game.Services.Catalog.Scenes.Where(scene => scene.Villager == "rowan")];
        first = told[0];
        second = told[1];
    }

    /// <summary>Everyone has something to tell at two hearts and at seven, with two different answers.</summary>
    [Test]
    public void EveryoneHasTwoThingsToTell()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            catalog.Scenes.Where(scene => scene.Villager == villager.Id).Select(scene => scene.Hearts).ShouldBe([2, 7], villager.Id);
        }

        catalog.Scenes.Count.ShouldBe(catalog.Villagers.Count * 2);
        catalog.Scenes.ShouldAllBe(scene => scene.Warm != scene.Plain && scene.Warm.Length <= 80 && scene.Plain.Length <= 80);
        catalog.Scenes.ShouldAllBe(scene => scene.Line.Length > 0 && scene.WarmReply.Length > 0 && scene.PlainReply.Length > 0);
    }

    /// <summary>Short of the hearts there is only ordinary talk.</summary>
    [Test]
    public void StrangersHearNothingPrivate()
    {
        player.Relationship("rowan").Points = 479;
        player.Relationship("rowan").Level = 0;

        Talk();

        player.Conversation!.Thinking.ShouldBeTrue();
        player.Conversation.Scene.ShouldBe(0);
        game.Context.Talks.Count.ShouldBe(1);
        player.Relationship("rowan").Heard.ShouldBe(0);
    }

    /// <summary>A friend is told at once, without asking the storyteller, and the villager remembers it.</summary>
    [Test]
    public void AFriendIsTold()
    {
        // The day's first talk is counted before the hearts are.
        player.Relationship("rowan").Points = 480;
        player.Relationship("rowan").Level = 1;

        Talk();

        Conversation talk = player.Conversation!;
        talk.Line.ShouldBe(first.Line);
        talk.Choices.ShouldBe([first.Warm, first.Plain]);
        talk.Scene.ShouldBe(2);
        talk.Thinking.ShouldBeFalse();
        game.Context.Talks.ShouldBeEmpty();
        player.Relationship("rowan").Heard.ShouldBe(1);
        game.World.Total("scenes").ShouldBe(1);
        game.State.Villagers["rowan"].Memories.ShouldHaveSingleItem().ShouldContain("something private");
    }

    /// <summary>The warm answer wins more than the plain one, each with its own reply, and only once.</summary>
    [Test]
    public void EachAnswerHasItsReply()
    {
        foreach ((bool warm, int points) in (ReadOnlySpan<(bool, int)>)[(true, 60), (false, 20)])
        {
            Setup();
            Talk();
            game.Context.Events.Clear();
            int before = player.Relationship("rowan").Points;

            Say(warm ? first.Warm : first.Plain);

            player.Conversation!.Line.ShouldBe(warm ? first.WarmReply : first.PlainReply);
            player.Conversation.Choices.ShouldBeEmpty();
            player.Conversation.Scene.ShouldBe(0);
            player.Relationship("rowan").Points.ShouldBe(before + points);
            game.Context.Talks.ShouldBeEmpty();
            game.Context.Events.Any(happened => happened is { Kind: SimEventKind.Effect, Text: "heart" }).ShouldBe(warm);

            Say(first.Warm);
            player.Relationship("rowan").Points.ShouldBe(before + points);
            game.Context.Talks.ShouldBeEmpty("it is no longer on offer");
        }
    }

    /// <summary>Only the two answers on offer are taken; any other words are ignored.</summary>
    [Test]
    public void OtherWordsAreIgnored()
    {
        Talk();
        int before = player.Relationship("rowan").Points;

        Say("   ");
        player.Conversation!.Scene.ShouldBe(2);

        Say("Nice weather.");

        player.Conversation.Thinking.ShouldBeFalse();
        player.Conversation.Scene.ShouldBe(2);
        game.Context.Talks.ShouldBeEmpty();
        player.Relationship("rowan").Points.ShouldBe(before);
    }

    /// <summary>They are told in order, one at a time, and then there is nothing left.</summary>
    [Test]
    public void EachIsToldOnlyOnce()
    {
        player.Relationship("rowan").Points = 2500;
        player.Relationship("rowan").Level = 5;

        Talk();
        player.Conversation!.Line.ShouldBe(first.Line);
        Leave();
        Talk();
        player.Conversation!.Line.ShouldBe(second.Line);
        player.Conversation.Scene.ShouldBe(7);
        Say(second.Warm);
        player.Conversation.Line.ShouldBe(second.WarmReply);
        Leave();
        Talk();

        player.Conversation!.Scene.ShouldBe(0);
        player.Relationship("rowan").Heard.ShouldBe(2);
        game.World.Total("scenes").ShouldBe(2);
    }

    /// <summary>The second waits for seven hearts.</summary>
    [Test]
    public void TheSecondWaitsForCloserFriends()
    {
        player.Relationship("rowan").Heard = 1;
        player.Relationship("rowan").Points = 1700;
        player.Relationship("rowan").Level = 3;

        Talk();

        player.Conversation!.Scene.ShouldBe(0);
        player.Relationship("rowan").Heard.ShouldBe(1);
    }

    /// <summary>What was heard and what waits for an answer are kept in the save.</summary>
    [Test]
    public void ConfidencesAreSaved()
    {
        Talk();

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.Players[player.Id].Relationships["rowan"].Heard.ShouldBe(1);
        read.Players[player.Id].Conversation!.Scene.ShouldBe(2);
    }

    private void Talk()
        => game.Send(player, CommandKind.Interact, rowan);

    private void Say(string words)
        => game.Send(player, CommandKind.Reply, text: words);

    private void Leave()
        => game.Send(player, CommandKind.EndTalk);
}
