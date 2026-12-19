namespace Markwardt.TownSim;

/// <summary>Tests of the bosses of Frostpeak, the volcano and the open sea, and of the gear their trophies make.</summary>
internal sealed class NewBossTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Each boss is an enemy kind with a trophy that Bram turns into something worn.</summary>
    [Test]
    public void EachBossLeavesATrophyBramUses()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach ((string kind, string place, string trophy, string made) in (ReadOnlySpan<(string, string, string, string)>)[("hoarfang", "frostpeak", "hoarfang_pelt", "hoarfang_boots"), ("caldera_drake", "volcano", "drake_fang", "drakescale_plate"), ("leviathan", "sea", "leviathan_tooth", "leviathan_ring")])
        {
            catalog.Bosses.Single(boss => boss.Kind == kind).Place.ShouldBe(place);
            catalog.Bosses.Single(boss => boss.Kind == kind).Trophy.ShouldBe(trophy);
            catalog.Items.ContainsKey(trophy).ShouldBeTrue(trophy);
            catalog.Enemies[kind].IsHeavy.ShouldBeTrue(kind);
            catalog.Recipes.Single(recipe => recipe.Output == made).Teacher.ShouldBe("bram");
            catalog.Recipes.Single(recipe => recipe.Output == made).Ingredients.ContainsKey(trophy).ShouldBeTrue(made);
        }

        catalog.Enemies["leviathan"].Health.ShouldBeGreaterThan(catalog.Enemies["kraken"].Health);
        catalog.Enemies["hoarfang"].Health.ShouldBeLessThan(catalog.Enemies["cinder_titan"].Health);
        catalog.Enemies["caldera_drake"].Health.ShouldBeLessThanOrEqualTo(catalog.Enemies["rime_tyrant"].Health);
    }

    /// <summary>The bosses of the wild areas wait at their marked lairs, fall once, pay their purse and trophy, and are back a week later.</summary>
    [Test]
    public void AWildBossLairsAndReturns()
    {
        Lair("hoarfang", "frostpeak", "hoarfang_pelt");
        Lair("caldera_drake", "volcano", "drake_fang");
    }

    private void Lair(string kind, string area, string trophy)
    {
        PlayerState player = game.Player;
        Zone zone = game.State.ZoneOf(area)!;
        Cell lair = zone.Map.PlaceOf(area, "boss");
        zone.Map.IsBlocked(lair).ShouldBeFalse(kind);

        game.Services.Islands.Populate(game.Context);
        EnemyState boss = game.State.Enemies.Single(enemy => enemy.Kind == kind);
        boss.Map.ShouldBe(zone.Map.Id);
        new Cell((int)boss.X, (int)boss.Y).ShouldBe(lair);

        game.Services.Islands.Populate(game.Context);
        game.State.Enemies.Count(enemy => enemy.Kind == kind).ShouldBe(1);

        game.Stand(player, new Cell(lair.X - 2, lair.Y), zone.Map.Id);
        (boss.X, boss.Y) = (player.X + 1, player.Y);
        int before = game.World.Money;
        game.Services.Combat.Wound(game.Context, player, boss, 100000);

        game.State.Enemies.ShouldNotContain(enemy => enemy.Kind == kind);
        game.World.Money.ShouldBe(before + game.Services.Catalog.Bosses.Single(known => known.Kind == kind).Purse);
        player.Inventory.CountOf(trophy).ShouldBe(1);
        game.World.Total("slain_" + kind).ShouldBe(1);

        game.World.Day += 6;
        game.Services.Islands.Populate(game.Context);
        game.State.Enemies.ShouldNotContain(enemy => enemy.Kind == kind);

        game.World.Day += 1;
        game.Services.Islands.Populate(game.Context);
        game.State.Enemies.ShouldContain(enemy => enemy.Kind == kind);
    }

    /// <summary>The Leviathan only surfaces once the ships are refitted, and stays away for a week after it falls.</summary>
    [Test]
    public void TheLeviathanIsRareAndRests()
    {
        MapState sea = game.Services.Actions.Map(game.Context, "sea");

        for (int day = 0; day < 40; day++)
        {
            game.Services.Sea.Roll(game.Context, sea);
            game.World.SeaToday.ShouldNotContain("leviathan");
        }

        game.World.Count("ship_level", 3);
        int days = 0;

        while (!game.State.Enemies.Any(enemy => enemy.Kind == "leviathan") && days++ < 400)
        {
            game.Services.Sea.Roll(game.Context, sea);
        }

        game.State.Enemies.Count(enemy => enemy.Kind == "leviathan").ShouldBe(1);
        game.World.SeaToday.ShouldContain("leviathan");

        PlayerState player = game.Player;
        game.Services.Actions.Travel(game.Context, player, "sea", null);
        EnemyState leviathan = game.State.Enemies.Single(enemy => enemy.Kind == "leviathan");
        (leviathan.X, leviathan.Y) = (player.X + 1, player.Y);
        game.Services.Combat.Wound(game.Context, player, leviathan, 100000);
        player.Inventory.CountOf("leviathan_tooth").ShouldBe(1);

        for (int day = 0; day < 60; day++)
        {
            game.Services.Sea.Roll(game.Context, sea);
            game.World.SeaToday.ShouldNotContain("leviathan");
        }
    }

    /// <summary>The new gear turns blows aside and quickens the feet as described.</summary>
    [Test]
    public void TheNewGearWorks()
    {
        PlayerState player = game.Player;
        player.Armor = "drakescale_plate";
        player.Guard.ShouldBe(40);
        player.Armor = null;
        player.Boots = "hoarfang_boots";
        player.Guard.ShouldBe(30);

        float bare = player.Speed(0);
        player.Boots = "wyrmscale_boots";
        player.Speed(0).ShouldBeLessThan(bare);

        player.Boots = null;
        player.Map = "reef";
        float slow = player.Speed(0);
        player.Ring = "leviathan_ring";
        player.Speed(0).ShouldBeGreaterThan(slow);
    }
}
