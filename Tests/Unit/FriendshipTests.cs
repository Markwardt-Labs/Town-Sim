namespace Markwardt.TownSim;

/// <summary>Tests of birthdays and the presents friends hand over.</summary>
internal sealed class FriendshipTests(Node testScene) : TestClass(testScene)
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
        game.Hold(player, null);
    }

    /// <summary>A birthday present counts three times over, and does not use up the week's gifts.</summary>
    [Test]
    public void ABirthdayGiftCountsTriple()
    {
        VillagerInfo info = game.Services.Catalog.Villager("rowan")!;
        Birthday(info);
        Relationship bond = player.Relationship("rowan");
        bond.GiftsThisWeek = 2;
        game.Hold(player, "pumpkin_pie", 3);

        Give().ShouldBeTrue();

        bond.Points.ShouldBe(240);
        bond.GiftsThisWeek.ShouldBe(2);
        Give().ShouldBeFalse("one gift a day still holds");
    }

    /// <summary>Something disliked on a birthday earns nothing, but takes nothing away either.</summary>
    [Test]
    public void ABadBirthdayGiftIsPolitelyAccepted()
    {
        Birthday(game.Services.Catalog.Villager("rowan")!);
        player.Relationship("rowan").Points = 500;
        player.Relationship("rowan").Level = 1;
        game.Hold(player, "slime_gel");

        Give().ShouldBeTrue();

        player.Relationship("rowan").Points.ShouldBe(500);
    }

    /// <summary>On other days the week's two gifts are the limit.</summary>
    [Test]
    public void OtherDaysKeepTheLimit()
    {
        player.Relationship("rowan").GiftsThisWeek = 2;
        game.Hold(player, "pumpkin_pie");

        Give().ShouldBeFalse();
    }

    /// <summary>A birthday is announced the morning it comes, for neighbors who live here.</summary>
    [Test]
    public void BirthdaysAreAnnounced()
    {
        VillagerInfo info = game.Services.Catalog.Villager("rowan")!;
        Birthday(info);
        game.World.Day--;

        game.Services.Days.Advance(game.Context);

        game.Messages.ShouldContain("It is Rowan's birthday. A gift would mean a lot today.");
        game.Context.Events.Clear();

        game.State.Villagers["rowan"].Arrived = false;
        game.World.Day--;
        game.Services.Days.Advance(game.Context);
        game.Messages.ShouldNotContain(message => message.Contains("birthday"));
    }

    /// <summary>The storyteller is told whose birthday it is.</summary>
    [Test]
    public void TheStorytellerHearsOfBirthdays()
    {
        Birthday(game.Services.Catalog.Villager("rowan")!);

        game.Services.Digest.World(game.Context).ShouldContain("\"birthdaysToday\":[\"Rowan\"]");
    }

    /// <summary>At three, six and nine hearts talking hands over each present once.</summary>
    [Test]
    public void FriendsHandOverPresents()
    {
        VillagerInfo info = game.Services.Catalog.Villager("rowan")!;
        Relationship bond = player.Relationship("rowan");
        bond.Points = 700;
        bond.Level = 1;
        Talk();
        bond.Rewarded.ShouldBe(0);

        foreach ((int turn, int points) in (ReadOnlySpan<(int, int)>)[(0, 750), (1, 1500), (2, 2250)])
        {
            bond.Points = points;
            bond.Level = ((points / 250) + 1) / 2;
            int before = player.Inventory.CountOf(info.Presents[turn].Item);

            Talk();
            Talk();

            bond.Rewarded.ShouldBe(turn + 1);
            player.Inventory.CountOf(info.Presents[turn].Item).ShouldBe(before + info.Presents[turn].Count);
        }

        bond.Points = 2500;

        bond.Level = 5;
        Talk();
        bond.Rewarded.ShouldBe(3);
        game.Messages.ShouldContain("Rowan gave you Wood x50.");
    }

    /// <summary>The present given on the very talk that earns the heart arrives at once.</summary>
    [Test]
    public void TheTalkThatEarnsTheHeartCounts()
    {
        player.Relationship("rowan").Points = 730;
        player.Relationship("rowan").Level = 2;

        Talk();

        player.Relationship("rowan").Rewarded.ShouldBe(1);
    }

    /// <summary>Several presents owed are handed over one talk at a time.</summary>
    [Test]
    public void OwedPresentsComeOneByOne()
    {
        player.Relationship("rowan").Points = 2500;
        player.Relationship("rowan").Level = 5;

        Talk();
        player.Relationship("rowan").Rewarded.ShouldBe(1);
        Talk();
        player.Relationship("rowan").Rewarded.ShouldBe(2);
    }

    /// <summary>With a full pack the present is kept until there is room.</summary>
    [Test]
    public void AFullPackMakesThePresentWait()
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "axe", Count = 1 };
        }

        player.Relationship("rowan").Points = 750;

        player.Relationship("rowan").Level = 2;

        Talk();

        player.Relationship("rowan").Rewarded.ShouldBe(0);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Text == "Rowan has something for you, once your pack has room.");
        game.State.Drops.ShouldBeEmpty();

        player.Inventory[20] = null;
        Talk();
        player.Relationship("rowan").Rewarded.ShouldBe(1);
        player.Inventory.CountOf("wood").ShouldBe(50);
    }

    private void Birthday(VillagerInfo info)
    {
        game.World.Day = ((int)info.BirthSeason * 28) + info.BirthDay;
        info.BornOn(game.World).ShouldBeTrue();
    }

    private bool Give()
        => game.Services.Social.Give(game.Context, player, "rowan");

    private void Talk()
    {
        player.Conversation = null;
        game.Send(player, CommandKind.Interact, rowan);
    }

    /// <summary>Of two neighbors side by side, the one nearest the farmer answers, whoever moved in first.</summary>
    [Test]
    public void TheNearerOfTwoNeighborsAnswers()
    {
        Cell cell = game.Meet(player, "rowan");
        game.Meet(player, "bram");
        VillagerState rowan = game.State.Villagers["rowan"];
        VillagerState bram = game.State.Villagers["bram"];
        (rowan.X, rowan.Y) = (cell.X + 1.2f, cell.Y + 0.6f);
        (bram.X, bram.Y) = (cell.X + 0.5f, cell.Y + 0.6f);
        (player.X, player.Y) = (cell.X + 0.5f, cell.Y + 1.6f);

        game.Send(player, CommandKind.Interact, cell);

        player.Conversation!.Villager.ShouldBe("bram");
    }
}
