namespace Markwardt.TownSim;

/// <summary>Tests of insects coming out, moving about and being netted.</summary>
internal sealed class CritterTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player in a clear field on a sunny spring morning.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
        game.World.Weather = Weather.Sunny;
        game.State.Phase = DayPhase.Morning;
    }

    /// <summary>Beetles and hoppers walk the ground and butterflies, bees and dragonflies fly.</summary>
    [Test]
    public void SomeInsectsWalkAndSomeFly()
    {
        IReadOnlyList<CritterInfo> all = game.Services.Catalog.Critters;

        foreach (string walker in (string[])["ladybug", "stag_beetle", "cricket", "mantis", "walking_leaf", "water_strider"])
        {
            all.Single(critter => critter.Id == walker).Crawls.ShouldBeTrue(walker);
        }

        foreach (string flier in (string[])["monarch", "bumblebee", "dragonfly", "firefly", "cicada"])
        {
            all.Single(critter => critter.Id == flier).Crawls.ShouldBeFalse(flier);
        }
    }

    /// <summary>The far places have insects of their own, and weather does not reach those in the sea cave.</summary>
    [Test]
    public void TheFarPlacesHaveInsects()
    {
        foreach (string map in (string[])["volcano", "headland", "hollow", "frostpeak", "seacave", "skyholm"])
        {
            game.Services.Catalog.Critters.Where(critter => critter.Maps.Contains(map)).ShouldNotBeEmpty(map);
        }

        game.Stand(player, new Cell(6, 8), "seacave");
        game.World.Weather = Weather.Rain;
        Update(200);

        game.State.Critters.ShouldNotBeEmpty();
        game.State.Critters.ShouldAllBe(critter => critter.Kind == "cave_weta");
    }

    /// <summary>A map with someone on it fills with its share of insects of the season and part of the day.</summary>
    [Test]
    public void InsectsComeOutUpToTheirShare()
    {
        Update(200);

        game.State.Critters.Count.ShouldBe(4);
        game.State.Critters.ShouldAllBe(critter => game.State.AreaOf(critter) == "settlement");
        string[] abroad = [.. game.Services.Catalog.Critters.Where(info => info.Maps.Contains("settlement") && info.Seasons.Contains(Season.Spring) && info.Phases.Contains(DayPhase.Morning) && (info.From == 0 || (game.State.Minutes >= info.From && game.State.Minutes < info.To))).Select(info => info.Id)];
        abroad.ShouldContain("white_butterfly");
        abroad.ShouldNotContain("firefly");
        game.State.Critters.ShouldAllBe(critter => abroad.Contains(critter.Kind));
        game.State.Critters.Select(critter => critter.Id).ShouldBeUnique();
    }

    /// <summary>They are out as soon as the part of the day begins, and stay until it ends, with no one coming or going meanwhile.</summary>
    [Test]
    public void TheyAppearAtOnceAndStayThroughThePhase()
    {
        Update(4);

        game.State.Critters.Count.ShouldBe(4);
        int[] ids = [.. game.State.Critters.Select(critter => critter.Id)];

        Update(400);

        game.State.Critters.Select(critter => critter.Id).ShouldBe(ids, ignoreOrder: true);
    }

    /// <summary>Summer evenings bring out others, and a heavier weight is picked more readily.</summary>
    [Test]
    public void ThePhaseAndSeasonDecideWhichAreAbout()
    {
        game.World.Day = 29;
        game.State.Phase = DayPhase.Evening;

        Update(400);

        string[] abroad = ["cricket", "firefly", "click_beetle", "katydid", "dusk_hawkmoth"];
        game.State.Critters.ShouldNotBeEmpty();
        game.State.Critters.ShouldAllBe(critter => abroad.Contains(critter.Kind));

        game.State.Critters.Clear();
        Release(new RiggedRandom(0));
        game.State.Critters.ShouldHaveSingleItem().Kind.ShouldBe("cricket");

        game.State.Critters.Clear();
        game.Clear(game.Farm, Corner(first: false), 1);
        game.Farm.SetGround(Corner(first: false), Ground.Grass);
        Release(new RiggedRandom(999));
        game.State.Critters.ShouldHaveSingleItem().Kind.ShouldBe("firefly");
    }

    /// <summary>Rain and storm send them under cover, as does the day moving on past their part of it.</summary>
    [Test]
    public void BadWeatherAndNightClearThem()
    {
        foreach (Weather weather in (Weather[])[Weather.Rain, Weather.Storm])
        {
            game.World.Weather = Weather.Sunny;
            Add("ladybug", game.At("settlement", 20, 34));
            game.World.Weather = weather;

            Update(5);

            game.State.Critters.ShouldBeEmpty(weather.ToString());
        }

        game.World.Weather = Weather.Sunny;
        Add("ladybug", game.At("settlement", 20, 34));
        game.State.Phase = DayPhase.Evening;
        game.Services.Critters.Update(game.Context, 0);
        game.State.Critters.ShouldBeEmpty();
    }

    /// <summary>Above the clouds it never rains, so the moths stay out.</summary>
    [Test]
    public void SkyholmIsAlwaysDry()
    {
        MapState sky = game.Services.Actions.Map(game.Context, "skyholm");
        player.Map = sky.Id;
        game.World.Weather = Weather.Storm;

        Update(400);

        game.State.Critters.ShouldNotBeEmpty();
        string[] aloft = [.. game.Services.Catalog.Critters.Where(info => info.Maps.Contains("skyholm")).Select(info => info.Id)];
        game.State.Critters.ShouldAllBe(critter => aloft.Contains(critter.Kind) && critter.Map == "skyholm");
    }

    /// <summary>The mine keeps its glow beetles whatever the weather above.</summary>
    [Test]
    public void TheMineIsAlwaysDry()
    {
        MapState mine = game.Services.Actions.Map(game.Context, "mine1");
        player.Map = mine.Id;
        game.World.Weather = Weather.Storm;

        Update(400);

        game.State.Critters.ShouldNotBeEmpty();
        game.State.Critters.ShouldAllBe(critter => critter.Kind == "glow_beetle" && critter.Map == "mine1");
    }

    /// <summary>Insects of a map nobody is on are forgotten, and quiet places stay quiet.</summary>
    [Test]
    public void NobodyThereMeansNothingThere()
    {
        Add("ladybug", game.At("settlement", 20, 34));
        game.Stand(player, TestAt.Of("river", 20, 10), "river");
        game.World.Day = 85;

        Update(100);

        game.State.Critters.ShouldBeEmpty();
    }

    /// <summary>A map that is not there, or has no open ground, gets nothing.</summary>
    [Test]
    public void NowhereToSettleMeansNone()
    {
        Array.Fill(game.Farm.Tiles, (byte)Ground.Water);
        Update(100);
        game.State.Critters.ShouldBeEmpty();

        game.State.Maps.Remove("skyholm");
        player.Map = "skyholm";
        Update(100);
        game.State.Critters.ShouldBeEmpty();

        game.State.Critters.Add(new CritterState { Id = 1, Kind = "cloud_moth", Map = "skyholm", X = 5, Y = 5 });
        Update(5);
        game.State.Critters.ShouldBeEmpty();
    }

    /// <summary>They drift about, never past the edge of the map.</summary>
    [Test]
    public void TheyDriftWithinTheMap()
    {
        CritterState critter = Add(Settle(new Cell(1, 1)), 1, 1);
        critter.DriftX = -5;
        critter.DriftY = -5;
        critter.DriftSeconds = 10;

        game.Services.Critters.Update(game.Context, 1);

        critter.X.ShouldBe(1);
        critter.Y.ShouldBe(1);

        critter.Kind = Settle(new Cell(game.Farm.Width - 1, game.Farm.Height - 1));
        critter.X = game.Farm.Width - 1;
        critter.Y = game.Farm.Height - 1;
        critter.DriftX = 5;
        critter.DriftY = 5;
        game.Services.Critters.Update(game.Context, 1);
        critter.X.ShouldBe(game.Farm.Width - 1);
        critter.Y.ShouldBe(game.Farm.Height - 1);

        critter.X = game.Farm.Width - 4;
        critter.DriftSeconds = 0;
        game.Services.Critters.Update(game.Context, 0.1f);
        critter.DriftSeconds.ShouldBeInRange(0.6f, 2.1f);
    }

    /// <summary>Walking up sends one off; standing beside it does not.</summary>
    [Test]
    public void WalkersFrightenThem()
    {
        CritterState critter = Add("ladybug", player.X + 1, player.Y);
        critter.DriftSeconds = 10;

        game.Services.Critters.Update(game.Context, 0.1f);
        critter.X.ShouldBe(player.X + 1);

        player.Moving = true;
        game.Services.Critters.Update(game.Context, 0.1f);

        critter.DriftX.ShouldBe(2.5f, 0.001f);
        critter.DriftY.ShouldBe(0);
        critter.DriftSeconds.ShouldBe(0.5f);
        critter.X.ShouldBeGreaterThan(player.X + 1);
    }

    /// <summary>A net takes the nearest insect, counts it and tells everyone of the first of its kind.</summary>
    [Test]
    public void TheNetCatchesTheNearest()
    {
        Cell target = new(here.X + 1, here.Y);
        game.Hold(player, "net");
        CritterState far = Add("bumblebee", target.X + 1.4f, target.Y + 0.5f);
        CritterState first = Add("ladybug", target.X + 0.6f, target.Y + 0.5f);
        game.Context.Events.Clear();
        player.Fullness = 0;

        game.Services.Actions.Use(game.Context, player, target);

        game.State.Critters.ShouldBe([far]);
        game.State.Critters.ShouldNotContain(first);
        player.Inventory.CountOf("ladybug").ShouldBe(1);
        player.Activity.ShouldBe(PlayerActivity.Swinging);
        player.Fullness.ShouldBe(0, "netting costs nothing");
        player.Practice[SkillKind.Foraging].ShouldBe(5);
        game.World.Total("bugs").ShouldBe(1);
        game.World.Total("insect_kinds").ShouldBe(1);
        game.World.Insects.ShouldBe(["ladybug"]);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Announce && happened.Text == $"Ada netted the valley's first ladybug! (1/{game.Services.Catalog.Critters.Count})");

        game.Context.Events.Clear();
        Add("ladybug", target.X + 0.5f, target.Y + 0.5f);
        game.Services.Critters.Net(game.Context, player, target);

        game.World.Total("bugs").ShouldBe(2);
        game.World.Total("insect_kinds").ShouldBe(1);
        game.Messages.ShouldContain("You netted a ladybug.");
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.Announce);
    }

    /// <summary>A swing at empty air, or at one on another map, catches nothing, and a full pack lets it be.</summary>
    [Test]
    public void SomeSwingsCatchNothing()
    {
        Cell target = new(here.X + 1, here.Y);
        CritterState elsewhere = Add("ladybug", target.X + 0.5f, target.Y + 0.5f);
        elsewhere.Map = "skyholm";
        CritterState away = Add("ladybug", target.X + 3, target.Y + 0.5f);

        game.Services.Critters.Net(game.Context, player, target);

        game.State.Critters.Count.ShouldBe(2);
        game.World.Total("bugs").ShouldBe(0);

        away.X = target.X + 0.5f;

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] ??= new ItemStack { Item = "wood", Count = 1 };
        }

        game.Services.Critters.Net(game.Context, player, target);

        game.State.Critters.Count.ShouldBe(2);
        game.Messages.ShouldContain("Your pack is full.");
    }

    /// <summary>A bug hotel lets a place hold more insects and give more in a day, and draws some round it, however many are built.</summary>
    [Test]
    public void ABugHotelDrawsMoreInsects()
    {
        Cell site = new(here.X + 3, here.Y);
        game.Farm.Objects[game.Farm.Index(site)] = new MapObject { Kind = ObjectKind.Placed, Item = "bug_hotel", Health = 1 };
        game.Farm.Objects[game.Farm.Index(new Cell(site.X, site.Y + 2))] = new MapObject { Kind = ObjectKind.Placed, Item = "bug_hotel", Health = 1 };

        Update(8);

        game.State.Critters.Count.ShouldBe(6);
        game.State.Critters.ShouldContain(critter => MathF.Abs(critter.X - site.X) < 6 && MathF.Abs(critter.Y - site.Y) < 8);

        game.State.Netted["settlement"] = 10;
        Update(400);
        game.State.Critters.ShouldNotBeEmpty();

        game.State.Netted["settlement"] = 15;
        Update(4);
        game.State.Critters.ShouldBeEmpty();
    }

    /// <summary>A bug hotel built after the place was last looked at counts at once, and one taken away stops counting.</summary>
    [Test]
    public void ABugHotelIsNoticedAsItComesAndGoes()
    {
        Update(8);
        game.State.Critters.Count.ShouldBe(4);

        Cell site = new(here.X + 3, here.Y);
        game.Farm.Objects[game.Farm.Index(site)] = new MapObject { Kind = ObjectKind.Placed, Item = "bug_hotel", Health = 1 };
        Update(8);
        game.State.Critters.Count.ShouldBeGreaterThan(4);

        game.State.Netted["settlement"] = 10;
        Update(4);
        game.State.Critters.ShouldNotBeEmpty();

        game.Farm.Objects.Remove(game.Farm.Index(site));
        Update(4);
        game.State.Critters.ShouldBeEmpty();
    }

    /// <summary>Peeking into a bug hotel says whether anything is stirring.</summary>
    [Test]
    public void ABugHotelCanBePeekedInto()
    {
        Cell site = new(here.X + 1, here.Y);
        game.Farm.Objects[game.Farm.Index(site)] = new MapObject { Kind = ObjectKind.Placed, Item = "bug_hotel", Health = 1 };

        game.Send(player, CommandKind.Interact, site);
        game.Messages.ShouldContain("All is quiet inside just now.");

        Update(4);
        game.Send(player, CommandKind.Interact, site);
        game.Messages.ShouldContain("Something is rustling inside, and its neighbors are out and about.");
    }

    /// <summary>A dear insect uses up more of a place's day than a plain one, so the rarest cannot be netted ten at a time for a fortune.</summary>
    [Test]
    public void DearInsectsUseUpMoreOfTheDay()
    {
        Cell target = new(here.X + 1, here.Y);
        Add("ladybug", target.X + 0.5f, target.Y + 0.5f);
        game.Services.Critters.Net(game.Context, player, target);

        game.State.Netted["settlement"].ShouldBe(1);

        for (int caught = 0; caught < 3; caught++)
        {
            Add("snow_moth", target.X + 0.5f, target.Y + 0.5f);
            game.Services.Critters.Net(game.Context, player, target);
        }

        game.State.Netted["settlement"].ShouldBe(10);
        game.World.Total("bugs").ShouldBe(4);

        Update(200);

        game.State.Critters.ShouldBeEmpty();
    }

    /// <summary>Dear insects that are out together cannot be netted past the day's share, and are let go once it is spent.</summary>
    [Test]
    public void TheDaysShareHoldsEvenWithSeveralDearOnesOut()
    {
        Cell target = new(here.X + 1, here.Y);
        game.State.Netted["settlement"] = 6;

        for (int shown = 0; shown < 4; shown++)
        {
            Add("atlas_moth", target.X + 0.5f, target.Y + 0.5f);
        }

        for (int swing = 0; swing < 4; swing++)
        {
            game.Services.Critters.Net(game.Context, player, target);
        }

        game.World.Total("bugs").ShouldBe(1);
        game.State.Netted["settlement"].ShouldBe(11);
        game.State.Critters.Count.ShouldBe(3);

        Update(1);

        game.State.Critters.ShouldBeEmpty();
    }

    /// <summary>Time brings them out through the running game, and the night takes them in.</summary>
    [Test]
    public void TheyLiveWithTheClockAndSleepAtNight()
    {
        game.Run(40);
        game.State.Critters.ShouldNotBeEmpty();

        game.State.Arrows.Add(new ArrowState { Id = 1, Map = game.Farm.Id, Life = 100 });
        game.Services.Days.Advance(game.Context);

        game.State.Critters.ShouldBeEmpty();
        game.State.Arrows.ShouldBeEmpty();
    }

    /// <summary>Netting enough, and every kind, earns the achievements.</summary>
    [Test]
    public void CollectingEarnsAchievements()
    {
        game.World.Count("bugs", 60);
        game.World.Count("insect_kinds", game.Services.Catalog.Critters.Count);

        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldContain("bugs");
        game.World.Achievements.ShouldContain("guide");
    }

    private CritterState Add(string kind, float x, float y)
    {
        CritterState critter = new() { Id = game.World.NextId++, Kind = kind, Map = game.Farm.Id, X = x, Y = y };
        game.State.Critters.Add(critter);
        return critter;
    }

    private CritterState Add(string kind, Cell cell)
        => Add(kind, cell.X + 0.5f, cell.Y + 0.5f);

    private void Update(int times)
    {
        game.Context.Rouse();

        for (int time = 0; time < times; time++)
        {
            game.Services.Critters.Update(game.Context, 0.5f);
        }
    }

    private string Settle(Cell edge)
    {
        string area = game.Farm.AreaAt(edge);
        CritterInfo info = game.Services.Catalog.Critters.First(known => known.Maps.Contains(area));
        game.World.Day = ((int)info.Seasons.First() * 28) + 1;
        game.State.Phase = info.Phases.First();
        game.Stand(player, edge, area);
        game.Context.Rouse();
        return info.Id;
    }

    private Cell Corner(bool first)
    {
        IReadOnlyList<Cell> cells = new Zone(game.Farm, "settlement").Cells;
        return first ? cells[0] : cells[Math.Min(999, cells.Count - 1)];
    }

    // One release with chance rigged, so the tile and kind are known.
    private void Release(Random random)
    {
        SimContext rigged = new(game.State, game.Services.Catalog, random);

        if (random.NextSingle() == 0)
        {
            Cell first = Corner(first: true);
            game.Clear(game.Farm, first, 1);
            game.Farm.SetGround(first, Ground.Grass);
            game.Services.Critters.Update(rigged, 1);
        }
        else
        {
            game.Services.Critters.Update(rigged, 3);
        }
    }
}
