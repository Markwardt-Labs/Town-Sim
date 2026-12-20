namespace Markwardt.TownSim;

/// <summary>Tests of Lantern Night: the festival itself, paper lanterns, fireworks and the evening show, and kites.</summary>
internal sealed class LanternNightTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 40, 36);
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell rowan;

    /// <summary>Stands a player beside the carpenter on a plain morning.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        rowan = game.Meet(player, "rowan");
        game.Hold(player, null);
        game.State.Phase = DayPhase.Morning;
    }

    /// <summary>The nineteenth of summer is a festival, clear of the other festivals, the cup and the show.</summary>
    [Test]
    public void TheCalendarHoldsLanternNightInSummer()
    {
        Season.Summer.FestivalOn(19).ShouldBe("Lantern Night");
        Season.Summer.FestivalOn(14).ShouldBe("Fishing Derby");
        Season.Summer.FestivalOn(24).ShouldBe("Potluck");

        foreach (Season season in Enum.GetValues<Season>().Where(season => season != Season.Summer))
        {
            season.FestivalOn(19).ShouldBeNull();
        }

        WorldFacts day = new() { Day = 47 };
        day.DayOfSeason.ShouldBe(19);
        day.Season.ShouldBe(Season.Summer);
        day.IsShowDay.ShouldBeFalse();
        day.IsCupDay.ShouldBeFalse();
    }

    /// <summary>The eve brings a letter, and the day gathers everyone on the plaza for the evening.</summary>
    [Test]
    public void TheDayGathersEveryoneOnThePlaza()
    {
        game.World.Day = 46;
        game.Services.Festivals.NewDay(game.Context);
        game.World.Festival.ShouldBeEmpty();
        game.World.Letters[^1].Text.ShouldStartWith("Tomorrow is Lantern Night, on the plaza.");

        game.World.Day = 47;
        game.Services.Festivals.NewDay(game.Context);

        game.World.Festival.ShouldBe("Lantern Night");
        game.World.Holiday.ShouldBe("Lantern Night");
        game.Messages.ShouldContain(message => message.StartsWith("Today is Lantern Night!", StringComparison.Ordinal) && message.Contains("fireworks", StringComparison.Ordinal));
        game.State.Villagers["rowan"].Schedule.Where(entry => entry.Phase == DayPhase.Evening).Select(entry => entry.Place).ShouldBe(["plaza", "home"]);
    }

    /// <summary>The director cannot start the festival: the calendar already did, and nothing else can be called on the day.</summary>
    [Test]
    public void TheDirectorCannotStartIt()
    {
        game.World.Day = 47;
        game.Services.Festivals.NewDay(game.Context);

        game.Services.Director.Festival(game.Context, "Lantern Night", "Come").ShouldStartWith("There is already a festival today");
    }

    /// <summary>Handing a paper lantern to a neighbor sends it up together, once a festival, with a line from the set.</summary>
    [Test]
    public void ALanternIsSentUpWithANeighbor()
    {
        Begin(DayPhase.Evening);
        game.Hold(player, "paper_lantern", 2);

        game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeTrue();

        player.Inventory.CountOf("paper_lantern").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBe(120);
        game.State.Villagers["rowan"].Bubble.ShouldBeOneOf([.. game.Services.Catalog.LanternLines]);
        game.World.Attended.ShouldContain(player.Id);
        game.World.Total("lanterns").ShouldBe(1);
        game.World.Total("festivals").ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "sky_lantern");
        game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeFalse();
        player.Inventory.CountOf("paper_lantern").ShouldBe(1);
    }

    /// <summary>Without a lantern in hand there is nothing to send up, and before the evening nobody has gathered.</summary>
    [Test]
    public void ALanternWantsTheEvening()
    {
        Begin(DayPhase.Evening);
        game.Hold(player, "hoe");
        game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeFalse();

        game.Hold(player, "paper_lantern");
        game.State.Phase = DayPhase.Afternoon;
        game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeFalse();
        player.Inventory.CountOf("paper_lantern").ShouldBe(1);
    }

    /// <summary>A lantern floated on water is spent, brings one small wish a day, and can be floated on only still water within reach.</summary>
    [Test]
    public void ALanternFloatsOnWaterAndBringsOneWishADay()
    {
        Cell water = new(spot.X + 1, spot.Y);
        game.Clear(game.Farm, spot, 4);
        game.Farm.SetGround(water, Ground.Water);
        game.Stand(player, spot);
        game.Hold(player, "paper_lantern", 3);

        game.Use(player, new Cell(spot.X, spot.Y - 1));
        player.Inventory.CountOf("paper_lantern").ShouldBe(3);
        game.Messages.ShouldContain(message => message.StartsWith("Float it on still water", StringComparison.Ordinal));

        game.Use(player, water);
        player.Inventory.CountOf("paper_lantern").ShouldBe(2);
        player.Floated.ShouldBe(game.World.Day);
        game.World.Total("lanterns").ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "water_lantern" && happened.X == water.X + 0.5f);
        game.State.Villagers.Values.Where(villager => villager.Arrived).Sum(villager => player.Relationship(villager.Id).Points).ShouldBe(60);

        game.Use(player, water);
        player.Inventory.CountOf("paper_lantern").ShouldBe(1);
        game.World.Total("lanterns").ShouldBe(2);
        game.State.Villagers.Values.Where(villager => villager.Arrived).Sum(villager => player.Relationship(villager.Id).Points).ShouldBe(60);

        game.World.Day++;
        game.Use(player, water);
        game.State.Villagers.Values.Where(villager => villager.Arrived).Sum(villager => player.Relationship(villager.Id).Points).ShouldBe(120);
    }

    /// <summary>Nothing is floated indoors or far from the water.</summary>
    [Test]
    public void LanternsStayOutdoorsAndWithinReach()
    {
        game.Clear(game.Farm, spot, 4);
        game.Farm.SetGround(new Cell(spot.X + 4, spot.Y), Ground.Water);
        game.Stand(player, spot);
        game.Hold(player, "paper_lantern");

        game.Use(player, new Cell(spot.X + 4, spot.Y));
        player.Inventory.CountOf("paper_lantern").ShouldBe(1);

        game.Stand(player, new Cell(2, 3), "home");
        game.Use(player, new Cell(3, 3));
        player.Inventory.CountOf("paper_lantern").ShouldBe(1);
        game.Messages.ShouldContain("Lanterns are floated outdoors, on still water.");
    }

    /// <summary>A rocket needs an open spot on an ordinary day, and its fireworks stay in the pack when refused.</summary>
    [Test]
    public void FireworksWantAnOpenSpotOnOrdinaryDays()
    {
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "firework", 3);
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 3, spot.Y + 1))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1 };

        game.Use(player, new Cell(spot.X + 1, spot.Y));
        player.Inventory.CountOf("firework").ShouldBe(3);
        game.Messages.ShouldContain(message => message.StartsWith("Too close to buildings", StringComparison.Ordinal));

        game.Use(player, new Cell(spot.X - 1, spot.Y));
        player.Inventory.CountOf("firework").ShouldBe(2);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Effect && happened.Text.StartsWith("firework_", StringComparison.Ordinal)).ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Text == "rocket");
        game.World.Launches.ShouldBeEmpty();
        game.World.Derby.ShouldBeEmpty();
    }

    /// <summary>Growing things and buildings make a spot unsafe, and the rule is dropped on a festival evening.</summary>
    [Test]
    public void AFestivalEveningLetsRocketsGoAnywhere()
    {
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "firework", 4);
        game.Farm.Soil[game.Farm.Index(new Cell(spot.X + 2, spot.Y))] = new SoilState { Crop = "parsnip" };

        game.Use(player, new Cell(spot.X + 1, spot.Y));
        player.Inventory.CountOf("firework").ShouldBe(4);

        game.World.Festival = "Fair";
        game.State.Phase = DayPhase.Evening;
        game.Use(player, new Cell(spot.X + 1, spot.Y));
        player.Inventory.CountOf("firework").ShouldBe(3);
    }

    /// <summary>Rockets are lit nowhere indoors, in a wall or out of reach.</summary>
    [Test]
    public void FireworksAreNotLitIndoors()
    {
        game.Hold(player, "firework", 2);
        game.Stand(player, new Cell(2, 3), "home");

        game.Use(player, new Cell(3, 3));

        player.Inventory.CountOf("firework").ShouldBe(2);
        game.Messages.ShouldContain("Not indoors, nor underground.");
    }

    /// <summary>Enough rockets together put on the show, which pays friendship to all and a star lantern and a hat to those who lit one, and happens once.</summary>
    [Test]
    public void EnoughRocketsTogetherPutOnTheShow()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        Begin(DayPhase.Evening);
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "firework", 5);
        int money = game.World.Money;

        for (int shot = 0; shot < 3; shot++)
        {
            Launch();
            game.World.FestivalOpened.ShouldBeFalse();
        }

        game.Messages.ShouldContain("Fireworks this evening: 3 of 4 for the show.");
        Launch();

        game.World.FestivalOpened.ShouldBeTrue();
        game.World.Total("firework_shows").ShouldBe(1);
        game.World.Derby[player.Id].ShouldBe(4);
        player.Inventory.CountOf("star_lantern").ShouldBe(1);
        player.Inventory.CountOf("lantern_hat").ShouldBe(1);
        bo.Inventory.CountOf("star_lantern").ShouldBe(0);
        bo.Relationship("rowan").Points.ShouldBe(50);
        player.Relationship("rowan").Points.ShouldBe(50);
        game.World.Money.ShouldBe(money + 1500, "only the one-time achievement pays");
        game.Messages.ShouldContain(message => message.StartsWith("The sky over the plaza blooms", StringComparison.Ordinal));
        List<SimEvent> bursts = [.. game.Context.Events.Where(happened => happened.Kind == SimEventKind.Effect && happened.Text.StartsWith("firework_", StringComparison.Ordinal) && happened.Value > 0)];
        bursts.Count.ShouldBeGreaterThanOrEqualTo(11);
        bursts.ShouldAllBe(happened => happened.Map == "overworld");

        Launch();
        game.World.Total("firework_shows").ShouldBe(1);
        player.Inventory.CountOf("star_lantern").ShouldBe(1);
    }

    /// <summary>The need is the same however many play, so one farmer can light it and eight can share the lighting.</summary>
    [Test]
    public void TheShowNeedsTheSameForOneOrEight()
    {
        foreach (string name in (string[])["B", "C", "D", "E", "F", "G", "H"])
        {
            game.Simulation.Join(name);
        }

        game.Context.Active.Count().ShouldBe(8);
        Begin(DayPhase.Evening);
        game.Clear(game.Farm, spot, 5);
        List<PlayerState> everyone = [.. game.Context.Active];

        for (int index = 0; index < everyone.Count; index++)
        {
            game.Stand(everyone[index], new Cell(spot.X - 3 + index, spot.Y));
            game.Hold(everyone[index], "firework", 1);
            game.Send(everyone[index], CommandKind.Use, new Cell(spot.X - 3 + index, spot.Y + 1));
        }

        game.World.Total("firework_shows").ShouldBe(1);
        everyone.Take(4).ShouldAllBe(each => each.Inventory.CountOf("star_lantern") == 1);
        everyone.Skip(4).ShouldAllBe(each => each.Inventory.CountOf("star_lantern") == 0 && each.Inventory.CountOf("firework") == 0);
        game.World.Launches.Count.ShouldBe(4);
    }

    /// <summary>Rockets before the evening, off the plaza's map or on a declared festival make no show, and those of the afternoon are not counted in the evening.</summary>
    [Test]
    public void OnlyTheEveningOnTheSettlementCounts()
    {
        Begin(DayPhase.Afternoon);
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "firework", 14);

        for (int shot = 0; shot < 5; shot++)
        {
            Launch();
        }

        game.World.Launches.ShouldBeEmpty();

        game.State.Phase = DayPhase.Evening;

        for (int shot = 0; shot < 3; shot++)
        {
            Launch();
        }

        game.World.Launches.Count.ShouldBe(3);
        game.World.FestivalOpened.ShouldBeFalse();

        game.World.Day = 5;
        game.World.Festival = "Lantern Night";
        game.State.Phase = DayPhase.Evening;

        for (int shot = 0; shot < 5; shot++)
        {
            Launch();
        }

        game.World.FestivalOpened.ShouldBeFalse();
        game.World.Total("firework_shows").ShouldBe(0);
    }

    /// <summary>The night ends warmly as the day does for whoever took part, and quietly for nobody.</summary>
    [Test]
    public void TheNightEndsWarmly()
    {
        Begin(DayPhase.Evening);
        game.World.Attended.Add(player.Id);
        game.Services.Festivals.Update(game.Context);
        game.World.FestivalClosed.ShouldBeFalse("the evening goes on until the day ends");

        game.Services.Festivals.Conclude(game.Context);

        game.World.FestivalClosed.ShouldBeTrue();
        player.Relationship("rowan").Points.ShouldBe(30);
        game.Messages.ShouldContain(message => message.StartsWith("The last lanterns drift away", StringComparison.Ordinal));

        game.World.FestivalClosed = false;
        game.World.Attended.Clear();
        game.World.Derby.Clear();
        game.Services.Festivals.Conclude(game.Context);
        game.Messages.ShouldContain("Lantern Night ends quietly, with the lanterns still in their boxes.");
        player.Relationship("rowan").Points.ShouldBe(30);
    }

    /// <summary>Whoever took part is thanked as the day ends, though they have left the game by then.</summary>
    [Test]
    public void AGuestWhoHasLeftIsStillThanked()
    {
        PlayerState other = game.Simulation.Join("Bo");
        Begin(DayPhase.Evening);
        game.World.Attended.Add(other.Id);

        game.Simulation.Leave(other.Id);
        game.Services.Festivals.Conclude(game.Context);

        other.Relationship("rowan").Points.ShouldBe(30);
        player.Relationship("rowan").Points.ShouldBe(0);
    }

    /// <summary>The wind follows the weather: storms blow a gale, wet days are calm, clear days are breezy on some days.</summary>
    [Test]
    public void TheWindFollowsTheWeather()
    {
        game.World.WindOn(10, Weather.Storm).ShouldBe(Wind.Gale);
        game.World.WindOn(10, Weather.Rain).ShouldBe(Wind.Calm);
        game.World.WindOn(10, Weather.Snow).ShouldBe(Wind.Calm);
        int breezy = Enumerable.Range(1, 200).Count(day => game.World.WindOn(day, Weather.Sunny) == Wind.Breezy);
        breezy.ShouldBeInRange(50, 110);
        game.World.WindOn(33, Weather.Sunny).ShouldBe(game.World.WindOn(33, Weather.Sunny));

        game.World.Weather = Weather.Storm;
        game.World.Forecast = Weather.Rain;
        game.World.Wind.ShouldBe(Wind.Gale);
        game.World.WindTomorrow.ShouldBe(Wind.Calm);
    }

    /// <summary>A kite flies only on a breezy day, once for its good fortune, and a neighbor nearby joins in.</summary>
    [Test]
    public void AKiteFliesOnABreezyDay()
    {
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "kite");
        game.World.Weather = Weather.Rain;
        game.Use(player, spot);
        game.Messages.ShouldContain(message => message.StartsWith("Not a breath of wind", StringComparison.Ordinal));
        player.Flown.ShouldBe(0);

        game.World.Weather = Weather.Storm;
        game.Use(player, spot);
        game.Messages.ShouldContain("The gale would tear it out of your hands.");

        BreezyDay();
        game.State.Phase = DayPhase.Morning;
        VillagerState neighbor = game.State.Villagers["rowan"];
        neighbor.X = player.X + 2;
        neighbor.Y = player.Y;
        neighbor.Map = "overworld";
        game.Use(player, spot);

        player.Flown.ShouldBe(game.World.Day);
        player.StrideUntil.ShouldBe(DayPhase.Evening.Begins, "the wind lasts the rest of the morning and the afternoon");
        game.World.Total("kites").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBe(50);
        neighbor.Bubble.ShouldBe("Higher! Let me hold the string a moment!");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "kite");
        player.Inventory.CountOf("kite").ShouldBe(1);

        game.Context.Events.Clear();
        game.Use(player, spot);
        game.World.Total("kites").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBe(50);
        game.Messages.ShouldContain("Your kite has had its day in the sky.");
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.Effect);
    }

    /// <summary>The kite has no use indoors, and flying alone still lends the wind.</summary>
    [Test]
    public void AKiteWantsOpenSky()
    {
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "kite");
        BreezyDay();
        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            villager.Map = "overworld";
        }

        game.Use(player, spot);
        player.Flown.ShouldBe(game.World.Day);
        player.Relationship("rowan").Points.ShouldBe(0);
        game.Messages.ShouldContain("The kite climbs and tugs. The wind is at your back for a while.");

        game.Stand(player, new Cell(2, 3), "home");
        game.Use(player, new Cell(3, 3));
        game.Messages.ShouldContain("A kite wants open sky.");
    }

    /// <summary>A kite flown in the afternoon has the wind behind it for the rest of the day.</summary>
    [Test]
    public void AnAfternoonKiteLastsToTheEnd()
    {
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "kite");
        BreezyDay();
        game.State.Phase = DayPhase.Afternoon;

        game.Use(player, spot);

        player.StrideUntil.ShouldBe(1560);
    }

    /// <summary>The wind at a kite's back ends with the day.</summary>
    [Test]
    public void TheKiteWindEndsWithTheDay()
    {
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "kite");
        BreezyDay();
        game.Use(player, spot);
        player.StrideUntil.ShouldBeGreaterThan(0);

        game.Sleep();

        player.StrideUntil.ShouldBe(0);
    }

    /// <summary>The weathervane tells tomorrow's wind as well as tomorrow's weather.</summary>
    [Test]
    public void TheWeathervaneTellsTheWind()
    {
        game.Clear(game.Farm, spot, 4);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "weathervane", Health = 1 };
        game.Stand(player, new Cell(spot.X, spot.Y + 1));
        game.World.Forecast = Weather.Storm;

        game.Send(player, CommandKind.Interact, spot);

        game.Messages.ShouldContain(message => message.Contains("a gale that no kite would survive", StringComparison.Ordinal));
    }

    /// <summary>Every new craft fetches less than its makings, can be learned from someone who lives here, and only the show hands out the star lantern and the hat.</summary>
    [Test]
    public void NothingHereIsAMint()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string made in (string[])["paper_lantern", "lantern_line", "firework", "kite"])
        {
            RecipeInfo recipe = catalog.Recipes.Single(candidate => candidate.Output == made);
            int sold = catalog.Items[made].Price * recipe.Count;
            int makings = recipe.Ingredients.Sum(pair => catalog.Items[pair.Key].Price * pair.Value);

            sold.ShouldBeLessThan(makings, made);
            recipe.Teacher.ShouldNotBeNull();
            catalog.Items[made].IsGift.ShouldBeFalse();
        }

        catalog.Items["star_lantern"].IsAward.ShouldBeTrue();
        catalog.Items["lantern_hat"].Price.ShouldBe(0);
        catalog.Recipes.Select(recipe => recipe.Output).ShouldNotContain("star_lantern");
        catalog.Recipes.Select(recipe => recipe.Output).ShouldNotContain("lantern_hat");
        catalog.Villagers.SelectMany(villager => villager.Stock).Where(offer => offer.Item is "paper_lantern" or "firework" or "kite")
            .ShouldAllBe(offer => offer.Price > catalog.Items[offer.Item].Price * 4);
    }

    /// <summary>Lantern Night adds three achievements, each on its own total.</summary>
    [Test]
    public void ThreeAchievementsFollowTheTotals()
    {
        foreach ((string id, string total, int goal) in (ReadOnlySpan<(string, string, int)>)[("lanterns", "lanterns", 25), ("fireworks", "firework_shows", 1), ("kites", "kites", 10)])
        {
            AchievementInfo achievement = game.Services.Catalog.Achievements.Single(candidate => candidate.Id == id);
            achievement.Total.ShouldBe(total);
            achievement.Goal.ShouldBe(goal);
        }

        game.World.Count("kites", 10);
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("kites");
    }

    /// <summary>The placed lantern line is walked through like string lights, and the star lantern is an ordinary placeable.</summary>
    [Test]
    public void ALanternLineCanBeWalkedThrough()
    {
        "lantern_line".IsWalkThrough.ShouldBeTrue();
        "lantern_line".IsFlooring.ShouldBeFalse();

        game.Clear(game.Farm, spot, 3);
        game.Stand(player, new Cell(spot.X, spot.Y + 1));
        game.Hold(player, "lantern_line", 2);
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldNotBeNull().Item.ShouldBe("lantern_line");
        player.Inventory.CountOf("lantern_line").ShouldBe(1);
    }

    /// <summary>The evening's launches, a wish and a flown kite survive saving and loading.</summary>
    [Test]
    public void StateSurvivesASave()
    {
        game.World.Launches.AddRange([1200, 1200]);
        player.Floated = 12;
        player.Flown = 13;

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.World.Launches.ShouldBe([1200, 1200]);
        read.Players[player.Id].Floated.ShouldBe(12);
        read.Players[player.Id].Flown.ShouldBe(13);
    }

    /// <summary>The storyteller is told how Lantern Night and the wind stand, and a new day forgets the launches.</summary>
    [Test]
    public void TheStorytellerKnowsHowItStands()
    {
        Begin(DayPhase.Evening);
        game.World.Launches.Add(1200);
        game.World.Count("lanterns", 3);

        string digest = game.Services.Digest.World(game.Context);

        digest.ShouldContain("\"lanternNight\":{\"tonight\":true,\"showHeld\":false,\"firesLaunchedTonight\":1,\"lanternsFloated\":3,\"showsHeld\":0}");
        digest.ShouldContain("\"wind\":{\"today\":\"");

        game.Services.Festivals.NewDay(game.Context);
        game.World.Launches.ShouldBeEmpty();
    }

    /// <summary>Weeds, wild finds and dig spots are no hindrance to a rocket.</summary>
    [Test]
    public void WildGrowthDoesNotStopARocket()
    {
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);
        game.Hold(player, "firework", 3);
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 2, spot.Y + 1))] = new MapObject { Kind = ObjectKind.Weed, Health = 1 };
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 3, spot.Y))] = new MapObject { Kind = ObjectKind.DigSpot, Health = 1 };

        game.Use(player, new Cell(spot.X + 1, spot.Y));

        player.Inventory.CountOf("firework").ShouldBe(2);
    }

    private void Begin(DayPhase phase)
    {
        game.World.Day = 47;
        game.World.Festival = "Lantern Night";
        game.State.Phase = phase;
    }

    private void BreezyDay()
    {
        for (int day = game.World.Day; ; day++)
        {
            game.World.Day = day;
            game.World.Weather = Weather.Sunny;

            if (game.World.Wind == Wind.Breezy && game.World.Festival.Length == 0)
            {
                return;
            }
        }
    }

    private void Launch()
        => game.Use(player, new Cell(spot.X + 1, spot.Y));
}
