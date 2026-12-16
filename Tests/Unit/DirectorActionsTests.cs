namespace Markwardt.TownSim;

/// <summary>Tests of the limits on everything the storyteller may change.</summary>
internal sealed class DirectorActionsTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private DirectorActions actions = null!;

    /// <summary>Builds the actions over the real rules.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive("rowan");
        actions = game.Services.Director;
    }

    /// <summary>Nothing more is strewn where plenty already lies uncollected.</summary>
    [Test]
    public void FindsDoNotPileUp()
    {
        for (int day = 0; day < 40; day++)
        {
            game.NewsDay();
            actions.Encounter(game.Context, "meteor", "settlement", 5, "");
        }

        game.State.ZoneOf("settlement")!.Objects.Count(pair => pair.Value.Kind == ObjectKind.Ore).ShouldBeInRange(40, 44);
        game.NewsDay();
        actions.Encounter(game.Context, "meteor", "settlement", 5, "").ShouldBe("There is already plenty lying about there.");
    }

    /// <summary>Strewn finds stay off the farm plot and the other reserved ground.</summary>
    [Test]
    public void FindsKeepOffTheFarmPlot()
    {
        for (int day = 0; day < 30; day++)
        {
            game.NewsDay();
            actions.Encounter(game.Context, "meteor", "settlement", 5, "");
        }

        game.Farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.Ore).ShouldNotBeEmpty();
        game.Farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.Ore).ShouldAllBe(pair => !game.Farm.IsReserved(game.Farm.CellAt(pair.Key)));
    }

    /// <summary>Only residents get schedules, of real places and real phases of the day, with two places for a phase at most.</summary>
    [Test]
    public void SchedulesAreChecked()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        actions.SetSchedule(game.Context, "finn", [Entry(DayPhase.Morning, "plaza")]).ShouldBe("No such villager lives here.");
        actions.SetSchedule(game.Context, "nobody", [Entry(DayPhase.Morning, "plaza")]).ShouldBe("No such villager lives here.");
        actions.SetSchedule(game.Context, "rowan", [Entry(DayPhase.Morning, "moon"), Entry((DayPhase)9, "plaza"), Entry(DayPhase.Evening, "player_home")]).ShouldStartWith("No entry was valid.");

        actions.SetSchedule(game.Context, "rowan", [Entry(DayPhase.Afternoon, "pond"), Entry(DayPhase.Morning, "plaza", new string('a', 200)), Entry(DayPhase.Afternoon, "well"), Entry(DayPhase.Afternoon, "market")]).ShouldBe("Planned 3 entries.");
        rowan.Schedule.Where(entry => entry.Phase != DayPhase.Evening).Select(entry => (entry.Phase, entry.Place)).ShouldBe([(DayPhase.Morning, "plaza"), (DayPhase.Afternoon, "pond"), (DayPhase.Afternoon, "well")]);
        rowan.Schedule.First().Activity.Length.ShouldBe(60);
        rowan.Schedule.Select(entry => entry.Phase).ShouldBeInOrder();
        rowan.Schedule.Count(entry => entry.Phase == DayPhase.Evening).ShouldBeGreaterThan(0);

        actions.SetSchedule(game.Context, "rowan", [.. Enumerable.Range(0, 30).Select(index => Entry((DayPhase)(index % 3), "well"))]).ShouldBe("Planned 6 entries.");
        rowan.Schedule.Count.ShouldBe(6);
    }

    /// <summary>Until the tavern is built, a plan for it sends the villager to the plaza with a matching activity.</summary>
    [Test]
    public void ATavernPlanWaitsForTheTavern()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        actions.SetSchedule(game.Context, "rowan", [Entry(DayPhase.Evening, "tavern", "having a pint")]).ShouldBe("Planned 1 entries.");
        ScheduleEntry evening = rowan.Schedule.Single(entry => entry.Phase == DayPhase.Evening);
        evening.Place.ShouldBe("plaza");
        evening.Activity.ShouldBe("relaxing on the plaza");

        game.World.Projects.Add("tavern");
        actions.SetSchedule(game.Context, "rowan", [Entry(DayPhase.Evening, "tavern", "having a pint")]);
        rowan.Schedule.Single(entry => entry.Phase == DayPhase.Evening).Place.ShouldBe("tavern");
    }

    /// <summary>A phase left out keeps its plan, the villager sets out for a changed phase at once, and the home of a spouse is for spouses.</summary>
    [Test]
    public void ASchedulePlansOnlyThePhasesItNames()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        List<ScheduleEntry> evening = [.. rowan.Schedule.Where(entry => entry.Phase == DayPhase.Evening)];
        rowan.Turn = 1;
        rowan.Settled = DayPhase.Morning;

        actions.SetSchedule(game.Context, "rowan", [Entry(DayPhase.Morning, "pond")]).ShouldBe("Planned 1 entries.");

        rowan.Schedule.Where(entry => entry.Phase == DayPhase.Evening).ShouldBe(evening);
        rowan.Schedule.Single(entry => entry.Phase == DayPhase.Morning).Place.ShouldBe("pond");
        rowan.Settled.ShouldBeNull();

        actions.SetSchedule(game.Context, "rowan", [Entry(DayPhase.Afternoon, "player_home")]).ShouldStartWith("No entry was valid.");
        rowan.Partner = game.Player.Id;
        game.Player.Relationship("rowan").Status = RelationshipStatus.Married;
        actions.SetSchedule(game.Context, "rowan", [Entry(DayPhase.Afternoon, "player_home")]).ShouldBe("Planned 1 entries.");
    }

    /// <summary>The forecast cannot rain in winter or snow otherwise.</summary>
    [Test]
    public void ForecastsSuitTheSeason()
    {
        actions.SetForecast(game.Context, Weather.Snow).ShouldBe("That weather does not happen in that season.");
        actions.SetForecast(game.Context, Weather.Storm).ShouldBe("Tomorrow will be Storm.");
        game.World.Forecast.ShouldBe(Weather.Storm);

        game.World.Day = 84;
        actions.SetForecast(game.Context, Weather.Rain).ShouldBe("That weather does not happen in that season.");
        actions.SetForecast(game.Context, Weather.Snow).ShouldBe("Tomorrow will be Snow.");
    }

    /// <summary>News is limited to four a day.</summary>
    [Test]
    public void AnnouncementsAreLimitedPerDay()
    {
        actions.Announce(game.Context, "  ").ShouldStartWith("Not announced");

        for (int index = 0; index < 4; index++)
        {
            actions.Announce(game.Context, new string('n', 400)).ShouldBe("Announced.");
        }

        actions.Announce(game.Context, "more").ShouldStartWith("Not announced");
        game.World.Journal[^1].Length.ShouldBeLessThan(175);

        game.NewsDay();
        actions.Announce(game.Context, "more").ShouldBe("Announced.");
    }

    /// <summary>Letters are limited and gifts must be cheap and real.</summary>
    [Test]
    public void LettersAndTheirGiftsAreLimited()
    {
        actions.SendLetter(game.Context, "A", " ", null).ShouldStartWith("Not sent");
        actions.SendLetter(game.Context, "A", "hello", "golem_core").ShouldStartWith("Sent without the gift");
        actions.SendLetter(game.Context, "A", "hello", "hoe").ShouldStartWith("Sent without the gift");
        actions.SendLetter(game.Context, new string('a', 90), new string('t', 900), "bread").ShouldBe("Sent.");
        actions.SendLetter(game.Context, "A", "hello", null).ShouldStartWith("Not sent");

        List<Letter> sent = [.. game.World.Letters.TakeLast(3)];
        sent[0].Gift.ShouldBeNull();
        sent[2].Gift.ShouldBe("bread");
        sent[2].From.Length.ShouldBe(30);
        sent[2].Text.Length.ShouldBe(500);
        sent.Select(letter => letter.Id).Distinct().Count().ShouldBe(3);

        game.World.LettersToday = 0;
        actions.SendLetter(game.Context, "A", "hello", "sky_melon_seeds").ShouldStartWith("Sent without the gift");
        actions.SendLetter(game.Context, "A", "hello", "aurel_coin").ShouldStartWith("Sent without the gift");

        game.World.LettersToday = 0;
        actions.SendLetter(game.Context, "A", "hello", "skystone").ShouldStartWith("Sent without the gift", customMessage: "nobody has been up to Skyholm");
        actions.SendLetter(game.Context, "A", "hello", "silk_rug").ShouldStartWith("Sent without the gift", customMessage: "the trade runs bring those");
    }

    /// <summary>A prize that is won once is neither sent as a present nor asked for on the board.</summary>
    [Test]
    public void PrizesAreNeitherSentNorAskedFor()
    {
        game.NewsDay();
        game.Arrive("rowan");

        foreach (string prize in (string[])["show_rosette", "racing_trophy"])
        {
            actions.SendLetter(game.Context, "A", "hello", prize).ShouldStartWith("Sent without the gift");
            game.World.Letters[^1].Gift.ShouldBeNull();
            actions.PostRequest(game.Context, "rowan", prize, 1, "Please.").ShouldBe("That item cannot be requested.");
        }
    }

    /// <summary>Requests need a resident and a sellable item, one each and four in all.</summary>
    [Test]
    public void RequestsAreBounded()
    {
        actions.PostRequest(game.Context, "finn", "wood", 1, "x").ShouldBe("No such villager lives here.");
        actions.PostRequest(game.Context, "rowan", "hoe", 1, "x").ShouldBe("That item cannot be requested.");
        actions.PostRequest(game.Context, "rowan", "unicorn", 1, "x").ShouldBe("That item cannot be requested.");
        actions.PostRequest(game.Context, "rowan", "moon_aster", 1, "x").ShouldBe("That item cannot be requested.");
        actions.PostRequest(game.Context, "rowan", "ironjaw", 1, "x").ShouldBe("That item cannot be requested.");
        actions.PostRequest(game.Context, "rowan", "wood", 500, "x").ShouldBe("Posted.");
        actions.PostRequest(game.Context, "rowan", "stone", 1, "x").ShouldStartWith("The board is full");

        RequestState request = game.World.Requests[0];
        request.Count.ShouldBe(15);
        request.Reward.ShouldBe(60);

        game.Arrive("marigold", "bram", "sable", "finn");
        actions.PostRequest(game.Context, "marigold", "golem_core", 9, "x").ShouldStartWith("Nobody");
        game.World.Cleared.Add("bramble");
        actions.PostRequest(game.Context, "marigold", "golem_core", 9, "x").ShouldBe("Posted.");
        game.World.Requests[1].Count.ShouldBe(2);
        actions.PostRequest(game.Context, "bram", "coal", 0, "x");
        actions.PostRequest(game.Context, "sable", "bone", 1, "x");
        actions.PostRequest(game.Context, "finn", "carp", 1, "x").ShouldStartWith("The board is full");
    }

    /// <summary>Encounters do what their kind says, only outdoors, and monsters spare the daytime town.</summary>
    [Test]
    public void EncountersAreBounded()
    {
        actions.Encounter(game.Context, "forage", "forest", 1, "").ShouldBe("The forest is still cut off.");
        game.World.Cleared.UnionWith(["log", "bridge", "bramble"]);
        actions.Encounter(game.Context, "monsters", "home", 1, "").ShouldStartWith("Unknown outdoor map");
        actions.Encounter(game.Context, "monsters", "nowhere", 1, "").ShouldStartWith("Unknown outdoor map");
        actions.Encounter(game.Context, "monsters", "settlement", 1, "").ShouldBe("Monsters only come to the settlement in the evening, and never on a festival day.");
        actions.Encounter(game.Context, "dragons", "forest", 1, "").ShouldStartWith("Unknown kind");

        int boars = Count("boar", "forest");
        actions.Encounter(game.Context, "monsters", "forest", 99, "Boars!").ShouldBe("It happened.");
        Count("boar", "forest").ShouldBe(boars + 5);
        game.Messages.ShouldContain("Boars!");

        int treasures = game.State.MapOf("forest")!.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure);
        actions.Encounter(game.Context, "treasure", "forest", 5, "").ShouldBe("It happened.");
        game.State.MapOf("forest")!.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure).ShouldBe(treasures + 1);

        actions.Encounter(game.Context, "forage", "river", 2, "").ShouldBe("It happened.");
        actions.Encounter(game.Context, "meteor", "river", 2, "").ShouldBe("Enough has happened today.");

        game.NewsDay();
        int ores = game.Farm.Objects.Values.Count(found => found.Kind == ObjectKind.Ore);
        actions.Encounter(game.Context, "meteor", "settlement", 2, "").ShouldBe("It happened.");
        game.Farm.Objects.Values.Count(found => found.Kind == ObjectKind.Ore).ShouldBe(ores + 2);
        game.State.Minutes = 1200;
        int wisps = Count("wisp", "ruins");
        actions.Encounter(game.Context, "monsters", "settlement", 3, "").ShouldBe("It happened.");
        actions.Encounter(game.Context, "monsters", "ruins", 3, "").ShouldBe("It happened.");
        Count("slime", "settlement").ShouldBe(3);
        Count("wisp", "ruins").ShouldBe(wisps + 3);
    }

    /// <summary>A festival needs two neighbors, early notice and happens once a day.</summary>
    [Test]
    public void FestivalsGatherTheNeighbors()
    {
        game.State.Villagers["pell"].Arrived = false;
        actions.Festival(game.Context, "Fair", "Come").ShouldStartWith("A festival needs");
        game.Arrive("finn");
        game.State.Phase = DayPhase.Evening;
        actions.Festival(game.Context, "Fair", "Come").ShouldStartWith("A festival needs");
        game.State.Phase = DayPhase.Morning;
        actions.Festival(game.Context, "  ", "Come").ShouldStartWith("There is already");
        game.Player.Energy = 10;

        actions.Festival(game.Context, "Fair", "Come").ShouldBe("Declared. Everyone gathers at the plaza in the evening.");

        game.World.Festival.ShouldBe("Fair");
        game.Player.Energy.ShouldBe(70);
        game.State.Villagers["rowan"].Schedule.ShouldContain(entry => entry.Phase == DayPhase.Evening && entry.Place == "plaza");
        game.State.Villagers["rowan"].Schedule.Select(entry => entry.Phase).ShouldBeInOrder();
        actions.Festival(game.Context, "Again", "Come").ShouldStartWith("There is already");
    }

    /// <summary>A text left out by the storyteller does not leave a festival declared and never announced.</summary>
    [Test]
    public void AFestivalWithoutAnInvitationIsStillAnnounced()
    {
        game.Arrive("finn");

        actions.Festival(game.Context, "Fair", null!).ShouldStartWith("Declared.");
        game.Messages.ShouldContain("Fair: Everyone is welcome this evening.");
        actions.Festival(game.Context, null!, null!).ShouldStartWith("There is already");
    }

    /// <summary>One newcomer a day, and only through the settlement's rules.</summary>
    [Test]
    public void WelcomingGoesThroughTheRules()
    {
        actions.Welcome(game.Context, "finn").ShouldBe("Someone already arrived today.");
        game.State.Villagers["finn"].Arrived.ShouldBeFalse();

        game.World.Day = 2;
        actions.Welcome(game.Context, "finn").ShouldStartWith("They are not eligible");
        game.World.Cleared.Add("bridge");
        actions.Welcome(game.Context, "finn").ShouldBe("They have arrived.");
        game.State.Villagers["finn"].Arrived.ShouldBeTrue();
    }

    /// <summary>Speech is short, and notes go to the journal.</summary>
    [Test]
    public void SpeechAndNotes()
    {
        actions.Say(game.Context, "finn", "x").ShouldBe("No such villager lives here.");
        actions.Say(game.Context, "rowan", new string('s', 200)).ShouldBe("Said.");
        game.State.Villagers["rowan"].Bubble.Length.ShouldBe(70);
        actions.Remember(game.Context, "a note").ShouldBe("Noted.");
        game.World.Journal[^1].ShouldBe("Spring 1: a note");
    }

    /// <summary>Line breaks cannot stretch what is shown, a letter keeps its lines, and no character is cut in half.</summary>
    [Test]
    public void TextIsMadeFitToShow()
    {
        actions.Say(game.Context, "rowan", " Hello\r\n\n\nthere\t friend ").ShouldBe("Said.");
        game.State.Villagers["rowan"].Bubble.ShouldBe("Hello there friend");

        actions.SendLetter(game.Context, "A\nfriend", "Dear farmer,\r\n\r\n\n\n  Come by.\n", null).ShouldBe("Sent.");
        game.World.Letters[^1].From.ShouldBe("A friend");
        game.World.Letters[^1].Text.ShouldBe("Dear farmer,\nCome by.");

        actions.Say(game.Context, "rowan", new string('s', 69) + "\U0001F600").ShouldBe("Said.");
        game.State.Villagers["rowan"].Bubble.ShouldBe(new string('s', 69));
    }

    /// <summary>A sung forecast stands for the day, whatever the storyteller would have.</summary>
    [Test]
    public void ASungForecastStands()
    {
        TestGame sung = new();
        sung.World.Forecast = Weather.Rain;
        sung.World.ForecastSung = sung.World.Day;

        sung.Services.Director.SetForecast(sung.Context, Weather.Sunny).ShouldContain("sung");
        sung.World.Forecast.ShouldBe(Weather.Rain);

        sung.World.Day++;
        sung.Services.Director.SetForecast(sung.Context, Weather.Sunny);
        sung.World.Forecast.ShouldBe(Weather.Sunny);
    }

    /// <summary>The storyteller's own festivals are rare.</summary>
    [Test]
    public void DeclaredFestivalsAreRare()
    {
        TestGame gay = new();
        gay.Arrive("rowan", "marigold");
        gay.Services.Director.Festival(gay.Context, "Pie Day", "Pie for all.").ShouldStartWith("Declared");

        gay.World.Festival = "";
        gay.World.Day += 13;
        gay.Services.Director.Festival(gay.Context, "Pie Day", "Again.").ShouldContain("not long ago");

        gay.World.Day++;
        gay.Services.Director.Festival(gay.Context, "Pie Day", "Again.").ShouldStartWith("Declared");
    }

    private int Count(string kind, string area)
        => game.State.Enemies.Count(enemy => enemy.Kind == kind && game.State.AreaOf(enemy) == area);

    private ScheduleEntry Entry(DayPhase phase, string place, string activity = "doing")
        => new() { Phase = phase, Place = place, Activity = activity };
}
