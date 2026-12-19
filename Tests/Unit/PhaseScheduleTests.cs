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

    /// <summary>Every villager has one or two places for each phase, in any weather, with something to be doing there.</summary>
    [Test]
    public void EveryVillagerHasAllThreePhases()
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
                    foreach (DayPhase phase in Enum.GetValues<DayPhase>())
                    {
                        List<ScheduleEntry> stops = [.. villager.Schedule.Where(entry => entry.Phase == phase)];
                        stops.Count.ShouldBeInRange(1, 2, $"{villager.Id} {phase} {weather}");
                        stops.ShouldAllBe(entry => places.Contains(entry.Place) && entry.Activity.Length > 0);
                        stops.Select(entry => entry.Place).Distinct().Count().ShouldBe(stops.Count);
                    }

                    villager.Schedule.Select(entry => entry.Phase).ShouldBeInOrder();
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
        game.State.Villagers.Values.SelectMany(villager => villager.Schedule).ShouldNotContain(entry => entry.Place == "tavern" && entry.Phase != DayPhase.Evening);
    }

    /// <summary>How long they stay is from 40 to 90 seconds, differs between villagers, phases and turns, and is the same every time it is asked.</summary>
    [Test]
    public void TheirStayIsBoundedAndDeterministic()
    {
        HashSet<int> seen = [];

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            foreach (DayPhase phase in Enum.GetValues<DayPhase>())
            {
                for (villager.Turn = 0; villager.Turn < 40; villager.Turn++)
                {
                    int stay = villager.Dwell(phase);
                    stay.ShouldBeInRange(40, 90);
                    villager.Dwell(phase).ShouldBe(stay);
                    seen.Add(stay);
                }
            }
        }

        seen.Count.ShouldBeGreaterThan(30);
    }

    /// <summary>A villager with two places walks to the first, stays the time planned and drifts to the second and back, never waiting on a phase that is not theirs.</summary>
    [Test]
    public void AVillagerDriftsBetweenTheirPlaces()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule =
        [
            new() { Phase = DayPhase.Morning, Place = "plaza", Activity = "a" },
            new() { Phase = DayPhase.Morning, Place = "pond", Activity = "b" },
        ];
        Cell plaza = game.Farm.PlaceOf("settlement", "plaza");
        float elapsed = 0;
        int dwell = rowan.Dwell(DayPhase.Morning);
        float switched = 0;

        while (elapsed < 400 && rowan.Turn < 2)
        {
            Update(0.1f);
            elapsed += 0.1f;

            if (rowan.Turn == 1 && switched == 0)
            {
                switched = elapsed;
                MathF.Abs(rowan.X - plaza.X).ShouldBeLessThan(6);
                rowan.Stop(DayPhase.Morning)!.Place.ShouldBe("pond");
            }
        }

        switched.ShouldBeInRange(dwell, dwell + 30);
        rowan.Turn.ShouldBe(2);
        rowan.Stop(DayPhase.Morning)!.Place.ShouldBe("plaza");
        elapsed.ShouldBeLessThan(switched + 200);
    }

    /// <summary>Once home with the players in the evening, a spouse stays there.</summary>
    [Test]
    public void AnEveningAtThePlayersHomeIsNotLeft()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        game.State.Phase = DayPhase.Evening;
        rowan.Schedule =
        [
            new() { Phase = DayPhase.Evening, Place = "plaza", Activity = "a" },
            new() { Phase = DayPhase.Evening, Place = "player_home", Activity = "b" },
        ];

        Update(600);

        rowan.Turn.ShouldBe(1);
        rowan.Stop(DayPhase.Evening)!.Place.ShouldBe("player_home");
    }

    /// <summary>With a single place nobody drifts anywhere.</summary>
    [Test]
    public void ASinglePlaceIsKept()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza", Activity = "a" }];

        Update(300);

        rowan.Turn.ShouldBe(0);
        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeLessThan(5);
    }

    /// <summary>A new phase sends them to the first place planned for it, and they reach it in good time, walking the settlement's own paths.</summary>
    [Test]
    public void AChangeOfPhaseSendsThemOn()
    {
        game.World.Projects.Add("tavern");

        foreach (Weather weather in (ReadOnlySpan<Weather>)[Weather.Sunny, Weather.Snow])
        {
            game.World.Weather = weather;
            game.Services.Villagers.Plan(game.Context);
            game.State.Phase = DayPhase.Morning;
            game.State.Villagers.Values.ToList().ForEach(villager => game.Arrive(villager.Id));
            Reach();
        }
    }

    /// <summary>They are seen walking to a new place while someone is looking, and are simply there when nobody is on the settlement.</summary>
    [Test]
    public void TheyOnlyWalkWhereTheyAreSeen()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza" }, new() { Phase = DayPhase.Afternoon, Place = "pond" }];
        Update(60);
        game.State.Phase = DayPhase.Afternoon;

        Update(1);

        new Cell((int)rowan.X, (int)rowan.Y).ShouldNotBe(game.Farm.PlaceOf("settlement", "pond"));
        rowan.Moving.ShouldBeTrue();

        game.State.Phase = DayPhase.Morning;
        Update(60);
        Leave();
        game.State.Phase = DayPhase.Afternoon;

        Update(0.1f);

        MathF.Abs(rowan.X - game.Farm.PlaceOf("settlement", "pond").X).ShouldBeLessThan(5);
        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "pond").Y).ShouldBeLessThan(5);
        rowan.Moving.ShouldBeFalse();
    }

    /// <summary>Rain keeps them in, with the evening at the tavern once it is built.</summary>
    [Test]
    public void RainMovesThemIndoors()
    {
        game.World.Weather = Weather.Rain;
        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);
        VillagerState finn = game.State.Villagers["finn"];

        finn.Schedule.Where(entry => entry.Phase != DayPhase.Evening).ShouldAllBe(entry => entry.Place == "home");
        finn.Schedule.Where(entry => entry.Phase == DayPhase.Evening).Select(entry => entry.Place).ShouldBe(["tavern", "home"]);
        finn.Schedule[0].Activity.ShouldStartWith("waiting out the rain");

        Update(80);

        finn.Map.ShouldBe("house_finn");

        game.World.Weather = Weather.Snow;
        game.Services.Villagers.Plan(game.Context);
        finn.Schedule[0].Activity.ShouldStartWith("watching the snow fall");
    }

    /// <summary>A spouse has the morning and the end of the evening at the players' home, and the day starts there.</summary>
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
            marigold.Schedule[0].Phase.ShouldBe(DayPhase.Morning);
            marigold.Schedule[^1].Place.ShouldBe("player_home");
            marigold.Schedule[^1].Phase.ShouldBe(DayPhase.Evening);
            marigold.Schedule.Count(entry => entry.Phase == DayPhase.Morning).ShouldBeInRange(1, 2);
            marigold.Schedule.Count(entry => entry.Phase == DayPhase.Evening).ShouldBeInRange(1, 2);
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
        Math.Abs(rowan.Goal.X - (game.Farm.Origin("settlement").X + 32)).ShouldBeLessThan(8);

        game.Farm.Places.Remove(game.Farm.PlaceKey("settlement", "door_rowan"));
        rowan.Map = "house_rowan";
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza" }];
        Update(0.1f);
        game.State.AreaOf(rowan).ShouldBe("settlement");
    }

    /// <summary>A villager walled in is left to wait only a little while before being set down at the spot.</summary>
    [Test]
    public void ABlockedVillagerIsSetDownAfterAWhile()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        Cell here = new((int)rowan.X, (int)rowan.Y);

        foreach (Cell cell in (Cell[])[new(here.X - 1, here.Y), new(here.X + 1, here.Y), new(here.X, here.Y - 1), new(here.X, here.Y + 1)])
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Rock };
        }

        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "plaza" }];

        Update(5);
        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeGreaterThan(3);

        Update(6);

        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeLessThan(5);
        game.State.AreaOf(rowan).ShouldBe("settlement");
    }

    /// <summary>The plan, which place they are at and the phase they last set out for are state the clients are sent, and a save from the days of minutes loads as phases.</summary>
    [Test]
    public void ThePlanTravelsAsState()
    {
        game.Services.Villagers.Plan(game.Context);
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Turn = 3;

        VillagerState copy = game.Services.Json.Read<VillagerState>(game.Services.Json.Write(rowan));

        copy.Turn.ShouldBe(3);
        copy.Schedule.Select(entry => (entry.Phase, entry.Place, entry.Activity)).ShouldBe(rowan.Schedule.Select(entry => (entry.Phase, entry.Place, entry.Activity)));

        foreach (DayPhase phase in Enum.GetValues<DayPhase>())
        {
            copy.Stop(phase)!.Place.ShouldBe(rowan.Stop(phase)!.Place);
            copy.Dwell(phase).ShouldBe(rowan.Dwell(phase));
        }

        VillagerState old = game.Services.Json.Read<VillagerState>("""{"Id":"rowan","Schedule":[{"Minute":360,"Place":"work","Activity":"a"},{"Minute":540,"Place":"plaza","Activity":"b"},{"Minute":720,"Place":"pond","Activity":"c"},{"Minute":900,"Place":"well","Activity":"d"},{"Minute":1080,"Place":"tavern","Activity":"e"},{"Minute":1260,"Place":"home","Activity":"f"}]}""");

        old.Schedule.Select(entry => entry.Phase).ShouldBe([DayPhase.Morning, DayPhase.Morning, DayPhase.Afternoon, DayPhase.Afternoon, DayPhase.Evening, DayPhase.Evening]);
        game.Services.Json.Write(old).ShouldNotContain("Minute");
    }

    /// <summary>A phase with no plan of its own keeps the last place planned before it, and a villager with no plan at all has no place.</summary>
    [Test]
    public void APhaseWithoutAPlanKeepsTheLastPlace()
    {
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "pond" }, new() { Phase = DayPhase.Morning, Place = "well" }];
        rowan.Turn = 3;

        rowan.Stop(DayPhase.Morning)!.Place.ShouldBe("well");
        rowan.Stop(DayPhase.Evening)!.Place.ShouldBe("well");

        rowan.Schedule = [new() { Phase = DayPhase.Evening, Place = "home" }];
        rowan.Stop(DayPhase.Morning)!.Place.ShouldBe("home");

        rowan.Schedule = [];
        rowan.Stop(DayPhase.Morning).ShouldBeNull();
        Update(1);
    }

    /// <summary>The storyteller is told where each villager is and what they will do in the phases still to come.</summary>
    [Test]
    public void TheDigestListsTheDay()
    {
        game.Services.Villagers.Plan(game.Context);
        game.Player.Relationship("rowan").Points = 500;
        game.Player.Relationship("rowan").Level = 1;

        using JsonDocument world = JsonDocument.Parse(game.Services.Digest.World(game.Context));
        JsonElement rowan = world.RootElement.GetProperty("residents").EnumerateArray().First(resident => resident.GetProperty("id").GetString() == "rowan");

        rowan.GetProperty("now").GetString().ShouldBe("sawing and sanding at the workshop (work)");
        rowan.GetProperty("later").GetArrayLength().ShouldBe(2);
        rowan.GetProperty("later")[0].GetString().ShouldStartWith("afternoon: ");
        rowan.GetProperty("later")[1].GetString()!.ShouldContain("whittling by the window (home)");
        world.RootElement.GetProperty("phase").GetString().ShouldBe("Morning");

        game.State.Phase = DayPhase.Evening;

        using JsonDocument late = JsonDocument.Parse(game.Services.Digest.World(game.Context));
        late.RootElement.GetProperty("residents").EnumerateArray().First().GetProperty("later").GetArrayLength().ShouldBe(0);

        using JsonDocument talk = JsonDocument.Parse(JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = game.Player.Id, Villager = "rowan", Ticket = 1 })));
        talk.RootElement.GetProperty("YourActivity").GetString().ShouldBe("relaxing on the plaza");
        talk.RootElement.GetProperty("YourDayAhead").GetArrayLength().ShouldBe(0);
    }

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

    private void Reach()
    {
        foreach (DayPhase phase in Enum.GetValues<DayPhase>())
        {
            game.State.Phase = phase;
            Dictionary<string, float> reached = [];

            for (float elapsed = 0; elapsed < 100 && reached.Count < game.State.Villagers.Count; elapsed += 0.1f)
            {
                Update(0.1f);

                foreach (VillagerState villager in game.State.Villagers.Values.Where(villager => !reached.ContainsKey(villager.Id) && villager.Turn == 0))
                {
                    if (game.State.AreaOf(villager) != "settlement" || new Cell((int)villager.X, (int)villager.Y) == villager.Goal)
                    {
                        reached[villager.Id] = elapsed;
                    }
                }
            }

            reached.Keys.ShouldBe(game.State.Villagers.Keys, true, phase.ToString());

            foreach (VillagerState villager in game.State.Villagers.Values)
            {
                villager.Settled.ShouldBe(phase);
                ScheduleEntry stop = villager.Schedule.First(entry => entry.Phase == phase);

                if (stop.Place == "home")
                {
                    villager.Map.ShouldBe("house_" + villager.Id);
                }
            }
        }
    }
}
