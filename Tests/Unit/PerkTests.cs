namespace Markwardt.TownSim;

/// <summary>Tests of choosing a skill's perk and of what each one does.</summary>
internal sealed class PerkTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell ahead = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player in a clear field.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 4);
        game.Stand(player, here);
        game.Context.Events.Clear();
    }

    /// <summary>At level five a skill gives one perk of its two, for good.</summary>
    [Test]
    public void OnePerkASkillFromLevelFive()
    {
        player.Practice[SkillKind.Farming] = 749;
        Choose("grower");
        player.Perks.ShouldBeEmpty();

        player.Practice[SkillKind.Farming] = 750;
        Choose("nonsense");
        Choose("miner");
        player.Perks.ShouldBeEmpty();

        Choose("grower");
        Choose("rancher");
        Choose("grower");

        player.Perks.ShouldBe(["grower"]);
        game.Messages.ShouldBe(["Grower: Harvests double more often."]);
    }

    /// <summary>The guardian is hardier at once, and stays so through later levels.</summary>
    [Test]
    public void TheGuardianHasMoreHealth()
    {
        player.Practice[SkillKind.Combat] = 750;
        game.Services.Skills.Refit(game.Context, player);
        player.Health = 50;
        player.MaxHealth.ShouldBe(125);

        Choose("guardian");

        player.MaxHealth.ShouldBe(155);
        player.Health.ShouldBe(80);
        game.Services.Skills.Practice(game.Context, player, SkillKind.Combat, 350);
        player.MaxHealth.ShouldBe(160);
        game.Services.Skills.Practice(game.Context, player, SkillKind.Mining, 50);
        player.MaxHealth.ShouldBe(160);
        player.MaxFullness.ShouldBe(1000);
    }

    /// <summary>The fighter's sword bites deeper.</summary>
    [Test]
    public void TheFighterHitsHarder()
    {
        game.Hold(player, "sword");
        game.Services.Combat.Spawn(game.Context, "golem", game.Farm, ahead);
        EnemyState golem = game.State.Enemies[^1];
        int health = golem.Health;
        player.Perks.Add("fighter");

        game.Services.Actions.Use(game.Context, player, ahead);

        golem.Health.ShouldBe(health - 14);
    }

    /// <summary>The grower sometimes harvests two.</summary>
    [Test]
    public void TheGrowerHarvestsDouble()
    {
        Harvest("grower", 0).ShouldBe(2);
        Harvest("grower", 99).ShouldBe(1);
        Harvest("rancher", 0).ShouldBe(1);
    }

    /// <summary>The gatherer sometimes picks up two.</summary>
    [Test]
    public void TheGathererFindsDouble()
    {
        Forage("gatherer", 0).ShouldBe(2);
        Forage("gatherer", 1).ShouldBe(1);
        Forage("lumberjack", 0).ShouldBe(1);
    }

    /// <summary>The lumberjack gets five more wood from a tree.</summary>
    [Test]
    public void TheLumberjackGetsMoreWood()
    {
        Fell(false).ShouldBe(8);
        Fell(true).ShouldBe(13);
    }

    /// <summary>The miner and the delver's boon each add an ore.</summary>
    [Test]
    public void OreVeinsGiveMore()
    {
        int plain = Ore(false, false);

        Ore(true, false).ShouldBe(plain + 1);
        Ore(false, true).ShouldBe(plain + 1);
        Ore(true, true).ShouldBe(plain + 2);
    }

    /// <summary>The prospector turns up gems where others would not.</summary>
    [Test]
    public void TheProspectorFindsGems()
    {
        Gems(null).ShouldBe(0);
        Gems("miner").ShouldBe(0);
        Gems("prospector").ShouldBe(1);
    }

    /// <summary>The rancher sometimes gets two from an animal.</summary>
    [Test]
    public void TheRancherCollectsDouble()
    {
        Collect("rancher", 0).ShouldBe(2);
        Collect("rancher", 1).ShouldBe(1);
        Collect("grower", 0).ShouldBe(1);
    }

    /// <summary>The trawler sometimes lands two, though never two boots or two Moonfins.</summary>
    [Test]
    public void TheTrawlerLandsPairs()
    {
        Land("trawler", "carp", 0).ShouldBe(2);
        Land("trawler", "carp", 1).ShouldBe(1);
        Land("patient", "carp", 0).ShouldBe(1);
        Land("trawler", "old_boot", 0).ShouldBe(1);
        Land("trawler", "legend_fish", 0).ShouldBe(1);
    }

    /// <summary>The patient wait half as long for a bite.</summary>
    [Test]
    public void ThePatientGetBitesSooner()
        => Wait(true).ShouldBe(Wait(false) / 2, 0.001f);

    /// <summary>The tides boon takes some of the fight out of fish.</summary>
    [Test]
    public void TheTidesCalmFish()
        => Difficulty(true).ShouldBe(Difficulty(false) - 10);

    private void Choose(string perk)
        => game.Send(player, CommandKind.ChoosePerk, text: perk);

    private (TestGame Game, SimContext Context) Rigged(string? perk, int roll)
    {
        TestGame rigged = new();
        rigged.Clear(rigged.Farm, here, 4);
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

        rigged.Services.Actions.Interact(context, rigged.Player, ahead);

        return rigged.Player.Inventory.CountOf("parsnip");
    }

    private int Forage(string perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Forage, Item = "daffodil" };

        rigged.Services.Actions.Interact(context, rigged.Player, ahead);

        return rigged.Player.Inventory.CountOf("daffodil");
    }

    private int Fell(bool lumberjack)
    {
        (TestGame rigged, SimContext context) = Rigged(lumberjack ? "lumberjack" : null, 0);
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 1 };
        rigged.Hold(rigged.Player, "axe");

        rigged.Services.Actions.Use(context, rigged.Player, ahead);

        return rigged.State.Drops.Where(drop => drop.Item == "wood").Sum(drop => drop.Count);
    }

    private int Ore(bool miner, bool delver)
    {
        (TestGame rigged, SimContext context) = Rigged(miner ? "miner" : null, 0);

        if (delver)
        {
            rigged.World.Boons.Add("delver");
        }

        MapObject vein = new() { Kind = ObjectKind.Ore, Item = "ore_copper" };
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = vein;

        rigged.Services.Quarry.Break(context, rigged.Player, rigged.Farm, ahead, vein);

        return rigged.State.Drops.Where(drop => drop.Item == "copper_ore").Sum(drop => drop.Count);
    }

    private int Gems(string? perk)
    {
        // A roll of five misses the plain chance of four in two hundred and makes the doubled one.
        (TestGame rigged, SimContext context) = Rigged(perk, 5);
        MapObject rock = new() { Kind = ObjectKind.Rock, Item = "rock" };
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = rock;

        rigged.Services.Quarry.Break(context, rigged.Player, rigged.Farm, ahead, rock);

        return rigged.State.Drops.Count(drop => drop.Item is "amethyst" or "topaz");
    }

    private int Collect(string perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        AnimalState hen = new() { Id = 900, Kind = "chicken", Name = "Clover", X = ahead.X + 0.5f, Y = ahead.Y + 0.6f, Ready = true };
        rigged.State.Animals.Add(hen);

        rigged.Services.Ranch.Tend(context, rigged.Player, ahead).ShouldBeTrue();

        int count = rigged.Player.Inventory.CountOf(rigged.Services.Catalog.Animals["chicken"].Product);
        rigged.World.Total("animal_goods").ShouldBe(count);
        return count;
    }

    private int Land(string perk, string fish, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Player.Activity = PlayerActivity.Reeling;
        rigged.Player.Hooked = fish;

        rigged.Services.Fishing.Finish(context, rigged.Player, true);

        int count = rigged.Player.Inventory.CountOf(fish);
        rigged.World.Total("fish").ShouldBe(fish == "old_boot" ? 0 : count);
        return count;
    }

    private float Wait(bool patient)
    {
        (TestGame rigged, SimContext context) = Rigged(patient ? "patient" : null, 1);

        rigged.Services.Fishing.Cast(context, rigged.Player, TestAt.Of("settlement", 38, 41));

        return rigged.Player.ActivitySeconds;
    }

    private int Difficulty(bool tides)
    {
        (TestGame rigged, SimContext context) = Rigged(null, 0);

        if (tides)
        {
            rigged.World.Boons.Add("tides");
        }

        rigged.World.Day = 29;
        rigged.Services.Fishing.Cast(context, rigged.Player, TestAt.Of("settlement", 38, 41));

        for (int step = 0; step < 400 && !context.Events.Any(happened => happened.Kind == SimEventKind.FishBite); step++)
        {
            rigged.Services.Fishing.Update(context, rigged.Player, 0.1f);
            rigged.Player.ActivitySeconds -= 0.1f;
        }

        return context.Events.Single(happened => happened.Kind == SimEventKind.FishBite).Value;
    }
}
