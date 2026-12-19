namespace Markwardt.TownSim;

/// <summary>Tests that the reef, the volcano, the deep mine and the far islands each meet the player with a varied and fitting roster of beasts.</summary>
internal sealed class RosterVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private TestGame game = null!;

    private IEnumerable<string> Kinds => catalog.Islands.SelectMany(island => island.Beasts.Select(beast => beast.Kind))
        .Concat(catalog.Depths.SelectMany(depth => depth.Beasts))
        .Concat(catalog.Delves.SelectMany(delve => delve.Beasts.Select(beast => beast.Kind)))
        .Concat(["jellyfish", "moray", "shark", "lantern_eel", "spine_urchin", "magma_slime", "cinder_bat", "salamander", "steam_newt", "ember"])
        .Distinct();

    /// <summary>Starts a game with nothing roaming.</summary>
    [Setup]
    public void Start()
    {
        game = new TestGame();
        game.World.Cleared.Add("skiff");
        game.World.Cleared.Add("craterpath");
        game.State.Enemies.Clear();
    }

    /// <summary>The reef holds five kinds of creature that move and strike differently.</summary>
    [Test]
    public void TheReefHoldsAMixOfCreatures()
    {
        game.Services.Diving.Populate(game.Context);

        List<string> kinds = [.. game.State.Enemies.Where(enemy => enemy.Map == "reef").Select(enemy => enemy.Kind).Distinct()];

        kinds.ShouldBeSubsetOf(["jellyfish", "moray", "shark", "lantern_eel", "spine_urchin"]);
        kinds.Count.ShouldBe(5);
        kinds.Select(kind => catalog.Enemies[kind].Move).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
    }

    /// <summary>The volcano holds five kinds, and nothing is set down near the way in.</summary>
    [Test]
    public void TheVolcanoHoldsAMixOfCreatures()
    {
        game.Services.Volcano.Populate(game.Context);

        List<EnemyState> found = [.. game.State.Enemies.Where(enemy => game.State.AreaOf(enemy) == "volcano")];
        Cell entrance = game.State.MapOf("volcano")!.PlaceOf("volcano", "spawn");

        found.Select(enemy => enemy.Kind).Distinct().Order().ShouldBe(["cinder_bat", "ember", "magma_slime", "salamander", "steam_newt"]);
        found.ShouldAllBe(enemy => Math.Abs(enemy.X - entrance.X) + Math.Abs(enemy.Y - entrance.Y) >= 8);
    }

    /// <summary>Each far island musters five kinds or more, led by a champion, and no kind it adds out-fights that champion.</summary>
    [Test]
    public void EveryIslandMustersAMix()
    {
        foreach (IslandInfo island in catalog.Islands)
        {
            island.Beasts.Select(beast => beast.Kind).ShouldBeUnique(island.Id);
            island.Beasts.Count.ShouldBeGreaterThanOrEqualTo(5, island.Id);
            island.Beasts.Select(beast => catalog.Enemies[beast.Kind].Move).Distinct().Count().ShouldBeGreaterThanOrEqualTo(2, island.Id);
            island.Beasts.Where(beast => beast.Champion).Max(beast => Threat(beast.Kind)).ShouldBe(island.Beasts.Max(beast => Threat(beast.Kind)), island.Id);
        }

        catalog.Islands.Select(island => island.Id).ShouldBe(["corsair", "mangrove", "cinder", "glacier"]);
    }

    /// <summary>Each island's own kinds are not all shared with the island before it.</summary>
    [Test]
    public void TheIslandsDifferFromOneAnother()
    {
        for (int index = 1; index < catalog.Islands.Count; index++)
        {
            IEnumerable<string> before = catalog.Islands[index - 1].Beasts.Select(beast => beast.Kind);
            catalog.Islands[index].Beasts.Select(beast => beast.Kind).Except(before).Count().ShouldBeGreaterThanOrEqualTo(4, catalog.Islands[index].Id);
        }
    }

    /// <summary>Each stratum of the mine has six kinds, at least two that no other stratum has, and a rising average of danger.</summary>
    [Test]
    public void EveryStratumHasItsOwnMix()
    {
        float before = 0;

        foreach (DepthInfo depth in catalog.Depths)
        {
            depth.Beasts.ShouldBeUnique(depth.Id);
            depth.Beasts.Count.ShouldBeGreaterThanOrEqualTo(6, depth.Id);
            depth.Beasts.Except(catalog.Depths.Where(other => other != depth).SelectMany(other => other.Beasts)).Count().ShouldBeGreaterThanOrEqualTo(2, depth.Id);

            float average = depth.Beasts.Average(Threat);
            average.ShouldBeGreaterThan(before, depth.Id);
            before = average;
        }
    }

    /// <summary>Each kind of floor can have a day with at least five different beasts to meet, and each beast of a day is a regular kind.</summary>
    [Test]
    public void EveryKindOfFloorHasAMixOfDays()
    {
        foreach (string floors in (string[])["mine", "barrow", "vault"])
        {
            List<DelveInfo> days = [.. catalog.Delves.Where(delve => delve.Floors == floors && delve.Beasts.Count > 0)];

            days.Select(delve => delve.Id).ShouldBeUnique(floors);
            days.SelectMany(delve => delve.Beasts.Select(beast => beast.Kind)).Distinct().Count().ShouldBeGreaterThanOrEqualTo(5, floors);
        }
    }

    /// <summary>Every kind in a roster exists, is drawn, hits within the bounds of the game and drops items that exist.</summary>
    [Test]
    public void EveryRosterKindIsSound()
    {
        using Godot.FileAccess file = Godot.FileAccess.Open("res://Assets/Atlas.json", Godot.FileAccess.ModeFlags.Read);
        Dictionary<string, float[]> atlas = JsonSerializer.Deserialize<Dictionary<string, float[]>>(file.GetAsText())!;

        foreach (string kind in Kinds)
        {
            catalog.Enemies.ShouldContainKey(kind);
            EnemyInfo enemy = catalog.Enemies[kind];

            atlas.ShouldContainKey("enemy_" + kind);
            enemy.Health.ShouldBeInRange(18, 260, kind);
            enemy.Damage.ShouldBeInRange(6, 30, kind);
            enemy.Speed.ShouldBeInRange(0.9f, 3.3f, kind);
            enemy.Drops.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), kind);
        }
    }

    /// <summary>The beast new to the reef is tallied by the wardens, and slow enough to be fought on foot.</summary>
    [Test]
    public void TheUrchinIsTallied()
    {
        catalog.Hunts.Count(hunt => hunt.Enemy == "spine_urchin").ShouldBe(1);
        catalog.Enemies["spine_urchin"].Move.ShouldBe(EnemyMove.Slam);
        catalog.Enemies["spine_urchin"].Speed.ShouldBeLessThan(1.5f);
    }

    /// <summary>Every kind in a roster can be put down on a map.</summary>
    [Test]
    public void EveryRosterKindSpawns()
    {
        foreach (string kind in Kinds)
        {
            game.State.Enemies.Clear();
            game.Services.Combat.Scatter(game.Context, kind, game.Farm, 1).ShouldBe(1, kind);
            game.State.Enemies.ShouldContain(enemy => enemy.Kind == kind, kind);
        }
    }

    private float Threat(string kind)
        => catalog.Enemies[kind].Health * catalog.Enemies[kind].Damage;
}
