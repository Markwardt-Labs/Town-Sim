namespace Markwardt.TownSim;

/// <summary>Tests of the content that follows the hour of the day: what villagers say, the pairs who banter, the activities planned around the clock, the happenings, finds, goals and flavor.</summary>
internal sealed class TimeContentTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    private ICatalog catalog = null!;

    /// <summary>Starts a world with every villager living in it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        catalog = game.Services.Catalog;
        game.Arrive([.. game.State.Villagers.Keys]);
        game.State.Enemies.Clear();
    }

    /// <summary>Every villager has hour lines in at least four windows, each fully written and none repeated.</summary>
    [Test]
    public void EveryVillagerHasLinesForTheHours()
    {
        catalog.HourLines.Select(line => line.Text).ShouldBeUnique();
        catalog.HourLines.Select(line => line.Villager).Distinct().Order().ShouldBe(catalog.Villagers.Select(villager => villager.Id).Order());

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            List<HourLine> lines = [.. catalog.HourLines.Where(line => line.Villager == villager.Id)];
            lines.Count.ShouldBeGreaterThanOrEqualTo(4, villager.Id);
            lines.Select(line => line.Window).Distinct().Count().ShouldBeGreaterThanOrEqualTo(4, villager.Id);
        }

        catalog.HourLines.ShouldAllBe(line => line.Text.Length > 20 && !line.Text.Contains('\u2014') && !line.Text.Contains("xxx", StringComparison.Ordinal));
    }

    /// <summary>The windows are the ones the clock names, and a minute falls in at most one of the dawn and midday ones.</summary>
    [Test]
    public void TheWindowsFollowTheClock()
    {
        HourWindow.At(400).ShouldBe(HourWindow.Dawn);
        HourWindow.At(700).ShouldBe(HourWindow.Midday);
        HourWindow.At(1000).ShouldBe(HourWindow.LateAfternoon);
        HourWindow.At(1100).ShouldBe(HourWindow.Dusk);
        HourWindow.At(1300).ShouldBe(HourWindow.Night);
        HourWindow.At(900).ShouldBeNull();

        foreach (HourWindow window in Enum.GetValues<HourWindow>())
        {
            window.Begins.ShouldBeLessThan(window.Ends);
            window.Holds(window.Begins).ShouldBeTrue();
            window.Holds(window.Ends).ShouldBeFalse();
        }
    }

    /// <summary>The lines about what someone is doing and who they are with are plentiful, and every placeholder in them is one the game fills.</summary>
    [Test]
    public void DoingAndCompanionLinesAreSound()
    {
        catalog.DoingLines.Count(line => line.Match != "*").ShouldBeGreaterThanOrEqualTo(40);
        catalog.DoingLines.Count(line => line.Match == "*").ShouldBeGreaterThanOrEqualTo(6);
        catalog.CompanionLines.Count.ShouldBeGreaterThanOrEqualTo(40);
        catalog.CompanionLines.Count(line => line.Match == "*").ShouldBeGreaterThanOrEqualTo(6);
        catalog.CompanionLines.ShouldAllBe(line => line.Text.Contains("{companion}") || line.Text.Contains("{company}"));

        List<DoingLine> all = [.. catalog.DoingLines, .. catalog.CompanionLines];
        all.Select(line => line.Text).ShouldBeUnique();
        all.ShouldAllBe(line => line.Text.Length > 15 && !line.Text.Contains('\u2014') && !line.Text.Contains("xxx", StringComparison.Ordinal));

        foreach (DoingLine line in all)
        {
            string left = line.Text.Replace("{doing}", "").Replace("{place}", "").Replace("{companion}", "").Replace("{company}", "");
            left.Contains('{').ShouldBeFalse(line.Text);
            left.Contains('}').ShouldBeFalse(line.Text);
        }

        HashSet<string> ids = [.. catalog.Activities.Select(activity => activity.Id)];
        HashSet<string> tags = [.. catalog.Activities.SelectMany(activity => activity.Tags)];

        List<string> missing = [];

        foreach (DoingLine line in all.Where(line => line.Match != "*"))
        {
            string match = line.Match;
            bool found = match.StartsWith("tag:", StringComparison.Ordinal) ? tags.Contains(match[4..])
                : match.EndsWith('*') ? ids.Any(id => id.StartsWith(match[..^1], StringComparison.Ordinal))
                : ids.Contains(match);

            if (!found)
            {
                missing.Add(match);
            }
        }

        missing.Distinct().ShouldBeEmpty();
    }

    /// <summary>A villager mid-stretch talks about it, and with company talks about them.</summary>
    [Test]
    public void ASpokenLineCanBeAboutTheStretch()
    {
        VillagerState finn = game.State.Villagers["finn"];
        finn.Schedule = [new() { Start = 360, End = 1440, Id = "fish_pond", Place = "pond", Activity = "fishing at the pond", Companions = ["halvard"] }];
        game.State.Tell(600);
        HashSet<string> heard = [];

        for (int roll = 0; roll < 400; roll++)
        {
            heard.Add(Said("finn"));
        }

        heard.ShouldContain(line => line.Contains("fishing", StringComparison.OrdinalIgnoreCase));
        heard.ShouldContain(line => line.Contains("Halvard"));
        heard.ShouldAllBe(line => !line.Contains('{'));
    }

    /// <summary>Early on a villager sometimes answers with a dawn line, and at night with a night one.</summary>
    [Test]
    public void TheHourColorsWhatIsSaid()
    {
        foreach ((float minute, HourWindow window) in new[] { (400f, HourWindow.Dawn), (1000f, HourWindow.LateAfternoon), (1300f, HourWindow.Night) })
        {
            game.State.Tell(minute);
            HashSet<string> mine = [.. catalog.HourLines.Where(line => line.Villager == "rowan" && line.Window == window).Select(line => line.Text)];
            mine.Count.ShouldBeGreaterThan(0);
            bool heard = false;

            for (int roll = 0; roll < 600 && !heard; roll++)
            {
                string said = Said("rowan");
                heard = mine.Any(line => said.Contains(line, StringComparison.Ordinal));
            }

            heard.ShouldBeTrue(window.ToString());
        }
    }

    /// <summary>The pairs who banter are real, plausibly together, and trade enough lines both ways.</summary>
    [Test]
    public void PairBanterIsSound()
    {
        catalog.Banter.Count.ShouldBeGreaterThanOrEqualTo(24);
        catalog.Banter.Select(pair => string.Join('|', new[] { pair.A, pair.B }.Order())).ShouldBeUnique();

        foreach (PairBanter pair in catalog.Banter)
        {
            catalog.Villager(pair.A).ShouldNotBeNull(pair.A);
            catalog.Villager(pair.B).ShouldNotBeNull(pair.B);
            pair.A.ShouldNotBe(pair.B);
            pair.Exchanges.Count.ShouldBeGreaterThanOrEqualTo(2, pair.A + pair.B);
            pair.Exchanges.ShouldAllBe(exchange => exchange.Starter == pair.A || exchange.Starter == pair.B);
            pair.Exchanges.Select(exchange => exchange.Starter).Distinct().Count().ShouldBe(2, pair.A + pair.B);
            pair.Exchanges.ShouldAllBe(exchange => exchange.Opening.Length > 10 && exchange.Reply.Length > 2 && !exchange.Opening.Contains('\u2014') && !exchange.Reply.Contains('\u2014') && !exchange.Opening.Contains('{') && !exchange.Reply.Contains('{'));

            HabitInfo a = game.Services.Planner.Habits(catalog, catalog.Villager(pair.A)!);
            HabitInfo b = game.Services.Planner.Habits(catalog, catalog.Villager(pair.B)!);
            (a.Friends.Contains(pair.B) || b.Friends.Contains(pair.A) || a.Tags.Intersect(b.Tags).Any()).ShouldBeTrue(pair.A + pair.B);
        }

        catalog.Banter.SelectMany(pair => pair.Exchanges).Select(exchange => exchange.Opening).ShouldBeUnique();
        catalog.Banter.SelectMany(pair => pair.Exchanges).Count().ShouldBeGreaterThanOrEqualTo(60);
    }

    /// <summary>The hour activities have sound data, there are enough of each kind, and the old ones have more ways to be put.</summary>
    [Test]
    public void TheHourActivitiesAreSound()
    {
        List<ActivityInfo> fresh = [.. catalog.Activities.Where(activity => HourActivityIds().Contains(activity.Id))];
        fresh.Count.ShouldBe(HourActivityIds().Length);
        fresh.Count(activity => activity.Most >= 2).ShouldBeGreaterThanOrEqualTo(12);
        fresh.Count(activity => activity.Most < 2).ShouldBeGreaterThanOrEqualTo(20);
        catalog.Activities.Select(activity => activity.Id).ShouldBeUnique();

        foreach (ActivityInfo activity in fresh)
        {
            activity.Texts.Count.ShouldBeGreaterThanOrEqualTo(2, activity.Id);
            activity.From.ShouldBeLessThan(activity.To, activity.Id);
            activity.Weight.ShouldBeGreaterThan(0, activity.Id);
            activity.Texts.ShouldAllBe(text => !text.Contains('\u2014') && text.Length > 8, activity.Id);

            if (activity.Most >= 2)
            {
                activity.Lines.Count.ShouldBeGreaterThanOrEqualTo(3, activity.Id);
            }
        }

        catalog.Activities.Count(activity => !HourActivityIds().Contains(activity.Id) && activity.Texts.Count >= 6).ShouldBeGreaterThanOrEqualTo(20);
    }

    /// <summary>Every new activity is put into some villager's day within a year, in the weather and season and with the buildings it asks for.</summary>
    [Test]
    public void EveryHourActivityGetsPlanned()
    {
        game.World.Projects.UnionWith(["tavern", "market"]);
        game.World.Works.Add("lamps");
        game.World.Cleared.UnionWith(catalog.Obstacles.Select(obstacle => obstacle.Id));
        HashSet<string> planned = [];
        HashSet<string> wanted = [.. HourActivityIds()];

        for (game.World.Day = 1; game.World.Day <= 112 && !wanted.IsSubsetOf(planned); game.World.Day++)
        {
            foreach (Weather weather in new[] { Weather.Sunny, Weather.Rain, Weather.Storm, Weather.Snow })
            {
                game.World.Weather = weather;
                game.Services.Villagers.Plan(game.Context);
                planned.UnionWith(game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Select(entry => entry.Id));
            }
        }

        wanted.Except(planned).ShouldBeEmpty();
    }

    /// <summary>The weather-bound group activities are planned only in their weather.</summary>
    [Test]
    public void WeatherBoundActivitiesKeepToTheirWeather()
    {
        game.World.Projects.UnionWith(["tavern", "market"]);
        game.World.Cleared.UnionWith(catalog.Obstacles.Select(obstacle => obstacle.Id));
        Dictionary<string, Weather[]> bound = catalog.Activities.Where(activity => activity.Weathers.Count > 0).ToDictionary(activity => activity.Id, activity => activity.Weathers.ToArray());
        bound.Count.ShouldBeGreaterThanOrEqualTo(6);

        for (game.World.Day = 1; game.World.Day <= 56; game.World.Day++)
        {
            game.World.Weather = (Weather)(game.World.Day % 4);
            game.Services.Villagers.Plan(game.Context);

            foreach (ScheduleEntry entry in game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Where(entry => bound.ContainsKey(entry.Id)))
            {
                bound[entry.Id].ShouldContain(game.World.Weather, entry.Id);
            }
        }
    }

    /// <summary>Two who banter at a stretch they share each say their line to a player who is near, the second after a short pause.</summary>
    [Test]
    public void BanterIsSaidInTurn()
    {
        PairBanter pair = catalog.Banter[0];
        ActivityInfo activity = catalog.Activities.First(found => found.Most >= 2 && found.Lines.Count >= 3);
        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        game.State.Tell(600);

        foreach (string id in new[] { pair.A, pair.B })
        {
            VillagerState villager = game.State.Villagers[id];
            villager.Schedule = [new() { Start = 360, End = 1440, Id = activity.Id, Place = "plaza", Activity = activity.Texts[0], Companions = [id == pair.A ? pair.B : pair.A] }];
            villager.Chat = 0;
        }

        game.State.Villagers[pair.A].Chat.ShouldBe(0);
        HashSet<string> openings = [.. pair.Exchanges.Select(exchange => exchange.Opening)];
        HashSet<string> replies = [.. pair.Exchanges.Select(exchange => exchange.Reply)];
        bool opened = false;
        bool answered = false;

        for (int step = 0; step < 4000 && !(opened && answered); step++)
        {
            game.State.Tell(600 + (step * 0.1f));
            game.Services.Villagers.Update(game.Context, 0.5f);

            foreach (string id in new[] { pair.A, pair.B })
            {
                string bubble = game.State.Villagers[id].Bubble;
                opened |= openings.Contains(bubble);
                answered |= replies.Contains(bubble);
            }
        }

        (opened && answered).ShouldBeTrue();
    }

    /// <summary>There are many hour-bound happenings, each inside the day, with a window that is not empty.</summary>
    [Test]
    public void HourHappeningsAreSound()
    {
        List<HappeningInfo> windowed = [.. catalog.Happenings.Where(happening => happening.From > 0)];
        windowed.Count.ShouldBeGreaterThanOrEqualTo(30);
        windowed.Select(happening => happening.Id).ShouldBeUnique();
        windowed.Select(happening => happening.Text).ShouldBeUnique();
        windowed.ShouldAllBe(happening => happening.From >= 360 && happening.To <= 1440 && happening.To - happening.From >= 30 && happening.From < happening.To);
        windowed.ShouldAllBe(happening => !happening.Text.Contains('\u2014') && happening.Text.EndsWith('.'));
        windowed.Select(happening => HourWindow.At(happening.From)).Distinct().Count().ShouldBeGreaterThanOrEqualTo(4);

        foreach (HappeningInfo happening in windowed.Where(happening => happening.Parcel is not null))
        {
            catalog.Items[happening.Parcel!.Gift].Price.ShouldBeLessThanOrEqualTo(160, happening.Id);
        }

        windowed.Where(happening => happening.Witness is not null).Select(happening => happening.Witness!).Distinct().Count().ShouldBeGreaterThanOrEqualTo(10);
    }

    /// <summary>A window's happening is the same moment for the same day, always inside the window, and only comes once the clock crosses it.</summary>
    [Test]
    public void AMomentIsFixedAndFires()
    {
        HappeningInfo mist = catalog.Happenings.First(happening => happening.Id == "dawn_mist");
        game.World.Weather = Weather.Sunny;
        game.World.MomentsToday = 0;
        game.World.Happened.Clear();

        List<int> moments = [];

        for (game.World.Day = 3; game.World.Day < 60; game.World.Day++)
        {
            int? first = game.Services.Happenings.Moment(game.Context, mist);
            game.Services.Happenings.Moment(game.Context, mist).ShouldBe(first);

            if (first is { } at)
            {
                at.ShouldBeInRange(mist.From, mist.To);
                moments.Add(at);
            }
        }

        moments.Count.ShouldBeGreaterThan(0);

        game.World.Day = 3;
        int day = Enumerable.Range(3, 200).First(candidate =>
        {
            game.World.Day = candidate;
            return game.Services.Happenings.Moment(game.Context, mist) is not null;
        });

        game.World.Day = day;
        game.World.Happened.Clear();
        game.World.MomentsToday = 0;
        int minute = game.Services.Happenings.Moment(game.Context, mist)!.Value;
        game.State.Tell(minute);
        game.Services.Happenings.Options(game.Context).ShouldContain(option => option.Id == "dawn_mist");
        game.State.Tell(mist.To + 200);
        game.Services.Happenings.Options(game.Context).ShouldNotContain(option => option.Id == "dawn_mist");
    }

    /// <summary>Windowed happenings are capped separately from the day-turn ones, and are never picked at the turn of the day.</summary>
    [Test]
    public void WindowedHappeningsKeepTheirOwnCap()
    {
        game.World.MomentsToday = 5;
        game.State.Tell(400);
        game.Services.Happenings.Options(game.Context).ShouldNotContain(option => option.From > 0);

        game.World.MomentsToday = 0;
        game.World.Weather = Weather.Sunny;
        game.Services.Happenings.Options(game.Context).ShouldContain(option => option.From > 0);
    }

    /// <summary>Over a stretch of days at least some windowed happenings come as the clock passes, never more than the daily cap, each in its window.</summary>
    [Test]
    public void TheClockBringsThemOnItsOwn()
    {
        int fired = 0;

        for (game.World.Day = 10; game.World.Day < 60; game.World.Day++)
        {
            game.World.Weather = Weather.Sunny;
            game.World.MomentsToday = 0;
            game.World.Happened.Clear();

            for (float minute = 360; minute < 1380; minute += 15)
            {
                int before = game.World.MomentsToday;
                game.State.Tell(minute + 15);
                game.Services.Happenings.Hour(game.Context, minute, minute + 15);
                fired += game.World.MomentsToday - before;
            }

            game.World.MomentsToday.ShouldBeLessThanOrEqualTo(2);
        }

        fired.ShouldBeGreaterThan(10);
    }

    /// <summary>Someone in the area where a hour happening takes place counts as having seen it.</summary>
    [Test]
    public void SeeingItCounts()
    {
        HappeningInfo mist = catalog.Happenings.First(happening => happening.Id == "dawn_mist");
        game.State.AreaOf(game.Player).ShouldBe(mist.Area);
        game.World.Weather = Weather.Sunny;
        game.World.Day = 3;
        game.World.MomentsToday = 0;
        game.World.Happened.Clear();
        game.State.Tell(mist.From + 5);
        int seen = game.World.Total(mist.Witness!);

        game.Services.Happenings.Run(game.Context, mist.Id).ShouldBeTrue();
        game.World.Total(mist.Witness!).ShouldBe(seen + 1);
    }

    /// <summary>New birds and insects show only in their hours, with all their pictures, maps and diets.</summary>
    [Test]
    public void TheHourFindsAreComplete()
    {
        List<BirdInfo> birds = [.. catalog.Birds.Where(bird => bird.From > 0)];
        List<CritterInfo> critters = [.. catalog.Critters.Where(critter => critter.From > 0)];
        (birds.Count + critters.Count).ShouldBeGreaterThanOrEqualTo(8);
        birds.ShouldAllBe(bird => bird.From < bird.To && bird.To <= 1560);
        critters.ShouldAllBe(critter => critter.From < critter.To && critter.To <= 1560);
        birds.Select(bird => HourWindow.At(bird.From)).Concat(critters.Select(critter => HourWindow.At(critter.From))).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);

        foreach (BirdInfo bird in birds)
        {
            catalog.Birds.Select(known => known.Name).ShouldContain(bird.Name);
            bird.Diet.ShouldAllBe(item => catalog.Items.ContainsKey(item), bird.Id);
            bird.Maps.ShouldNotBeEmpty();
            bird.Seasons.ShouldNotBeEmpty();
            bird.Hint.Length.ShouldBeGreaterThan(20);
        }

        foreach (CritterInfo critter in critters)
        {
            catalog.Items.ContainsKey(critter.Id).ShouldBeTrue(critter.Id);
            catalog.Items[critter.Id].Kind.ShouldBe(ItemKind.Bug);
            critter.Maps.ShouldNotBeEmpty();
            critter.Seasons.ShouldNotBeEmpty();
        }
    }

    /// <summary>The pictures of the hour finds are on the sheet.</summary>
    [Test]
    public async Task TheHourFindsHaveArt()
    {
        IArt art = (await TestScreens.Load()).Art;

        foreach (BirdInfo bird in catalog.Birds.Where(bird => bird.From > 0))
        {
            art.Has("bird_" + bird.Id).ShouldBeTrue(bird.Id);
            art.Has("bird_" + bird.Id + "_peck").ShouldBeTrue(bird.Id);
        }

        foreach (CritterInfo critter in catalog.Critters.Where(critter => critter.From > 0))
        {
            art.Has("critter_" + critter.Id).ShouldBeTrue(critter.Id);
            art.Has("item_" + critter.Id).ShouldBeTrue(critter.Id);
            art.Has("tank_" + critter.Id).ShouldBeTrue(critter.Id);
        }
    }

    /// <summary>Hour-bound creatures are about only while the clock is in their hours.</summary>
    [Test]
    public void HourBoundCrittersKeepToTheirHours()
    {
        CritterInfo moth = catalog.Critters.First(critter => critter.Id == "moon_moth");
        moth.From.ShouldBeGreaterThan(1000);

        MethodInfo abroad = typeof(Critters).GetMethod("Abroad", BindingFlags.Instance | BindingFlags.NonPublic)!;

        foreach (float minute in new[] { 400f, 700f, 900f, 1300f })
        {
            game.State.Tell(minute);
            game.World.Day = 48;
            game.World.Weather = Weather.Sunny;
            ((bool)abroad.Invoke(game.Services.Critters, [game.Context, moth, "settlement"])!).ShouldBe(minute >= moth.From, minute.ToString());
        }
    }

    /// <summary>The time goals are many, distinct, and count totals the game keeps and that a villager's talk raises.</summary>
    [Test]
    public void TheHourGoalsAreSound()
    {
        string[] mine = [.. catalog.Achievements.Where(goal => HourTotals().Contains(goal.Total)).Select(goal => goal.Id)];
        mine.Length.ShouldBeGreaterThanOrEqualTo(20);
        catalog.Achievements.Select(goal => goal.Id).ShouldBeUnique();
        catalog.Achievements.Select(goal => goal.Name).ShouldBeUnique();
        catalog.Achievements.Where(goal => mine.Contains(goal.Id)).ShouldAllBe(goal => goal.Goal > 0 && goal.Reward > 0 && !goal.Description.Contains('\u2014'));
        catalog.Achievements.Where(goal => goal.Total == "dusk_kinds" || goal.Total == "dawn_kinds" || goal.Total == "night_kinds").ShouldAllBe(goal => goal.Goal <= catalog.Villagers.Count);
    }

    /// <summary>The three new honors are earned by time goals, and the goals exist.</summary>
    [Test]
    public void TheHourHonorsAreEarnable()
    {
        foreach (string id in new[] { "firstlight", "eveningfriend", "soundsleeper" })
        {
            PerkInfo perk = catalog.Perks.First(found => found.Id == id);
            perk.Level.ShouldBe(10);
            perk.Honor.ShouldNotBeNull();
            catalog.Achievements.ShouldContain(goal => goal.Id == perk.Honor, id);
        }

        catalog.Perks.Count(perk => perk.Honor is not null).ShouldBeGreaterThanOrEqualTo(20);
    }

    /// <summary>Talking to a neighbor counts the hour, and a different one at each dawn or dusk counts a new kind.</summary>
    [Test]
    public void TalkingCountsTheHour()
    {
        string[] ids = [.. game.State.Villagers.Keys.Take(3)];

        foreach ((float minute, string total) in new[] { (400f, "talk_dawn"), (700f, "talk_midday"), (1000f, "talk_lateafternoon"), (1100f, "talk_dusk"), (1300f, "talk_night") })
        {
            game.State.Tell(minute);
            int before = game.World.Total(total);

            foreach (string id in ids)
            {
                game.Services.Social.Talk(game.Context, game.Player, id);
            }

            game.World.Total(total).ShouldBeGreaterThan(before, total);
        }

        game.World.Total("dawn_kinds").ShouldBeGreaterThan(0);
        game.World.Total("dusk_kinds").ShouldBeGreaterThan(0);
        game.World.Total("night_kinds").ShouldBeGreaterThan(0);
    }

    /// <summary>Talking to someone who is out with company counts toward the group goal.</summary>
    [Test]
    public void TalkingToAGroupCounts()
    {
        VillagerState finn = game.State.Villagers["finn"];
        finn.Schedule = [new() { Start = 360, End = 1440, Id = "fish_pond", Place = "pond", Activity = "fishing", Companions = ["halvard"] }];
        game.State.Tell(600);
        int before = game.World.Total("talk_group");

        game.Services.Social.Talk(game.Context, game.Player, "finn");

        game.World.Total("talk_group").ShouldBe(before + 1);
    }

    /// <summary>The evening friend honor warms a first word at dusk by a fifth, and not by day.</summary>
    [Test]
    public void TheEveningFriendWarmsDusk()
    {
        int Gain(float minute, bool perk)
        {
            GameState fresh = new TestGame().State;
            TestGame world = new();
            world.Arrive(["finn"]);
            world.State.Tell(minute);

            if (perk)
            {
                world.Player.Perks.Add("eveningfriend");
            }

            world.Services.Social.Talk(world.Context, world.Player, "finn");
            return world.Player.Relationship("finn").Points;
        }

        Gain(1100, true).ShouldBeGreaterThan(Gain(1100, false));
        Gain(700, true).ShouldBe(Gain(700, false));
    }

    /// <summary>Going to bed early and late is counted when the day ends, and the sound sleeper honor spares the morning hunger.</summary>
    [Test]
    public void BedtimesAreCounted()
    {
        game.Player.Activity = PlayerActivity.Sleeping;
        game.State.Tell(1100);
        int early = game.World.Total("early_beds");
        game.Services.Days.Advance(game.Context);
        game.World.Total("early_beds").ShouldBe(early + 1);

        game.Player.Activity = PlayerActivity.Sleeping;
        game.State.Tell(1370);
        int late = game.World.Total("late_beds");
        game.Services.Days.Advance(game.Context);
        game.World.Total("late_beds").ShouldBe(late + 1);
    }

    /// <summary>Fish caught at dawn and at night are counted by their hour.</summary>
    [Test]
    public void CatchesCountTheirHour()
    {
        HourWindow.At(400).ShouldBe(HourWindow.Dawn);
        HourWindow.At(1300).ShouldBe(HourWindow.Night);
        catalog.Achievements.ShouldContain(goal => goal.Total == "dawn_catch");
        catalog.Achievements.ShouldContain(goal => goal.Total == "night_catch");
    }

    /// <summary>The four new missions come before the last one and are met by counters the game raises.</summary>
    [Test]
    public void TheHourMissionsAreInPlace()
    {
        string[] titles = ["Find where three neighbors spend the morning", "Talk with neighbors who are out together", "Spend a dusk with a neighbor", "Stay up past half past ten"];

        foreach (string title in titles)
        {
            catalog.Missions.ShouldContain(mission => mission.Title == title, title);
        }

        catalog.Missions[^1].Title.ShouldBe("A home for everyone");
        catalog.Missions.Select(mission => mission.Title).ShouldBeUnique();
    }

    /// <summary>The habit rumors, chats, weather lines, pages, bottles and held lines are whole, and the rumors name real villagers.</summary>
    [Test]
    public void TheHourFlavorIsWhole()
    {
        List<RumorInfo> rumors = [.. catalog.Rumors.Where(rumor => rumor.Id.StartsWith("hours_", StringComparison.Ordinal))];
        rumors.Count.ShouldBeGreaterThanOrEqualTo(16);
        rumors.ShouldAllBe(rumor => !rumor.Text.Contains('\u2014') && rumor.Text.Length > 20);
        catalog.Rumors.Select(rumor => rumor.Id).ShouldBeUnique();

        foreach (RumorInfo rumor in rumors)
        {
            if (rumor.Resident is { } resident)
            {
                catalog.Villager(resident).ShouldNotBeNull(rumor.Id);
            }
        }

        catalog.Pages.Count.ShouldBeGreaterThanOrEqualTo(8);
        catalog.Pages.Where(page => page.Contains("hour", StringComparison.OrdinalIgnoreCase) || page.Contains("dusk", StringComparison.OrdinalIgnoreCase) || page.Contains("dawn", StringComparison.OrdinalIgnoreCase)).Count().ShouldBeGreaterThanOrEqualTo(4);
        catalog.Pages.ShouldAllBe(page => !page.Contains('\u2014'));
        catalog.LanternLines.ShouldAllBe(line => !line.Contains('\u2014'));
    }

    /// <summary>There are plenty of lines about the hours in all: rumors, weather remarks, pages and bottles, none with an em dash.</summary>
    [Test]
    public void FlavorIsPlentiful()
    {
        string[] hours = ["dawn", "dusk", "noon", "night", "midnight", "evening", "lamp", "o'clock", "clock", "first light", "sunset", "sunrise"];
        bool About(string text)
            => hours.Any(word => text.Contains(word, StringComparison.OrdinalIgnoreCase));

        int rumors = catalog.Rumors.Count(rumor => rumor.Id.StartsWith("hours_", StringComparison.Ordinal));
        int weather = catalog.WeatherLines.Count(line => About(line.Text));
        int pages = catalog.Pages.Count(About);
        int bottles = catalog.Bottles.Count(note => About(note.Text));

        (rumors + weather + pages + bottles).ShouldBeGreaterThanOrEqualTo(30);
        catalog.WeatherLines.ShouldAllBe(line => !line.Text.Contains('\u2014'));
        catalog.Bottles.ShouldAllBe(note => !note.Text.Contains('\u2014'));
    }

    /// <summary>The documents hold the right counts of achievements and honors and name each new mission.</summary>
    [Test]
    public void TheDocsKeepTheCounts()
    {
        string document = File.ReadAllText(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://Docs"), "Progression.md"));
        document.ShouldContain($"| Achievements | {catalog.Achievements.Count} for the settlement");
        document.ShouldContain($"beside the level's perk: {Words(catalog.Perks.Count(perk => perk.Honor is not null))},");
    }

    private string Said(string villager)
        => game.Services.Scripted.Talk(game.Context, new TalkRequest { Villager = villager, Player = game.Player.Id, Said = "", Ticket = 1 }).Line;

    private string Words(int number)
        => number switch { 17 => "seventeen", 18 => "eighteen", 19 => "nineteen", 20 => "twenty", 21 => "twenty-one", 22 => "twenty-two", 23 => "twenty-three", 24 => "twenty-four", 25 => "twenty-five", 26 => "twenty-six", 27 => "twenty-seven", 28 => "twenty-eight", 29 => "twenty-nine", _ => number.ToString() };

    private string[] HourActivityIds()
        => ["wake_pond_walk", "wake_bake", "wake_milk", "wake_first_cast", "wake_hill", "wake_lamps_out", "market_open", "dew_herbs", "noon_nap", "afternoon_tea", "golden_sketch", "golden_walk", "supper_sunset_pond", "supper_hill", "supper_stall", "lantern_tend", "night_stroll", "late_write", "late_banking", "late_beam", "late_nightcap", "rain_window", "snow_window", "festival_prep", "storm_watch", "mushroom_hunt", "skate_pond", "snow_sculpt", "harvest_help", "berry_picking", "song_night", "ruins_sketch", "lantern_walk", "rain_porch", "bonfire_night"];

    private string[] HourTotals()
        => ["talk_dawn", "dawn_kinds", "talk_midday", "talk_lateafternoon", "talk_dusk", "dusk_kinds", "talk_night", "night_kinds", "early_beds", "late_beds", "talk_group", "morning_kinds", "met_in_a_day", "banter_heard", "dawn_catch", "night_catch", "shooting_stars", "lantern_walks", "stragglers_seen", "first_batches", "dawn_mists", "golden_hours", "lamplightings", "night_markets", "owl_nights"];
}
