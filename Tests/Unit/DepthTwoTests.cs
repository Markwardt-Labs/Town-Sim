namespace Markwardt.TownSim;

/// <summary>Tests of the goals and honors for the great beasts, neighbors, songs, crops, dishes and gatherings.</summary>
internal sealed class DepthTwoTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell ahead = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;
    private List<AchievementInfo> goals = null!;
    private List<PerkInfo> honors = null!;

    /// <summary>Stands a player in a clear field and picks out the goals and honors of this file.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);
        game.Context.Events.Clear();
        string depth = File.ReadAllText(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://Source"), "Content", "CatalogDepth2.cs"));
        goals = [.. game.Services.Catalog.Achievements.Where(goal => depth.Contains($"Goal(\"{goal.Id}\"", StringComparison.Ordinal))];
        honors = [.. game.Services.Catalog.Perks.Where(perk => depth.Contains($"Id = \"{perk.Id}\"", StringComparison.Ordinal))];
    }

    /// <summary>The goals and honors are all there, none of them named twice, and every honor is earned by a goal of this file.</summary>
    [Test]
    public void GoalsAndHonorsAreDistinct()
    {
        ICatalog catalog = game.Services.Catalog;

        goals.Count.ShouldBeInRange(24, 28);
        honors.Count.ShouldBeInRange(4, 6);
        catalog.Achievements.Select(goal => goal.Id).ShouldBeUnique();
        catalog.Achievements.Select(goal => goal.Name).ShouldBeUnique();
        catalog.Perks.Select(perk => perk.Id).ShouldBeUnique();
        honors.Select(perk => perk.Skill).Distinct().Count().ShouldBeGreaterThan(3);
        honors.ShouldAllBe(perk => perk.Level == 10 && goals.Any(goal => goal.Id == perk.Honor));
        goals.ShouldAllBe(goal => goal.Reward >= 1500 && goal.Reward <= 8000);
    }

    /// <summary>Every total counted is one the simulation really keeps, and every honor has its effect in the rules.</summary>
    [Test]
    public void CountersAreKeptAndHonorsApply()
    {
        string source = string.Join('\n', Directory.EnumerateFiles(Godot.ProjectSettings.GlobalizePath("res://Source"), "*.cs", SearchOption.AllDirectories).Where(file => !Path.GetFileName(file).StartsWith("Catalog", StringComparison.Ordinal)).Select(File.ReadAllText));
        ICatalog catalog = game.Services.Catalog;

        foreach (string total in goals.Select(goal => goal.Total).Distinct())
        {
            if (total.StartsWith("slain_", StringComparison.Ordinal))
            {
                catalog.Bosses.Any(boss => boss.Kind == total[6..]).ShouldBeTrue(total);
                continue;
            }

            source.ShouldContain($"Count(\"{total}\"", customMessage: total);
        }

        foreach (PerkInfo honor in honors)
        {
            source.ShouldContain($"Contains(\"{honor.Id}\")", customMessage: honor.Id);
        }
    }

    /// <summary>No goal asks for more than the catalog holds, and the whole-set goals ask for exactly that.</summary>
    [Test]
    public void TargetsCanBeReached()
    {
        ICatalog catalog = game.Services.Catalog;
        int taught = catalog.Recipes.Where(recipe => recipe.Teacher is not null).GroupBy(recipe => recipe.Teacher!).Sum(teacher => 1 + teacher.Select(recipe => recipe.Home).Distinct().Count());
        Dictionary<string, int> room = new()
        {
            ["bosses_all"] = catalog.Bosses.Count,
            ["songs_all"] = catalog.Songs.Count,
            ["gatherings_all"] = catalog.Gatherings.Count,
            ["neighbors_all"] = catalog.Villagers.Count,
            ["valley_folk"] = catalog.Villagers.Count(villager => villager.Island is null),
            ["armors"] = catalog.Items.Values.Count(item => item.Kind == ItemKind.Armor),
            ["crops_many"] = catalog.Crops.Values.Count(crop => !crop.IsHybrid),
            ["beasts_many"] = catalog.Enemies.Count - catalog.Bosses.Count,
            ["dishes_vast"] = catalog.Recipes.Where(recipe => catalog.Items[recipe.Output].Kind == ItemKind.Food).Select(recipe => recipe.Output).Distinct().Count(),
            ["fish_many"] = catalog.Fish.Count - 1,
            ["lessons_vast"] = taught,
            ["books_ten"] = catalog.Books.Count,
            ["songs_half"] = catalog.Songs.Count,
        };

        foreach (AchievementInfo goal in goals.Where(goal => room.ContainsKey(goal.Id)))
        {
            goal.Goal.ShouldBeLessThanOrEqualTo(room[goal.Id], goal.Id);
        }

        foreach (string whole in new[] { "bosses_all", "songs_all", "gatherings_all", "neighbors_all", "valley_folk", "armors" })
        {
            goals.Single(goal => goal.Id == whole).Goal.ShouldBe(room[whole], whole);
        }

        catalog.Songs.Select(song => song.Teacher).Distinct().ShouldAllBe(teacher => catalog.Villagers.Any(villager => villager.Id == teacher));
    }

    /// <summary>The later goals of a chain ask more of the same count and pay at least as much, the old boss goal included.</summary>
    [Test]
    public void ChainsPayMoreAsTheyAskMore()
    {
        foreach (IGrouping<string, AchievementInfo> group in game.Services.Catalog.Achievements.GroupBy(goal => goal.Total).Where(group => group.Any(goal => goals.Contains(goal))))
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

    /// <summary>An honor of this file is offered once its goal is reached, beside the pair, and only then.</summary>
    [Test]
    public void AnHonorNeedsItsGoal()
    {
        player.Practice[SkillKind.Combat] = 3300;
        game.Send(player, CommandKind.ChoosePerk, text: "ironclad");
        player.Perks.ShouldBeEmpty();

        game.World.Achievements.Add("armors");
        game.Send(player, CommandKind.ChoosePerk, text: "ironclad");
        game.Send(player, CommandKind.ChoosePerk, text: "fighter");
        game.Send(player, CommandKind.ChoosePerk, text: "guardian");

        player.Perks.ShouldContain("ironclad");
    }

    /// <summary>Felling a great beast counts the beast, its kind and the beasts together, and a kind is counted once.</summary>
    [Test]
    public void ABeastFelledIsTallied()
    {
        Fell("hoarfang");
        Fell("hoarfang");

        game.World.Total("slain_hoarfang").ShouldBe(2);
        game.World.Total("beast_kinds").ShouldBe(1);
        game.World.Total("bosses").ShouldBe(1);

        Fell("slime");

        game.World.Total("beast_kinds").ShouldBe(2);
        game.World.Total("bosses").ShouldBe(1);
    }

    /// <summary>A kindness, a harvest, a suit of armor and a neighbor moving in each count what they should.</summary>
    [Test]
    public void DeedsAreTallied()
    {
        player.Relationship("rowan").Points = 1500;
        player.Relationship("rowan").Level = 3;
        player.Conversation = new Conversation { Villager = "rowan", Line = "Hello.", Ticket = 1 };
        game.Send(player, CommandKind.Kindness, text: "rowan");

        game.World.Total("kindnesses").ShouldBe(1);
        player.Conversation = null;

        Cell plot = ahead;
        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState { Crop = "tomato", Days = 100 };
        game.Send(player, CommandKind.Interact, plot);

        game.World.Total("crop_kinds").ShouldBe(1);
        game.World.Total("harvested_tomato").ShouldBe(1);

        player.Inventory[20] = new ItemStack { Item = "frost_mail", Count = 1 };
        game.Send(player, CommandKind.Equip, number: 20);
        player.Inventory[20] = new ItemStack { Item = "frost_mail", Count = 1 };
        game.Send(player, CommandKind.Equip, number: 20);

        player.Armor.ShouldBe("frost_mail");
        game.World.Total("armors").ShouldBe(1);

        game.Services.Settlement.Welcome(game.Context, "rowan").ShouldBeTrue();
        game.Services.Settlement.Welcome(game.Context, "mags").ShouldBeTrue();

        game.World.Total("neighbors").ShouldBe(2);
        game.World.Total("valley_folk").ShouldBe(1);
        game.World.Total("islanders").ShouldBe(1);
    }

    /// <summary>Armor turns aside a tenth more for an ironclad wearer, and a bare one has nothing to turn aside with.</summary>
    [Test]
    public void IroncladStrengthensArmor()
    {
        PlayerState plain = new() { Armor = "frost_mail" };
        PlayerState clad = new() { Armor = "frost_mail", Perks = ["ironclad"] };
        PlayerState bare = new() { Perks = ["ironclad"] };

        plain.Guard.ShouldBe(30);
        clad.Guard.ShouldBe(40);
        bare.Guard.ShouldBe(0);
    }

    /// <summary>A neighbor is warmed a fifth more by a present from a dear neighbor.</summary>
    [Test]
    public void DearNeighborWarmsPresents()
    {
        Warmth(false).ShouldBe(80);
        Warmth(true).ShouldBe(96);
    }

    /// <summary>A hoard keeper now and then gets a further ore from a vein, and a big pot a serving more from a batch.</summary>
    [Test]
    public void ExtraOreAndExtraServings()
    {
        Ore("hoardkeeper", 0).ShouldBe(Ore(null, 0) + 1);
        Ore("hoardkeeper", 1).ShouldBe(Ore(null, 1));
        Servings("bigpot", 0).ShouldBe(Servings(null, 0) + 1);
        Servings("bigpot", 1).ShouldBe(Servings(null, 1));
    }

    private int Warmth(bool dear)
    {
        TestGame gifted = new();

        if (dear)
        {
            gifted.Player.Perks.Add("dearneighbor");
        }

        Cell rowan = gifted.Meet(gifted.Player, "rowan");
        gifted.Player.Relationship("rowan").TalkedToday = true;
        gifted.Hold(gifted.Player, "pumpkin_pie");
        gifted.Send(gifted.Player, CommandKind.Interact, rowan);
        return gifted.Player.Relationship("rowan").Points;
    }

    private void Fell(string kind)
    {
        game.Services.Combat.Spawn(game.Context, kind, game.Farm, ahead);
        game.State.Enemies[^1].Health = 1;
        player.Facing = Direction.Right;
        game.Services.Combat.Strike(game.Context, player, 50).ShouldBeTrue();
    }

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

    private int Ore(string? perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Services.Quarry.Break(context, rigged.Player, rigged.Farm, ahead, new MapObject { Kind = ObjectKind.Ore, Item = "ore_copper" });

        return rigged.State.Drops.Where(drop => drop.Item == "copper_ore").Sum(drop => drop.Count);
    }

    private int Servings(string? perk, int roll)
    {
        (TestGame rigged, SimContext context) = Rigged(perk, roll);
        rigged.Arrive("marigold");
        rigged.Farm.Objects[rigged.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
        context.Give(rigged.Player, "wheat", 20);

        rigged.Services.Economy.Craft(context, rigged.Player, "bread");

        return rigged.Player.Inventory.CountOf("bread");
    }
}
