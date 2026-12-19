namespace Markwardt.TownSim;

/// <summary>Tests of how many different things can turn up in the areas, the sea cave, the far islands, the open sea and the underground.</summary>
internal sealed class EncounterVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly List<string> ores = ["ore_crystal", "ore_iron", "ore_gold", "ore_copper", "ore_frost", "ore_mythril", "ore_obsidian", "ore_opal", "ore_lodestone", "ore_moonstone", "ore_sulphur", "ore_saltcrust", "ore_cogs", "ore_skystone"];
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

    /// <summary>Every place a happening names is an area of the overworld, the sea cave or a far island, and each has several of its own.</summary>
    [Test]
    public void EveryPlaceHasSeveral()
    {
        HashSet<string> places = [.. catalog.Regions.Select(region => region.Area), "seacave", .. catalog.Islands.Select(island => island.Id)];
        catalog.Happenings.ShouldAllBe(happening => places.Contains(happening.Area));

        foreach (string place in places)
        {
            catalog.Happenings.Count(happening => happening.Area == place).ShouldBeGreaterThanOrEqualTo(place == "seacave" ? 7 : 3, place);
        }
    }

    /// <summary>Every overworld area has something that can turn up in each season, so no part of the year is quiet there.</summary>
    [Test]
    public void EveryAreaHasSomethingEachSeason()
    {
        foreach (RegionInfo region in catalog.Regions)
        {
            foreach (Season season in Enum.GetValues<Season>())
            {
                catalog.Happenings.ShouldContain(happening => happening.Area == region.Area && (happening.Seasons.Count == 0 || happening.Seasons.Contains(season)), $"{region.Area} in {season}");
            }
        }
    }

    /// <summary>Every area also has something for each kind of weather, apart from snow where it never falls.</summary>
    [Test]
    public void EveryAreaHasSomethingEachWeather()
    {
        foreach (RegionInfo region in catalog.Regions)
        {
            foreach (Weather weather in new[] { Weather.Sunny, Weather.Rain, Weather.Storm })
            {
                catalog.Happenings.ShouldContain(happening => happening.Area == region.Area && (happening.Weathers.Count == 0 || happening.Weathers.Contains(weather)), $"{region.Area} in {weather}");
            }
        }
    }

    /// <summary>Texts are all different, plain and well formed, across the happenings, the underground conditions and the sea meetings.</summary>
    [Test]
    public void TextsAreUniqueAndPlain()
    {
        List<string> texts = [.. catalog.Happenings.Select(happening => happening.Text), .. catalog.Happenings.Select(happening => happening.Lingering).OfType<string>(), .. catalog.Delves.Select(delve => delve.Text)];
        texts.ShouldBeUnique();
        catalog.Delves.Select(delve => delve.Id).ShouldBeUnique();
        catalog.SeaEvents.Select(meeting => meeting.Id).ShouldBeUnique();

        foreach (string text in texts)
        {
            text.Contains('\u2014').ShouldBeFalse(text);
            text.EndsWith('.').ShouldBeTrue(text);
            char.IsUpper(text[0]).ShouldBeTrue(text);
            text.Contains("  ", StringComparison.Ordinal).ShouldBeFalse(text);
        }

        foreach (HappeningInfo happening in catalog.Happenings.Where(found => found.Parcel is not null))
        {
            happening.Parcel!.Text.Contains('\u2014').ShouldBeFalse(happening.Id);
        }
    }

    /// <summary>Every item, ore and enemy that the happenings, the underground conditions and the sea meetings use is real.</summary>
    [Test]
    public void EveryItemAndBeastIsReal()
    {
        List<HappeningSpawn> spawns = [.. catalog.Happenings.SelectMany(happening => happening.Spawns), .. catalog.Delves.SelectMany(delve => delve.Spawns), .. catalog.SeaEvents.SelectMany(meeting => meeting.Spawns)];
        List<HappeningBeast> beasts = [.. catalog.Happenings.SelectMany(happening => happening.Beasts), .. catalog.Delves.SelectMany(delve => delve.Beasts), .. catalog.SeaEvents.SelectMany(meeting => meeting.Beasts)];

        foreach (HappeningSpawn spawn in spawns)
        {
            spawn.Count.ShouldBeGreaterThan(0);

            foreach (string item in spawn.Items)
            {
                if (spawn.Kind == ObjectKind.Ore)
                {
                    ores.ShouldContain(item);
                }
                else if (spawn.Kind == ObjectKind.DigSpot)
                {
                    item.ShouldBe("dig_spot");
                }
                else
                {
                    catalog.Items.ShouldContainKey(item);
                }
            }
        }

        foreach (HappeningBeast beast in beasts)
        {
            beast.Count.ShouldBeGreaterThan(0);
            catalog.Enemies.ShouldContainKey(beast.Kind);
        }
    }

    /// <summary>The rare happenings are rare and take their time coming again, and a fair number of packs linger for days.</summary>
    [Test]
    public void SomeAreRareAndSomeLinger()
    {
        catalog.Happenings.Count(happening => happening.Weight == 1).ShouldBeGreaterThanOrEqualTo(25);
        catalog.Happenings.Count(happening => happening.Rest == 40).ShouldBeGreaterThanOrEqualTo(15);
        catalog.Happenings.Count(happening => happening.Lingers > 0).ShouldBeGreaterThanOrEqualTo(14);
    }

    /// <summary>Nothing is said of the sea cave until the way to the headland is open.</summary>
    [Test]
    public void TheSeaCaveWaitsForTheHeadland()
    {
        game.World.Cleared.Clear();
        game.Services.Happenings.Options(game.Context).ShouldNotContain(option => option.Area == "seacave");
        game.World.Cleared.UnionWith(catalog.Obstacles.Select(obstacle => obstacle.Id));
        game.Services.Happenings.Options(game.Context).ShouldContain(option => option.Id == "glowcap_pools");
    }

    /// <summary>A happening in the sea cave leaves its finds on the wet rock, which is not open ground anywhere else.</summary>
    [Test]
    public void TheSeaCaveGetsItsFinds()
    {
        MapState cave = game.State.Maps["seacave"];
        int before = cave.Objects.Count(pair => pair.Value.Kind == ObjectKind.Forage);

        game.Services.Happenings.Run(game.Context, "glowcap_pools").ShouldBeTrue();

        cave.Objects.Count(pair => pair.Value.Kind == ObjectKind.Forage).ShouldBeGreaterThan(before);
        game.Messages.ShouldContain("Rain has seeped through the rock over the sea cave, and glowcaps have lit its damp walls.");

        game.World.Day = 20;
        game.State.Enemies.Clear();
        game.World.Weather = Weather.Storm;
        game.Services.Happenings.Run(game.Context, "cave_boom").ShouldBeTrue();
        game.State.Enemies.ShouldContain(enemy => enemy.Map == "seacave" && enemy.Kind == "wrackling");
    }

    /// <summary>An island has nothing happen on it until a ship has reached it and its map is laid out, and then things do.</summary>
    [Test]
    public void AnIslandNeedsToHaveBeenReached()
    {
        game.World.Weather = Weather.Storm;
        game.Services.Happenings.Options(game.Context).ShouldNotContain(option => option.Area == "corsair");
        game.Services.Happenings.Run(game.Context, "washed_cargo").ShouldBeFalse();

        MapState island = game.Services.Actions.Map(game.Context, "corsair");
        int before = island.Objects.Count(pair => pair.Value.Kind == ObjectKind.Forage);
        game.Services.Happenings.Options(game.Context).ShouldContain(option => option.Id == "washed_cargo");
        game.Services.Happenings.Run(game.Context, "washed_cargo").ShouldBeTrue();

        island.Objects.Count(pair => pair.Value.Kind == ObjectKind.Forage).ShouldBeGreaterThan(before);
    }

    /// <summary>A pack on an island is announced, comes with a champion and lingers.</summary>
    [Test]
    public void AnIslandPackLingers()
    {
        game.World.Day = 40;
        game.World.Weather = Weather.Sunny;
        MapState island = game.Services.Actions.Map(game.Context, "corsair");
        game.State.Enemies.RemoveAll(enemy => enemy.Map == island.Id);

        game.Services.Happenings.Run(game.Context, "buccaneer_feast").ShouldBeTrue();

        game.State.Enemies.Count(enemy => enemy.Map == island.Id && enemy.Kind == "buccaneer").ShouldBeGreaterThan(0);
        game.State.Enemies.ShouldContain(enemy => enemy.Map == island.Id && enemy.Champion);
        game.World.Lingering["buccaneer_feast"].ShouldBe(42);
    }

    /// <summary>Wreckage and a pod of serpents are met on the sea now and then, each leaving what it brings round its spot and nothing behind the next day.</summary>
    [Test]
    public void TheSeaMeetsWreckageAndSerpents()
    {
        game.World.Cleared.Add(catalog.Islands[0].Hull);
        MapState sea = game.Services.Actions.Map(game.Context, "sea");
        HashSet<string> seen = [];

        for (int day = 0; day < 80; day++)
        {
            game.Services.Sea.Roll(game.Context, sea);
            seen.UnionWith(game.World.SeaToday);

            sea.Places.ContainsKey("wreckage").ShouldBe(game.World.SeaToday.Contains("wreckage"));

            if (game.World.SeaToday.Contains("wreckage"))
            {
                Cell at = sea.Places["wreckage"];
                Enumerable.Range(-2, 5).SelectMany(row => Enumerable.Range(-2, 5).Select(column => new Cell(at.X + column, at.Y + row))).Count(cell => sea.ObjectAt(cell) is { Kind: ObjectKind.Forage }).ShouldBe(6);
            }

            if (game.World.SeaToday.Contains("serpent_pod"))
            {
                game.State.Enemies.Count(enemy => enemy.Map == "sea" && enemy.Kind == "sea_serpent").ShouldBeGreaterThanOrEqualTo(4);
                game.State.Enemies.Count(enemy => enemy.Map == "sea" && enemy.Champion).ShouldBeGreaterThanOrEqualTo(1);
                game.State.Enemies.RemoveAll(enemy => enemy.Map == "sea");
            }
        }

        seen.ShouldContain("wreckage");
        seen.ShouldContain("serpent_pod");
    }

    /// <summary>Each kind of underground floor has several conditions of its own, and the new ones shape the floors as they are made.</summary>
    [Test]
    public void EveryKindOfFloorHasSeveralConditions()
    {
        foreach (string floors in new[] { "mine", "barrow", "vault" })
        {
            catalog.Delves.Count(delve => delve.Floors == floors).ShouldBeGreaterThanOrEqualTo(6, floors);
        }

        game.World.Delve = "spider_nest";
        MapState mine = game.Services.Actions.Map(game.Context, "mine1");
        game.State.Enemies.Count(enemy => enemy.Map == mine.Id && enemy.Kind == "spider").ShouldBeGreaterThanOrEqualTo(5);

        game.World.Delve = "cog_glut";
        MapState vault = game.Services.Actions.Map(game.Context, "vault1");
        vault.Objects.Count(pair => pair.Value.Item == "ore_cogs").ShouldBeGreaterThan(5);
    }
}
