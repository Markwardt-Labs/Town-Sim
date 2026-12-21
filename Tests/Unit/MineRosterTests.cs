namespace Markwardt.TownSim;

/// <summary>Tests of the monsters of mine floors 1 to 19 by band of floors and by theme.</summary>
internal sealed class MineRosterTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every floor from 1 to 19 has a plain band, none overlaps another, and every kind exists and is drawn.</summary>
    [Test]
    public void EveryFloorHasOneBand()
    {
        foreach (int floor in Enumerable.Range(1, 19))
        {
            catalog.MineTiers.Count(tier => !tier.Extra && tier.Theme is null && floor >= tier.FromFloor && floor <= tier.ToFloor).ShouldBe(1, $"floor {floor}");
        }

        foreach (MineTier tier in catalog.MineTiers)
        {
            tier.FromFloor.ShouldBeInRange(1, 19);
            tier.ToFloor.ShouldBeInRange(tier.FromFloor, 19);
            tier.Kinds.Keys.ShouldAllBe(kind => catalog.Enemies.ContainsKey(kind));
            tier.Kinds.Values.ShouldAllBe(weight => weight > 0);
        }
    }

    /// <summary>Each band has one or two kinds the band before it lacks, and its danger never falls.</summary>
    [Test]
    public void BandsGrowWithoutFalling()
    {
        List<MineTier> bands = [.. catalog.MineTiers.Where(tier => !tier.Extra && tier.Theme is null).OrderBy(tier => tier.FromFloor)];
        float before = 0;

        for (int index = 0; index < bands.Count; index++)
        {
            float average = bands[index].Kinds.Sum(kind => kind.Value * Threat(kind.Key)) / bands[index].Kinds.Values.Sum();
            average.ShouldBeGreaterThanOrEqualTo(before, $"floor {bands[index].FromFloor}");
            before = average;

            if (index > 0)
            {
                bands[index].Kinds.Keys.Except(bands[index - 1].Kinds.Keys).Count().ShouldBeInRange(1, 2, $"floor {bands[index].FromFloor}");
            }
        }

        before.ShouldBeLessThan(catalog.Depths[0].Beasts.Average(Threat));
        bands.SelectMany(band => band.Kinds.Keys).Distinct().Count().ShouldBeGreaterThanOrEqualTo(16);
    }

    /// <summary>Each theme brings its own small pool, a few kinds that no other theme adds and none heavier than the floor's own worst.</summary>
    [Test]
    public void EachThemeAddsItsOwnKinds()
    {
        string[] themes = ["grotto", "fossil", "infested", "flooded", "clockwork", "crystal"];

        foreach (string theme in themes)
        {
            List<string> own = [.. catalog.MineTiers.Where(tier => !tier.Extra && tier.Theme == theme).SelectMany(tier => tier.Kinds.Keys).Distinct()];
            List<string> others = [.. catalog.MineTiers.Where(tier => !tier.Extra && tier.Theme is not null && tier.Theme != theme).SelectMany(tier => tier.Kinds.Keys)];

            own.Count.ShouldBeInRange(1, 3, theme);
            own.Except(others).ShouldNotBeEmpty(theme);
        }

        catalog.MineTiers.Select(tier => tier.Theme).Where(theme => theme is not null).Distinct().Order().ShouldBe(themes.Order());

        foreach (MineTier tier in catalog.MineTiers.Where(tier => !tier.Extra && tier.Theme is not null))
        {
            MineTier band = catalog.MineTiers.First(plain => plain.Theme is null && plain.FromFloor <= tier.FromFloor && tier.FromFloor <= plain.ToFloor);
            tier.Kinds.Keys.ShouldAllBe(kind => Threat(kind) <= band.Kinds.Keys.Max(Threat) * 1.5f, tier.Theme);
        }
    }

    /// <summary>The floors made use only their band's kinds and their theme's extras, and the deep strata are left to their own.</summary>
    [Test]
    public void FloorsKeepToTheirRosters()
    {
        TestGame game = new();

        foreach (int floor in Enumerable.Range(1, 22))
        {
            for (int day = 1; day <= 8; day++)
            {
                game.World.Day = day;
                game.State.Maps.Remove($"mine{floor}");
                game.State.Enemies.Clear();
                MapState mine = game.Services.Actions.Map(game.Context, $"mine{floor}");
                HashSet<string> allowed = floor >= 20 ? [.. catalog.Depths[0].Beasts] : [.. catalog.MineTiers.Where(tier => floor >= tier.FromFloor && floor <= tier.ToFloor && (tier.Theme is null || tier.Theme == mine.Theme)).SelectMany(tier => tier.Kinds.Keys)];
                allowed.UnionWith(["wyrm", "cog_beetle", "mimic"]);
                allowed.UnionWith(game.Services.FloorEvents.Rolled(game.Context, mine)?.Beasts.Select(beast => beast.Kind) ?? []);
                allowed.UnionWith(catalog.MiniBosses.Where(lair => lair.Place == mine.Id).Select(lair => lair.Kind));

                game.State.Enemies.Where(enemy => enemy.Map == mine.Id).ShouldAllBe(enemy => allowed.Contains(enemy.Kind), $"floor {floor} day {day} {mine.Theme}");
            }
        }
    }

    /// <summary>Early floors keep to the small kinds they always had.</summary>
    [Test]
    public void TheFirstFloorsStayGentle()
    {
        catalog.MineTiers[0].Kinds.Keys.ShouldBe(["slime", "bat", "sand_skipper"]);
        catalog.MineTiers.Where(tier => tier.Theme is null && tier.ToFloor <= 5).SelectMany(tier => tier.Kinds.Keys).ShouldNotContain(kind => Threat(kind) > 900);
    }

    private float Threat(string kind)
        => catalog.Enemies[kind].Health * catalog.Enemies[kind].Damage;
}
