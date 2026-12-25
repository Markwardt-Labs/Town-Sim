namespace Markwardt.TownSim;

/// <summary>Tests of villagers walking through their day.</summary>
internal sealed class VillagerLifeTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private VillagerState rowan = null!;

    /// <summary>Moves the carpenter in.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive("rowan");
        rowan = game.State.Villagers["rowan"];
        game.State.Enemies.Clear();
    }

    /// <summary>A villager walks to where the plan says.</summary>
    [Test]
    public void VillagersWalkToTheirPlaces()
    {
        Plan("plaza");
        float x = rowan.X;
        float y = rowan.Y;

        Update(1);
        (MathF.Abs(rowan.X - x) + MathF.Abs(rowan.Y - y)).ShouldBeGreaterThan(0.1f);
        Update(600);

        Cell plaza = game.Farm.PlaceOf("settlement", "plaza");
        MathF.Abs(rowan.X - plaza.X).ShouldBeLessThan(5);
        MathF.Abs(rowan.Y - plaza.Y).ShouldBeLessThan(3);
        rowan.Moving.ShouldBeFalse();
    }

    /// <summary>Going home takes them inside, and going out puts them back at the door.</summary>
    [Test]
    public void VillagersGoIndoorsAndOut()
    {
        Plan("home");
        Update(600);
        rowan.Map.ShouldBe("house_rowan");
        game.State.Maps.ShouldContainKey("house_rowan");
        Update(1);
        rowan.Map.ShouldBe("house_rowan");

        Plan("work");
        Update(0.1f);
        game.State.AreaOf(rowan).ShouldBe("settlement");
    }

    /// <summary>With no way through they stay where they are and try again, never jumping there in front of someone.</summary>
    [Test]
    public void ABoxedInVillagerWaitsRatherThanJumps()
    {
        Cell here = new((int)rowan.X, (int)rowan.Y);
        Cell[] walls = [new(here.X - 1, here.Y), new(here.X + 1, here.Y), new(here.X, here.Y - 1), new(here.X, here.Y + 1)];

        foreach (Cell cell in walls)
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Rock };
        }

        (float x, float y) = (rowan.X, rowan.Y);
        Plan("plaza");
        Update(100);
        (rowan.X, rowan.Y).ShouldBe((x, y));

        foreach (Cell cell in walls)
        {
            game.Farm.Objects.Remove(game.Farm.Index(cell));
        }

        float longest = 0;

        for (int step = 0; step < 6000; step++)
        {
            (x, y) = (rowan.X, rowan.Y);
            Update(0.1f);
            longest = MathF.Max(longest, MathF.Abs(rowan.X - x) + MathF.Abs(rowan.Y - y));
        }

        longest.ShouldBeLessThan(0.5f);
        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeLessThan(3);
    }

    /// <summary>A villager in a talk stands still, and speech bubbles fade.</summary>
    [Test]
    public void TalkingStopsThemAndBubblesFade()
    {
        Plan("plaza");
        rowan.Bubble = "hi";
        rowan.BubbleSeconds = 1;
        game.Player.Conversation = new Conversation { Villager = "rowan" };
        float x = rowan.X;
        float y = rowan.Y;

        Update(2);

        rowan.X.ShouldBe(x);
        rowan.Y.ShouldBe(y);
        rowan.Bubble.ShouldBeEmpty();
    }

    /// <summary>Wet days are spent indoors, and the tavern draws them in the evening once it is built, on some days or other.</summary>
    [Test]
    public void PlansFollowWeatherAndBuildings()
    {
        game.Services.Villagers.Plan(game.Context);
        rowan.Schedule.ShouldNotContain(entry => entry.Place == "tavern");
        rowan.Schedule.Select(entry => entry.Place).Distinct().Count().ShouldBeGreaterThan(3);

        game.World.Projects.Add("tavern");
        bool tavern = false;

        for (game.World.Day = 1; game.World.Day < 15; game.World.Day++)
        {
            game.Services.Villagers.Plan(game.Context);
            tavern |= rowan.Schedule.Any(entry => entry.Place == "tavern" && entry.Start >= 1020);
        }

        tavern.ShouldBeTrue();

        game.World.Weather = Weather.Rain;
        game.Services.Villagers.Plan(game.Context);
        rowan.Schedule.Select(entry => entry.Place).ShouldBeSubsetOf(["home", "tavern", "plaza", "market", "post", "work", "door_rowan", "building:workshop", "building:barn", "building:coop", "building:stable", "building:hutch", "building:greenhouse"]);
        rowan.Schedule.Count(entry => entry.Place == "home").ShouldBeGreaterThan(3);
    }

    /// <summary>A spouse starts and ends the day in the player's home.</summary>
    [Test]
    public void SpousesLiveWithTheirPlayer()
    {
        rowan.Partner = game.Player.Id;
        game.Player.Relationship("rowan").Status = RelationshipStatus.Married;
        game.Services.Villagers.Plan(game.Context);
        rowan.Schedule[0].Place.ShouldBe("player_home");
        rowan.Schedule[^1].Place.ShouldBe("player_home");

        Update(60);

        rowan.Map.ShouldBe("home");
    }

    /// <summary>A spouse sleeps in the bed of the farmer's home that a farmer coming from the door side does not take, and is up again in the morning.</summary>
    [Test]
    public void ASpouseSleepsInTheHomesBed()
    {
        MapState home = game.Cottage();
        rowan.Partner = game.Player.Id;
        game.Player.Relationship("rowan").Status = RelationshipStatus.Married;
        rowan.Schedule = [new ScheduleEntry { Start = 360, End = 1320, Place = "player_home", Activity = "having breakfast" }, new ScheduleEntry { Start = 1320, End = 1440, Place = "player_home", Activity = "settling in" }];
        game.State.Minutes = 1360;
        Update(600);

        Cell at = new((int)rowan.X, (int)rowan.Y);
        rowan.Map.ShouldBe("home");
        at.ShouldBe(new Cell(1, 2));
        home.ObjectAt(at)!.Kind.ShouldBe(ObjectKind.Bed);
        rowan.Asleep(game.State.Minutes).ShouldBeTrue();

        game.State.Minutes = 400;
        Update(1);
        home.ObjectAt(new Cell((int)rowan.X, (int)rowan.Y))!.Item.ShouldBe("chair");
        rowan.Asleep(game.State.Minutes).ShouldBeFalse();
    }

    /// <summary>A spouse watched from the room walks to the bed, gets in, and in the morning gets out of it again.</summary>
    [Test]
    public void ASpouseIsSeenToBedAndUp()
    {
        MapState home = game.Cottage();
        rowan.Partner = game.Player.Id;
        game.Player.Relationship("rowan").Status = RelationshipStatus.Married;
        rowan.Schedule = [new ScheduleEntry { Start = 360, End = 1320, Place = "player_home", Activity = "having breakfast" }, new ScheduleEntry { Start = 1320, End = 1440, Place = "player_home", Activity = "settling in" }];
        game.State.Minutes = 400;
        game.Stand(game.Player, new Cell(6, 6), "home");
        Update(600);
        game.State.Minutes = 1360;
        Update(100);

        new Cell((int)rowan.X, (int)rowan.Y).ShouldBe(new Cell(1, 2));

        game.State.Minutes = 400;
        Update(100);

        home.ObjectAt(new Cell((int)rowan.X, (int)rowan.Y))!.Item.ShouldBe("chair");
    }

    /// <summary>A new plan from the storyteller never takes a spouse away from the start and end of the day at home.</summary>
    [Test]
    public void APlanKeepsASpouseAtHome()
    {
        rowan.Partner = game.Player.Id;
        game.Player.Relationship("rowan").Status = RelationshipStatus.Married;
        game.Services.Villagers.Plan(game.Context);

        game.Services.Director.SetSchedule(game.Context, "rowan", [.. Enum.GetValues<DayPhase>().Select(phase => new ScheduleEntry { Phase = phase, Place = "plaza" })]);

        rowan.Schedule.Select(entry => (entry.Phase, entry.Place)).ShouldBe(
            [(DayPhase.Morning, "player_home"), (DayPhase.Morning, "plaza"), (DayPhase.Afternoon, "plaza"), (DayPhase.Evening, "plaza"), (DayPhase.Evening, "player_home")]);
    }

    /// <summary>What a villager says keeps until someone is there to see it.</summary>
    [Test]
    public void ABubbleWaitsToBeSeen()
    {
        Plan("plaza");
        game.Stand(game.Player, new Cell(2, 3), "home");
        game.Services.Director.Say(game.Context, "rowan", "Morning!");

        Update(20);
        rowan.Bubble.ShouldBe("Morning!");

        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        Update(20);
        rowan.Bubble.ShouldBeEmpty();
    }

    /// <summary>Half an hour into the night at home they are in bed, saying nothing to anyone, and in the morning they are up again.</summary>
    [Test]
    public void TheyTurnInAndRiseAgain()
    {
        Night();
        game.State.Minutes = 1330;
        Update(600);
        rowan.Map.ShouldBe("house_rowan");
        Bed().ShouldBeFalse();

        game.State.Minutes = 1360;
        Update(1);
        Bed().ShouldBeTrue();

        game.State.Minutes = 400;
        Update(1);
        Bed().ShouldBeFalse();
        game.State.Maps["house_rowan"].IsBlocked(new Cell((int)rowan.X, (int)rowan.Y)).ShouldBeFalse();
    }

    /// <summary>With someone in the room they walk across it to bed rather than turning up there.</summary>
    [Test]
    public void TheyWalkToBedWhenWatched()
    {
        Night();
        game.State.Minutes = 1330;
        Update(600);
        game.Stand(game.Player, new Cell(2, 4), "house_rowan");

        game.State.Minutes = 1360;
        Update(0.1f);
        Bed().ShouldBeFalse();
        rowan.Moving.ShouldBeTrue();

        Update(10);
        Bed().ShouldBeTrue();
    }

    /// <summary>A meal at home is taken in the chair, where there is one.</summary>
    [Test]
    public void MealsAreTakenInTheChair()
    {
        rowan.HomeTier = 1;
        rowan.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = "home", Activity = "having lunch at home" }];
        Update(600);

        game.State.Maps["house_rowan"].ObjectAt(new Cell((int)rowan.X, (int)rowan.Y))!.Item.ShouldBe("chair");
    }

    /// <summary>Whoever is to fish stands where there is water to cast into.</summary>
    [Test]
    public void FishersStandAtTheWater()
    {
        rowan.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = "pond", Activity = "fishing the pond" }];
        Update(600);

        Cell at = new((int)rowan.X, (int)rowan.Y);
        ((Cell[])[new(at.X, at.Y + 1), new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1)]).ShouldContain(cell => game.Farm.GroundAt(cell) == Ground.Water);
    }

    private void Night()
        => rowan.Schedule = [new ScheduleEntry { Start = 1320, End = 1440, Place = "home", Activity = "writing up the day" }];

    private bool Bed()
        => game.State.Maps["house_rowan"].ObjectAt(new Cell((int)rowan.X, (int)rowan.Y))?.Kind == ObjectKind.Bed;

    private void Plan(string place)
        => rowan.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = place }];

    private void Update(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.1f)
        {
            game.Services.Villagers.Update(game.Context, 0.1f);
        }
    }
}
