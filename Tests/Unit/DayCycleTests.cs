namespace Markwardt.TownSim;

/// <summary>Tests of sleeping and the turn of the day.</summary>
internal sealed class DayCycleTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with two players.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
    }

    /// <summary>A grandfather clock strikes as the day moves on and as a new one starts, where it stands.</summary>
    [Test]
    public void AGrandfatherClockStrikesTheHours()
    {
        Cell spot = TestAt.Of("settlement", 20, 30);
        game.Clear(game.Farm, spot);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "grandfather_clock", Health = 1 };

        game.Services.Days.NextPhase(game.Context);

        SimEvent strike = game.Context.Events.Single(happened => happened.Kind == SimEventKind.Sound && happened.Text == "bell");
        (strike.Map, strike.X, strike.Y).ShouldBe((game.Farm.Id, spot.X + 0.5f, spot.Y + 0.5f));

        game.Context.Events.Clear();
        game.Sleep();

        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Sound && happened.Text == "bell").ShouldBe(1);
    }

    /// <summary>Everyone wakes with nothing out in their hands, whatever they went to bed holding.</summary>
    [Test]
    public void EveryoneWakesEmptyHanded()
    {
        foreach (PlayerState player in game.Context.Active)
        {
            game.Take(player, 0);
            player.Held.ShouldNotBeNull();
        }

        game.Sleep();

        game.Context.Active.ShouldAllBe(player => player.Held == null && player.Stowed);
    }

    /// <summary>The day only ends when everyone playing is in bed.</summary>
    [Test]
    public void EveryoneMustSleep()
    {
        game.Stand(player, new Cell(2, 3), "home");
        game.Send(player, CommandKind.Interact, new Cell(2, 2));
        player.Activity.ShouldBe(PlayerActivity.Sleeping);
        game.Run(1);
        game.World.Day.ShouldBe(1);

        game.Walk(player, 1, 0);
        player.Activity.ShouldBe(PlayerActivity.Idle);

        player.Energy = 4;
        game.Sleep();
        game.World.Day.ShouldBe(2);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        player.Energy.ShouldBe(player.MaxEnergy);
        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Map.ShouldBe("home");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.DayStarted && happened.Value == 2);
    }

    /// <summary>Staying up costs nothing: the evening holds until the players are ready for bed, and the day never ends by itself.</summary>
    [Test]
    public void StayingUpCostsNothing()
    {
        game.World.Money = 20000;
        game.State.Phase = DayPhase.Evening;
        game.State.Enemies.Clear();
        player.Energy = 100;

        game.Run(600);

        game.World.Day.ShouldBe(1);
        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.World.Money.ShouldBe(20000);
        player.Energy.ShouldBe(100);

        foreach (PlayerState each in game.State.Players.Values)
        {
            game.Send(each, CommandKind.MoveOn, number: 1);
        }

        game.Run(0.2f);

        game.World.Day.ShouldBe(2);
        game.World.Money.ShouldBe(20000);
        player.Energy.ShouldBe(player.MaxEnergy);
    }

    /// <summary>The forecast becomes the weather, and passing things are cleared away.</summary>
    [Test]
    public void ANewDayTidiesTheWorld()
    {
        game.World.Forecast = Weather.Storm;
        game.World.Festival = "x";
        game.World.Requests.Add(new RequestState { Id = 1, Villager = "rowan" });
        game.World.Requests.Add(new RequestState { Id = 2, Villager = "finn" });

        for (int letter = 0; letter < 30; letter++)
        {
            game.World.Letters.Add(new Letter { Id = 100 + letter });
        }

        game.Services.Actions.Map(game.Context, "mine1");
        game.Context.Drop("wood", 1, "forest", 5, 5);
        game.State.Enemies.Add(new EnemyState { Id = 9999, Kind = "slime", Map = game.Farm.Id });

        game.Sleep();

        game.World.Weather.ShouldBe(Weather.Storm);
        game.World.Festival.ShouldBeEmpty();
        game.World.Requests.Select(request => request.Id).ShouldBe([1, 2], "a request stays posted until it is fulfilled");
        game.World.Letters.Count.ShouldBe(20);
        game.World.Letters[^1].Id.ShouldBe(129);
        game.State.Maps.Keys.ShouldNotContain("mine1");
        game.State.Drops.ShouldAllBe(drop => !drop.Map.StartsWith("mine", StringComparison.Ordinal), "what lay in the mines is carried up, not left in a floor that is lost");
        game.State.Enemies.ShouldNotContain(enemy => enemy.Id == 9999);
        game.State.Enemies.ShouldContain(enemy => game.State.AreaOf(enemy) == "forest");
    }

    /// <summary>Saplings become trees and wild things sprout, though never on the farm.</summary>
    [Test]
    public void TheWildGrowsBack()
    {
        MapState forest = game.State.MapOf("forest")!;
        foreach (int index in Woods(forest).Select(pair => pair.Key).ToList())
        {
            forest.Objects.Remove(index);
        }

        forest.Objects[forest.Index(TestAt.Of("forest", 5, 5))] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling" };
        List<int> farmPlot = [.. game.Farm.Objects.Keys.Where(Plot)];

        for (int day = 0; day < 4; day++)
        {
            game.Sleep();
        }

        forest.ObjectAt(TestAt.Of("forest", 5, 5))!.Kind.ShouldBe(ObjectKind.Tree);
        forest.ObjectAt(TestAt.Of("forest", 5, 5))!.Item.ShouldBe("tree_pine", "one that came up by itself is the tree of the pinewood");
        Woods(forest).ShouldContain(pair => pair.Value.Kind == ObjectKind.Forage);
        Woods(forest).ShouldContain(pair => pair.Value.Kind == ObjectKind.Rock);
        game.Farm.Objects.Keys.Where(Plot)
            .Except(farmPlot).Count(index => game.Farm.Objects[index].Kind != ObjectKind.Placed).ShouldBe(0);
    }

    /// <summary>Snow only falls in winter, rain never does.</summary>
    [Test]
    public void WeatherSuitsTheSeason()
    {
        List<Weather> Rolls(Season season) => [.. Enumerable.Range(0, 400).Select(_ => game.Services.Days.Roll(game.Context, season)).Distinct()];

        Rolls(Season.Winter).ShouldBe([Weather.Snow, Weather.Sunny], true);
        Rolls(Season.Spring).ShouldBe([Weather.Sunny, Weather.Rain, Weather.Storm], true);
    }

    /// <summary>Villagers wake at their doors with a plan for the day.</summary>
    [Test]
    public void VillagersStartTheDayAtHome()
    {
        game.Arrive("rowan");
        game.State.Villagers["rowan"].Map = "house_rowan";
        game.State.Villagers["rowan"].Mood = "grumpy";

        game.Sleep();

        VillagerState rowan = game.State.Villagers["rowan"];
        game.State.AreaOf(rowan).ShouldBe("settlement");
        rowan.Mood.ShouldBe("content");
        rowan.Y.ShouldBeGreaterThan(game.Services.Generator.DoorOf("rowan").Y);
        rowan.Schedule.Select(entry => entry.Phase).Distinct().ShouldBe([DayPhase.Morning, DayPhase.Afternoon, DayPhase.Evening]);
    }

    private bool Plot(int index)
    {
        Cell origin = game.Farm.Origin("settlement");
        return game.Farm.AreaAt(game.Farm.CellAt(index)) == "settlement" && game.Farm.CellAt(index) is { } cell && cell.X - origin.X is >= 7 and <= 38 && cell.Y - origin.Y is >= 13 and <= 43;
    }

    private IEnumerable<KeyValuePair<int, MapObject>> Woods(MapState forest)
        => forest.Objects.Where(pair => forest.AreaAt(forest.CellAt(pair.Key)) == "forest");
}
