namespace Markwardt.TownSim;

/// <summary>Tests of gems set into tools.</summary>
internal sealed class EnchantTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with the blacksmith moved in and money to spend.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("bram");
        game.World.Money = 10000;
        game.Clear(game.Farm, field);
        game.Stand(player, new Cell(field.X - 1, field.Y));
        player.Facing = Direction.Right;
    }

    /// <summary>A setting costs gems and gold, needs the blacksmith, and takes the place of the one before.</summary>
    [Test]
    public void SettingCostsGemsAndGold()
    {
        Set("wellspring");
        player.Enchanted("wellspring").ShouldBeFalse();
        game.Messages.ShouldContain("Bram needs topaz x2 and 500g.");

        Give("topaz", 4);
        Set("wellspring");
        player.Enchanted("wellspring").ShouldBeTrue();
        game.World.Money.ShouldBe(9500);
        player.Inventory.CountOf("topaz").ShouldBe(2);
        game.World.Total("enchants").ShouldBe(1);

        Set("wellspring");
        game.World.Money.ShouldBe(9500);

        Give("emerald", 1);
        Set("furrow");
        Set("light_hoe");
        player.Enchants["hoe"].ShouldBe("light_hoe");
        player.Enchanted("furrow").ShouldBeFalse();
        player.Enchanted("wellspring").ShouldBeTrue();

        game.State.Villagers["bram"].Arrived = false;
        Give("emerald", 2);
        Set("lure");
        Set("nothing");
        player.Enchanted("lure").ShouldBeFalse();
    }

    /// <summary>A light setting takes no fullness to use its tool, and the others still tire.</summary>
    [Test]
    public void LightToolsTakeNoFullness()
    {
        Give("amethyst", 4);
        Set("light_pick");
        int fullness = player.Fullness;
        game.Hold(player, "pickaxe");
        game.Use(player, field);
        player.Fullness.ShouldBe(fullness);

        game.Hold(player, "axe");
        game.Use(player, field);
        player.Fullness.ShouldBeLessThan(fullness);
    }

    /// <summary>Heartwood gets half as much wood again from a tree, and gleam one more from a rock.</summary>
    [Test]
    public void BetterTakings()
    {
        Give("ruby", 3);
        Set("heartwood");
        Set("gleam");
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 1 };
        game.Hold(player, "axe");
        game.Use(player, field);
        game.World.Total("wood").ShouldBeGreaterThanOrEqualTo(12);

        game.Clear(game.Farm, field);
        game.State.Drops.Clear();
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
        game.Hold(player, "pickaxe");
        game.Use(player, field);
        (game.State.Drops.Where(drop => drop.Item == "stone").Sum(drop => drop.Count) + player.Inventory.CountOf("stone")).ShouldBeGreaterThanOrEqualTo(2);
    }

    /// <summary>A keen edge hits a fifth harder, and vigor gives health back for each foe felled.</summary>
    [Test]
    public void WeaponSettings()
    {
        EnemyState slime = Slime(1000);
        game.Hold(player, "sword");
        game.Use(player, field);
        int plain = 1000 - slime.Health;

        Give("diamond", 1);
        Set("keen");
        slime = Slime(1000);
        game.Use(player, field);
        (1000 - slime.Health).ShouldBe(plain * 6 / 5);

        Give("ruby", 2);
        Set("vigor");
        player.Enchanted("keen").ShouldBeFalse();
        player.Health = 50;
        player.Invulnerable = 60;
        game.State.Enemies.Clear();
        Slime(1);
        game.Use(player, field);
        player.Health.ShouldBe(55);
    }

    /// <summary>An arrow that lands after its archer has fallen does not put heart back into them.</summary>
    [Test]
    public void VigorWaitsForAStandingArcher()
    {
        player.Enchants["weapon"] = "vigor";
        EnemyState slime = Slime(1);
        player.Activity = PlayerActivity.Downed;
        player.ActivitySeconds = 25;
        player.Health = 0;
        game.State.Arrows.Add(new ArrowState { Id = 7001, Map = slime.Map, X = slime.X, Y = slime.Y - 0.3f, Life = 0.5f, Power = 5, Owner = player.Id });

        game.Services.Archery.Update(game.Context, 0.1f);

        game.State.Enemies.ShouldBeEmpty();
        player.Health.ShouldBe(0);
    }

    /// <summary>A setting is shown on the tool it is in, whatever make the tool is, and nowhere else.</summary>
    [Test]
    public void TheToolShowsItsSetting()
    {
        Give("diamond", 1);
        Set("keen");

        player.SettingOf(game.Services.Catalog, "sword")!.Id.ShouldBe("keen");
        player.SettingOf(game.Services.Catalog, "war_hammer")!.Id.ShouldBe("keen");
        player.SettingOf(game.Services.Catalog, "axe").ShouldBeNull();
        player.SettingOf(game.Services.Catalog, "bread").ShouldBeNull();
    }

    /// <summary>Every setting takes a gem that exists and goes in a kind of tool there is.</summary>
    [Test]
    public void SettingsAreSound()
    {
        Catalog catalog = game.Services.Catalog;
        catalog.Enchants.Select(setting => setting.Id).ShouldBeUnique();
        catalog.Enchants.ShouldAllBe(setting => catalog.Items[setting.Gem].Kind == ItemKind.Gem && setting.Count > 0 && setting.Gold > 0);
        catalog.Enchants.ShouldAllBe(setting => setting.Tool == "weapon" || catalog.Items.ContainsKey(setting.Tool));
    }

    private EnemyState Slime(int health)
    {
        game.State.Enemies.Clear();
        EnemyState slime = new() { Id = 7000, Kind = "slime", Map = game.Farm.Id, X = player.X + 1, Y = player.Y, Health = health };
        game.State.Enemies.Add(slime);
        return slime;
    }

    private void Give(string item, int count)
        => game.Context.Give(player, item, count);

    private void Set(string enchant)
        => game.Send(player, CommandKind.Enchant, text: enchant);
}
