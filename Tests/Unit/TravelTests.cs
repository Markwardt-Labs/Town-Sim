namespace Markwardt.TownSim;

/// <summary>Tests of the ferries and caravans and of the far stops they reach.</summary>
internal sealed class TravelTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState ben = null!;
    private ICatalog catalog = null!;

    /// <summary>Starts a world with two players, the bridge and the causeway open and money in the purse.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Ben");
        ada = game.Player;
        ben = game.State.Players.Values.Last();
        catalog = game.Services.Catalog;
        game.World.Cleared.Add("bridge");
        game.World.Cleared.Add("causeway");
        game.World.Money = 2000;
        At(DayPhase.Morning);
        game.State.World.Weather = Weather.Sunny;
    }

    /// <summary>A new valley has no posts, and they are set down once a second stop of their kind opens, without anything else asking for it.</summary>
    [Test]
    public void PostsComeOnlyWithSomewhereToGo()
    {
        TestGame fresh = new();
        IEnumerable<MapObject> Posts()
            => fresh.State.Maps.Values.Where(map => map.Id is "overworld" or "isles").SelectMany(map => map.Objects.Values).Where(thing => thing.Item is "ferry_post" or "caravan_wagon");

        fresh.Run(1);
        Posts().ShouldBeEmpty();

        fresh.World.Cleared.Add("causeway");
        fresh.Run(1);
        Posts().Select(post => post.Text).ShouldBe(["gate_wagon", "coast_wagon"], ignoreOrder: true);

        fresh.World.Cleared.Add("bridge");
        fresh.Run(1);
        Posts().Select(post => post.Text).ShouldBe(["gate_wagon", "coast_wagon", "river_dock", "coast_pier"], ignoreOrder: true);
    }

    /// <summary>Every stop stands on a map and place that exist, asks for obstacles and items that exist, and a far stop always has a way home.</summary>
    [Test]
    public void EveryStopIsReal()
    {
        catalog.Stops.Select(stop => stop.Id).Distinct().Count().ShouldBe(catalog.Stops.Count);
        catalog.Stops.Count(stop => stop.Kind == StopKind.Ferry).ShouldBeGreaterThanOrEqualTo(2);
        catalog.Stops.Count(stop => stop.Kind == StopKind.Caravan).ShouldBeGreaterThanOrEqualTo(2);

        game.World.Cleared.UnionWith(catalog.Stops.SelectMany(stop => stop.Needs).Where(need => !need.StartsWith("fact:", StringComparison.Ordinal)));
        game.World.Totals["fact_unlock_ren_fjord"] = 1;

        foreach (StopInfo stop in catalog.Stops)
        {
            stop.Needs.ShouldAllBe(need => need.StartsWith("fact:", StringComparison.Ordinal) || catalog.Obstacles.Any(obstacle => obstacle.Id == need), stop.Id);
            stop.Fare.ShouldBeGreaterThan(0, stop.Id);

            if (stop.Tokens > 0)
            {
                catalog.Items.ShouldContainKey(stop.Token!);
            }

            if (stop.Back is not null)
            {
                catalog.Stops.Single(known => known.Id == stop.Back).Kind.ShouldBe(stop.Kind);
            }

            if (stop.Errand is { } errand)
            {
                catalog.Items.ShouldContainKey(errand.Item);
                catalog.Items.ShouldContainKey(errand.Gift);
                stop.Keeper.ShouldNotBeNullOrEmpty();
            }

            MapState map = game.Services.Actions.Map(game.Context, stop.Map);
            game.Services.Travel.Lay(game.Context);
            map.Places.ShouldContainKey("stop_" + stop.Id, stop.Id);
            map.Places["stop_" + stop.Id].ShouldNotBe(default);
            map.ObjectAt(map.Places["stop_" + stop.Id])!.Text.ShouldBe(stop.Id);
        }

        catalog.Stalls.Keys.ShouldAllBe(id => catalog.Stops.Any(stop => stop.Id == id));
        catalog.Stalls.Values.SelectMany(wares => wares).ShouldAllBe(ware => catalog.Items.ContainsKey(ware.Item));
        catalog.Stops.Where(stop => stop.Map is "delta" or "fjord").ShouldAllBe(stop => stop.Back != null);
    }

    /// <summary>Riding takes the player to the stop and charges the fare once, at a service that runs.</summary>
    [Test]
    public void ARideCostsTheFareAndArrives()
    {
        Stand(ada, "river_dock");
        int money = game.World.Money;

        Ride(ada, "river_dock", "coast_pier");

        game.World.Money.ShouldBe(money - catalog.Stops.Single(stop => stop.Id == "coast_pier").Fare);
        game.World.Total("rides").ShouldBe(1);
        Near(ada, "coast_pier").ShouldBeTrue();
        ada.Boarding.ShouldBe("");
    }

    /// <summary>Companions who wait at the stop and are near go along and pay their own fare, and the rest stay.</summary>
    [Test]
    public void WaitingCompanionsGoAlong()
    {
        PlayerState cy = game.Simulation.Join("Cy");
        game.Equip(cy);
        Stand(ada, "river_dock");
        Stand(ben, "river_dock");
        Stand(cy, "river_dock");
        game.Send(ben, CommandKind.Wait, number: 1, text: "");
        ben.Visiting = "river_dock";
        game.Send(ben, CommandKind.Wait, number: 1);
        ben.Boarding.ShouldBe("river_dock");
        int money = game.World.Money;

        Ride(ada, "river_dock", "coast_pier");

        game.World.Money.ShouldBe(money - (2 * catalog.Stops.Single(stop => stop.Id == "coast_pier").Fare));
        Near(ben, "coast_pier").ShouldBeTrue();
        Near(cy, "river_dock").ShouldBeTrue();
        Near(cy, "coast_pier").ShouldBeFalse();
    }

    /// <summary>The ferry runs in the morning and afternoon and the caravan in the morning, and a storm stops both.</summary>
    [Test]
    public void SchedulesFollowThePartsOfTheDay()
    {
        StopInfo ferry = catalog.Stops.Single(stop => stop.Id == "river_dock");
        StopInfo wagon = catalog.Stops.Single(stop => stop.Id == "gate_wagon");

        game.State.ServiceOf(ferry).Running.ShouldBeTrue();
        game.State.ServiceOf(wagon).Running.ShouldBeTrue();

        At(DayPhase.Afternoon);
        game.State.ServiceOf(ferry).Running.ShouldBeTrue();
        game.State.ServiceOf(wagon).Running.ShouldBeFalse();
        game.State.ServiceOf(wagon).Words.ShouldBe("Leaves again tomorrow morning.");

        At(DayPhase.Evening);
        game.State.ServiceOf(ferry).Running.ShouldBeFalse();
        game.State.ServiceOf(ferry).Words.ShouldBe("Sails again tomorrow morning.");

        At(DayPhase.Morning);
        game.World.Weather = Weather.Storm;
        game.State.ServiceOf(ferry).Words.ShouldBe("Not sailing today.");
        game.State.ServiceOf(wagon).Words.ShouldBe("Not running today.");
    }

    /// <summary>A ride is refused out of hours, in a storm, from the wrong place, or to a stop that is not open, and costs nothing.</summary>
    [Test]
    public void RefusedRidesCostNothing()
    {
        Stand(ada, "river_dock");
        int money = game.World.Money;

        game.World.Weather = Weather.Storm;
        Ride(ada, "river_dock", "coast_pier");
        game.Messages.ShouldContain("Not sailing today.");
        game.World.Weather = Weather.Sunny;

        At(DayPhase.Evening);
        Ride(ada, "river_dock", "coast_pier");
        At(DayPhase.Morning);

        Ride(ada, "river_dock", "gate_wagon");
        Ride(ada, "river_dock", "nowhere");
        Ride(ada, "river_dock", "river_dock");
        Ride(ada, "coast_pier", "river_dock");
        Ride(ada, "river_dock", "fjord_landing");
        Ride(ada, "river_dock", new string('z', 4000));

        game.World.Money.ShouldBe(money);
        game.World.Total("rides").ShouldBe(0);
        Near(ada, "river_dock").ShouldBeTrue();

        game.Stand(ada, new Cell(2, 2), "home");
        Ride(ada, "river_dock", "coast_pier");
        game.World.Total("rides").ShouldBe(0);

        Stand(ada, "river_dock");
        game.World.Money = 5;
        Ride(ada, "river_dock", "coast_pier");
        game.World.Total("rides").ShouldBe(0);
        game.Messages.ShouldContain("Not enough gold.");
    }

    /// <summary>The far stops are only reached by the ferry, made when first arrived at, and always have a free way back whatever the hour.</summary>
    [Test]
    public void TheDeltaIsReachedAndLeftAtAnyHour()
    {
        game.State.Maps.ContainsKey("delta").ShouldBeFalse();
        Stand(ada, "river_dock");
        Ride(ada, "river_dock", "delta_landing");

        ada.Map.ShouldBe("delta");
        game.State.Maps.ShouldContainKey("delta");
        game.State.Enemies.Count(enemy => enemy.Map == "delta").ShouldBeGreaterThan(0);
        Near(ada, "delta_landing").ShouldBeTrue();

        game.World.Weather = Weather.Storm;
        At(DayPhase.Evening);
        int money = game.World.Money;
        Ride(ada, "delta_landing", "river_dock");

        ada.Map.ShouldBe("overworld");
        game.World.Money.ShouldBe(money);
        Near(ada, "river_dock").ShouldBeTrue();
    }

    /// <summary>The fjord asks for oil as well as coin and an opened way, and a rider without it is left behind.</summary>
    [Test]
    public void TheFjordAsksForOil()
    {
        Stand(ada, "river_dock");
        Ride(ada, "river_dock", "fjord_landing");
        game.World.Total("rides").ShouldBe(0);

        game.World.Cleared.Add("icefall");
        Ride(ada, "river_dock", "fjord_landing");
        game.World.Total("rides").ShouldBe(0);
        game.Messages.ShouldNotContain("The fare asks for 2 lamp oil.");

        game.World.Totals["fact_unlock_ren_fjord"] = 1;
        Ride(ada, "river_dock", "fjord_landing");
        game.World.Total("rides").ShouldBe(0);
        game.Messages.ShouldContain("The fare asks for 2 lamp oil.");

        ada.Inventory.Add(catalog.Items["lamp_oil"], 2);
        Ride(ada, "river_dock", "fjord_landing");
        ada.Map.ShouldBe("fjord");
        ada.Inventory.CountOf("lamp_oil").ShouldBe(0);
    }

    /// <summary>A repaired ferry halves its fares.</summary>
    [Test]
    public void ARepairedFerryIsCheaper()
    {
        StopInfo pier = catalog.Stops.Single(stop => stop.Id == "coast_pier");
        game.State.FareTo(pier).ShouldBe(pier.Fare);
        game.World.Count("ferry_fare");
        game.State.FareTo(pier).ShouldBe((pier.Fare + 1) / 2);
        game.State.FareTo(catalog.Stops.Single(stop => stop.Id == "gate_wagon")).ShouldBe(catalog.Stops.Single(stop => stop.Id == "gate_wagon").Fare);
    }

    /// <summary>A keeper's errand is done once, pays coin and a gift, and nothing else is taken.</summary>
    [Test]
    public void AKeepersErrandIsDoneOnce()
    {
        StopInfo landing = catalog.Stops.Single(stop => stop.Id == "delta_landing");
        StopErrand errand = landing.Errand!;
        Stand(ada, "river_dock");
        Ride(ada, "river_dock", "delta_landing");
        ada.Visiting = "delta_landing";
        int money = game.World.Money;

        game.Send(ada, CommandKind.Deliver);
        game.World.Money.ShouldBe(money);

        ada.Inventory.Add(catalog.Items[errand.Item], errand.Count * 2);
        (float x, float y) = (ada.X, ada.Y);
        ada.X += 20;
        game.Send(ada, CommandKind.Deliver);
        game.World.Money.ShouldBe(money, "nothing is handed in from afar");

        (ada.X, ada.Y) = (x, y);
        game.Send(ada, CommandKind.Deliver);
        game.World.Money.ShouldBe(money + errand.Gold);
        ada.Inventory.CountOf(errand.Item).ShouldBe(errand.Count);
        ada.Inventory.CountOf(errand.Gift).ShouldBeGreaterThan(0);

        game.Send(ada, CommandKind.Deliver);
        game.World.Money.ShouldBe(money + errand.Gold);
        ada.Inventory.CountOf(errand.Item).ShouldBe(errand.Count);
    }

    /// <summary>A far stop's stall sells its own wares only to someone at that stop.</summary>
    [Test]
    public void AStallSellsItsWares()
    {
        Stand(ada, "river_dock");
        Ride(ada, "river_dock", "delta_landing");
        ada.Visiting = "delta_landing";
        int money = game.World.Money;
        int cress = ada.Inventory.CountOf("watercress");

        game.Send(ada, CommandKind.Buy, text: "watercress", target: "delta_landing");
        ada.Inventory.CountOf("watercress").ShouldBe(cress + 1);
        game.World.Money.ShouldBeLessThan(money);

        game.Send(ada, CommandKind.Buy, text: "lamp_oil", target: "delta_landing");
        ada.Inventory.CountOf("lamp_oil").ShouldBe(0);
    }

    /// <summary>The far maps are made the same from the same seed and are walkable from their landing.</summary>
    [Test]
    public void FarMapsAreDeterministicAndOpen()
    {
        foreach (string id in (string[])["delta", "fjord"])
        {
            MapState one = id == "delta" ? game.Services.Generator.Delta(5) : game.Services.Generator.Fjord(5);
            MapState two = id == "delta" ? game.Services.Generator.Delta(5) : game.Services.Generator.Fjord(5);
            one.Tiles.ShouldBe(two.Tiles);
            one.Places.ShouldBe(two.Places);
            one.Places.ShouldContainKey("landing");
            one.Places.ShouldContainKey("spawn");
            one.IsBlocked(one.Places["landing"]).ShouldBeFalse();
            one.Objects.Values.Where(thing => thing.Kind == ObjectKind.Forage).Select(thing => thing.Item).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
            one.Places.Keys.Count(name => name != "landing" && name != "spawn").ShouldBeGreaterThanOrEqualTo(3);
        }
    }

    /// <summary>The far stops come back whole from a save, with their beasts and posts.</summary>
    [Test]
    public void FarStopsSurviveARoundTrip()
    {
        Stand(ada, "river_dock");
        Ride(ada, "river_dock", "delta_landing");
        GameState back = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        back.Maps.ShouldContainKey("delta");
        back.Maps["delta"].Places.ShouldContainKey("stop_delta_landing");
        back.Players[ada.Id].Map.ShouldBe("delta");
    }

    private void At(DayPhase phase)
    {
        game.State.Minutes = phase.Begins + 5;
        game.State.Phase = phase;
    }

    private void Stand(PlayerState player, string stop)
    {
        StopInfo info = catalog.Stops.Single(known => known.Id == stop);
        MapState map = game.Services.Actions.Map(game.Context, info.Map);
        game.Services.Travel.Lay(game.Context);
        Cell post = map.Places["stop_" + stop];
        game.Stand(player, new Cell(post.X, post.Y + 1), info.Map);
        player.Visiting = stop;
    }

    private bool Near(PlayerState player, string stop)
    {
        StopInfo info = catalog.Stops.Single(known => known.Id == stop);
        Cell post = game.State.Maps[info.Map].Places["stop_" + stop];
        return player.Map == info.Map && Math.Abs(post.X + 0.5f - player.X) <= 4 && Math.Abs(post.Y + 0.5f - player.Y) <= 4;
    }

    private void Ride(PlayerState player, string from, string to)
    {
        player.Visiting = from;
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Ride, Text = to });
    }
}
