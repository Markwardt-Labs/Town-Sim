namespace Markwardt.TownSim;

/// <summary>Tests of what the town's raised buildings do, how the town's standing is earned and how its happenings come and go.</summary>
internal sealed class TownGrowthTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>The library lends one volume a day, in the hours it is open, and says so when there is nothing new.</summary>
    [Test]
    public void TheLibraryLendsOneVolumeADay()
    {
        game.State.Minutes = 600;
        Enter("town_library");
        game.World.Lore.ShouldContain("shelf_1");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Learned);
        Enter("town_library");
        game.World.Lore.ShouldNotContain("shelf_2");
        game.Messages.ShouldContain("Nothing new on the shelves today.");
    }

    /// <summary>A building that is shut turns a visitor away without doing its work.</summary>
    [Test]
    public void AShutBuildingTurnsVisitorsAway()
    {
        game.State.Minutes = 60;
        Enter("market_hall");
        game.Messages.ShouldContain(game.Services.Catalog.CivicOf("market_hall")!.Shut);
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.OpenShop);
    }

    /// <summary>The market hall opens its own shop, whose shelves grow with the town's prosperity.</summary>
    [Test]
    public void TheMarketHallShelvesGrowWithProsperity()
    {
        ICatalog catalog = game.Services.Catalog;
        game.State.Minutes = 600;
        Enter("market_hall");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Text == "market_hall");
        int before = catalog.CivicShelves(game.World, "market_hall").Count;
        game.World.Totals["rep_prosperity"] = 400;
        catalog.CivicShelves(game.World, "market_hall").Count.ShouldBeGreaterThan(before);
    }

    /// <summary>The clinic mends the hurt and sends the whole away.</summary>
    [Test]
    public void TheClinicMendsOnlyTheHurt()
    {
        game.State.Minutes = 600;
        game.Player.Health = 10;
        Enter("clinic");
        game.Player.Health.ShouldBe(game.Player.MaxHealth);
        Enter("clinic");
        game.Messages.ShouldContain("Nothing to mend.");
    }

    /// <summary>The public baths mend the hurt and add to hospitality once a day.</summary>
    [Test]
    public void TheBathsMendAndWelcomeOnceADay()
    {
        game.State.Minutes = 700;
        game.Player.Health = 5;
        Enter("baths");
        game.Player.Health.ShouldBe(game.Player.MaxHealth);
        Enter("baths");
        game.World.Total("rep_hospitality").ShouldBe(1);
    }

    /// <summary>The town hall opens the page of the town's standing.</summary>
    [Test]
    public void TheHallOpensTheTownPage()
    {
        game.State.Minutes = 600;
        Enter("town_hall");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenTown);
        game.Player.Visiting.ShouldBe("town");
    }

    /// <summary>Standing follows deeds, and each level is reached at its own threshold.</summary>
    [Test]
    public void StandingFollowsDeeds()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (StandingInfo standing in catalog.Standings)
        {
            catalog.StandingLevel(game.World, standing.Id).ShouldBe(0);
            game.World.Totals["rep_" + standing.Id] = standing.Thresholds[1];
            catalog.StandingLevel(game.World, standing.Id).ShouldBe(2);
        }

        game.World.Totals["rep_renown"] = 0;
        catalog.FareOff(game.World).ShouldBe(0);
        game.World.Totals["rep_renown"] = catalog.Standings.Single(standing => standing.Id == "renown").Thresholds[3];
        catalog.FareOff(game.World).ShouldBeGreaterThan(0);
    }

    /// <summary>A raised building adds its standing once and leaves a line in the chronicle, and a level reached is noted too.</summary>
    [Test]
    public void BuildingsAndLevelsAreChronicled()
    {
        game.Services.TownLife.NewDay(game.Context);
        game.World.Projects.Add("town_hall");
        game.Services.TownLife.NewDay(game.Context);
        game.Services.TownLife.NewDay(game.Context);
        game.World.Annals.ShouldContain(entry => entry.Text == game.Services.Catalog.CivicOf("town_hall")!.Chronicle);
        game.World.Total("rep_prosperity").ShouldBe(10);
        game.World.Totals["rep_prosperity"] = 20;
        game.World.Day = 5;
        game.Services.TownLife.NewDay(game.Context);
        game.World.Annals.ShouldContain(entry => entry.Kind == "standing");
    }

    /// <summary>Each season's events come once, leave facts to be weathered, and come round again the next year.</summary>
    [Test]
    public void EventsComeRoundEachYear()
    {
        foreach (string key in (string[])["rep_hospitality", "rep_safety", "rep_prosperity", "rep_culture", "rep_renown"])
        {
            game.World.Totals[key] = 500;
        }

        game.Arrive([.. game.Services.Catalog.TownEvents.Select(known => known.Herald).Distinct()]);
        int seen = 0;

        for (int day = 1; day <= 224; day++)
        {
            game.World.Day = day;
            game.Services.TownLife.NewDay(game.Context);

            if (game.World.Total("tev_weathered") > seen)
            {
                seen = game.World.Total("tev_weathered");
                game.Services.TownLife.Current(game.World).ShouldBeEmpty();
            }
        }

        seen.ShouldBeGreaterThan(game.Services.Catalog.TownEvents.Count(known => known.Season == Season.Winter));
        game.World.Annals.Count(entry => entry.Kind == "event").ShouldBe(seen);
    }

    /// <summary>A townsperson's arrival waits for the building and the standing the story gives them, and not before.</summary>
    [Test]
    public void TownsfolkArriveWithTheirBuilding()
    {
        ICatalog catalog = game.Services.Catalog;
        IReadOnlyList<string> needs = catalog.ArrivalNeeds("pilar")!;
        game.Context.Holds(null, null, needs).ShouldBeFalse();
        game.World.Projects.Add("town_library");
        game.World.Totals["rep_culture"] = 1000;
        game.Context.Holds(null, null, needs).ShouldBeTrue();
        catalog.ArrivalNeeds("rowan").ShouldBeNull();
    }

    /// <summary>Renown takes a share off the fare, and prosperity adds wares to the cart.</summary>
    [Test]
    public void StandingEasesFaresAndFillsTheCart()
    {
        StopInfo ferry = game.Services.Catalog.Stops.First(stop => stop.Kind == StopKind.Ferry);
        game.State.FareTo(ferry, 40).ShouldBeLessThan(ferry.Fare);
        game.Services.Catalog.ExtraWares(game.World).ShouldBe(0);
        game.World.Totals["rep_prosperity"] = 1000;
        game.Services.Catalog.ExtraWares(game.World).ShouldBeGreaterThan(0);
    }

    private void Enter(string project)
    {
        BuildingState building = game.Farm.Buildings.FirstOrDefault(known => known.Id == project) ?? new BuildingState { Id = project, Sprite = project, X = 3, Y = 3, Width = 4, Height = 3 };

        if (!game.Farm.Buildings.Contains(building))
        {
            game.Farm.Buildings.Add(building);
        }

        game.Context.Events.Clear();
        game.Services.Actions.Enter(game.Context, game.Player, building.Door);
    }
}
