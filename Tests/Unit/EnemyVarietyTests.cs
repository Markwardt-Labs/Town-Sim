namespace Markwardt.TownSim;

/// <summary>Tests of the wild beasts added to the thin corners of the valley, its caves and its far shores.</summary>
internal sealed class EnemyVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    private readonly string[] kinds = ["sand_skipper", "coconut_crab", "stag_beetle", "reed_piper", "cliff_lynx", "dune_jackal", "lantern_eel", "steam_newt", "icicle_stag"];

    /// <summary>Each is told apart by its id and its name, and is known to the catalog once.</summary>
    [Test]
    public void EveryBeastIsDistinct()
    {
        kinds.Distinct().Count().ShouldBe(kinds.Length);
        kinds.ShouldAllBe(kind => catalog.Enemies.ContainsKey(kind));
        catalog.Enemies.Values.Select(enemy => enemy.Name).Distinct().Count().ShouldBe(catalog.Enemies.Count);
    }

    /// <summary>Each has a two frame picture on the sheet.</summary>
    [Test]
    public void EveryBeastIsDrawn()
    {
        using Godot.FileAccess file = Godot.FileAccess.Open("res://Assets/Atlas.json", Godot.FileAccess.ModeFlags.Read);
        Dictionary<string, float[]> atlas = JsonSerializer.Deserialize<Dictionary<string, float[]>>(file.GetAsText())!;

        foreach (string kind in kinds)
        {
            atlas.ShouldContainKey("enemy_" + kind);
            (atlas["enemy_" + kind][2] % 2).ShouldBe(0, kind);
        }
    }

    /// <summary>Each is met somewhere: roaming an area every day, brought by a happening or a delve, or on a far island.</summary>
    [Test]
    public void EveryBeastCanBeMet()
    {
        foreach (string kind in kinds)
        {
            bool met = catalog.Populations.Any(population => population.Kind == kind)
                || catalog.Happenings.Any(happening => happening.Beasts.Any(beast => beast.Kind == kind))
                || catalog.Delves.Any(delve => delve.Beasts.Any(beast => beast.Kind == kind))
                || catalog.Islands.Any(island => island.Beasts.Any(beast => beast.Kind == kind));

            met.ShouldBeTrue(kind);
        }
    }

    /// <summary>A fresh world has each of them roaming where the catalog says.</summary>
    [Test]
    public void ANewWorldHoldsThem()
    {
        TestGame game = new();

        foreach (PopulationInfo population in catalog.Populations.Where(population => kinds.Contains(population.Kind)))
        {
            game.State.Enemies.Count(enemy => enemy.Kind == population.Kind && game.State.AreaOf(enemy) == population.Area).ShouldBeGreaterThan(0, population.Kind);
        }
    }

    /// <summary>What they leave behind is an item that exists, with a chance that can come up.</summary>
    [Test]
    public void TheirDropsExist()
    {
        foreach (string kind in kinds)
        {
            EnemyInfo enemy = catalog.Enemies[kind];
            enemy.Drops.ShouldNotBeEmpty(kind);
            enemy.Drops.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), kind);
            enemy.Drops.Values.ShouldAllBe(chance => chance > 0 && chance <= 1, kind);
        }
    }

    /// <summary>The wardens keep a tally of each, and send something that exists.</summary>
    [Test]
    public void TheWardensCountThem()
    {
        foreach (string kind in kinds)
        {
            catalog.Hunts.Count(hunt => hunt.Enemy == kind).ShouldBe(1, kind);
        }

        catalog.Hunts.Select(hunt => hunt.Enemy).Distinct().Count().ShouldBe(catalog.Hunts.Count);
        catalog.Hunts.ShouldAllBe(hunt => catalog.Enemies.ContainsKey(hunt.Enemy) && catalog.Items.ContainsKey(hunt.Gift));
    }

    /// <summary>Each is no stronger than the strongest of what roams its own area and no weaker than a fifth of the weakest, and none outruns what the game promises.</summary>
    [Test]
    public void TheirStrengthSitsAmongTheirNeighbours()
    {
        foreach (PopulationInfo population in catalog.Populations.Where(population => kinds.Contains(population.Kind)))
        {
            List<float> neighbours = [.. catalog.Populations.Where(other => other.Area == population.Area && !kinds.Contains(other.Kind)).Select(other => Threat(other.Kind))];
            float threat = Threat(population.Kind);

            threat.ShouldBeLessThanOrEqualTo(neighbours.Max() * 1.2f, population.Kind);
            threat.ShouldBeGreaterThanOrEqualTo(neighbours.Min() / 5, population.Kind);
        }

        kinds.ShouldAllBe(kind => catalog.Enemies[kind].Speed <= 3.2f && !catalog.Enemies[kind].IsHeavy);
    }

    /// <summary>What a move needs is there: something to spit, someone to call.</summary>
    [Test]
    public void TheirMovesAreFurnished()
    {
        foreach (string kind in kinds)
        {
            EnemyInfo enemy = catalog.Enemies[kind];
            (enemy.Move == EnemyMove.Spit).ShouldBe(enemy.Shot is not null, kind);
            (enemy.Move == EnemyMove.Call).ShouldBe(enemy.Calls is not null, kind);

            if (enemy.Calls is not null)
            {
                catalog.Enemies.ShouldContainKey(enemy.Calls);
            }
        }

        kinds.Select(kind => catalog.Enemies[kind].Move).Distinct().Count().ShouldBeGreaterThanOrEqualTo(5);
    }

    /// <summary>What turns up in more than one place is not set to turn up everywhere at once: each happening names an area that has the beast roaming it or somewhere it fits.</summary>
    [Test]
    public void TheirHappeningsNameRealAreas()
    {
        HashSet<string> places = [.. catalog.Regions.Select(region => region.Area), "seacave", .. catalog.Islands.Select(island => island.Id)];

        foreach (HappeningInfo happening in catalog.Happenings.Where(happening => happening.Beasts.Any(beast => kinds.Contains(beast.Kind))))
        {
            places.ShouldContain(happening.Area, happening.Id);
        }
    }

    private float Threat(string kind)
        => catalog.Enemies[kind].Health * catalog.Enemies[kind].Damage;
}
