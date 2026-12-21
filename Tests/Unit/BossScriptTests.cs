namespace Markwardt.TownSim;

/// <summary>Tests of the great beasts of the wild areas: where they wait, what unlocks them, how they fight and what follows when they fall.</summary>
internal sealed class BossScriptTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Every great beast has a lair, a drop that feeds a gear chain, a journal entry and a reaction from a villager who exists.</summary>
    [Test]
    public void EveryBossIsComplete()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (BossInfo boss in catalog.Bosses)
        {
            catalog.BossScripts.ShouldContainKey(boss.Kind);
            BossScript script = catalog.BossScripts[boss.Kind];
            script.Lair.ShouldNotBeEmpty(boss.Kind);
            script.Journal.ShouldNotBeEmpty(boss.Kind);
            script.Moves.Count.ShouldBeGreaterThanOrEqualTo(2, boss.Kind);
            catalog.Items.ContainsKey(boss.Trophy).ShouldBeTrue(boss.Kind);
            catalog.Recipes.Any(recipe => recipe.Ingredients.ContainsKey(boss.Trophy)).ShouldBeTrue(boss.Kind);
        }

        foreach (BossInfo boss in catalog.Bosses.Where(boss => catalog.BossReactions.Any(reaction => reaction.Kind == boss.Kind)))
        {
            BossReaction reaction = catalog.BossReactions.Single(known => known.Kind == boss.Kind);
            catalog.Villager(reaction.Villager).ShouldNotBeNull(boss.Kind);
            catalog.Plays.Any(play => play.Id == reaction.Play).ShouldBeTrue(boss.Kind);
        }

        catalog.Bosses.Count(boss => catalog.BossScripts.ContainsKey(boss.Kind) && catalog.BossScripts[boss.Kind].Needs.Count > 0).ShouldBeGreaterThanOrEqualTo(8);
    }

    /// <summary>A new great beast stays away until the world has come far enough, then waits at its lair.</summary>
    [Test]
    public void ABossWaitsForProgress()
    {
        game.Services.Islands.Populate(game.Context);
        game.State.Enemies.ShouldNotContain(enemy => enemy.Kind == "thorn_matron");

        game.World.Day = 20;
        game.World.Cleared.Add("log");
        game.Services.Islands.Populate(game.Context);

        EnemyState matron = game.State.Enemies.Single(enemy => enemy.Kind == "thorn_matron");
        game.State.AreaOf(matron).ShouldBe("forest");
        game.State.ZoneOf("forest")!.Map.Places.ShouldContainKey("forest:boss");
    }

    /// <summary>Each wears down through its phases, calls its helpers at each turn and is enraged near the end.</summary>
    [Test]
    public void ABossHasPhasesAndRages()
    {
        PlayerState player = game.Player;
        EnemyState boss = Fight("pale_chancellor", out MapState map);
        int before = game.State.Enemies.Count;

        boss.Health = boss.Vigor * 60 / 100;
        game.Run(0.2f);
        boss.Stage.ShouldBe(1);
        game.State.Enemies.Count.ShouldBeGreaterThan(before);

        boss.Health = boss.Vigor * 15 / 100;
        game.Run(0.2f);
        boss.Stage.ShouldBe(2);
        boss.Enraged.ShouldBeTrue();
        player.ShouldNotBeNull();
        map.ShouldNotBeNull();
    }

    /// <summary>Marked ground hurts whoever is on it when its moment is up, and the foul kind leaves its status.</summary>
    [Test]
    public void MarkedGroundBreaks()
    {
        PlayerState player = game.Player;
        EnemyState boss = Fight("mire_mother", out _);
        game.State.Enemies.Clear();
        game.State.Zones.Add(new ZoneState { Id = 9001, Map = player.Map, X = player.X, Y = player.Y, Radius = 1.5f, Delay = 0.5f, Life = 2, Power = 12, Kind = "bog" });
        int health = player.Health;

        game.Run(0.3f);
        player.Health.ShouldBe(health);
        game.Run(0.5f);
        player.Health.ShouldBeLessThan(health);
        player.Ailments.ShouldContainKey("poison");
        boss.ShouldNotBeNull();

        game.Run(3);
        game.State.Zones.ShouldBeEmpty();
    }

    /// <summary>Its patterns lay marked ground and send rings of shots, so that a farmer who stands still is hurt.</summary>
    [Test]
    public void APatternMarksGroundAndRingsShots()
    {
        PlayerState player = game.Player;
        EnemyState boss = Fight("thunder_roc", out _);
        boss.Stage = 1;
        boss.Doing = EnemyMove.Rain;
        boss.Act = EnemyAct.Winding;
        boss.ActSeconds = 0.05f;
        game.Run(0.3f);
        game.State.Zones.ShouldNotBeEmpty();

        boss.Doing = EnemyMove.Ring;
        boss.Act = EnemyAct.Winding;
        boss.ActSeconds = 0.05f;
        game.Run(0.2f);
        game.State.Shots.Count.ShouldBeGreaterThanOrEqualTo(8);
        player.ShouldNotBeNull();
    }

    /// <summary>Felling one sets a fact of the world, pays the purse and the trophy and leaves a reaction waiting to be told.</summary>
    [Test]
    public void FellingABossLeavesAFactAndAReaction()
    {
        PlayerState player = game.Player;
        EnemyState boss = Fight("kettle_king", out _);
        BossReaction reaction = game.Services.Catalog.BossReactions.Single(known => known.Kind == "kettle_king");
        int money = game.World.Money;

        game.Services.Combat.Wound(game.Context, player, boss, 1000000);

        game.World.Total(reaction.Fact).ShouldBe(1);
        game.World.Money.ShouldBe(money + game.Services.Catalog.Bosses.Single(known => known.Kind == "kettle_king").Purse);
        player.Inventory.CountOf("kettle_core").ShouldBe(1);
        player.Arcs["react_kettle_king"].ShouldBe(1);
        game.State.Zones.ShouldBeEmpty();

        game.Services.Errands.Chapter(game.Context, player, reaction.Villager, 600)!.Id.ShouldBe(reaction.Play);
    }

    /// <summary>More farmers make a tougher and fiercer beast.</summary>
    [Test]
    public void BossesScaleWithCompany()
    {
        TestGame pair = new(7, "Ada", "Bea");
        MapState map = pair.Farm;
        pair.Services.Combat.Spawn(pair.Context, "thunder_roc", map, new Cell(10, 10));
        EnemyState two = pair.State.Enemies[^1];
        game.Services.Combat.Spawn(game.Context, "thunder_roc", game.Farm, new Cell(10, 10));
        EnemyState one = game.State.Enemies[^1];

        two.Health.ShouldBeGreaterThan(one.Health);
        two.Fierce.ShouldBeGreaterThan(one.Fierce);
    }

    private EnemyState Fight(string kind, out MapState map)
    {
        PlayerState player = game.Player;
        map = game.Farm;
        game.Clear(map, new Cell((int)player.X, (int)player.Y), 8);
        game.Services.Combat.Spawn(game.Context, kind, map, new Cell((int)player.X + 3, (int)player.Y));
        EnemyState boss = game.State.Enemies[^1];
        return boss;
    }
}
