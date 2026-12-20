namespace Markwardt.TownSim;

/// <summary>Tests of what happens overhead and what it does.</summary>
internal sealed class SkyTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Only a clear day holds anything, each season has its own, and a rainbow follows rain.</summary>
    [Test]
    public void EachEventKeepsToItsSeasonAndWeather()
    {
        Rolled(Season.Winter, Weather.Sunny, Weather.Sunny).ShouldBe([SkyEvent.None, SkyEvent.Aurora, SkyEvent.MeteorShower], ignoreOrder: true);
        Rolled(Season.Summer, Weather.Sunny, Weather.Sunny).ShouldBe([SkyEvent.None, SkyEvent.MeteorShower, SkyEvent.Whales], ignoreOrder: true);
        Rolled(Season.Spring, Weather.Sunny, Weather.Sunny).ShouldBe([SkyEvent.None, SkyEvent.Fog, SkyEvent.MeteorShower, SkyEvent.Whales], ignoreOrder: true);
        Rolled(Season.Fall, Weather.Storm, Weather.Sunny).ShouldContain(SkyEvent.Rainbow);
        Rolled(Season.Winter, Weather.Rain, Weather.Sunny).ShouldNotContain(SkyEvent.Rainbow);
        Rolled(Season.Summer, Weather.Sunny, Weather.Rain).ShouldBe([SkyEvent.None]);
    }

    /// <summary>The day turn brings in what was foreseen, or drops it when the weather has no room, and says so.</summary>
    [Test]
    public void TheDayTurnBringsInTheForeseenSky()
    {
        game.World.Forecast = Weather.Sunny;
        game.World.SkyTomorrow = SkyEvent.Fog;

        game.Sleep();

        game.World.Sky.ShouldBe(SkyEvent.Fog);
        game.State.Overhead.ShouldBe(SkyEvent.Fog);
        game.Messages.ShouldContain("Mist lies over the valley this morning.");

        game.World.Forecast = Weather.Rain;
        game.World.SkyTomorrow = SkyEvent.MeteorShower;
        game.Sleep();

        game.World.Sky.ShouldBe(SkyEvent.None);
    }

    /// <summary>Each event shows only in its own part of the day: mist in the morning, a rainbow in the afternoon, and stars and lights in the evening.</summary>
    [Test]
    public void EventsShowInTheirPartOfTheDay()
    {
        Shown(SkyEvent.Fog, DayPhase.Morning).ShouldBe(SkyEvent.Fog);
        Shown(SkyEvent.Fog, DayPhase.Afternoon).ShouldBe(SkyEvent.None);
        Shown(SkyEvent.Rainbow, DayPhase.Morning).ShouldBe(SkyEvent.None);
        Shown(SkyEvent.Rainbow, DayPhase.Afternoon).ShouldBe(SkyEvent.Rainbow);
        Shown(SkyEvent.Rainbow, DayPhase.Evening).ShouldBe(SkyEvent.None);
        Shown(SkyEvent.Aurora, DayPhase.Afternoon).ShouldBe(SkyEvent.None);
        Shown(SkyEvent.Aurora, DayPhase.Evening).ShouldBe(SkyEvent.Aurora);
        Shown(SkyEvent.MeteorShower, DayPhase.Evening).ShouldBe(SkyEvent.MeteorShower);
    }

    /// <summary>A rainbow is welcomed once as the afternoon begins.</summary>
    [Test]
    public void ARainbowIsWelcomedInTheAfternoon()
    {
        game.World.Sky = SkyEvent.Rainbow;
        game.State.Phase = DayPhase.Afternoon;

        game.Services.Sky.Update(game.Context);
        game.Services.Sky.Update(game.Context);

        game.Messages.Count(message => message == "A rainbow stands over the valley!").ShouldBe(1);
    }

    /// <summary>A fixed handful of stars fall once as the evening begins, near whoever is out, and a shard is picked up like any find.</summary>
    [Test]
    public void ShardsFallAndArePickedUp()
    {
        game.World.Sky = SkyEvent.MeteorShower;
        game.State.Phase = DayPhase.Afternoon;
        game.Services.Sky.Update(game.Context);
        Shards(game.Farm).ShouldBeEmpty();

        game.State.Phase = DayPhase.Evening;
        game.Services.Sky.Update(game.Context);
        game.Services.Sky.Update(game.Context);

        List<Cell> shards = Shards(game.Farm);
        shards.Count.ShouldBe(5);
        game.Messages.ShouldContain("Stars are falling! Look for their shards on the ground.");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "starfall");

        game.Stand(player, new Cell(shards[0].X, shards[0].Y));
        game.Send(player, CommandKind.Interact, shards[0]);

        player.Inventory.CountOf("star_shard").ShouldBeGreaterThan(0);
        Shards(game.Farm).Count.ShouldBe(4);
    }

    /// <summary>A few shards are left by dawn for those who slept, and are gone the dawn after.</summary>
    [Test]
    public void SomeShardsAreLeftByDawnAndBurnOutTheNext()
    {
        game.World.Sky = SkyEvent.MeteorShower;
        game.State.Phase = DayPhase.Evening;
        game.Sleep();

        Shards(game.Farm).Count.ShouldBe(3);

        game.World.Sky = SkyEvent.None;
        game.Sleep();

        Shards(game.Farm).ShouldBeEmpty();
    }

    /// <summary>A shower that never began, because the day was slept through, leaves no shards.</summary>
    [Test]
    public void ASleptThroughShowerLeavesNoShards()
    {
        game.World.Sky = SkyEvent.MeteorShower;
        game.Sleep();

        Shards(game.Farm).ShouldBeEmpty();
    }

    /// <summary>Under the northern lights a farmer out of doors is rested once, and one indoors is not, until they step out.</summary>
    [Test]
    public void TheAuroraRestsThoseOutsideOnce()
    {
        game.World.Sky = SkyEvent.Aurora;
        game.State.Phase = DayPhase.Evening;
        game.Stand(player, new Cell(3, 3), "home");

        game.Services.Sky.Update(game.Context);
        player.Potency(BuffKind.Vigor, game.State.Minutes).ShouldBe(0);

        game.Stand(player, TestAt.Of("settlement", 40, 36));
        game.Services.Sky.Update(game.Context);
        player.Potency(BuffKind.Vigor, game.State.Minutes).ShouldBe(1);
        player.Buffs.Clear();
        game.Services.Sky.Update(game.Context);

        player.Potency(BuffKind.Vigor, game.State.Minutes).ShouldBe(0, "once");
        player.Fullness.ShouldBe(player.MaxFullness);
    }

    /// <summary>The star ring mends a little over the evening that begins, whatever the sky, and fills nothing.</summary>
    [Test]
    public void TheStarRingRestoresAsEveningBegins()
    {
        player.Ring = "star_ring";
        game.Services.Sky.Update(game.Context);
        player.ActiveBuffs(game.State.Minutes).ShouldBeEmpty();

        game.State.Phase = DayPhase.Evening;
        game.Services.Sky.Update(game.Context);
        game.Services.Sky.Update(game.Context);
        player.Potency(BuffKind.Vigor, game.State.Minutes).ShouldBe(1);
        player.Fullness.ShouldBe(player.MaxFullness);
    }

    /// <summary>In the mist fish bite sooner.</summary>
    [Test]
    public void FishBiteSoonerInTheMist()
    {
        float clear = Wait(SkyEvent.None);

        Wait(SkyEvent.Fog).ShouldBe(clear * 0.6f, 0.001f);
    }

    /// <summary>The astronomer, in a talk, tells of tonight and tomorrow, and a telescope tells of tomorrow.</summary>
    [Test]
    public void TheSkyCanBeForetold()
    {
        game.World.Sky = SkyEvent.MeteorShower;
        game.World.SkyTomorrow = SkyEvent.Rainbow;

        game.Send(player, CommandKind.Stargaze);
        game.Messages.ShouldBeEmpty();

        Cell beside = game.Meet(player, "ione");
        game.Send(player, CommandKind.Interact, beside);
        game.Send(player, CommandKind.Stargaze);

        game.Messages.ShouldContain($"Ione: \"Tonight, {SkyEvent.MeteorShower.Omen}. Tomorrow, {SkyEvent.Rainbow.Omen}.\"");

        game.Send(player, CommandKind.EndTalk);
        game.State.Villagers["ione"].Arrived = false;
        Cell spot = TestAt.Of("settlement", 20, 30);
        game.Clear(game.Farm, spot);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "telescope", Health = 1 };
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Send(player, CommandKind.Interact, spot);

        game.Messages.ShouldContain($"Through the glass you read the sky. Tomorrow, {SkyEvent.Rainbow.Omen}.");
    }

    /// <summary>A change of weather by the storyteller takes with it a sky the new weather has no room for.</summary>
    [Test]
    public void AChangedForecastCanCloudOverTheSky()
    {
        game.World.SkyTomorrow = SkyEvent.MeteorShower;

        game.Services.Director.SetForecast(game.Context, Weather.Rain);

        game.World.SkyTomorrow.ShouldBe(SkyEvent.None);
    }

    /// <summary>A sky whale answers a farmer who dances under the pod, once in a day, and only while it passes.</summary>
    [Test]
    public void AWhaleAnswersADancer()
    {
        game.World.Sky = SkyEvent.Whales;
        game.State.Phase = DayPhase.Morning;
        game.Send(player, CommandKind.Emote, number: 4);
        Amber().ShouldBe(0);

        game.State.Phase = DayPhase.Afternoon;
        game.Send(player, CommandKind.Emote, number: 4);
        game.Services.Sky.Hail(game.Context, player);

        Amber().ShouldBe(1);
        player.WhaleDay.ShouldBe(game.World.Day);
    }

    private int Amber()
        => player.Inventory.CountOf("cloud_amber") + game.State.Drops.Where(drop => drop.Item == "cloud_amber").Sum(drop => drop.Count);

    /// <summary>The sky is saved and sent with the rest of the world.</summary>
    [Test]
    public void TheSkyIsKept()
    {
        game.World.Sky = SkyEvent.Aurora;
        game.World.SkyTomorrow = SkyEvent.Fog;

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.World.Sky.ShouldBe(SkyEvent.Aurora);
        read.World.SkyTomorrow.ShouldBe(SkyEvent.Fog);
    }

    private HashSet<SkyEvent> Rolled(Season season, Weather before, Weather weather)
        => [.. Enumerable.Range(0, 600).Select(_ => game.Services.Sky.Roll(game.Context, season, before, weather))];

    private SkyEvent Shown(SkyEvent sky, DayPhase phase)
    {
        game.World.Sky = sky;
        game.State.Phase = phase;
        return game.State.Overhead;
    }

    private List<Cell> Shards(MapState map)
        => [.. map.Objects.Where(pair => pair.Value.Item == "star_shard").Select(pair => map.CellAt(pair.Key))];

    private float Wait(SkyEvent sky)
    {
        game.World.Sky = sky;
        SimContext context = new(game.State, game.Services.Catalog, new Random(3));
        MapState river = game.State.MapOf("river")!;
        player.Map = "overworld";
        Cell water = Enumerable.Range(0, river.Width * river.Height).Select(river.CellAt).First(cell => river.GroundAt(cell) == Ground.Water);
        game.Services.Fishing.Cast(context, player, water).ShouldBeTrue();
        return player.ActivitySeconds;
    }
}
