namespace Markwardt.TownSim;

/// <summary>Tests of the long-game goals and the honors they earn.</summary>
internal sealed class DepthTests(Node testScene) : TestClass(testScene)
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
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);
        game.Context.Events.Clear();
    }

    /// <summary>Every goal of this file counts something the simulation really tallies.</summary>
    [Test]
    public void EveryCountedTotalIsKept()
    {
        ICatalog catalog = game.Services.Catalog;
        string source = string.Join('\n', Directory.EnumerateFiles(Godot.ProjectSettings.GlobalizePath("res://Source"), "*.cs", SearchOption.AllDirectories).Where(file => !file.EndsWith("Catalog.cs", StringComparison.Ordinal) && !file.EndsWith("CatalogDepth.cs", StringComparison.Ordinal)).Select(File.ReadAllText));
        string depth = File.ReadAllText(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://Source"), "Content", "CatalogDepth.cs"));
        IEnumerable<string> totals = catalog.Achievements.Where(goal => depth.Contains($"Goal(\"{goal.Id}\"", StringComparison.Ordinal)).Select(goal => goal.Total).Distinct();

        totals.Count().ShouldBeGreaterThan(30);
        totals.Where(total => !source.Contains($"Count(\"{total}\"", StringComparison.Ordinal) && !source.Contains($"Count($\"{total}", StringComparison.Ordinal)).ShouldBeEmpty();
        catalog.Achievements.Select(goal => goal.Id).ShouldBeUnique();
        catalog.Achievements.Select(goal => goal.Name).ShouldBeUnique();
    }

    /// <summary>A goal that counts the neighbors or homes in the catalog asks for no more than there are.</summary>
    [Test]
    public void BoundedGoalsCanBeMet()
    {
        ICatalog catalog = game.Services.Catalog;
        Dictionary<string, int> room = new() { ["recruited"] = catalog.Recruits.Count, ["upgrades"] = catalog.Upgrades.Count * catalog.Villagers.Count, ["companions"] = catalog.Villagers.Count, ["errands"] = catalog.Errands.Count * 4, ["births"] = 200 };

        foreach (AchievementInfo goal in catalog.Achievements.Where(goal => room.ContainsKey(goal.Total)))
        {
            goal.Goal.ShouldBeLessThanOrEqualTo(room[goal.Total], goal.Id);
        }
    }

    /// <summary>The later goals sit above the ones they extend, and pay more.</summary>
    [Test]
    public void LaterGoalsAskAndPayMore()
    {
        foreach (IGrouping<string, AchievementInfo> group in game.Services.Catalog.Achievements.GroupBy(goal => goal.Total).Where(group => group.Count() > 1))
        {
            List<AchievementInfo> ladder = [.. group.OrderBy(goal => goal.Goal)];

            for (int step = 1; step < ladder.Count; step++)
            {
                if (ladder[step].Goal > ladder[step - 1].Goal)
                {
                    ladder[step].Reward.ShouldBeGreaterThanOrEqualTo(ladder[step - 1].Reward, ladder[step].Id);
                }
            }
        }
    }

    /// <summary>Every honor is earned by a goal that exists, at the top of its skill.</summary>
    [Test]
    public void HonorsNameRealGoals()
    {
        ICatalog catalog = game.Services.Catalog;
        List<PerkInfo> honors = [.. catalog.Perks.Where(perk => perk.Honor is not null)];

        honors.Count.ShouldBeGreaterThanOrEqualTo(6);
        honors.Select(perk => perk.Id).Concat(catalog.Perks.Where(perk => perk.Honor is null).Select(perk => perk.Id)).ShouldBeUnique();
        honors.ShouldAllBe(perk => perk.Level == 10 && catalog.Achievements.Any(goal => goal.Id == perk.Honor));
    }

    /// <summary>An honor needs the skill at ten and the goal reached, is taken beside the pair and only once.</summary>
    [Test]
    public void AnHonorIsTakenBesideThePair()
    {
        player.Practice[SkillKind.Farming] = 3300;
        Choose("marketeer");
        player.Perks.ShouldBeEmpty();

        game.World.Achievements.Add("harvest_vast");
        Choose("marketeer");
        Choose("grower");
        Choose("seedsaver");
        Choose("marketeer");

        player.Perks.ShouldBe(["marketeer", "grower", "seedsaver"], true);

        player.Practice[SkillKind.Mining] = 3300;
        Choose("smelter");
        player.Perks.ShouldNotContain("smelter");
    }

    /// <summary>Honors that favor a kind of goods raise the price of that kind alone, and the audit's bound holds with all of them.</summary>
    [Test]
    public void SalesHonorsRaiseTheirKind()
    {
        player.Perks.Add("marketeer");
        player.Perks.Add("hedgewarden");

        player.Premium(ItemKind.Produce).ShouldBe(10);
        player.Premium(ItemKind.Artisan).ShouldBe(0);
        player.Premium(ItemKind.Forage).ShouldBe(15);
        player.Premium(ItemKind.Fish).ShouldBe(0);
        game.Services.Economy.ValueOf(game.Context, player, "parsnip").ShouldBe(game.World.SaleOf(game.Services.Catalog.Items["parsnip"].Price) * 110 / 100);
    }

    /// <summary>A smelter now and then gets a bar more, and no one else does.</summary>
    [Test]
    public void TheSmelterGetsMoreBars()
    {
        Smelt("smelter", 0).ShouldBe(2);
        Smelt("smelter", 1).ShouldBe(1);
        Smelt(null, 0).ShouldBe(1);
    }

    /// <summary>A cellarman now and then gets one more from a machine, and no one else does.</summary>
    [Test]
    public void TheCellarmanGetsMoreFromMachines()
    {
        Collect("cellarman", 0).ShouldBe(2);
        Collect("cellarman", 1).ShouldBe(1);
        Collect(null, 0).ShouldBe(1);
    }

    /// <summary>A crown breaker takes one more of everything from a champion, and nothing more from the rest.</summary>
    [Test]
    public void TheCrownBreakerTakesMoreFromChampions()
    {
        Slay("crownbreaker", true).ShouldBe(2);
        Slay("crownbreaker", false).ShouldBe(1);
        Slay(null, true).ShouldBe(1);
    }

    /// <summary>A bounty master is paid a fifth more, and the count of bounties is one.</summary>
    [Test]
    public void TheBountyMasterIsPaidMore()
    {
        game.Services.Fleet.NewDay(game.Context);
        BountyInfo bounty = game.World.Posted(game.Services.Catalog)[0];
        game.World.Count(bounty.Total, bounty.Goal);
        player.Perks.Add("wardenpride");
        int money = game.World.Money;

        game.Services.Fleet.Claim(game.Context, player, bounty.Id);

        (game.World.Money - money).ShouldBe(bounty.Gold * 6 / 5);
        game.World.Total("bounties").ShouldBe(1);
    }

    /// <summary>Selling counts the money taken, and the day turning counts the days lived.</summary>
    [Test]
    public void SalesAndDaysAreTallied()
    {
        player.Inventory[20] = new ItemStack { Item = "parsnip", Count = 4 };
        int price = game.Services.Economy.ValueOf(game.Context, player, "parsnip");

        game.Send(player, CommandKind.Sell, number: 20, other: 4);

        game.World.Total("takings").ShouldBe(price * 4);

        int day = game.World.Day;
        game.Sleep();

        game.World.Day.ShouldBe(day + 1);
        game.World.Total("days").ShouldBe(game.World.Day);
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

    private int Smelt(string? perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Arrive("bram");
        rigged.Farm.Objects[rigged.Farm.Index(new Cell((int)rigged.Player.X + 1, (int)rigged.Player.Y + 2))] = new MapObject { Kind = ObjectKind.Placed, Item = "furnace" };
        context.Give(rigged.Player, "copper_ore", 5);
        context.Give(rigged.Player, "coal", 1);

        rigged.Services.Economy.Craft(context, rigged.Player, "copper_bar");

        rigged.World.Total("bars").ShouldBe(rigged.Player.Inventory.CountOf("copper_bar"));
        return rigged.Player.Inventory.CountOf("copper_bar");
    }

    private int Collect(string? perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        MapObject keg = new() { Kind = ObjectKind.Placed, Item = "keg", Making = "ale", Yield = 1 };
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = keg;

        rigged.Services.Actions.Interact(context, rigged.Player, ahead);

        return rigged.Player.Inventory.CountOf("ale");
    }

    private int Slay(string? perk, bool champion)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, 0);
        rigged.Services.Combat.Spawn(context, "spirit", rigged.Farm, ahead);
        rigged.State.Enemies[^1].Health = 1;
        rigged.State.Enemies[^1].Champion = champion;
        rigged.Hold(rigged.Player, "sword");

        rigged.Services.Actions.Use(context, rigged.Player, ahead);

        return rigged.State.Drops.Where(drop => drop.Item == "pumpkin_candy").Sum(drop => drop.Count);
    }
}
