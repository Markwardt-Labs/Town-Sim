namespace Markwardt.TownSim;

/// <summary>Tests of the small gatherings between the great festivals, the letters the authored storyteller writes as the settlement grows, and the late missions.</summary>
internal sealed class CalendarDepthTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with the carpenter beside the player.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Meet(player, "rowan");
        game.Hold(player, null);
    }

    /// <summary>Every season holds one small gathering on a day of its own, which is in the catalog and clear of the other festivals and the weekly judging.</summary>
    [Test]
    public void EachSeasonHoldsASmallGathering()
    {
        HashSet<string> names = [];

        foreach (Season season in Enum.GetValues<Season>())
        {
            season.FestivalOn(season.GatheringDay).ShouldBe(season.Gathering);
            game.Services.Catalog.Gathering(season.Gathering).ShouldNotBeNull();
            names.Add(season.Gathering).ShouldBeTrue();
            season.GatheringDay.ShouldNotBeOneOf(7, 14, 19, 21, 24, 28);
            Enumerable.Range(1, 28).Count(day => season.FestivalOn(day) is not null).ShouldBe((season == Season.Summer ? 4 : 3) + season.MoreGatherings.Count);
        }

        game.Services.Catalog.Gatherings.Count.ShouldBe(4 + Enum.GetValues<Season>().Sum(season => season.MoreGatherings.Count));
        game.Services.Catalog.Gathering(null).ShouldBeNull();
        game.Services.Catalog.Gathering("Egg Hunt").ShouldBeNull();
    }

    /// <summary>What each gathering hands out and takes exists, and the neighbors who speak at it are real and several.</summary>
    [Test]
    public void TheGatheringsAreAuthoredWithCare()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (GatheringInfo gathering in catalog.Gatherings)
        {
            gathering.Words.Count.ShouldBeGreaterThanOrEqualTo(6, gathering.Name);
            gathering.Words.Keys.ShouldAllBe(id => catalog.Villager(id) != null, gathering.Name);
            gathering.Words.Values.ShouldAllBe(line => line.Length > 10 && !line.Contains('\u2014'), gathering.Name);
            gathering.Returns.ShouldAllBe(item => catalog.Items.ContainsKey(item), gathering.Name);
            gathering.Items.ShouldAllBe(item => catalog.Items.ContainsKey(item), gathering.Name);
            catalog.Items.ContainsKey(gathering.Prize).ShouldBeTrue(gathering.Name);
            (gathering.Kinds.Count + gathering.Items.Count).ShouldBeGreaterThan(0, gathering.Name);
            gathering.Invitation.ShouldNotBeEmpty();
            gathering.Closing.ShouldNotBeEmpty();
            gathering.Quiet.ShouldNotBeEmpty();
        }
    }

    /// <summary>The evening before brings a letter, and the day itself the gathering with villagers on the plaza.</summary>
    [Test]
    public void TheEveBringsALetterAndTheDayAGathering()
    {
        foreach ((int eve, string name) in (ReadOnlySpan<(int, string)>)[(8, "Seed Swap"), (30, "Tide Day"), (65, "Cider Day"), (91, "Hearth Night")])
        {
            game.World.Day = eve;
            game.World.Festival = "";
            game.Services.Festivals.NewDay(game.Context);

            game.World.Festival.ShouldBeEmpty();
            game.World.Letters[^1].Text.ShouldStartWith($"Tomorrow is {name.AsOccasion}, on the plaza.");

            game.World.Day = eve + 1;
            game.Services.Festivals.NewDay(game.Context);

            game.World.Holiday.ShouldBe(name);
            game.State.Villagers["rowan"].Schedule.ShouldContain(entry => entry.Phase == DayPhase.Evening && entry.Place == "plaza");
        }
    }

    /// <summary>Each gathering takes what it asks for once in the evening, gives something back, warms the neighbor, speaks in their words, and ends with a token for those who took part.</summary>
    [Test]
    public void EachGatheringTakesAPartAndThanksIt()
    {
        foreach ((int day, string held) in (ReadOnlySpan<(int, string)>)[(9, "parsnip_seeds"), (31, "shell"), (66, "apple"), (92, "wood")])
        {
            GatheringInfo gathering = game.Services.Catalog.Gathering(((Season)((day - 1) / 28 % 4)).FestivalOn(((day - 1) % 28) + 1))!;
            game.World.Day = day;
            game.World.Festival = gathering.Name;
            game.World.Attended.Clear();
            game.World.Derby.Clear();
            game.World.FestivalClosed = false;
            game.State.Phase = DayPhase.Evening;
            player.Relationship("rowan").Points = 0;
            int prizes = player.Inventory.CountOf(gathering.Prize);

            game.Hold(player, "hoe");
            game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeFalse(gathering.Name + " takes no hoe");

            game.Hold(player, held, 3);
            game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeTrue(gathering.Name);

            game.World.Attended.ShouldContain(player.Id);
            player.Relationship("rowan").Points.ShouldBeGreaterThan(0);
            game.State.Villagers["rowan"].Bubble.ShouldBe(gathering.Words.GetValueOrDefault("rowan") ?? gathering.Reply);
            game.Messages.ShouldContain(message => message.Contains(gathering.Done));
            game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeFalse(gathering.Name + " is taken part in once");

            game.Services.Festivals.Conclude(game.Context);

            game.World.FestivalClosed.ShouldBeTrue();
            player.Inventory.CountOf(gathering.Prize).ShouldBeGreaterThanOrEqualTo(prizes + gathering.PrizeCount);
            game.Messages.ShouldContain(gathering.Closing);
        }
    }

    /// <summary>A gathering nobody took part in ends with its quiet line and no tokens.</summary>
    [Test]
    public void AnEmptyGatheringEndsQuietly()
    {
        GatheringInfo gathering = game.Services.Catalog.Gathering("Cider Day")!;
        game.World.Day = 66;
        game.World.Festival = gathering.Name;
        game.World.Derby.Clear();
        int prizes = player.Inventory.CountOf(gathering.Prize);

        game.Services.Festivals.Conclude(game.Context);

        game.Messages.ShouldContain(gathering.Quiet);
        player.Inventory.CountOf(gathering.Prize).ShouldBe(prizes);
    }

    /// <summary>Every rumor is written with care: a sender, a text that fits a letter, a small present that exists and conditions that name real things.</summary>
    [Test]
    public void TheRumorsAreAuthoredWithCare()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Rumors.Count.ShouldBeGreaterThanOrEqualTo(15);
        catalog.Rumors.Select(rumor => rumor.Id).Distinct().Count().ShouldBe(catalog.Rumors.Count);
        catalog.Rumors.Select(rumor => rumor.Text).Distinct().Count().ShouldBe(catalog.Rumors.Count);

        foreach (RumorInfo rumor in catalog.Rumors)
        {
            rumor.From.Length.ShouldBeInRange(1, 30, rumor.Id);
            rumor.Text.Length.ShouldBeInRange(40, 500, rumor.Id);
            rumor.Text.Contains('\u2014').ShouldBeFalse(rumor.Id);

            if (rumor.Gift is not null)
            {
                catalog.Items[rumor.Gift].Price.ShouldBeInRange(1, 160, rumor.Id);
            }

            if (rumor.Resident is not null)
            {
                catalog.Villager(rumor.Resident).ShouldNotBeNull(rumor.Id);
            }

            if (rumor.Island is not null)
            {
                catalog.Islands.ShouldContain(island => island.Id == rumor.Island, rumor.Id);
                rumor.Level.ShouldBeInRange(1, 3, rumor.Id);
            }

            if (rumor.Boss is not null)
            {
                catalog.Bosses.ShouldContain(boss => boss.Kind == rumor.Boss, rumor.Id);
            }
        }

        foreach (Season season in Enum.GetValues<Season>())
        {
            catalog.Rumors.Count(rumor => rumor.Season == season).ShouldBeGreaterThan(0, season.ToString());
        }
    }

    /// <summary>A letter only comes once the settlement stands as it describes, and does not come again within its rest.</summary>
    [Test]
    public void ARumorWaitsForTheTownToFitIt()
    {
        game.Arrive("marigold", "pell");
        game.World.Day = 3;
        game.World.Weather = Weather.Rain;

        PlanDays(80);

        game.World.Letters.ShouldContain(letter => letter.Text.Contains("bean poles"));
        game.World.Letters.Count(letter => letter.Text.Contains("bean poles")).ShouldBe(1, "it rests before it comes again");
        game.World.Letters.ShouldNotContain(letter => letter.Text.Contains("Twenty doors"));
        game.World.Letters.ShouldNotContain(letter => letter.Text.Contains("anvil"));
        game.World.Letters.ShouldNotContain(letter => letter.Text.Contains("island"));
    }

    /// <summary>Armor on someone's back, the outposts and the felled bosses each bring their own word.</summary>
    [Test]
    public void TheSettlementsDeedsAreRemarkedOn()
    {
        game.Arrive("bram", "isolde", "pyra");
        game.World.Day = 3;
        player.Armor = "buccaneer_coat";
        game.World.Count("outpost_corsair", 3);
        game.World.Count("outpost_cinder", 1);
        game.World.Count("boss_day_corsair_captain", 2);
        game.World.Count("bosses", 1);

        PlanDays(300);

        string[] told = [.. game.World.Letters.Select(letter => letter.Text)];
        told.ShouldContain(text => text.Contains("anvil"));
        told.ShouldContain(text => text.Contains("Corsair Cove"));
        told.ShouldContain(text => text.Contains("Cinder Isle"));
        told.ShouldContain(text => text.Contains("captain's fall"));
        told.ShouldNotContain(text => text.Contains("Mangrove Reach"));
        told.ShouldNotContain(text => text.Contains("tremors"));
    }

    /// <summary>The late missions come before the last, which stays the one about the residents, and each is finished by its own counter.</summary>
    [Test]
    public void TheLateMissionsLeadUpToTheLast()
    {
        IReadOnlyList<MissionInfo> missions = game.Services.Catalog.Missions;
        missions[^1].Counter.ShouldBe("residents");
        missions.Select(mission => mission.Title).Distinct().Count().ShouldBe(missions.Count);
        int sail = missions.ToList().FindIndex(mission => mission.Counter == "islands");
        sail.ShouldBeGreaterThan(missions.ToList().FindIndex(mission => mission.Counter == "upgrades" && mission.Target == 5));
        missions.Select(mission => mission.Counter).Skip(sail).Take(6).ShouldBe(["islands", "outposts", "bosses", "ship_level", "bounties", "companions"]);
        missions.Select(mission => mission.Counter).Skip(sail + 6).SkipLast(1).ShouldBe(["meal_warmth", "entered_heat", "ward_bosses", "morning_kinds", "talk_group", "dusk_kinds", "late_beds", "gleaned_kinds", "troubles_turned", "baits_used", "secrets", "visitor_gifts", "duos", "sets", "built_town_hall", "built_town_library", "built_harbour", "built_watchtower", "tev_weathered"]);

        game.World.Mission = sail;
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(sail, "no ship has reached an island");

        game.World.Count("islands");
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(sail + 1);
    }

    private void PlanDays(int days)
    {
        for (int day = 0; day < days; day++)
        {
            game.World.LettersToday = 0;
            game.World.EncountersToday = 0;
            game.World.Day++;
            game.Services.Scripted.PlanDay(game.Context);
        }
    }
}
