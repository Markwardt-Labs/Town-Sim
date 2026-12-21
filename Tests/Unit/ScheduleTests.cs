namespace Markwardt.TownSim;

/// <summary>Tests of the timed plans that villagers live by: how they are put together, how they vary, who goes together and where.</summary>
internal sealed class ScheduleTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world with every villager living in it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive([.. game.State.Villagers.Keys]);
        game.State.Enemies.Clear();
    }

    /// <summary>The same world on the same day always gives the same plans, and another day gives other ones.</summary>
    [Test]
    public void PlansAreFixedByTheWorldAndTheDay()
    {
        Dictionary<string, string> first = Plans();
        Plans().ShouldBe(first);

        game.World.Day++;
        Dictionary<string, string> next = Plans();

        next.Count(pair => pair.Value != first[pair.Key]).ShouldBeGreaterThan(30);

        game.World.Day--;
        game.World.Seed++;

        Plans().Count(pair => pair.Value != first[pair.Key]).ShouldBeGreaterThan(30);
    }

    /// <summary>Over a week each villager is somewhere different, with a different pattern of places each day.</summary>
    [Test]
    public void EveryVillagerVariesTheirWeek()
    {
        Dictionary<string, HashSet<string>> days = game.State.Villagers.Keys.ToDictionary(id => id, _ => new HashSet<string>());
        Dictionary<string, HashSet<string>> places = game.State.Villagers.Keys.ToDictionary(id => id, _ => new HashSet<string>());

        for (game.World.Day = 1; game.World.Day <= 7; game.World.Day++)
        {
            game.Services.Villagers.Plan(game.Context);

            foreach (VillagerState villager in game.State.Villagers.Values)
            {
                days[villager.Id].Add(string.Join(',', villager.Schedule.Select(entry => entry.Place).Distinct().Order()));
                places[villager.Id].UnionWith(villager.Schedule.Select(entry => entry.Place));
            }
        }

        foreach (string id in days.Keys)
        {
            days[id].Count.ShouldBeGreaterThanOrEqualTo(4, id);
            places[id].Count.ShouldBeGreaterThanOrEqualTo(8, id);
        }
    }

    /// <summary>Whatever the weather, the day is stretches of 30 to 150 minutes from 6:00 to bedtime, in order with no gaps, ending at home.</summary>
    [Test]
    public void EveryDayIsWholeAndEndsHome()
    {
        foreach (Weather weather in Enum.GetValues<Weather>())
        {
            game.World.Weather = weather;

            for (game.World.Day = 1; game.World.Day <= 3; game.World.Day++)
            {
                game.Services.Villagers.Plan(game.Context);

                foreach (VillagerState villager in game.State.Villagers.Values)
                {
                    string told = $"{villager.Id} {weather} {game.World.Day}";
                    List<ScheduleEntry> day = villager.Schedule;
                    day[0].Start.ShouldBe(360, told);
                    day[^1].End.ShouldBe(1440, told);
                    day[^1].Place.ShouldBe("home", told);
                    day[^1].Start.ShouldBeInRange(1260, 1380, told);
                    day.Count.ShouldBeInRange(8, 15, told);
                    day.Take(day.Count - 1).ShouldAllBe(entry => entry.End - entry.Start >= 30 && entry.End - entry.Start <= 150, told);

                    for (int index = 1; index < day.Count; index++)
                    {
                        day[index].Start.ShouldBe(day[index - 1].End, told);
                    }
                }
            }
        }
    }

    /// <summary>Night owls keep later hours than early birds.</summary>
    [Test]
    public void NightOwlsTurnInLate()
    {
        game.Services.Villagers.Plan(game.Context);

        game.State.Villagers["ione"].Schedule[^1].Start.ShouldBe(1380);
        game.State.Villagers["finn"].Schedule[^1].Start.ShouldBeLessThan(1330);
        game.State.Villagers["rowan"].Schedule[^1].Start.ShouldBe(1320);
    }

    /// <summary>Every place in a plan is one the map has, whatever the season, weather or buildings.</summary>
    [Test]
    public void PlansOnlyUseWhatExists()
    {
        game.World.Projects.Add("tavern");
        game.World.Cleared.UnionWith(game.Services.Catalog.Obstacles.Select(obstacle => obstacle.Id));

        for (game.World.Day = 1; game.World.Day <= 10; game.World.Day++)
        {
            game.World.Weather = (Weather)(game.World.Day % 4);
            game.Services.Villagers.Plan(game.Context);
            VenueSet venues = new Venues(game.Services.Pathfinder).Open(game.Context);
            venues.Landmarks.ShouldNotBeEmpty();

            foreach (ScheduleEntry entry in game.State.Villagers.Values.SelectMany(villager => villager.Schedule))
            {
                Known(venues, entry.Place).ShouldBeTrue(entry.Place);
            }
        }
    }

    /// <summary>Everyone named as company has the same stretch naming the others, and groups are of two to four.</summary>
    [Test]
    public void GroupsAreMirrored()
    {
        int groups = 0;
        HashSet<string> kinds = [];

        for (game.World.Day = 1; game.World.Day <= 6; game.World.Day++)
        {
            game.World.Projects.Add("tavern");
            game.Services.Villagers.Plan(game.Context);
            Mirrored();

            foreach (VillagerState villager in game.State.Villagers.Values)
            {
                foreach (ScheduleEntry entry in villager.Schedule.Where(entry => entry.Companions.Count > 0))
                {
                    groups++;
                    kinds.Add(entry.Id);
                    entry.Companions.Count.ShouldBeInRange(1, 3);
                }
            }
        }

        groups.ShouldBeGreaterThan(120);
        kinds.Count.ShouldBeGreaterThan(12);
    }

    /// <summary>What opens up or is built brings new things to do on the next plan, and nothing is planned at what is not there.</summary>
    [Test]
    public void NewPlacesBringNewDays()
    {
        List<ScheduleEntry> Week()
        {
            List<ScheduleEntry> all = [];

            for (game.World.Day = 1; game.World.Day <= 7; game.World.Day++)
            {
                game.Services.Villagers.Plan(game.Context);
                all.AddRange(game.State.Villagers.Values.SelectMany(villager => villager.Schedule));
            }

            return all;
        }

        List<ScheduleEntry> before = Week();
        before.Any(entry => entry.Place == "tavern" || entry.Place == "building:workshop" || Opened.Contains(entry.Id)).ShouldBeFalse();

        game.World.Projects.Add("tavern");
        game.World.Cleared.UnionWith(game.Services.Catalog.Obstacles.Select(obstacle => obstacle.Id));
        Cell site = game.At("settlement", 10, 10);
        game.Farm.Buildings.Add(new BuildingState { Id = "workshop", Sprite = "workshop", X = site.X, Y = site.Y, Width = 4, Height = 3 });
        List<ScheduleEntry> after = Week();

        after.Count(entry => entry.Place == "tavern").ShouldBeGreaterThan(40);
        after.Count(entry => entry.Place == "tavern" && entry.Companions.Count > 0).ShouldBeGreaterThan(10);
        after.ShouldContain(entry => entry.Place == "building:workshop");
        after.ShouldContain(entry => entry.Id == "fish_river" || entry.Id == "fish_river_together");
        after.ShouldContain(entry => entry.Id == "forage_forest" || entry.Id == "forage_together");
        after.Any(entry => entry.Id.StartsWith("hike_highlands", StringComparison.Ordinal)).ShouldBeTrue();
    }

    /// <summary>A villager nobody wrote habits for, who has only a routine, still has a whole day with company.</summary>
    [Test]
    public void ANewcomerWithOnlyARoutineHasAFullDay()
    {
        VillagerInfo template = game.Services.Catalog.Villager("rowan")!;
        VillagerInfo newcomer = template with { Id = "newcomer", Name = "Newcomer", Role = "Cobbler", Routine = [new(DayPhase.Morning, "work", "stitching soles"), new(DayPhase.Afternoon, "market", "selling boots at the market"), new(DayPhase.Evening, "tavern", "telling tall tales"), new(DayPhase.Evening, "home", "oiling leather")] };
        List<VillagerInfo> cast = [.. game.Services.Catalog.Villagers, newcomer];
        HabitInfo habits = game.Services.Planner.Habits(game.Services.Catalog, newcomer);

        habits.Tags.ShouldNotBeEmpty();
        habits.Tags.ShouldContain("trading");

        for (game.World.Day = 1; game.World.Day <= 5; game.World.Day++)
        {
            List<ScheduleEntry> day = game.Services.Planner.Compose(game.Context, cast)["newcomer"];

            day[0].Start.ShouldBe(360);
            day[^1].End.ShouldBe(1440);
            day.Count.ShouldBeInRange(8, 15);
            day.Select(entry => entry.Place).Distinct().Count().ShouldBeGreaterThan(3);
            day.ShouldAllBe(entry => entry.Activity.Length > 0);
        }

        game.Services.Planner.Compose(game.Context, cast).Count.ShouldBe(cast.Count);
    }

    /// <summary>The villagers from the far islands live in the valley once they have come, with days like anyone else's, and go about with one another.</summary>
    [Test]
    public void IslandersPairUpToo()
    {
        HashSet<string> islanders = [.. game.Services.Catalog.Villagers.Where(villager => villager.Island is not null).Select(villager => villager.Id)];
        islanders.Count.ShouldBe(12);
        int together = 0;

        VenueSet venues = new Venues(game.Services.Pathfinder).Open(game.Context);

        for (game.World.Day = 1; game.World.Day <= 8; game.World.Day++)
        {
            game.Services.Villagers.Plan(game.Context);

            foreach (string id in islanders)
            {
                game.State.Villagers[id].Schedule.Count.ShouldBeInRange(8, 15);
                game.State.Villagers[id].Schedule.ShouldAllBe(entry => Known(venues, entry.Place));
                together += game.State.Villagers[id].Schedule.Count(entry => entry.Companions.Any(islanders.Contains));
            }
        }

        together.ShouldBeGreaterThan(8);
    }

    /// <summary>Storms and snow keep everyone to their homes, the tavern and indoor places, rain adds what has a roof, and a fair day takes them out.</summary>
    [Test]
    public void TheWeatherDecidesWhereTheyGo()
    {
        game.World.Projects.Add("tavern");
        string[] indoors = ["home", "tavern", "building:greenhouse", "player_home"];

        foreach (Weather weather in (ReadOnlySpan<Weather>)[Weather.Storm, Weather.Snow])
        {
            game.World.Weather = weather;
            game.Services.Villagers.Plan(game.Context);

            game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Select(entry => entry.Place).Distinct().ShouldBeSubsetOf(indoors);
            game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Count(entry => entry.Place == "tavern").ShouldBeGreaterThan(10);
        }

        game.World.Weather = Weather.Rain;
        game.Services.Villagers.Plan(game.Context);
        List<string> wet = [.. game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Select(entry => entry.Place).Distinct()];

        wet.ShouldNotContain("pond");
        wet.ShouldNotContain("forest_edge");
        wet.ShouldContain("tavern");

        game.World.Weather = Weather.Sunny;
        game.Services.Villagers.Plan(game.Context);
        game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Select(entry => entry.Place).ShouldContain("pond");
    }

    /// <summary>A festival fills the evening and the villagers are home after it, and nobody is left naming company that has been called away.</summary>
    [Test]
    public void AFestivalReplacesTheEvening()
    {
        game.World.Day = 20;
        game.Services.Villagers.Plan(game.Context);
        game.World.Festival = "Potluck";
        game.Services.Festivals.Gather(game.Context, "plaza");
        Mirrored();

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            List<ScheduleEntry> evening = [.. villager.Schedule.Where(entry => entry.End > 1080)];
            evening.Select(entry => entry.Place).ShouldBe(["plaza", "home"], villager.Id);
            evening[0].Start.ShouldBe(1080);
            evening.ShouldAllBe(entry => entry.Companions.Count == 0);
            villager.Schedule[^1].End.ShouldBe(1440);
        }
    }

    /// <summary>A spouse has breakfast, supper and the night at the players' home, and is not drawn into company for them.</summary>
    [Test]
    public void ASpouseKeepsTheHome()
    {
        game.State.Villagers["finn"].Partner = game.Player.Id;
        game.Player.Relationship("finn").Status = RelationshipStatus.Married;

        for (game.World.Day = 1; game.World.Day <= 6; game.World.Day++)
        {
            game.Services.Villagers.Plan(game.Context);
            List<ScheduleEntry> day = game.State.Villagers["finn"].Schedule;

            day[0].Place.ShouldBe("player_home");
            day[^1].Place.ShouldBe("player_home");
            day.Where(entry => entry.Place == "player_home").ShouldAllBe(entry => entry.Companions.Count == 0);
            day.Count(entry => entry.Place == "player_home").ShouldBe(3);
            Mirrored();
        }
    }

    /// <summary>The storyteller's schedule replaces what its phases name, by time, and whoever shared a stretch that goes is no longer named by the rest.</summary>
    [Test]
    public void ADirectedScheduleReplacesByTimeRange()
    {
        VillagerState together = null!;

        for (game.World.Day = 1; game.World.Day <= 10 && together is null; game.World.Day++)
        {
            game.Services.Villagers.Plan(game.Context);
            together = game.State.Villagers.Values.FirstOrDefault(villager => villager.Schedule.Any(entry => entry.Companions.Count > 0 && entry.Start >= 360 && entry.Start < 720))!;
        }

        together.ShouldNotBeNull();
        List<ScheduleEntry> evening = [.. together.Schedule.Where(entry => entry.Start >= 1080)];

        game.Services.Director.SetSchedule(game.Context, together.Id, [new ScheduleEntry { Phase = DayPhase.Morning, Place = "pond", Activity = "fishing" }, new ScheduleEntry { Phase = DayPhase.Morning, Place = "well", Activity = "resting" }]).ShouldBe("Planned 2 entries.");

        together.Schedule.Where(entry => entry.Start < 720).Select(entry => (entry.Start, entry.End, entry.Place)).ShouldBe([(360, 540, "pond"), (540, 720, "well")]);
        together.Schedule.Where(entry => entry.Start >= 1080).ShouldBe(evening);
        together.Schedule.Select(entry => entry.Start).ShouldBeInOrder();
        Mirrored();
    }

    /// <summary>A day's plan, company and all, is the same after a round trip through JSON as the wire and the save make it.</summary>
    [Test]
    public void PlansRoundTripThroughJson()
    {
        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            VillagerState copy = game.Services.Json.Read<VillagerState>(game.Services.Json.Write(villager));

            copy.Schedule.Select(Shape).ShouldBe(villager.Schedule.Select(Shape), villager.Id);
        }
    }

    /// <summary>At each time of day an arrived villager is where the current stretch of their plan puts them.</summary>
    [Test]
    public void TheClockPicksWhereTheyAre()
    {
        game.Services.Villagers.Plan(game.Context);
        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        VillagerState rowan = game.State.Villagers["rowan"];

        foreach (int minute in (ReadOnlySpan<int>)[360, 720, 900, 1140, 1320])
        {
            game.State.Tell(minute);

            for (int step = 0; step < 900; step++)
            {
                game.Services.Villagers.Update(game.Context, 0.1f);
            }

            ScheduleEntry entry = rowan.Doing(minute)!;

            if (entry.Place == "home")
            {
                rowan.Map.ShouldBe("house_rowan", minute.ToString());
            }
            else
            {
                new Cell((int)rowan.X, (int)rowan.Y).ShouldBe(rowan.Spot, minute.ToString());
                rowan.Moving.ShouldBeFalse();
            }
        }
    }

    /// <summary>Those who are together stand together, each on a tile of their own, close to the first of them, with nobody else on theirs.</summary>
    [Test]
    public void AGroupStandsTogether()
    {
        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);
        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        ScheduleEntry entry = game.State.Villagers.Values.SelectMany(villager => villager.Schedule).First(known => known.Companions.Count >= 2 && known.Place != "home");
        List<VillagerState> members = [.. game.State.Villagers.Values.Where(villager => villager.Schedule.Any(known => known.Start == entry.Start && known.Place == entry.Place && known.Companions.Count > 0))];
        members.Count.ShouldBeGreaterThanOrEqualTo(3);

        game.State.Tell(entry.Start + 1);

        for (int step = 0; step < 1000; step++)
        {
            game.Services.Villagers.Update(game.Context, 0.1f);
        }

        List<Cell> stood = [.. members.Select(member => new Cell((int)member.X, (int)member.Y))];
        stood.Distinct().Count().ShouldBe(stood.Count);

        foreach (VillagerState member in members)
        {
            member.Moving.ShouldBeFalse(member.Id);
            Cell at = new((int)member.X, (int)member.Y);
            members.Max(other => Math.Abs(other.X - member.X) + Math.Abs(other.Y - member.Y)).ShouldBeLessThan(9);
            game.Farm.IsBlocked(at).ShouldBeFalse(member.Id);
        }

        game.State.Villagers.Values.Where(villager => !members.Contains(villager)).ToList().ForEach(villager => stood.ShouldNotContain(new Cell((int)villager.X, (int)villager.Y), $"{villager.Id} on a tile of the group's"));
    }

    /// <summary>Someone in a group now and then says a line that belongs to what they are doing, once they are all there and someone is by to hear it.</summary>
    [Test]
    public void AGroupTalksAmongThemselves()
    {
        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);
        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        ScheduleEntry entry = game.State.Villagers.Values.SelectMany(villager => villager.Schedule).First(known => known.Companions.Count >= 1 && known.Place is not ("home" or "tavern") && game.Services.Catalog.Activities.Any(activity => activity.Id == known.Id && activity.Lines.Count > 0));
        List<VillagerState> members = [.. game.State.Villagers.Values.Where(villager => villager.Schedule.Any(known => known.Start == entry.Start && known.Place == entry.Place && known.Companions.Count > 0))];
        IReadOnlyList<string> lines = game.Services.Catalog.Activities.First(activity => activity.Id == entry.Id).Lines;
        HashSet<string> heard = [];

        game.State.Tell(entry.Start + 1);

        for (int step = 0; step < 3000; step++)
        {
            game.Services.Villagers.Update(game.Context, 0.1f);
            heard.UnionWith(members.Select(member => member.Bubble).Where(bubble => bubble.Length > 0));
        }

        heard.ShouldNotBeEmpty();
        heard.ShouldAllBe(line => lines.Contains(line) || game.Services.Catalog.Banter.SelectMany(pair => pair.Exchanges).Any(trade => trade.Opening == line || trade.Reply == line));
    }

    /// <summary>A whole day, from the first light to the last, is lived at the real pace of the clock with someone watching: nobody is on another map or lost, and by the time they should be, everyone is where they are meant to be.</summary>
    [Test]
    public void AWholeDayIsLived()
    {
        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);
        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        List<string> problems = [];
        float minutes = 360;
        float step = 0.5f;
        HashSet<string> walked = [];

        while (minutes < 1430)
        {
            minutes += 0.8f * step;
            game.State.Tell(minutes);
            game.Services.Villagers.Update(game.Context, step);

            foreach (VillagerState villager in game.State.Villagers.Values)
            {
                ScheduleEntry entry = villager.Doing(minutes)!;
                bool inside = villager.Map == "house_" + villager.Id || villager.Map == "home";

                if (villager.Moving)
                {
                    walked.Add(villager.Id);
                }

                if (!inside && (villager.Map != "overworld" || game.State.AreaOf(villager) != "settlement"))
                {
                    problems.Add($"{villager.Id} is on {villager.Map} at {DayPhase.Format(minutes)}");
                }

                // Forty minutes into a stretch, which is 50 seconds of the clock, they are where it puts them.
                if (minutes - entry.Start >= 40 && minutes - entry.Start < 40.5f && !(entry.Place == "home" ? villager.Map == "house_" + villager.Id : entry.Place == "player_home" ? villager.Map == "home" || villager.Map == "house_" + villager.Id : new Cell((int)villager.X, (int)villager.Y) == villager.Spot))
                {
                    problems.Add($"{villager.Id} is not at {entry.Place} by {DayPhase.Format(minutes)} ({villager.Map} {villager.X:0.0},{villager.Y:0.0} spot {villager.Spot} path {villager.Path.Count} journey {villager.Journey:0} start {entry.Start})");
                }
            }
        }

        problems.ShouldBeEmpty();
        walked.Count.ShouldBeGreaterThan(30);

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            (villager.Map == "house_" + villager.Id).ShouldBeTrue(villager.Id + " " + villager.Map);
        }
    }

    /// <summary>What the planner draws on is sound: every activity can be told, has places, windows that make sense and lines for its company, and every villager has habits and friends who exist.</summary>
    [Test]
    public void TheActivityDataIsSound()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Activities.Select(activity => activity.Id).Distinct().Count().ShouldBe(catalog.Activities.Count);
        string[] needs = ["project:", "building:", "area:", "villager:", "work:", "event:", "fact:"];

        foreach (ActivityInfo activity in catalog.Activities)
        {
            activity.Places.ShouldNotBeEmpty(activity.Id);
            activity.Texts.Count.ShouldBeGreaterThanOrEqualTo(2, activity.Id);
            activity.From.ShouldBeLessThan(activity.To, activity.Id);
            activity.Shortest.ShouldBeLessThanOrEqualTo(activity.Longest, activity.Id);
            activity.Fewest.ShouldBeLessThanOrEqualTo(activity.Most, activity.Id);
            activity.Needs.ShouldAllBe(need => needs.Any(kind => need.StartsWith(kind, StringComparison.Ordinal)), activity.Id);

            if (activity.Most >= 2)
            {
                activity.Lines.Count.ShouldBeGreaterThanOrEqualTo(3, activity.Id);
            }

            if (activity.Texts.Any(text => text.Contains("{place}", StringComparison.Ordinal)))
            {
                activity.Places.ShouldAllBe(place => place.EndsWith('*'), activity.Id);
            }
        }

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            HabitInfo habit = catalog.Habit(villager.Id)!;
            habit.Tags.ShouldNotBeEmpty(villager.Id);
            habit.Friends.ShouldAllBe(friend => catalog.Villager(friend) != null && friend != villager.Id, villager.Id);
        }

        catalog.Habits.Select(habit => habit.Id).Distinct().Count().ShouldBe(catalog.Villagers.Count);
    }

    private HashSet<string> Opened { get; } = ["forage_forest", "forage_together", "hike_highlands", "fish_river"];

    private bool Known(VenueSet venues, string place)
        => place is "home" or "work" or "player_home" || venues.Places.Contains(place) || place.StartsWith("door_", StringComparison.Ordinal);

    private string Shape(ScheduleEntry entry)
        => $"{entry.Start}-{entry.End} {entry.Id} {entry.Place} {entry.Activity} {string.Join(',', entry.Companions)}";

    private Dictionary<string, string> Plans()
    {
        game.Services.Villagers.Plan(game.Context);
        return game.State.Villagers.ToDictionary(pair => pair.Key, pair => string.Join('|', pair.Value.Schedule.Select(Shape)));
    }

    private void Mirrored()
    {
        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            foreach (ScheduleEntry entry in villager.Schedule.Where(entry => entry.Companions.Count > 0))
            {
                entry.Companions.ShouldNotContain(villager.Id);
                entry.Companions.Distinct().Count().ShouldBe(entry.Companions.Count);

                foreach (string companion in entry.Companions)
                {
                    ScheduleEntry? same = game.State.Villagers[companion].Schedule.FirstOrDefault(other => other.Start == entry.Start);
                    same.ShouldNotBeNull($"{villager.Id} with {companion} at {entry.Start}");
                    (same.End, same.Place, same.Activity, same.Id).ShouldBe((entry.End, entry.Place, entry.Activity, entry.Id), $"{villager.Id} with {companion}");
                    same.Companions.Order().ShouldBe(entry.Companions.Append(villager.Id).Where(id => id != companion).Order(), $"{villager.Id} with {companion}");
                }
            }
        }
    }
}
