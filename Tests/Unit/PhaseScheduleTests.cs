namespace Markwardt.TownSim;

/// <summary>Tests of villagers living by the phases of the day.</summary>
internal sealed class PhaseScheduleTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] places = ["home", "work", "plaza", "pond", "farm", "tavern", "well", "market", "board", "forest_edge", "mine_entrance", "river_path", "ruins_gate", "ranch", "player_home", "post"];

    private TestGame game = null!;

    /// <summary>Starts a world with every villager living in it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive([.. game.State.Villagers.Keys]);
        game.State.Enemies.Clear();
    }


    /// <summary>Every villager has a day from first light to bedtime in any weather: stretches that follow one another without gaps, each with a place that exists and something to be doing there, ending at home.</summary>
    [Test]
    public void EveryVillagerHasAFullDay()
    {
        foreach (Weather weather in Enum.GetValues<Weather>())
        {
            foreach (bool tavern in (ReadOnlySpan<bool>)[false, true])
            {
                game.World.Weather = weather;

                if (tavern)
                {
                    game.World.Projects.Add("tavern");
                }

                game.Services.Villagers.Plan(game.Context);

                foreach (VillagerState villager in game.State.Villagers.Values)
                {
                    List<ScheduleEntry> day = villager.Schedule;
                    string label = $"{villager.Id} {weather} {tavern}";
                    day.Count.ShouldBeInRange(7, 16, label);
                    day[0].Start.ShouldBe(360, label);
                    day[^1].End.ShouldBe(1440, label);
                    day[^1].Place.ShouldBeOneOf(["home", "player_home"]);
                    day.ShouldAllBe(entry => entry.Activity.Length > 0 && Known(entry.Place), label);

                    for (int index = 1; index < day.Count; index++)
                    {
                        day[index].Start.ShouldBe(day[index - 1].End, label);
                    }

                    day.Take(day.Count - 1).ShouldAllBe(entry => entry.End - entry.Start >= 30 && entry.End - entry.Start <= 150, label);
                }
            }
        }
    }

    /// <summary>Every villager has a day of their own, and the tavern only draws them once it is built.</summary>
    [Test]
    public void EveryDayIsDifferent()
    {
        game.Services.Villagers.Plan(game.Context);

        game.State.Villagers.Values.Select(villager => string.Join('|', villager.Schedule.Select(entry => entry.Place + entry.Activity))).Distinct().Count().ShouldBe(game.State.Villagers.Count);
        game.State.Villagers.Values.SelectMany(villager => villager.Schedule).ShouldNotContain(entry => entry.Place == "tavern");

        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);

        game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Count(entry => entry.Place == "tavern" && entry.Phase == DayPhase.Evening).ShouldBeGreaterThan(3);
        game.State.Villagers.Values.SelectMany(villager => villager.Schedule).ShouldNotContain(entry => entry.Place == "tavern" && entry.Start < 660);
    }

    /// <summary>A villager with two stretches walks to the first, and when the clock reaches the second walks on to its place.</summary>
    [Test]
    public void AVillagerFollowsTheClockBetweenPlaces()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule =
        [
            new() { Start = 360, End = 600, Place = "plaza", Activity = "a" },
            new() { Start = 600, End = 720, Place = "pond", Activity = "b" },
        ];
        Cell plaza = game.Farm.PlaceOf("settlement", "plaza");
        game.State.Tell(400);
        Update(90);

        MathF.Abs(rowan.X - plaza.X).ShouldBeLessThan(6);
        rowan.Moving.ShouldBeFalse();

        game.State.Tell(610);
        Update(1);
        rowan.Moving.ShouldBeTrue();

        Update(90);

        MathF.Abs(rowan.X - game.Farm.PlaceOf("settlement", "pond").X).ShouldBeLessThan(6);
        rowan.Moving.ShouldBeFalse();
    }

    /// <summary>With a single stretch nobody goes anywhere else.</summary>
    [Test]
    public void ASinglePlaceIsKept()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza", Activity = "a" }];

        Update(300);

        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeLessThan(5);
    }

    /// <summary>The next stretch sends them on, and they reach it in good time, walking the settlement's own paths.</summary>
    [Test]
    public void AChangeOfStretchSendsThemOn()
    {
        game.World.Projects.Add("tavern");

        foreach (Weather weather in (ReadOnlySpan<Weather>)[Weather.Sunny, Weather.Snow])
        {
            game.World.Weather = weather;
            game.Services.Villagers.Plan(game.Context);
            game.State.Villagers.Values.ToList().ForEach(villager => game.Arrive(villager.Id));

            foreach (int minute in (ReadOnlySpan<int>)[360, 600, 780, 1000, 1200, 1400])
            {
                Reach(minute);
            }
        }
    }

    /// <summary>They are seen walking to a new place while someone is looking, and are simply there when nobody is on the settlement.</summary>
    [Test]
    public void TheyOnlyWalkWhereTheyAreSeen()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza" }, new() { Phase = DayPhase.Afternoon, Place = "pond" }];
        Update(60);
        game.State.Tell(800);

        Update(1);

        new Cell((int)rowan.X, (int)rowan.Y).ShouldNotBe(game.Farm.PlaceOf("settlement", "pond"));
        rowan.Moving.ShouldBeTrue();

        game.State.Tell(400);
        Update(60);
        Leave();
        game.State.Tell(800);

        Update(0.1f);

        MathF.Abs(rowan.X - game.Farm.PlaceOf("settlement", "pond").X).ShouldBeLessThan(5);
        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "pond").Y).ShouldBeLessThan(5);
        rowan.Moving.ShouldBeFalse();
    }

    /// <summary>Rain keeps them in, with the evening at the tavern once it is built, and every stretch says so.</summary>
    [Test]
    public void RainMovesThemIndoors()
    {
        game.World.Weather = Weather.Rain;
        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);
        VillagerState finn = game.State.Villagers["finn"];

        finn.Schedule.Where(entry => entry.Place is not ("home" or "tavern" or "player_home") && !entry.Place.StartsWith("door_", StringComparison.Ordinal)).Select(entry => entry.Place).ShouldBeSubsetOf(["plaza", "market", "post", "work", "door_finn", "building:workshop", "building:barn", "building:coop", "building:stable", "building:hutch", "building:greenhouse"]);
        finn.Schedule.Take(finn.Schedule.Count - 1).ShouldAllBe(entry => entry.Activity.StartsWith("waiting out the rain", StringComparison.Ordinal) || game.Services.Catalog.Activities.Any(activity => activity.Id == entry.Id && activity.Weathers.Contains(Weather.Rain)));
        finn.Schedule.Count(entry => entry.Place is "home" or "tavern" || entry.Place.StartsWith("door_", StringComparison.Ordinal)).ShouldBeGreaterThan(finn.Schedule.Count / 2);
        finn.Schedule.Count(entry => entry.Place == "home").ShouldBeGreaterThan(finn.Schedule.Count / 4);

        game.State.Tell(360);
        Update(80);

        finn.Map.ShouldBe("house_finn");

        game.World.Weather = Weather.Snow;
        game.Services.Villagers.Plan(game.Context);
        finn.Schedule[0].Activity.ShouldStartWith("watching the snow fall");
        finn.Schedule.Select(entry => entry.Place).ShouldBeSubsetOf(["home", "tavern"]);
    }

    /// <summary>A spouse has the morning, supper and the night at the players' home, and the day starts there.</summary>
    [Test]
    public void SpousesLiveAtTheHome()
    {
        VillagerState marigold = game.State.Villagers["marigold"];
        marigold.Partner = game.Player.Id;
        game.Player.Relationship("marigold").Status = RelationshipStatus.Married;

        foreach (Weather weather in (ReadOnlySpan<Weather>)[Weather.Sunny, Weather.Rain])
        {
            game.World.Weather = weather;
            game.Services.Villagers.Plan(game.Context);

            marigold.Schedule[0].Place.ShouldBe("player_home");
            marigold.Schedule[0].Start.ShouldBe(360);
            marigold.Schedule[^1].Place.ShouldBe("player_home");
            marigold.Schedule[^1].End.ShouldBe(1440);
            marigold.Schedule.Count(entry => entry.Place == "player_home").ShouldBeInRange(3, 4);
            marigold.Schedule[0].Activity.ShouldContain(game.Player.Name);
        }

        game.Sleep();

        marigold.Map.ShouldBe("home");
    }

    /// <summary>A place the map does not have sends them to the plaza, and a map without even that to its middle, rather than failing.</summary>
    [Test]
    public void MissingPlacesFallBack()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        game.Farm.Places.Remove(game.Farm.PlaceKey("settlement", "pond"));
        game.Farm.Places.Remove(game.Farm.PlaceKey("settlement", "work_rowan"));
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "pond" }];

        Update(0.1f);

        Cell goal = rowan.Goal;
        Math.Abs(goal.X - game.Farm.PlaceOf("settlement", "plaza").X).ShouldBeLessThan(8);
        Math.Abs(goal.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeLessThan(8);

        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "work" }];
        Update(0.1f);
        rowan.Goal.ShouldBe(game.Farm.PlaceOf("settlement", "plaza"));

        game.Farm.Places.Remove(game.Farm.PlaceKey("settlement", "plaza"));
        game.Farm.Places.Remove(game.Farm.PlaceKey("settlement", "tavern"));
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "tavern" }];
        Update(0.1f);
        game.Farm.Contains(rowan.Goal).ShouldBeTrue();
        game.Farm.AreaAt(rowan.Goal).ShouldBe("settlement");
        Math.Abs(rowan.Goal.X - (int)game.Farm.CellsOf("settlement").Average(cell => cell.X)).ShouldBeLessThan(8);

        game.Farm.Places.Remove(game.Farm.PlaceKey("settlement", "door_rowan"));
        rowan.Map = "house_rowan";
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza" }];
        Update(0.1f);
        game.State.AreaOf(rowan).ShouldBe("settlement");
    }

    /// <summary>A villager walled in waits where they are, however long, and walks once a way opens.</summary>
    [Test]
    public void ABlockedVillagerWaitsForAWay()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        Cell here = new((int)rowan.X, (int)rowan.Y);

        foreach (Cell cell in (Cell[])[new(here.X - 1, here.Y), new(here.X + 1, here.Y), new(here.X, here.Y - 1), new(here.X, here.Y + 1)])
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Rock };
        }

        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza" }];

        Update(90);
        new Cell((int)rowan.X, (int)rowan.Y).ShouldBe(here);

        game.Farm.Objects.Remove(game.Farm.Index(new Cell(here.X, here.Y + 1)));
        Update(120);

        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeLessThan(5);
        game.State.AreaOf(rowan).ShouldBe("settlement");
    }

    /// <summary>The plan is state the clients are sent, and what it says about any minute is the same on both sides.</summary>
    [Test]
    public void ThePlanTravelsAsState()
    {
        game.Services.Villagers.Plan(game.Context);
        VillagerState rowan = game.State.Villagers["rowan"];

        string json = game.Services.Json.Write(rowan);
        VillagerState copy = game.Services.Json.Read<VillagerState>(json);

        json.ShouldNotContain("\"Phase\"");
        copy.Schedule.Select(entry => (entry.Start, entry.End, entry.Id, entry.Place, entry.Activity, string.Join(',', entry.Companions))).ShouldBe(rowan.Schedule.Select(entry => (entry.Start, entry.End, entry.Id, entry.Place, entry.Activity, string.Join(',', entry.Companions))));

        for (int minute = 360; minute < 1440; minute += 20)
        {
            copy.Doing(minute)!.Place.ShouldBe(rowan.Doing(minute)!.Place);
        }
    }

    /// <summary>What they are meant to be doing is the stretch that began last, which with a plan that stops short stays the last, and a villager with no plan at all has no place.</summary>
    [Test]
    public void ADayWithoutAPlanKeepsTheLastPlace()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule = [new() { Start = 360, End = 450, Place = "pond" }, new() { Start = 450, End = 500, Place = "well" }];

        rowan.Doing(400)!.Place.ShouldBe("pond");
        rowan.Doing(450)!.Place.ShouldBe("well");
        rowan.Doing(1300)!.Place.ShouldBe("well");

        rowan.Schedule = [new() { Phase = DayPhase.Evening, Place = "home" }];
        rowan.Doing(400)!.Place.ShouldBe("home");

        rowan.Schedule = [];
        rowan.Doing(400).ShouldBeNull();
        Update(1);
    }

    /// <summary>The storyteller is told where each villager is and what they will do for the rest of the day.</summary>
    [Test]
    public void TheDigestListsTheDay()
    {
        game.Services.Villagers.Plan(game.Context);
        game.Player.Relationship("rowan").Points = 500;
        game.Player.Relationship("rowan").Level = 1;
        VillagerState state = game.State.Villagers["rowan"];
        game.State.Tell(480);

        using JsonDocument world = JsonDocument.Parse(game.Services.Digest.World(game.Context));
        JsonElement rowan = world.RootElement.GetProperty("residents").EnumerateArray().First(resident => resident.GetProperty("id").GetString() == "rowan");
        ScheduleEntry now = state.Doing(480)!;

        rowan.GetProperty("now").GetString()!.ShouldContain(now.Activity);
        rowan.GetProperty("now").GetString()!.ShouldEndWith($"({now.Place})");
        rowan.GetProperty("later").GetArrayLength().ShouldBe(Math.Min(5, state.Schedule.Count(entry => entry.Start > 480)));
        rowan.GetProperty("later")[0].GetString()!.ShouldMatch(@"^\d+:\d\d [ap]m: ");
        world.RootElement.GetProperty("phase").GetString().ShouldBe("Morning");

        game.State.Tell(1400);

        using JsonDocument late = JsonDocument.Parse(game.Services.Digest.World(game.Context));
        late.RootElement.GetProperty("residents").EnumerateArray().First().GetProperty("later").GetArrayLength().ShouldBe(0);

        using JsonDocument talk = JsonDocument.Parse(JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = game.Player.Id, Villager = "rowan", Ticket = 1 })));
        talk.RootElement.GetProperty("YourActivity").GetString()!.ShouldContain(state.Doing(1400)!.Activity);
        talk.RootElement.GetProperty("YourDayAhead").GetArrayLength().ShouldBe(0);
    }

    private bool Known(string place)
        => places.Contains(place) || place.StartsWith("door_", StringComparison.Ordinal) || place.StartsWith("building:", StringComparison.Ordinal) || game.Farm.TryPlace("settlement", place, out Cell _);

    /// <summary>Every villager has something to say for each part of the day that fits it, and nothing aimed at another part.</summary>
    [Test]
    public void GreetingsSuitThePhase()
    {
        string[] names = ["morning", "afternoon", "evening"];

        foreach (VillagerInfo info in game.Services.Catalog.Villagers)
        {
            foreach (DayPhase phase in Enum.GetValues<DayPhase>())
            {
                List<PhaseLine> lines = [.. info.Greetings.Where(line => line.Phase == phase)];
                lines.ShouldNotBeEmpty($"{info.Id} {phase}");

                foreach (PhaseLine line in lines)
                {
                    names.Where((_, index) => index != (int)phase).ShouldAllBe(other => !line.Text.Contains(other, StringComparison.OrdinalIgnoreCase), $"{info.Id}: {line.Text}");
                }
            }
        }
    }

    /// <summary>Talking in another part of the day, or in other weather, brings other words.</summary>
    [Test]
    public void TalkingDependsOnThePhaseAndTheWeather()
    {
        PlayerState player = game.Player;
        VillagerInfo rowan = game.Services.Catalog.Villager("rowan")!;
        HashSet<string> morning = Draw(player, DayPhase.Morning, Weather.Sunny);
        HashSet<string> evening = Draw(player, DayPhase.Evening, Weather.Sunny);

        morning.Intersect(Said(rowan, DayPhase.Morning)).ShouldNotBeEmpty();
        morning.Intersect(Said(rowan, DayPhase.Evening)).ShouldBeEmpty();
        evening.Intersect(Said(rowan, DayPhase.Evening)).ShouldNotBeEmpty();
        evening.Intersect(Said(rowan, DayPhase.Morning)).ShouldBeEmpty();

        Draw(player, DayPhase.Afternoon, Weather.Snow).ShouldContain(line => game.Services.Catalog.WeatherLines.Any(remark => remark.Weather == Weather.Snow && remark.Text == line));
        Draw(player, DayPhase.Afternoon, Weather.Sunny).ShouldNotContain(line => game.Services.Catalog.WeatherLines.Any(remark => remark.Text == line));
    }

    /// <summary>What villagers say aloud as a day begins can be a greeting too.</summary>
    [Test]
    public void TheDayBeginsWithAFittingWord()
    {
        game.State.Villagers.Values.Where(villager => villager.Id != "rowan").ToList().ForEach(villager => villager.Arrived = false);
        VillagerInfo rowan = game.Services.Catalog.Villager("rowan")!;
        HashSet<string> said = [];

        for (int day = 0; day < 80; day++)
        {
            game.State.Villagers["rowan"].Bubble = "";
            game.Services.Scripted.PlanDay(game.Context);
            said.Add(game.State.Villagers["rowan"].Bubble);
        }

        said.Intersect(Said(rowan, DayPhase.Morning)).ShouldNotBeEmpty();
        said.Intersect(Said(rowan, DayPhase.Evening)).ShouldBeEmpty();
    }

    private IEnumerable<string> Said(VillagerInfo villager, DayPhase phase)
        => villager.Greetings.Where(line => line.Phase == phase).Select(line => line.Text);

    /// <summary>A pet that stays home sits on the porch in the morning, goes out to its haunt in the afternoon and is back for the evening, and is simply there when nobody is looking.</summary>
    [Test]
    public void PetsKeepToTheirHaunts()
    {
        game.World.Money = 10000;
        game.Send(game.Player, CommandKind.AdoptPet, text: "dog");
        PetState dog = game.State.Pets.Single();
        Cell door = game.Services.Generator.DoorOf("player");
        Cell farm = game.Farm.PlaceOf("settlement", "farm");
        float porch = Distance(dog, door.X + 0.5f, door.Y + 0.6f);

        game.State.Phase = DayPhase.Afternoon;
        Pets(2);
        Distance(dog, farm.X, farm.Y).ShouldBeLessThan(Distance(door.X, door.Y, farm.X, farm.Y) - 4);
        dog.Moving.ShouldBeTrue();

        Pets(25);
        Distance(dog, farm.X, farm.Y).ShouldBeLessThan(porch + 12);

        game.State.Phase = DayPhase.Evening;
        Leave();
        Pets(0.1f);

        dog.X.ShouldBe(door.X + game.Services.Catalog.Pets.Single(pet => pet.Kind == "dog").PorchX);
        dog.Y.ShouldBe(door.Y + 1.6f);
        dog.Moving.ShouldBeFalse();

        game.State.Phase = DayPhase.Afternoon;
        Pets(0.1f);

        MathF.Abs(dog.X - farm.X).ShouldBeLessThan(2);
        MathF.Abs(dog.Y - farm.Y).ShouldBeLessThan(2);
    }

    /// <summary>Children out of the cradle go off to play somewhere else in the home when the phase changes, and a baby stays in its cradle.</summary>
    [Test]
    public void ChildrenPlayElsewhereAsTheDayMovesOn()
    {
        game.World.HomeTier = 2;
        MapState home = game.State.Maps["home"] = game.Services.Generator.Interior("home", 2, game.Farm.PlaceOf("settlement", "home"));
        game.World.Day = 100;
        ChildState baby = new() { Id = 1, Name = "Pip", Player = game.Player.Id, Villager = "rowan", Born = 95 };
        ChildState child = new() { Id = 2, Name = "Fern", Player = game.Player.Id, Villager = "rowan", Born = 10 };
        game.World.Children.AddRange([baby, child]);
        game.Services.Family.NewDay(game.Context, home);
        (float x, float y) = (baby.X, baby.Y);
        HashSet<(float, float)> spots = [(child.X, child.Y)];

        foreach (DayPhase next in (ReadOnlySpan<DayPhase>)[DayPhase.Afternoon, DayPhase.Evening])
        {
            game.State.Phase = next;
            game.Services.Days.NextPhase(game.Context);
            spots.Add((child.X, child.Y));

            (baby.X, baby.Y).ShouldBe((x, y));
            Math.Max(Math.Abs(baby.X - child.X), Math.Abs(baby.Y - child.Y)).ShouldBeGreaterThan(1);
            home.GroundAt(new Cell((int)child.X, (int)child.Y)).ShouldBeOneOf(Ground.Floor, Ground.Rug);
        }

        spots.Count.ShouldBeGreaterThan(1);
    }

    private float Distance(PetState pet, float x, float y)
        => Distance(pet.X, pet.Y, x, y);

    private float Distance(float x, float y, float otherX, float otherY)
        => MathF.Sqrt(((x - otherX) * (x - otherX)) + ((y - otherY) * (y - otherY)));

    private void Pets(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.1f)
        {
            game.Services.Pets.Update(game.Context, 0.1f);
        }
    }

    private HashSet<string> Draw(PlayerState player, DayPhase phase, Weather weather)
    {
        game.State.Phase = phase;
        game.World.Weather = weather;
        HashSet<string> lines = [];

        for (int index = 0; index < 120; index++)
        {
            lines.Add(game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "rowan", Ticket = 1 }).Line);
        }

        return lines;
    }

    private void Leave()
    {
        string far = game.Farm.AreaIds.First(area => area != "settlement" && !game.Farm.BordersOf("settlement").Contains(area));
        IReadOnlyList<Cell> cells = new Zone(game.Farm, far).Cells;
        game.Stand(game.Player, cells[cells.Count / 2], far);
        game.Context.Rouse();
    }

    private void Update(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.1f)
        {
            game.Services.Villagers.Update(game.Context, 0.1f);
        }
    }

    private void Reach(int minute)
    {
        game.State.Tell(minute);
        Dictionary<string, float> reached = [];

        for (float elapsed = 0; elapsed < 100 && reached.Count < game.State.Villagers.Count; elapsed += 0.1f)
        {
            Update(0.1f);

            foreach (VillagerState villager in game.State.Villagers.Values.Where(villager => !reached.ContainsKey(villager.Id)))
            {
                if (game.State.AreaOf(villager) != "settlement" || new Cell((int)villager.X, (int)villager.Y) == villager.Goal)
                {
                    reached[villager.Id] = elapsed;
                }
            }
        }

        reached.Keys.ShouldBe(game.State.Villagers.Keys, true, minute.ToString());
        Update(0.5f);

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            if (villager.Doing(minute)!.Place == "home")
            {
                villager.Map.ShouldBe("house_" + villager.Id);
            }
        }
    }
}
