namespace Markwardt.TownSim;

/// <summary>Tests of the second festival of each season, on the twenty-fourth.</summary>
internal sealed class SecondFestivalTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The calendar holds two festivals a season and a small gathering, and Lantern Night as another in summer, and nothing else.</summary>
    [Test]
    public void TheCalendarHoldsTwoASeason()
    {
        foreach ((Season season, string first, string second) in (ReadOnlySpan<(Season, string, string)>)[
            (Season.Spring, "Blossom Dance", "Egg Hunt"), (Season.Summer, "Fishing Derby", "Potluck"),
            (Season.Fall, "Harvest Fair", "Spirit Night"), (Season.Winter, "Starlight Feast", "Gift Exchange")])
        {
            season.Fair.ShouldBe(second);
            season.FestivalOn(14).ShouldBe(first);
            season.FestivalOn(24).ShouldBe(second);
            Enumerable.Range(1, 28).Count(day => season.FestivalOn(day) is not null).ShouldBe((season == Season.Summer ? 4 : 3) + season.MoreGatherings.Count);
        }
    }

    /// <summary>The twenty-third brings a letter, and the twenty-fourth the festival.</summary>
    [Test]
    public void TheEveBringsALetter()
    {
        foreach ((int day, string name) in (ReadOnlySpan<(int, string)>)[(23, "Egg Hunt"), (51, "Potluck"), (79, "Spirit Night"), (107, "Gift Exchange")])
        {
            game.World.Day = day;
            game.World.Festival = "";

            game.Services.Festivals.NewDay(game.Context);

            game.World.Festival.ShouldBeEmpty();
            game.World.Holiday.ShouldBeNull();
            game.World.Letters[^1].Text.ShouldStartWith($"Tomorrow is {name.AsOccasion}, on the plaza.");

            game.World.Day = day + 1;
            game.Services.Festivals.NewDay(game.Context);

            game.World.Festival.ShouldBe(name);
            game.World.Holiday.ShouldBe(name);
        }
    }

    /// <summary>Thirty eggs appear when the evening comes, are counted as they are picked up, and the best wins ears as the day ends.</summary>
    [Test]
    public void TheEggHunt()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        Begin(24, DayPhase.Afternoon);
        game.Services.Festivals.Update(game.Context);
        Eggs().ShouldBeEmpty();

        game.State.Phase = DayPhase.Evening;
        game.Services.Festivals.Update(game.Context);
        game.Services.Festivals.Update(game.Context);

        List<Cell> eggs = Eggs();
        eggs.Count.ShouldBe(30);
        game.World.FestivalOpened.ShouldBeTrue();
        game.Context.ChangedCells.ShouldContain((game.Farm.Id, game.Farm.Index(eggs[0])));
        Pick(player, eggs[0]);
        Pick(player, eggs[1]);
        Pick(bo, eggs[2]);
        game.World.Derby[player.Id].ShouldBe(2);
        game.World.Derby[bo.Id].ShouldBe(1);
        game.Messages.ShouldContain("Eggs found: 2");

        game.Services.Festivals.Update(game.Context);
        Eggs().Count.ShouldBe(27, "the hunt goes on until the day ends");
        game.World.FestivalClosed.ShouldBeFalse();

        game.Services.Festivals.Conclude(game.Context);

        Eggs().ShouldBeEmpty();
        game.World.FestivalClosed.ShouldBeTrue();
        player.Inventory.CountOf("bunny_ears").ShouldBe(1);
        bo.Inventory.CountOf("bunny_ears").ShouldBe(0);
        game.World.Total("festivals").ShouldBe(2);
        game.Messages.ShouldContain("Ada wins the Egg Hunt with 2 eggs: bunny ears!");
        game.Services.Festivals.Found(game.Context, player);
        game.World.Derby[player.Id].ShouldBe(2);
    }

    /// <summary>One who already has the ears is paid instead.</summary>
    [Test]
    public void TheEggHuntPaysTheOwnerOfTheHat()
    {
        player.Hat = "bunny_ears";
        Begin(24, DayPhase.Evening);
        game.Services.Festivals.Update(game.Context);
        Pick(player, Eggs()[0]);
        int money = game.World.Money;

        game.Services.Festivals.Conclude(game.Context);

        game.World.Money.ShouldBe(money + 500);
        player.Inventory.CountOf("bunny_ears").ShouldBe(0);
        Eggs().ShouldBeEmpty();
    }

    /// <summary>Going to bed clears the eggs, and a hunt nobody joined ends quietly.</summary>
    [Test]
    public void LeftoverEggsGoAtDayEnd()
    {
        Begin(24, DayPhase.Evening);
        game.Services.Festivals.Update(game.Context);
        Eggs().Count.ShouldBe(30);

        game.Sleep();

        Eggs().ShouldBeEmpty();
        game.World.FestivalOpened.ShouldBeFalse();
        game.World.Total("festivals").ShouldBe(0);
        game.World.Journal.ShouldContain(entry => entry.EndsWith("The Egg Hunt ends with nothing to show for it.", StringComparison.Ordinal));
    }

    /// <summary>What a neighbor is waiting on for an errand stays in the pack rather than going into the pot.</summary>
    [Test]
    public void AnErrandsBreadStaysOutOfThePot()
    {
        game.Arrive("juniper");
        Begin(52, DayPhase.Evening);
        player.Relationship("juniper").Points = 1000;
        player.Relationship("juniper").Level = 2;
        Cell beside = game.Meet(player, "juniper");

        // Nobody else is to hand, or the bread might be offered to them instead.
        foreach (VillagerState other in game.State.Villagers.Values.Where(other => other.Id != "juniper"))
        {
            other.X = 2;
        }

        game.Hold(player, "bread", 2);
        int carried = player.Inventory.CountOf("bread");

        game.Send(player, CommandKind.Interact, beside);

        // A fond neighbor may press a gift on them in the talk that follows, so there is never less.
        player.Inventory.CountOf("bread").ShouldBeGreaterThanOrEqualTo(carried);
        game.World.Pot.ShouldBe(0);
    }

    /// <summary>A dish goes into the pot once, and the supper served as the day ends warms everyone and thanks the cook.</summary>
    [Test]
    public void ThePotluck()
    {
        game.Arrive("finn");
        Begin(52, DayPhase.Afternoon);
        game.Hold(player, "bread", 2);
        Join().ShouldBeFalse("the pot is out in the evening");
        game.State.Phase = DayPhase.Evening;
        game.Hold(player, "wood");
        Join().ShouldBeFalse();
        game.Hold(player, "bread", 2);
        int bread = player.Inventory.CountOf("bread");

        game.Send(player, CommandKind.Interact, rowan);

        player.Inventory.CountOf("bread").ShouldBe(bread - 1);
        game.World.Pot.ShouldBe(30);
        game.World.Derby[player.Id].ShouldBe(30);
        game.World.Total("festivals").ShouldBe(1);
        game.Messages.ShouldContain("Ada brought bread to the potluck.");
        Join().ShouldBeFalse("only once each");
        game.World.Pot.ShouldBe(30);
        int points = player.Relationship("rowan").Points;
        int tonic = player.Inventory.CountOf("vigor_tonic");

        game.Services.Festivals.Update(game.Context);
        game.World.FestivalClosed.ShouldBeFalse("the pot is served when the day ends");
        game.Services.Festivals.Conclude(game.Context);
        game.Services.Festivals.Conclude(game.Context);

        player.Relationship("rowan").Points.ShouldBe(points + 26);
        player.Relationship("finn").Points.ShouldBe(26);
        player.Inventory.CountOf("vigor_tonic").ShouldBe(tonic + 1);
        game.World.Total("festivals").ShouldBe(1);
        game.Messages.ShouldContain("The potluck is served, and nobody goes home hungry.");
    }

    /// <summary>A cook who has left the game before the day ends is thanked all the same.</summary>
    [Test]
    public void ACookWhoLeftIsStillThankedForTheDish()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        Begin(52, DayPhase.Evening);
        game.Stand(bo, new Cell(rowan.X - 1, rowan.Y));
        game.Hold(bo, "bread");
        game.Send(bo, CommandKind.Interact, rowan);
        game.World.Pot.ShouldBe(30);
        game.Simulation.Leave("bo");

        game.Services.Festivals.Conclude(game.Context);

        bo.Inventory.CountOf("vigor_tonic").ShouldBe(1);
        bo.Relationship("rowan").Points.ShouldBeGreaterThan(player.Relationship("rowan").Points);
    }

    /// <summary>The day ending serves the supper, and an empty pot gives nothing.</summary>
    [Test]
    public void ThePotluckAtDayEnd()
    {
        Begin(52, DayPhase.Evening);
        game.Hold(player, "bread");
        Join().ShouldBeTrue();

        game.Services.Festivals.Conclude(game.Context);

        player.Inventory.CountOf("vigor_tonic").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBeGreaterThan(0);

        game.Services.Festivals.NewDay(game.Context);
        game.World.Pot.ShouldBe(0);
        game.Services.Festivals.Conclude(game.Context);
        player.Inventory.CountOf("vigor_tonic").ShouldBe(1);
        game.Messages.ShouldContain("The potluck pot is empty. Everyone goes home hungry.");
    }

    /// <summary>Spirits come in the evening, each seen off is tallied and leaves candy, and the day ending hands out the hat and lanterns.</summary>
    [Test]
    public void SpiritNight()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        Begin(80, DayPhase.Afternoon);
        game.Services.Festivals.Update(game.Context);
        Spirits().ShouldBeEmpty();

        game.State.Phase = DayPhase.Evening;
        game.Services.Festivals.Update(game.Context);
        game.Services.Festivals.Update(game.Context);

        List<EnemyState> spirits = Spirits();
        spirits.Count.ShouldBe(14);
        spirits.ShouldAllBe(spirit => game.State.AreaOf(spirit) == "settlement");
        game.Services.Combat.Wound(game.Context, player, spirits[0], 1000);
        game.Services.Combat.Wound(game.Context, player, spirits[1], 1000);
        game.Services.Combat.Wound(game.Context, bo, spirits[2], 1000);
        game.State.Drops.Count(drop => drop.Item == "pumpkin_candy").ShouldBe(3);
        game.World.Derby[player.Id].ShouldBe(2);
        game.World.Derby[bo.Id].ShouldBe(1);

        game.Services.Festivals.Update(game.Context);
        game.World.FestivalClosed.ShouldBeFalse();
        game.Services.Festivals.Conclude(game.Context);
        game.Services.Festivals.Conclude(game.Context);

        Spirits().ShouldBeEmpty();
        player.Inventory.CountOf("witch_hat").ShouldBe(1);
        bo.Inventory.CountOf("witch_hat").ShouldBe(0);
        player.Inventory.CountOf("jack_o_lantern").ShouldBe(1);
        bo.Inventory.CountOf("jack_o_lantern").ShouldBe(1);
        game.World.Total("festivals").ShouldBe(2);
        game.Messages.ShouldContain("Ada wins Spirit Night with 2 spirits: witch hat!");
    }

    /// <summary>Those who felled none get no lantern.</summary>
    [Test]
    public void OnlyThoseWhoFelledASpiritGetALantern()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        Begin(80, DayPhase.Evening);
        game.Services.Festivals.Update(game.Context);
        game.Services.Combat.Wound(game.Context, bo, Spirits()[0], 1000);

        game.Services.Festivals.Conclude(game.Context);

        bo.Inventory.CountOf("jack_o_lantern").ShouldBe(1);
        player.Inventory.CountOf("jack_o_lantern").ShouldBe(0);
    }

    /// <summary>A present traded is worth three times over, brings one home, and happens once.</summary>
    [Test]
    public void TheGiftExchange()
    {
        Begin(108, DayPhase.Afternoon);
        game.Hold(player, "wood", 3);
        Join().ShouldBeFalse();
        game.State.Phase = DayPhase.Evening;
        game.Hold(player, "hoe");
        Join().ShouldBeFalse();
        game.Hold(player, "wood", 3);
        int worth = game.Services.Social.Appeal(game.Context, "rowan", "wood");
        string[] returns = ["snowman", "vigor_tonic", "maple_candy", "cheesecake"];
        int presents = returns.Sum(player.Inventory.CountOf);
        int wood = player.Inventory.CountOf("wood");

        game.Send(player, CommandKind.Interact, rowan);

        player.Relationship("rowan").Points.ShouldBe(Math.Max(0, worth * 3));
        player.Inventory.CountOf("wood").ShouldBe(wood - 1);
        returns.Sum(player.Inventory.CountOf).ShouldBe(presents + 1);
        game.World.Total("festivals").ShouldBe(1);
        Join().ShouldBeFalse();
    }

    /// <summary>A bouquet or a pendant keeps its own meaning during the exchange, and is not traded away.</summary>
    [Test]
    public void CourtshipTokensAreNotTradedAway()
    {
        Begin(108, DayPhase.Evening);
        player.Relationship("rowan").Points = 2000;
        player.Relationship("rowan").Level = 4;
        game.Hold(player, "bouquet");

        Join().ShouldBeFalse();
        game.Send(player, CommandKind.Interact, rowan);

        player.Relationship("rowan").Status.ShouldBe(RelationshipStatus.Dating);
        game.Hold(player, "lantern_pendant");
        Join().ShouldBeFalse();
        player.Inventory.CountOf("lantern_pendant").ShouldBe(1);
        game.World.Attended.ShouldBeEmpty();
    }

    /// <summary>A festival of the same name called on an ordinary day has no eggs, spirits, pot or trading.</summary>
    [Test]
    public void ADeclaredNamesakeIsNoContest()
    {
        foreach (string name in (string[])["Egg Hunt", "Potluck", "Spirit Night", "Gift Exchange"])
        {
            game.World.Day = 5;
            game.World.Festival = name;
            game.World.Attended.Clear();
            game.State.Phase = DayPhase.Evening;
            game.World.Holiday.ShouldBeNull();

            game.Services.Festivals.Update(game.Context);
            game.Services.Festivals.Found(game.Context, player);
            game.Hold(player, "hoe");
            Join().ShouldBeTrue();
            game.Services.Festivals.Update(game.Context);
            game.Services.Festivals.Conclude(game.Context);

            Eggs().ShouldBeEmpty();
            Spirits().ShouldBeEmpty();
            game.World.Pot.ShouldBe(0);
            game.World.Derby.ShouldBeEmpty();
            game.World.FestivalOpened.ShouldBeFalse();
            game.World.FestivalClosed.ShouldBeFalse();
        }

        MapState farm = game.Farm;
        game.Services.Combat.Spawn(game.Context, "spirit", farm, TestAt.Of("settlement", 30, 30));
        game.Services.Combat.Wound(game.Context, player, Spirits()[0], 1000);
        game.World.Derby.ShouldBeEmpty();
    }

    /// <summary>The score, the pot, the flags and the day's news all come back from a save.</summary>
    [Test]
    public void TheNewStateSurvivesASave()
    {
        game.World.Pot = 120;
        game.World.FestivalOpened = true;
        game.World.FestivalClosed = true;
        game.World.Derby[player.Id] = 4;
        game.World.LettersToday = 1;
        game.World.EncountersToday = 2;
        game.World.AnnouncementsToday = 3;
        MapState mine = game.Services.Actions.Map(game.Context, "mine3");
        mine.Theme = "infested";

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        loaded.World.Pot.ShouldBe(120);
        loaded.World.FestivalOpened.ShouldBeTrue();
        loaded.World.FestivalClosed.ShouldBeTrue();
        loaded.World.Derby[player.Id].ShouldBe(4);
        loaded.World.LettersToday.ShouldBe(1);
        loaded.World.EncountersToday.ShouldBe(2);
        loaded.World.AnnouncementsToday.ShouldBe(3);
        loaded.Maps["mine3"].Theme.ShouldBe("infested");
    }

    /// <summary>Twelve parts taken in festivals earn the milestone.</summary>
    [Test]
    public void TwelveFestivalsEarnAMilestone()
    {
        game.World.Count("festivals", 11);
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldNotContain("festivals");

        game.World.Count("festivals");
        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldContain("festivals");
    }

    private void Begin(int day, DayPhase phase)
    {
        game.World.Day = day;
        game.World.Festival = game.World.Season.FestivalOn(game.World.DayOfSeason)!;
        game.State.Phase = phase;
    }

    private bool Join()
        => game.Services.Festivals.Join(game.Context, player, "rowan");

    private List<Cell> Eggs()
        => [.. game.Farm.Objects.Where(pair => pair.Value.Item == "painted_egg").Select(pair => game.Farm.CellAt(pair.Key))];

    private List<EnemyState> Spirits()
        => [.. game.State.Enemies.Where(enemy => enemy.Kind == "spirit")];

    private void Pick(PlayerState picker, Cell egg)
    {
        game.Stand(picker, egg);
        game.Send(picker, CommandKind.Interact, egg);
    }
}
