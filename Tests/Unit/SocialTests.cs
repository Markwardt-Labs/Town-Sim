namespace Markwardt.TownSim;

/// <summary>Tests of talk, gifts, their limits, dating and marriage.</summary>
internal sealed class SocialTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell rowan;

    /// <summary>Stands a player beside the carpenter.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        rowan = game.Meet(player, "rowan");
    }

    /// <summary>The first talk of a day builds friendship and asks the villager to answer.</summary>
    /// <summary>A neighbor wears a wreath set on them for the day, and takes only the one.</summary>
    [Test]
    public void ANeighborWearsAWreathForTheDay()
    {
        game.Hold(player, "holly_wreath", 2);

        Interact();

        VillagerState neighbor = game.State.Villagers["rowan"];
        neighbor.Wreath.ShouldBe("holly_wreath");
        neighbor.Crowned.ShouldBe(game.World.Day);
        player.Relationship("rowan").Points.ShouldBe(25);
        player.Inventory.CountOf("holly_wreath").ShouldBe(1);
        game.World.Total("wreaths").ShouldBe(1);
        player.Conversation.ShouldBeNull();

        Interact();

        player.Inventory.CountOf("holly_wreath").ShouldBe(1);
        player.Conversation.ShouldNotBeNull();
    }

    [Test]
    public void TalkingStartsAConversation()
    {
        game.Hold(player, null);
        Interact();

        player.Conversation!.Villager.ShouldBe("rowan");
        player.Conversation.Thinking.ShouldBeTrue();
        player.Relationship("rowan").Points.ShouldBe(20);
        TalkRequest request = game.Context.Talks.ShouldHaveSingleItem();
        request.Player.ShouldBe(player.Id);
        request.Said.ShouldBeEmpty();

        game.Send(player, CommandKind.Reply, text: "too early");
        game.Context.Talks.Count.ShouldBe(1);

        game.Services.Social.Deliver(game.Context, request, new DialogueReply { Line = "Hi.", Choices = ["a", "b", "c", "d"], Mood = "cheerful", Affinity = 15 });
        player.Conversation.Line.ShouldBe("Hi.");
        player.Conversation.Choices.ShouldBe(["a", "b", "c"]);
        game.Send(player, CommandKind.Reply, text: "d");
        game.Send(player, CommandKind.Reply, text: "something of my own");
        player.Conversation.Thinking.ShouldBeFalse("only what is offered can be said");
        game.Context.Talks.Count.ShouldBe(1);
        game.State.Villagers["rowan"].Mood.ShouldBe("cheerful");
        player.Relationship("rowan").Points.ShouldBe(20, "greetings give no affinity");

        game.Send(player, CommandKind.EndTalk);
        player.Conversation.ShouldBeNull();
        Interact();
        player.Relationship("rowan").Points.ShouldBe(20, "only once a day");
    }

    /// <summary>Only the second to fourth answers move the friendship, and old answers are dropped.</summary>
    [Test]
    public void ChattingCannotBeFarmed()
    {
        Interact();
        TalkRequest first = game.Context.Talks[^1];
        Deliver(new DialogueReply { Line = "x", Affinity = 15, Choices = ["more"] });

        for (int turn = 0; turn < 6; turn++)
        {
            game.Send(player, CommandKind.Reply, text: "more");
            Deliver(new DialogueReply { Line = "x", Affinity = 100, Memory = "memory " + turn, Choices = ["more"] });
        }

        player.Relationship("rowan").Points.ShouldBe(20 + (15 * 3));
        game.Services.Social.Deliver(game.Context, first, new DialogueReply { Line = "stale" });
        player.Conversation!.Line.ShouldBe("x");
        game.State.Villagers["rowan"].Memories.Count.ShouldBe(6);
    }

    /// <summary>Long answers and memories are cut, and only so many memories are kept.</summary>
    [Test]
    public void AnswersAreBounded()
    {
        for (int day = 0; day < 20; day++)
        {
            Interact();
            Deliver(new DialogueReply { Line = new string('l', 900), Choices = [new string('c', 200), ""], Mood = new string('m', 99), Memory = new string('r', 500) });
            game.Send(player, CommandKind.EndTalk);
        }

        VillagerState state = game.State.Villagers["rowan"];
        state.Memories.Count.ShouldBe(14);
        state.Memories[0].Length.ShouldBeLessThan(175);
        state.Mood.Length.ShouldBe(24);
        Interact();
        Deliver(new DialogueReply { Line = new string('l', 900), Choices = [new string('c', 200), ""] });
        player.Conversation!.Line.Length.ShouldBe(400);
        player.Conversation.Choices.ShouldHaveSingleItem().Length.ShouldBe(80);
    }

    /// <summary>A present that is turned down is not counted as a load handed over.</summary>
    [Test]
    public void ARefusedGiftIsNoDeed()
    {
        game.Hold(player, "bouquet");

        game.Services.Social.Give(game.Context, player, "rowan");

        game.World.Total("duo_handoff").ShouldBe(0);
        game.State.Deeds.ShouldBeEmpty();
        player.Held.ShouldBe("bouquet");
    }

    /// <summary>A gift counts once a day and twice a week, by how much it is liked.</summary>
    [Test]
    public void GiftsAreLimited()
    {
        player.Relationship("rowan").TalkedToday = true;
        Gift("pumpkin_pie");
        player.Relationship("rowan").Points.ShouldBe(80);
        game.Context.Talks[^1].Gift.ShouldBe("pumpkin_pie");
        player.Held.ShouldBeNull();
        game.Send(player, CommandKind.EndTalk);

        Gift("wood");
        player.Held.ShouldBe("wood", "a second gift the same day is kept");
        player.Conversation!.Villager.ShouldBe("rowan");
        game.Send(player, CommandKind.EndTalk);

        player.Relationship("rowan").GiftedToday = false;
        Gift("slime_gel");
        player.Relationship("rowan").Points.ShouldBe(80, "a disliked gift earns nothing and takes nothing away");
        game.Send(player, CommandKind.EndTalk);

        player.Relationship("rowan").GiftedToday = false;
        Gift("wood");
        player.Held.ShouldBe("wood", "no more than two a week");
    }

    /// <summary>Gift counts start again each day and week.</summary>
    [Test]
    public void GiftLimitsResetWithTime()
    {
        Relationship bond = player.Relationship("rowan");
        bond.GiftedToday = true;
        bond.GiftsThisWeek = 2;

        game.Sleep();
        bond.GiftedToday.ShouldBeFalse();
        bond.GiftsThisWeek.ShouldBe(2);

        game.World.Day = 7;
        game.Sleep();
        bond.GiftsThisWeek.ShouldBe(0);
    }

    /// <summary>Seeds and tools are not gifts.</summary>
    [Test]
    public void ToolsAndSeedsTalkInstead()
    {
        Gift("parsnip_seeds");

        player.Held.ShouldBe("parsnip_seeds");
        game.Context.Talks.ShouldHaveSingleItem().Gift.ShouldBeNull();
    }

    /// <summary>A bouquet needs eight hearts and a free heart.</summary>
    [Test]
    public void ABouquetStartsCourting()
    {
        Gift("bouquet");
        player.Relationship("rowan").Status.ShouldBe(RelationshipStatus.None);
        game.Messages.ShouldContain("Rowan is not ready for that yet.");

        player.Relationship("rowan").Points = 2000;

        player.Relationship("rowan").Level = 4;
        game.State.Villagers["rowan"].Partner = "someone";
        Gift("bouquet");
        game.Messages.ShouldContain("Rowan's heart is already spoken for.");

        game.State.Villagers["rowan"].Partner = null;
        Gift("bouquet");
        player.Relationship("rowan").Status.ShouldBe(RelationshipStatus.Dating);
        game.State.Villagers["rowan"].Partner.ShouldBe(player.Id);
        game.Send(player, CommandKind.EndTalk);
        Gift("bouquet");
        game.Messages.ShouldContain("You are already courting.");
    }

    /// <summary>A pendant needs courtship, ten hearts, a cabin and being unmarried.</summary>
    [Test]
    public void APendantMarries()
    {
        Relationship bond = player.Relationship("rowan");
        bond.Status = RelationshipStatus.Dating;
        bond.Points = 2500;
        bond.Level = 5;

        Gift("lantern_pendant");
        bond.Status.ShouldBe(RelationshipStatus.Dating);
        game.Messages.ShouldContain(message => message.StartsWith("A proposal needs", StringComparison.Ordinal));

        game.World.HomeTier = 1;
        Gift("lantern_pendant");
        bond.Status.ShouldBe(RelationshipStatus.Married);
        player.Held.ShouldBeNull();
        game.Messages.ShouldContain(message => message.Contains("are married"));
        game.State.Villagers["rowan"].Partner = player.Id;
        game.Send(player, CommandKind.EndTalk);

        game.Meet(player, "finn");
        Relationship other = player.Relationship("finn");
        other.Status = RelationshipStatus.Dating;
        other.Points = 2500;
        other.Level = 5;
        game.State.Villagers["rowan"].X = 5;
        Gift("lantern_pendant");
        other.Status.ShouldBe(RelationshipStatus.Dating);
        game.Messages.ShouldContain("You are already married.");
    }

    /// <summary>Friendship stays between nothing and ten hearts, and festivals make talk warmer.</summary>
    [Test]
    public void FriendshipIsBounded()
    {
        game.Services.Social.Befriend(player, "rowan", -50);
        player.Relationship("rowan").Points.ShouldBe(0);
        game.Services.Social.Befriend(player, "rowan", 99999);
        player.Relationship("rowan").Points.ShouldBe(2500);

        game.Meet(player, "finn");
        game.World.Festival = "Gathering";
        game.State.Villagers["rowan"].X = 5;
        Interact();
        player.Relationship("finn").Points.ShouldBe(50);
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, rowan);

    private void Gift(string item)
    {
        player.Conversation = null;
        game.Hold(player, item);
        Interact();
    }

    private void Deliver(DialogueReply reply)
        => game.Services.Social.Deliver(game.Context, game.Context.Talks[^1], reply);
}
