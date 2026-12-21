namespace Markwardt.TownSim;

/// <summary>Tests of what turns up in the different areas on random days.</summary>
internal sealed class HappeningTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private TestGame game = null!;

    /// <summary>Starts a game with every area open, on a rainy spring day.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada");
        game.World.Cleared.UnionWith(catalog.Obstacles.Select(obstacle => obstacle.Id));
        game.World.Day = 3;
        game.World.Weather = Weather.Rain;
    }

    /// <summary>Every happening names a real area (an overworld area, the sea cave or a far island), real items and enemies, and only brings forage in the seasons it grows.</summary>
    [Test]
    public void EveryHappeningIsSound()
    {
        catalog.Happenings.Select(happening => happening.Id).ShouldBeUnique();

        foreach (HappeningInfo happening in catalog.Happenings)
        {
            (happening.Area == "seacave" || catalog.Islands.Any(island => island.Id == happening.Area) || catalog.Regions.Any(region => region.Area == happening.Area)).ShouldBeTrue(happening.Id);
            happening.Text.ShouldNotBeNullOrWhiteSpace(happening.Id);
            happening.Text.Contains('\u2014').ShouldBeFalse(happening.Id);
            (happening.Spawns.Count + happening.Beasts.Count + (happening.Parcel is null ? 0 : 1)).ShouldBeGreaterThan(0, happening.Id);

            (happening.Lingers > 0).ShouldBe(happening.Lingering is not null, happening.Id);
            (happening.Lingers == 0 || happening.Beasts.Count > 0).ShouldBeTrue(happening.Id);

            if (happening.Voice is { } voice)
            {
                catalog.Villagers.ShouldContain(villager => villager.Id == voice.Villager, happening.Id);
                voice.Text.Length.ShouldBeLessThanOrEqualTo(70, happening.Id);
            }

            if (happening.Parcel is { } parcel)
            {
                catalog.Items.ShouldContainKey(parcel.Gift, happening.Id);
                catalog.Items[parcel.Gift].Price.ShouldBeLessThanOrEqualTo(160, happening.Id);
            }

            foreach (HappeningBeast beast in happening.Beasts)
            {
                catalog.Enemies.ShouldContainKey(beast.Kind, happening.Id);
            }

            foreach (HappeningSpawn spawn in happening.Spawns)
            {
                spawn.Count.ShouldBeGreaterThan(0, happening.Id);

                if (spawn.Kind == ObjectKind.Forage)
                {
                    foreach (string item in spawn.Items)
                    {
                        catalog.Items.ShouldContainKey(item, happening.Id);

                        foreach (Season season in happening.Seasons.Count > 0 ? happening.Seasons : [Season.Spring, Season.Summer, Season.Fall, Season.Winter])
                        {
                            item.IsInSeason(season).ShouldBeTrue($"{happening.Id}: {item} in {season}");
                        }
                    }
                }
            }
        }
    }

    /// <summary>Every area of the overworld and the isles has its own several things that can happen in it.</summary>
    [Test]
    public void EveryAreaHasItsOwn()
    {
        foreach (RegionInfo region in catalog.Regions)
        {
            catalog.Happenings.Count(happening => happening.Area == region.Area).ShouldBeGreaterThanOrEqualTo(3, region.Area);
        }
    }

    /// <summary>A happening leaves what it names in its area, is announced and counted, and cannot come again for a while.</summary>
    [Test]
    public void AHappeningLeavesItsFindsInItsArea()
    {
        int before = Count("forest", ObjectKind.Forage);
        game.Services.Happenings.Run(game.Context, "mushroom_flush").ShouldBeTrue();

        Count("forest", ObjectKind.Forage).ShouldBeGreaterThan(before);
        game.Messages.ShouldContain("The rain brought a flush of mushrooms up under the trees.");
        game.World.EncountersToday.ShouldBe(1);
        game.World.Happened["mushroom_flush"].ShouldBe(3);
        game.Services.Happenings.Run(game.Context, "mushroom_flush").ShouldBeFalse();
        game.World.Day = 16;
        game.Services.Happenings.Run(game.Context, "mushroom_flush").ShouldBeTrue();
    }

    /// <summary>What a happening brings out of season or in the wrong weather never comes.</summary>
    [Test]
    public void TheSeasonAndWeatherDecide()
    {
        game.World.Weather = Weather.Sunny;
        game.Services.Happenings.Run(game.Context, "mushroom_flush").ShouldBeFalse();
        game.World.Day = 100;
        game.Services.Happenings.Options(game.Context).ShouldContain(option => option.Id == "ice_blooms");
        game.World.Day = 3;
        game.Services.Happenings.Options(game.Context).ShouldNotContain(option => option.Id == "ice_blooms");
        game.Services.Happenings.Run(game.Context, "ice_blooms").ShouldBeFalse();
    }

    /// <summary>Nothing happens in an area nobody can get to yet, or once enough has happened today.</summary>
    [Test]
    public void ClosedAreasAndBusyDaysHaveNothing()
    {
        game.World.Cleared.Clear();
        game.Services.Happenings.Options(game.Context).ShouldNotContain(option => option.Area == "ruins");
        game.World.Cleared.UnionWith(catalog.Obstacles.Select(obstacle => obstacle.Id));
        game.Services.Happenings.Options(game.Context).ShouldNotBeEmpty();
        game.World.EncountersToday = 3;
        game.World.MomentsToday = 2;
        game.Services.Happenings.Options(game.Context).ShouldBeEmpty();
        game.Services.Happenings.Run(game.Context, "mushroom_flush").ShouldBeFalse();
    }

    /// <summary>A villager who lives here remarks on a happening, and one who has not arrived says nothing.</summary>
    [Test]
    public void AVillagerRemarksOnIt()
    {
        game.State.Villagers["elowen"].Arrived = true;
        game.Services.Happenings.Run(game.Context, "mushroom_flush").ShouldBeTrue();

        game.State.Villagers["elowen"].Bubble.ShouldBe("Mushrooms, after that rain. I will take a basket.");
        game.State.Villagers["elowen"].BubbleSeconds.ShouldBeGreaterThan(0);
        game.State.Villagers["finn"].Bubble.ShouldBeEmpty();
    }

    /// <summary>A rare happening waits much longer than an ordinary one to come again.</summary>
    [Test]
    public void ARareOneWaitsLonger()
    {
        game.World.Weather = Weather.Sunny;
        game.Services.Happenings.Run(game.Context, "comet_night").ShouldBeTrue();
        game.World.Day = 30;
        game.Services.Happenings.Run(game.Context, "comet_night").ShouldBeFalse();
        game.World.Day = 44;
        game.Services.Happenings.Run(game.Context, "comet_night").ShouldBeTrue();
    }

    /// <summary>A pack lingers: its enemies come again on the next mornings, then no more, without counting as new happenings.</summary>
    [Test]
    public void APackLingersForDays()
    {
        game.World.Day = 90;
        game.World.Weather = Weather.Sunny;
        game.State.Enemies.Clear();
        game.Services.Happenings.Run(game.Context, "wolf_pack").ShouldBeTrue();
        game.World.Lingering["wolf_pack"].ShouldBe(93);

        int wolves = game.State.Enemies.Count(enemy => enemy.Kind == "frost_wolf");
        game.State.Enemies.Clear();
        game.World.Day = 91;
        game.World.EncountersToday = 0;
        game.Services.Happenings.NewDay(game.Context);
        game.State.Enemies.Count(enemy => enemy.Kind == "frost_wolf").ShouldBeGreaterThanOrEqualTo(wolves);
        game.Messages.ShouldContain("The wolf pack still prowls Frostpeak.");

        game.State.Enemies.Clear();
        game.World.Day = 94;
        game.Services.Happenings.NewDay(game.Context);
        game.World.Lingering.ShouldNotContainKey("wolf_pack");
        game.State.Enemies.Count(enemy => enemy.Kind == "frost_wolf").ShouldBe(0);
    }

    /// <summary>Every underground condition names real ore, enemies and floors.</summary>
    [Test]
    public void EveryDelveIsSound()
    {
        catalog.Delves.Select(delve => delve.Id).ShouldBeUnique();

        foreach (DelveInfo delve in catalog.Delves)
        {
            delve.Floors.ShouldBeOneOf("mine", "barrow", "vault");
            (delve.Spawns.Count + delve.Beasts.Count).ShouldBeGreaterThan(0, delve.Id);
            delve.Beasts.ShouldAllBe(beast => catalog.Enemies.ContainsKey(beast.Kind), delve.Id);
            delve.Text.Contains('\u2014').ShouldBeFalse(delve.Id);
        }

        catalog.Delves.Select(delve => delve.Floors).Distinct().Count().ShouldBe(3);
    }

    /// <summary>The day's condition shapes the floors it touches as they are made, and leaves the others alone.</summary>
    [Test]
    public void ADelveShapesTheFloorsItTouches()
    {
        game.World.Delve = "restless_tombs";
        MapState barrow = game.Services.Actions.Map(game.Context, "barrow1");
        game.State.Enemies.Count(enemy => enemy.Map == barrow.Id && enemy.Kind == "mummy").ShouldBeGreaterThanOrEqualTo(4);
        game.State.Enemies.ShouldContain(enemy => enemy.Map == barrow.Id && enemy.Kind == "mummy" && enemy.Champion);

        game.World.Delve = "rich_seam";
        MapState mine = game.Services.Actions.Map(game.Context, "mine1");
        mine.Objects.Count(pair => pair.Value.Kind == ObjectKind.Ore && pair.Value.Item is "ore_gold" or "ore_iron").ShouldBeGreaterThan(5);
    }

    /// <summary>Some mornings the underground has a condition, announced, and others it has none.</summary>
    [Test]
    public void SomeMorningsTheDeepsAreDifferent()
    {
        HashSet<string> seen = [];
        int none = 0;

        for (int day = 3; day < 200; day++)
        {
            game.World.Day = day;
            game.Services.Happenings.NewDay(game.Context);
            seen.Add(game.World.Delve);
            none += game.World.Delve.Length == 0 ? 1 : 0;
        }

        seen.Count.ShouldBeGreaterThanOrEqualTo(8);
        none.ShouldBeGreaterThan(40);
    }

    /// <summary>A parcel happening has the courier bring a letter with its gift, once.</summary>
    [Test]
    public void AParcelBringsALetter()
    {
        game.Services.Happenings.Run(game.Context, "anglers_note").ShouldBeTrue();

        game.World.Letters.ShouldContain(letter => letter.From == "An angler" && letter.Gift == "trout");
        game.Services.Happenings.Run(game.Context, "anglers_note").ShouldBeFalse();
    }

    /// <summary>A pack arrives in its area, with one champion among it.</summary>
    [Test]
    public void APackComesWithAChampion()
    {
        game.World.Day = 3;
        int before = game.State.Enemies.Count(enemy => enemy.Map == "overworld");
        game.Services.Happenings.Run(game.Context, "slime_thaw").ShouldBeTrue();

        game.State.Enemies.Count(enemy => enemy.Map == "overworld").ShouldBeGreaterThan(before);
        game.State.Enemies.Count(enemy => enemy.Champion).ShouldBe(1);
    }

    /// <summary>Over many mornings something turns up in many different areas, on some mornings and not on others.</summary>
    [Test]
    public void RandomMorningsBringVariety()
    {
        HashSet<string> areas = [];
        int quiet = 0;

        for (int day = 3; day < 400; day++)
        {
            game.World.Day = day;
            game.World.Weather = (Weather)(day % 4);
            game.World.EncountersToday = 0;
            game.World.Happened.Clear();
            game.Services.Happenings.NewDay(game.Context);
            List<string> today = [.. game.World.Happened.Keys.Where(id => catalog.Happenings.Any(happening => happening.Id == id))];

            if (today.Count == 0)
            {
                quiet++;
            }

            foreach (string id in today)
            {
                areas.Add(catalog.Happenings.First(happening => happening.Id == id).Area);
            }
        }

        areas.Count.ShouldBeGreaterThanOrEqualTo(10);
        quiet.ShouldBeGreaterThan(50);
        quiet.ShouldBeLessThan(300);
    }

    /// <summary>The storyteller's tool lists what could happen and starts one, by the same rules.</summary>
    [Test]
    public void TheDirectorCanListAndStartHappenings()
    {
        game.Services.Director.Happening(game.Context, "list").ShouldContain("mushroom_flush (forest)");
        game.Services.Director.Happening(game.Context, "mushroom_flush").ShouldBe("It happened.");
        game.Services.Director.Happening(game.Context, "mushroom_flush").ShouldBe("That cannot happen today.");
        game.Services.Director.Happening(game.Context, "nonsense").ShouldBe("That cannot happen today.");
    }

    /// <summary>A new day can bring one, through the day cycle itself, with no storyteller at all.</summary>
    [Test]
    public void TheDayCycleBringsThemWithoutAStoryteller()
    {
        bool seen = false;

        for (int day = 0; day < 30 && !seen; day++)
        {
            game.Services.Days.Advance(game.Context);
            seen = game.World.Happened.Keys.Any(id => catalog.Happenings.Any(happening => happening.Id == id));
        }

        seen.ShouldBeTrue();
    }

    private int Count(string area, ObjectKind kind)
    {
        MapState map = game.State.MapOf(area)!;
        return map.Objects.Count(pair => pair.Value.Kind == kind && map.AreaAt(map.CellAt(pair.Key)) == area);
    }
}
