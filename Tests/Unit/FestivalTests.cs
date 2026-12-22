namespace Markwardt.TownSim;

/// <summary>Tests of the season's festivals.</summary>
internal sealed class FestivalTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The day before a festival brings a letter, and the day itself gathers everyone at the plaza.</summary>
    [Test]
    public void TheFourteenthIsAFestival()
    {
        game.World.Day = 12;
        game.Sleep();
        game.World.DayOfSeason.ShouldBe(13);
        game.World.Festival.ShouldBeEmpty();
        // Something else may turn up in the post the same morning.
        game.World.Letters.ShouldContain(letter => letter.From == "The whole valley" && letter.Text.StartsWith("Tomorrow is the Blossom Dance, on the plaza."));
        game.Messages.ShouldContain("Tomorrow is the Blossom Dance.");

        game.Sleep();
        game.World.Festival.ShouldBe("Blossom Dance");
        List<ScheduleEntry> plan = game.State.Villagers["rowan"].Schedule;
        plan.Where(entry => entry.Phase == DayPhase.Evening).Select(entry => entry.Place).ShouldBe(["plaza", "home"]);
        plan.Single(entry => entry.Id == "festival").Start.ShouldBe(1080);

        game.Sleep();
        game.World.Festival.ShouldBeEmpty();
    }

    /// <summary>Each season has its own festival, and an empty valley has none.</summary>
    [Test]
    public void EachSeasonHasItsOwn()
    {
        foreach ((int day, string name) in (ReadOnlySpan<(int, string)>)[(14, "Blossom Dance"), (42, "Fishing Derby"), (70, "Harvest Fair"), (98, "Starlight Feast")])
        {
            game.World.Day = day;
            game.World.Festival = "";
            game.Services.Festivals.NewDay(game.Context);
            game.World.Festival.ShouldBe(name);
        }

        game.State.Villagers["rowan"].Arrived = false;
        game.World.Festival = "";
        game.World.Day = 14;
        game.Services.Festivals.NewDay(game.Context);
        game.World.Festival.ShouldBeEmpty();
    }

    /// <summary>A spouse spends the festival evening on the plaza with everyone, and the day still starts at the players' home.</summary>
    [Test]
    public void SpousesJoinTheGathering()
    {
        game.Arrive("marigold");
        game.State.Villagers["marigold"].Partner = player.Id;
        player.Relationship("marigold").Status = RelationshipStatus.Married;
        game.World.Day = 14;
        game.Services.Villagers.Plan(game.Context);

        game.Services.Festivals.NewDay(game.Context);

        game.State.Villagers["rowan"].Schedule.Where(entry => entry.Phase == DayPhase.Evening).Select(entry => entry.Place).ShouldBe(["plaza", "home"]);
        game.State.Villagers["marigold"].Schedule.Where(entry => entry.Phase == DayPhase.Evening).Select(entry => entry.Place).ShouldBe(["plaza", "player_home"]);
        game.State.Villagers["marigold"].Schedule[0].Place.ShouldBe("player_home");
        game.State.Villagers["marigold"].Schedule[^1].End.ShouldBe(1440);
    }

    /// <summary>A dance is had in the evening by those close enough, once.</summary>
    [Test]
    public void TheSpringDance()
    {
        Hold(14, "Blossom Dance", DayPhase.Afternoon);
        player.Relationship("rowan").Points = 1000;
        player.Relationship("rowan").Level = 2;
        Join().ShouldBeFalse("the dancing waits for the evening");

        game.State.Phase = DayPhase.Evening;
        player.Relationship("rowan").Points = 999;
        player.Relationship("rowan").Level = 1;
        Join().ShouldBeFalse();
        player.Relationship("rowan").Points = 1000;
        player.Relationship("rowan").Level = 2;
        game.Hold(player, "wood");
        Join().ShouldBeFalse("a held present is given instead");
        game.Hold(player, "hoe");

        game.Send(player, CommandKind.Interact, rowan);

        player.Relationship("rowan").Points.ShouldBe(1150);
        player.Conversation.ShouldBeNull();
        game.State.Villagers["rowan"].Bubble.ShouldBe("What a lovely dance!");
        game.World.Attended.ShouldBe([player.Id]);
        Join().ShouldBeFalse();

        game.Send(player, CommandKind.Interact, rowan);
        player.Conversation.ShouldNotBeNull("after the dance there is talk as usual");
    }

    /// <summary>The fair pays for fine produce shown, which is kept.</summary>
    [Test]
    public void TheHarvestFair()
    {
        Hold(70, "Harvest Fair", DayPhase.Afternoon);
        game.Hold(player, "pumpkin");
        Join().ShouldBeFalse();
        game.State.Phase = DayPhase.Evening;
        game.Hold(player, "wood");
        Join().ShouldBeFalse();
        game.Hold(player, null);
        Join().ShouldBeFalse();
        game.Hold(player, "pumpkin");
        int money = game.World.Money;

        game.Send(player, CommandKind.Interact, rowan);

        game.World.Money.ShouldBeGreaterThanOrEqualTo(money + 560);
        player.Inventory.CountOf("pumpkin").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBe(60);
        game.State.Villagers["rowan"].Bubble.ShouldBe("What a fine pumpkin!");
        Join().ShouldBeFalse();
    }

    /// <summary>The derby counts catches all day and rewards the best angler when the day ends.</summary>
    [Test]
    public void TheFishingDerby()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        Hold(42, "Fishing Derby", DayPhase.Morning);
        Catch(player);
        Catch(bo);
        Catch(bo);
        game.World.Derby["bo"].ShouldBe(2);
        game.Messages.ShouldContain("Derby catch: 2");

        game.State.Phase = DayPhase.Evening;
        game.Services.Festivals.Update(game.Context);
        game.World.FestivalClosed.ShouldBeFalse("nothing closes the derby but the end of the day");
        Catch(player);
        game.World.Derby[player.Id].ShouldBe(2);
        game.World.Derby["bo"] = 3;
        int money = game.World.Money;
        int bait = bo.Inventory.CountOf("bait");

        game.Services.Festivals.Conclude(game.Context);
        Catch(player);

        game.World.Derby[player.Id].ShouldBe(2, "a catch after the judging does not count");
        game.World.Money.ShouldBe(money + 600);
        bo.Inventory.CountOf("bait").ShouldBe(bait + 10);
        game.Messages.ShouldContain("Bo wins the Fishing Derby with 3 fish: 600g and fresh bait!");
    }

    /// <summary>A derby winner with a full pack is mailed the bait.</summary>
    [Test]
    public void ADerbyPrizeForAFullPackComesByMail()
    {
        Hold(42, "Fishing Derby", DayPhase.Evening);
        game.World.Derby[player.Id] = 3;

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] ??= new ItemStack { Item = "wood", Count = 1 };
        }

        game.Services.Festivals.Conclude(game.Context);

        game.State.Drops.ShouldBeEmpty();
        game.World.Letters.ShouldContain(letter => letter.To == player.Id && letter.Gift == "bait" && letter.Count == 10);
    }

    /// <summary>Two fish on one line count as two in the derby, as they do in the anglers' cup.</summary>
    [Test]
    public void ADoubleCatchCountsTwiceInTheDerby()
    {
        Hold(42, "Fishing Derby", DayPhase.Afternoon);

        game.Services.Festivals.Caught(game.Context, player, "carp", 2);

        game.World.Derby[player.Id].ShouldBe(2);
    }

    /// <summary>A derby nobody fishes in ends quietly.</summary>
    [Test]
    public void AnEmptyDerby()
    {
        Hold(42, "Fishing Derby", DayPhase.Evening);
        int money = game.World.Money;

        game.Services.Festivals.Conclude(game.Context);

        game.World.Money.ShouldBe(money);
        game.Messages.ShouldContain("The Fishing Derby ends without a single catch.");
    }

    /// <summary>The winter feast gives everyone a present and warms every neighbor, once, as the day ends.</summary>
    [Test]
    public void TheStarlightFeast()
    {
        Hold(98, "Starlight Feast", DayPhase.Evening);
        game.Services.Festivals.Update(game.Context);
        game.World.FestivalClosed.ShouldBeFalse("the table is served when the day ends");
        int pack = player.Inventory.Count(slot => slot is not null);

        game.Services.Festivals.Conclude(game.Context);
        game.Services.Festivals.Conclude(game.Context);

        game.World.FestivalClosed.ShouldBeTrue();
        player.Relationship("rowan").Points.ShouldBe(60);
        player.Inventory.Count(slot => slot is not null).ShouldBeInRange(pack, pack + 1);
        game.Messages.Count(message => message == "The Starlight Feast is served. There is a present for everyone!").ShouldBe(1);
    }

    /// <summary>Two characters from one machine share a single present at the feast.</summary>
    [Test]
    public void TheFeastGivesOnePresentToAMachine()
    {
        game.Simulation.Join("Twin", "same-machine");
        game.Simulation.Join("Twin", "same-machine");
        Hold(98, "Starlight Feast", DayPhase.Evening);
        game.Services.Festivals.Update(game.Context);

        game.Services.Festivals.Conclude(game.Context);

        game.Context.Active.Count(someone => someone.Name.StartsWith("Twin", StringComparison.Ordinal)).ShouldBe(2);
        game.World.Total("festivals").ShouldBe(game.Context.Active.Select(someone => someone.Key ?? someone.Id).Distinct().Count());
    }

    /// <summary>A new day forgets who took part.</summary>
    [Test]
    public void ANewDayForgetsTheLastFestival()
    {
        game.World.Attended.Add(player.Id);
        game.World.Derby[player.Id] = 3;
        game.World.FestivalClosed = true;

        game.Services.Festivals.NewDay(game.Context);

        game.World.Attended.ShouldBeEmpty();
        game.World.Derby.ShouldBeEmpty();
        game.World.FestivalClosed.ShouldBeFalse();
    }

    private void Hold(int day, string festival, DayPhase phase)
    {
        game.World.Day = day;
        game.World.Festival = festival;
        game.State.Phase = phase;
    }

    private bool Join()
        => game.Services.Festivals.Join(game.Context, player, "rowan");

    private void Catch(PlayerState angler)
    {
        angler.Activity = PlayerActivity.Reeling;
        angler.Hooked = "carp";
        game.Send(angler, CommandKind.FishDone, number: 1);
    }
}
