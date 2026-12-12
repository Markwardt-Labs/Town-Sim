namespace Markwardt.TownSim;

/// <summary>Tests of the second perk each skill offers, at level ten.</summary>
internal sealed class MasteryTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = new(14, 34);
    private readonly Cell ahead = new(15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player in a clear field.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);
        game.Context.Events.Clear();
    }

    /// <summary>Every skill offers two perks at five and two at ten.</summary>
    [Test]
    public void EverySkillOffersAPairAtEachTier()
    {
        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            List<PerkInfo> perks = [.. game.Services.Catalog.Perks.Where(perk => perk.Skill == skill)];
            perks.Count(perk => perk.Level == 5).ShouldBe(2, skill.ToString());
            perks.Count(perk => perk.Level == 10).ShouldBe(2, skill.ToString());
        }
    }

    /// <summary>One perk is taken at each level of a skill, and the later one only at level ten.</summary>
    [Test]
    public void OnePerkASkillAtEachLevel()
    {
        player.Practice[SkillKind.Farming] = 3299;
        Choose("seedsaver");
        player.Perks.ShouldBeEmpty();

        player.Practice[SkillKind.Farming] = 3300;
        Choose("seedsaver");
        Choose("orchardist");
        Choose("seedsaver");
        player.Perks.ShouldBe(["seedsaver"], "taking a later perk does not need the earlier one");

        Choose("grower");
        Choose("rancher");
        player.Perks.ShouldBe(["seedsaver", "grower"], true);
        Choose("botanist");
        player.Perks.Count.ShouldBe(2, "another skill's perk needs that skill");
    }

    /// <summary>Reaching level ten is tallied once for each skill, and earns the achievement.</summary>
    [Test]
    public void MasteriesAreTalliedAndRewarded()
    {
        ISkills skills = game.Services.Skills;
        player.Practice[SkillKind.Mining] = 3299;
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldNotContain("mastery");

        skills.Practice(game.Context, player, SkillKind.Mining, 1);
        skills.Practice(game.Context, player, SkillKind.Mining, 500);
        game.World.Total("masteries").ShouldBe(1);

        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("mastery");

        skills.Practice(game.Context, player, SkillKind.Fishing, 5000);
        game.World.Total("masteries").ShouldBe(2);
    }

    /// <summary>A save from before the tally counts the skills already mastered, once.</summary>
    [Test]
    public void OldMasteriesAreCountedOnUpgrade()
    {
        player.Practice[SkillKind.Mining] = 3300;
        player.Practice[SkillKind.Combat] = 4000;
        player.Practice[SkillKind.Fishing] = 3299;

        game.Services.Upgrade.Apply(game.State);
        game.Services.Upgrade.Apply(game.State);

        game.World.Total("masteries").ShouldBe(2);
    }

    /// <summary>Every crop grown from seed has the seed a seed saver can get back.</summary>
    [Test]
    public void EveryCropHasSeeds()
    {
        foreach (string crop in game.Services.Catalog.Crops.Values.Where(crop => !crop.IsHybrid).Select(crop => crop.Id))
        {
            game.Services.Catalog.Items.ShouldContainKey(crop + "_seeds");
        }
    }

    /// <summary>The seed saver now and then gets a seed back from a harvest.</summary>
    [Test]
    public void TheSeedSaverGetsSeedsBack()
    {
        Harvest("seedsaver", 19).ShouldBe(1);
        Harvest("seedsaver", 20).ShouldBe(0);
        Harvest("grower", 0).ShouldBe(0);
    }

    /// <summary>The orchardist now and then picks one fruit more.</summary>
    [Test]
    public void TheOrchardistPicksOneMore()
    {
        Pick("orchardist", 0).ShouldBe(4);
        Pick("orchardist", 1).ShouldBe(3);
        Pick(null, 0).ShouldBe(3);
    }

    /// <summary>Wild food does a botanist twice the good, and other food no more than before.</summary>
    [Test]
    public void TheBotanistEatsWildFoodTwice()
    {
        ItemInfo wild = game.Services.Catalog.Items["cactus_fruit"];
        ItemInfo cooked = game.Services.Catalog.Items["bread"];
        wild.Kind.ShouldBe(ItemKind.Forage);

        Eat(null, "cactus_fruit").ShouldBe((10 + wild.Energy, 10 + wild.Health));
        Eat("botanist", "cactus_fruit").ShouldBe((10 + (wild.Energy * 2), 10 + (wild.Health * 2)));
        Eat("botanist", "bread").ShouldBe((10 + cooked.Energy, 10 + cooked.Health));
    }

    /// <summary>The forester always gets more sap, and a seed from an oak or a pine.</summary>
    [Test]
    public void TheForesterAlwaysGetsSapAndSeeds()
    {
        Fell("forester", "tree_oak").ShouldBe((3, 1, 0));
        Fell("forester", "tree_pine").ShouldBe((3, 0, 1));
        Fell(null, "tree_oak").ShouldBe((0, 0, 0));
    }

    /// <summary>A demolitionist's bomb reaches a tile further, against rock and monsters.</summary>
    [Test]
    public void TheDemolitionistReachesFurther()
    {
        Blast(null).ShouldBe((true, false));
        Blast("demolitionist").ShouldBe((false, true));
    }

    /// <summary>The gemologist and the fishmonger get more at the shop and at the shipping bin alike.</summary>
    [Test]
    public void PremiumsApplyWhereverGoodsAreSold()
    {
        foreach ((string perk, string item, int extra) in (ReadOnlySpan<(string, string, int)>)[("gemologist", "ruby", 20), ("gemologist", "ancient_coin", 20), ("fishmonger", "carp", 25), ("gemologist", "carp", 0), ("fishmonger", "ruby", 0), ("fishmonger", "wood", 0)])
        {
            int price = game.World.SaleOf(game.Services.Catalog.Items[item].Price) * (100 + extra) / 100;
            player.Perks.Clear();
            player.Perks.Add(perk);

            game.Services.Economy.ValueOf(game.Context, player, item).ShouldBe(price, $"{perk} {item}");

            player.Inventory[20] = new ItemStack { Item = item, Count = 3 };
            int money = game.World.Money;
            game.Send(player, CommandKind.Sell, number: 20, other: 3);
            (game.World.Money - money).ShouldBe(price * 3, $"shop: {perk} {item}");

            game.Stand(player, new Cell(26, 17));
            game.Hold(player, item, 3);
            money = game.World.Money;
            game.Send(player, CommandKind.Interact, new Cell(26, 16));
            (game.World.Money - money).ShouldBe(price * 3, $"bin: {perk} {item}");
        }
    }

    /// <summary>A salvager's line brings up sunken chests twice as often.</summary>
    [Test]
    public void TheSalvagerFindsMoreChests()
    {
        Treasures(null, 12).ShouldBe(0);
        Treasures("salvager", 12).ShouldBe(1);
        Treasures("salvager", 19).ShouldBe(1);
        Treasures("salvager", 20).ShouldBe(0);
    }

    /// <summary>A lifedrinker gets health back for each monster felled, up to full.</summary>
    [Test]
    public void TheLifedrinkerHeals()
    {
        Slay("lifedrinker", 1, 50).Health.ShouldBe(55);
        Slay("lifedrinker", 1, 98).Health.ShouldBe(100);
        Slay(null, 1, 50).Health.ShouldBe(50);
    }

    /// <summary>A scavenger now and then gets twice the drop.</summary>
    [Test]
    public void TheScavengerGetsDoubleDrops()
    {
        Slay("scavenger", 0, 50).Dropped.ShouldBe(2);
        Slay("scavenger", 1, 50).Dropped.ShouldBe(1);
        Slay(null, 0, 50).Dropped.ShouldBe(1);
    }

    private void Choose(string perk)
        => game.Send(player, CommandKind.ChoosePerk, text: perk);

    private (TestGame Game, SimContext Context) Rigged(string? perk, int roll)
    {
        TestGame rigged = new();
        rigged.Clear(rigged.Farm, here, 5);
        rigged.Stand(rigged.Player, here);

        if (perk is not null)
        {
            rigged.Player.Perks.Add(perk);
        }

        return (rigged, new SimContext(rigged.State, rigged.Services.Catalog, new RiggedRandom(roll)));
    }

    private int Harvest(string perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Farm.Soil[rigged.Farm.Index(ahead)] = new SoilState { Crop = "parsnip", Days = 30 };
        int before = rigged.Player.Inventory.CountOf("parsnip_seeds");

        rigged.Services.Actions.Interact(context, rigged.Player, ahead);

        rigged.Player.Inventory.CountOf("parsnip").ShouldBeGreaterThan(0);
        return rigged.Player.Inventory.CountOf("parsnip_seeds") - before;
    }

    private int Pick(string? perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.FruitTree, Item = "cherry", Age = 100, Fruit = 3 };

        rigged.Services.Actions.Interact(context, rigged.Player, ahead);

        int count = rigged.Player.Inventory.CountOf("cherry");
        rigged.World.Total("fruit").ShouldBe(count);
        return count;
    }

    private (int Energy, int Health) Eat(string? perk, string item)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, 0);
        rigged.Player.Energy = 10;
        rigged.Player.Health = 10;
        rigged.Hold(rigged.Player, item);

        rigged.Services.Actions.Eat(context, rigged.Player, 11);

        return (rigged.Player.Energy, rigged.Player.Health);
    }

    private (int Sap, int Acorns, int Pinecones) Fell(string? perk, string tree)
    {
        // A roll of ninety nine misses both the sap and the seed that chance would give.
        (TestGame rigged, SimContext context) = Rigged(perk, 99);
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Tree, Item = tree, Health = 1 };
        rigged.Hold(rigged.Player, "axe");

        rigged.Services.Actions.Use(context, rigged.Player, ahead);

        int Dropped(string item) => rigged.State.Drops.Where(drop => drop.Item == item).Sum(drop => drop.Count);
        return (Dropped("sap"), Dropped("acorn"), Dropped("pinecone"));
    }

    private (bool RockStands, bool MonsterHurt) Blast(string? perk)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, 0);
        Cell rock = new(here.X + 4, here.Y);
        rigged.Farm.Objects[rigged.Farm.Index(rock)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
        rigged.Services.Combat.Spawn(context, "golem", rigged.Farm, new Cell(here.X + 1, here.Y - 3));
        EnemyState golem = rigged.State.Enemies[^1];
        int health = golem.Health;
        rigged.Player.X = 2;
        rigged.State.Bombs.Add(new BombState { Map = "settlement", X = here.X + 1, Y = here.Y, Owner = rigged.Player.Id, Fuse = 0 });

        rigged.Services.Bombs.Update(context, 0.1f);

        return (rigged.Farm.ObjectAt(rock) is not null, golem.Health < health);
    }

    private int Treasures(string? perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Player.Activity = PlayerActivity.Casting;
        rigged.Player.ActivitySeconds = 0;
        rigged.Services.Fishing.Update(context, rigged.Player, 0.1f);

        rigged.Services.Fishing.Finish(context, rigged.Player, true, true);

        return rigged.World.Total("treasures");
    }

    private (int Health, int Dropped) Slay(string? perk, int roll, int health)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Services.Combat.Spawn(context, "spirit", rigged.Farm, ahead);
        rigged.State.Enemies[^1].Health = 1;
        rigged.Player.Health = health;
        rigged.Hold(rigged.Player, "sword");

        rigged.Services.Actions.Use(context, rigged.Player, ahead);

        rigged.State.Enemies.Where(enemy => enemy.Map == "settlement").ShouldBeEmpty();
        return (rigged.Player.Health, rigged.State.Drops.Where(drop => drop.Item == "pumpkin_candy").Sum(drop => drop.Count));
    }
}
