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

    /// <summary>With no way through they turn up rather than being stranded.</summary>
    [Test]
    public void ABoxedInVillagerStillArrives()
    {
        Cell here = new((int)rowan.X, (int)rowan.Y);

        foreach (Cell cell in (Cell[])[new(here.X - 1, here.Y), new(here.X + 1, here.Y), new(here.X, here.Y - 1), new(here.X, here.Y + 1)])
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Rock };
        }

        Plan("plaza");
        Update(0.1f);
        MathF.Abs(rowan.Y - game.Farm.PlaceOf("settlement", "plaza").Y).ShouldBeGreaterThan(3);

        Update(10);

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

    /// <summary>Wet days are spent indoors, and the evening moves to the tavern once built.</summary>
    [Test]
    public void PlansFollowWeatherAndBuildings()
    {
        game.Services.Villagers.Plan(game.Context);
        rowan.Schedule.ShouldContain(entry => entry.Place == "forest_edge");
        rowan.Schedule.ShouldContain(entry => entry.Place == "plaza");
        rowan.Schedule.First(entry => entry.Phase == DayPhase.Evening).Place.ShouldBe("plaza");

        game.World.Projects.Add("tavern");
        game.Services.Villagers.Plan(game.Context);
        rowan.Schedule.First(entry => entry.Phase == DayPhase.Evening).Place.ShouldBe("tavern");

        game.World.Weather = Weather.Rain;
        game.Services.Villagers.Plan(game.Context);
        rowan.Schedule.Where(entry => entry.Phase != DayPhase.Evening).Select(entry => entry.Place).ShouldBe(["home", "home"]);
        rowan.Schedule.Where(entry => entry.Phase == DayPhase.Evening).Select(entry => entry.Place).ShouldBe(["tavern", "home"]);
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
        game.Stand(game.Player, new Cell(2, 3), "home");
        game.Services.Director.Say(game.Context, "rowan", "Morning!");

        Update(20);
        rowan.Bubble.ShouldBe("Morning!");

        game.Stand(game.Player, TestAt.Of("settlement", 30, 26));
        Update(20);
        rowan.Bubble.ShouldBeEmpty();
    }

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
