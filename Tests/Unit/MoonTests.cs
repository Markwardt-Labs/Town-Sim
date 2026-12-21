namespace Markwardt.TownSim;

/// <summary>Tests of the moon's eight day cycle and what the full and new moon do.</summary>
internal sealed class MoonTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with the farmer out on the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.State.Phase = DayPhase.Evening;
    }

    /// <summary>The phases come round in eight days, the new moon darkening the evening and the full moon lighting it, and each has its picture.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task EightPhasesComeRound()
    {
        IArt art = (await TestScreens.Load()).Art;
        WorldFacts world = game.World;
        world.Day = 16;
        world.Moon.ShouldBe(MoonPhase.New);
        world.MoonTomorrow.ShouldBe(MoonPhase.WaxingCrescent);
        world.Day = 20;
        world.Moon.ShouldBe(MoonPhase.Full);
        world.Day = 28;
        world.Moon.ShouldBe(MoonPhase.Full);

        foreach (MoonPhase phase in Enum.GetValues<MoonPhase>())
        {
            art.Has(phase.Icon).ShouldBeTrue();
            phase.Glow.ShouldBeLessThanOrEqualTo(MoonPhase.Full.Glow);
        }

        MoonPhase.New.Glow.ShouldBeLessThan(0);
        MoonPhase.New.Occasion.ShouldNotBeNull();
        MoonPhase.Full.Occasion.ShouldNotBeNull();
        MoonPhase.FirstQuarter.Occasion.ShouldBeNull();
        game.State.Dial.ShouldBe(world.Moon.Icon);
        game.State.Phase = DayPhase.Morning;
        game.State.Dial.ShouldBe("ui_morning");
    }

    /// <summary>The full moon is welcomed as the evening begins, and a dance under it mends a farmer once a night, and only then.</summary>
    [Test]
    public void ADanceUnderTheFullMoonMends()
    {
        game.World.Day = 20;
        game.Services.Sky.Update(game.Context);
        game.Messages.ShouldContain(message => message.StartsWith("A full moon rises", StringComparison.Ordinal));

        player.Health = 10;
        game.Send(player, CommandKind.Emote, number: 4);

        player.Health.ShouldBe(Math.Min(player.MaxHealth, 20));
        player.MoonDay.ShouldBe(20);

        player.Health = 10;
        game.Send(player, CommandKind.Emote, number: 4);
        player.Health.ShouldBe(10);

        game.World.Day = 28;
        game.State.Phase = DayPhase.Afternoon;
        game.Send(player, CommandKind.Emote, number: 4);
        player.Health.ShouldBe(10);

        game.World.Day = 27;
        game.State.Phase = DayPhase.Evening;
        game.Send(player, CommandKind.Emote, number: 4);
        player.Health.ShouldBe(10);
    }

    /// <summary>On the darkest night a lone star falls for each farmer out of doors, and none indoors.</summary>
    [Test]
    public void TheNewMoonLetsAStarFall()
    {
        game.World.Day = 16;
        game.Services.Sky.Update(game.Context);
        game.Services.Sky.Update(game.Context);

        game.Messages.ShouldContain("There is no moon tonight, and the stars burn sharp.");
        game.Farm.Objects.Values.Count(found => found.Item == "star_shard").ShouldBe(1);

        game.Stand(player, game.State.Maps["home"].Places["spawn"], "home");
        game.World.SkyShown = null;
        game.Services.Sky.Update(game.Context);
        game.Farm.Objects.Values.Count(found => found.Item == "star_shard").ShouldBe(1);
    }

    /// <summary>A lunar dial, which Ione teaches, tells the moon when it is read.</summary>
    [Test]
    public void ALunarDialIsRead()
    {
        game.Services.Catalog.Recipes.ShouldContain(recipe => recipe.Output == "moon_dial" && recipe.Teacher == "ione");
        game.World.Day = 21;
        Cell spot = TestAt.Of("settlement", 20, 30);
        game.Clear(game.Farm, spot);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "moon_dial", Health = 1 };
        game.Stand(player, new Cell(spot.X - 1, spot.Y));

        game.Send(player, CommandKind.Interact, spot);

        game.Messages.ShouldContain("The moon is a waning gibbous tonight, and will be at its last quarter tomorrow.");
    }

    /// <summary>A grandfather clock names the day of the year and the next festival, counting on into the next season.</summary>
    [Test]
    public void AGrandfatherClockReadsTheCalendar()
    {
        game.World.Day = 22;
        game.World.CalendarNews.ShouldBe("It is Spring 22, year 1. The Egg Hunt is in 2 days.");
        game.World.Day = 24;
        game.World.CalendarNews.ShouldBe("It is Spring 24, year 1. The Egg Hunt is today.");
        game.World.Day = 25;
        game.World.CalendarNews.ShouldBe("It is Spring 25, year 1. The Tide Day is in 6 days.");
        game.World.Day = 13;
        game.World.CalendarNews.ShouldEndWith("The Blossom Dance is tomorrow.");

        Cell spot = TestAt.Of("settlement", 20, 30);
        game.Clear(game.Farm, spot);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "grandfather_clock", Health = 1 };
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Send(player, CommandKind.Interact, spot);

        game.Messages.ShouldContain(message => message.EndsWith("The Blossom Dance is tomorrow.", StringComparison.Ordinal));
        string part = game.State.Phase.Label.ToLowerInvariant();
        game.Messages.ShouldContain(message => message.StartsWith($"It is {part}. ", StringComparison.Ordinal));
        game.Messages.ShouldNotContain(message => System.Text.RegularExpressions.Regex.IsMatch(message, @"\d:\d\d"));
        game.Farm.ObjectAt(spot)!.Look.ShouldBe(1);
    }

    /// <summary>A placed telescope tells the sky and also changes its look.</summary>
    [Test]
    public void ATelescopeReadsTheSkyAndChangesItsLook()
    {
        Cell spot = TestAt.Of("settlement", 20, 30);
        game.Clear(game.Farm, spot);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "telescope", Health = 1 };
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Send(player, CommandKind.Interact, spot);

        game.Messages.ShouldContain(message => message.StartsWith("Through the glass you read the sky.", StringComparison.Ordinal));
        game.Farm.ObjectAt(spot)!.Look.ShouldBe(1);
    }

    /// <summary>The astronomer and a telescope both say what the moon will do.</summary>
    [Test]
    public void TheMoonCanBeForetold()
    {
        game.World.Day = 19;
        Cell beside = game.Meet(player, "ione");
        game.Send(player, CommandKind.Interact, beside);
        game.Send(player, CommandKind.Stargaze);

        game.Messages.ShouldContain("The moon is a waxing gibbous tonight, and will be full tomorrow.");
    }
}
