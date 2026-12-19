namespace Markwardt.TownSim;

/// <summary>Tests that the asks, tallies, weekly bounties, notes, pages and relics are many, distinct, sound and possible.</summary>
internal sealed class RequestVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly string dash = "\u2014";

    /// <summary>Every villager asks in five different ways, each naming the count and the item.</summary>
    [Test]
    public void EveryVillagerAsksFiveWays()
    {
        Catalog catalog = new TestGame().Services.Catalog;
        List<string> said = [];

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            for (int level = 1; level <= 5; level++)
            {
                string text = catalog.Play($"{villager.Id}_ask{level}")!.Beats[0].Text;
                text.ShouldContain("{count}", customMessage: villager.Id);
                text.ShouldContain("{item}", customMessage: villager.Id);
                text.ShouldNotContain(dash);
                said.Add(text);
            }
        }

        said.ShouldBeUnique();
    }

    /// <summary>What a villager asks for at each level of knowing them is something that exists and is worth something, at a count that can be carried.</summary>
    [Test]
    public void EveryAskNamesSomethingToBring()
    {
        TestGame game = new();
        Catalog catalog = game.Services.Catalog;

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            for (int level = 0; level < 5; level++)
            {
                Relationship bond = game.Player.Relationship(villager.Id);
                bond.Task = null;
                bond.Level = level;
                bond.Points = catalog.Bonds[level + 1].Regard;
                PersonalTask task = game.Services.Errands.Personal(catalog, game.Player, villager.Id)!;

                catalog.Items[task.Item].Price.ShouldBePositive(villager.Id);
                task.Count.ShouldBeInRange(1, 10);
            }
        }
    }

    /// <summary>The wardens keep a tally for more kinds of monster than the first few dozen, each for one that can be defeated anywhere but the arena.</summary>
    [Test]
    public void TheWardensTallyManyMonsters()
    {
        Catalog catalog = new TestGame().Services.Catalog;
        string[] arena = ["pit_hound", "gladiator", "pit_brute"];

        catalog.Hunts.Count.ShouldBeGreaterThanOrEqualTo(46);
        catalog.Hunts.Select(hunt => hunt.Enemy).ShouldBeUnique();
        catalog.Hunts.Select(hunt => hunt.Enemy).Intersect(arena).ShouldBeEmpty();
        catalog.Hunts.ShouldAllBe(hunt => catalog.Enemies.ContainsKey(hunt.Enemy) && catalog.Items.ContainsKey(hunt.Gift) && hunt.Goal >= 6);

        foreach (string enemy in (string[])["sporeling", "spider", "mimic", "bog_croc", "rime_wraith"])
        {
            catalog.Hunts.Select(hunt => hunt.Enemy).ShouldContain(enemy);
        }
    }

    /// <summary>The bounty pool is large and every deed counts a total that something in the game raises.</summary>
    [Test]
    public void EveryBountyCountsSomethingReal()
    {
        TestGame game = new();
        Catalog catalog = game.Services.Catalog;
        string source = string.Concat(Directory.EnumerateFiles(Godot.ProjectSettings.GlobalizePath("res://Source"), "*.cs", SearchOption.AllDirectories).Select(File.ReadAllText));

        catalog.Bounties.Count.ShouldBeGreaterThanOrEqualTo(60);
        catalog.Bounties.Select(bounty => bounty.Id).ShouldBeUnique();
        catalog.Bounties.Select(bounty => bounty.Deed).ShouldBeUnique();

        foreach (BountyInfo bounty in catalog.Bounties)
        {
            bounty.Deed.ShouldNotContain(dash);

            if (bounty.Total.StartsWith("slain_", StringComparison.Ordinal))
            {
                catalog.Enemies.ShouldContainKey(bounty.Total["slain_".Length..], bounty.Id);
            }
            else if (bounty.Total.StartsWith("caught_", StringComparison.Ordinal))
            {
                catalog.Fish.Select(fish => fish.Id).ShouldContain(bounty.Total["caught_".Length..], bounty.Id);
            }
            else
            {
                source.ShouldContain($"Count(\"{bounty.Total}\"", customMessage: bounty.Id);
            }
        }

        foreach (int week in (int[])[0, 1, 2, 9, 40])
        {
            game.World.Day = 1 + (week * 7);
            game.World.Posted(catalog).Select(bounty => bounty.Id).ShouldBeUnique();
            game.World.Posted(catalog).Count.ShouldBe(3);
        }
    }

    /// <summary>Notes in bottles and pages of the founders' journal are many and different, and each ends where it did.</summary>
    [Test]
    public void TheReadingIsDifferentEveryTime()
    {
        Catalog catalog = new TestGame().Services.Catalog;

        catalog.Bottles.Count.ShouldBeGreaterThanOrEqualTo(54);
        catalog.Bottles.Select(note => note.Text).ShouldBeUnique();
        catalog.Bottles.ShouldAllBe(note => note.Text.Length > 20 && !note.Text.Contains(dash) && (note.Gift == null || catalog.Items.ContainsKey(note.Gift)));
        catalog.Bottles[^1].Text.ShouldStartWith("If you have read all of ours");

        catalog.Pages.Count.ShouldBeGreaterThanOrEqualTo(20);
        catalog.Pages.ShouldBeUnique();
        catalog.Pages.ShouldAllBe(page => page.Length > 40 && !page.Contains(dash));
        catalog.Pages[0].ShouldStartWith("Day the first");
        catalog.Pages[^1].ShouldStartWith("I am the last");
    }

    /// <summary>Every relic is an artifact for the collection and for digging, every curio is kept out of the digs, and all are named once.</summary>
    [Test]
    public void RelicsAndCuriosJoinTheCollection()
    {
        Catalog catalog = new TestGame().Services.Catalog;
        string[] relics = ["flint_arrowhead", "bone_comb", "pewter_cup", "bronze_mirror", "stone_spindle", "mosaic_tile", "clay_lamp", "signet_seal", "ink_pot", "amber_fly", "loom_weight", "bronze_bell", "game_piece", "votive_hare"];
        string[] curios = ["aether_prism", "brass_butterfly", "memory_spool", "orrery_cog", "lamp_lens", "chime_bar"];

        foreach (string id in relics.Concat(curios))
        {
            catalog.Items[id].Kind.ShouldBe(ItemKind.Artifact, id);
            catalog.Items[id].Price.ShouldBePositive(id);
            catalog.Collectibles.ShouldContain(id);
        }


        foreach (string id in curios)
        {
            catalog.Curios.ShouldContain(id);
        }

        foreach (string id in relics)
        {
            catalog.Curios.ShouldNotContain(id);
        }

        catalog.Curios.ShouldBeUnique();
        catalog.Items.Values.Where(item => item.Kind == ItemKind.Artifact).Select(item => item.Name).ShouldBeUnique();
    }
}
