namespace Markwardt.TownSim;

/// <summary>Tests of wearing boots and what each pair does.</summary>
internal sealed class BootTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player on a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 6);
        game.Stand(player, spot);
    }

    /// <summary>Boots are worn from the pack, swapped for another pair and taken off with their own number.</summary>
    [Test]
    public void BootsAreWornSwappedAndTakenOff()
    {
        player.Inventory[15] = new ItemStack { Item = "leather_boots", Count = 1 };
        player.Inventory[16] = new ItemStack { Item = "ember_boots", Count = 1 };
        player.Ring = "ruby_ring";
        player.Hat = "crown";
        player.Tackle = "spinner";

        Equip(15);
        player.Boots.ShouldBe("leather_boots");
        player.Inventory[15].ShouldBeNull();

        Equip(16);
        player.Boots.ShouldBe("ember_boots");
        player.Inventory[16]!.Item.ShouldBe("leather_boots");

        Equip(-4);
        player.Boots.ShouldBeNull();
        player.Inventory.CountOf("ember_boots").ShouldBe(1);
        player.Ring.ShouldBe("ruby_ring");
        player.Hat.ShouldBe("crown");
        player.Tackle.ShouldBe("spinner");

        Equip(-4);
        Equip(-5);
        player.Inventory.CountOf("ember_boots").ShouldBe(1);
    }

    /// <summary>With a full pack the boots stay on.</summary>
    [Test]
    public void AFullPackKeepsTheBootsOn()
    {
        player.Boots = "leather_boots";

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "axe", Count = 1 };
        }

        Equip(-4);

        player.Boots.ShouldBe("leather_boots");
        game.Messages.ShouldContain("Your pack is full.");
    }

    /// <summary>Each pair takes its share off a bomb.</summary>
    [Test]
    public void BootsSoftenBombs()
    {
        Blasted(null, null).ShouldBe(20);
        Blasted("leather_boots", null).ShouldBe(17);
        Blasted("springheel_boots", null).ShouldBe(18);
        Blasted("ember_boots", null).ShouldBe(15);
        Blasted("wyrmscale_boots", null).ShouldBe(13);
    }

    /// <summary>The topaz ring and boots take their shares one after the other.</summary>
    [Test]
    public void BootsStackWithTheTopaz()
    {
        Blasted(null, "topaz_ring").ShouldBe(14);
        Blasted("ember_boots", "topaz_ring").ShouldBe(10);
        Blasted("wyrmscale_boots", "topaz_ring").ShouldBe(9);
    }

    /// <summary>A monster's blow is softened the same way.</summary>
    [Test]
    public void BootsSoftenMonsters()
    {
        int bare = Struck(null);

        bare.ShouldBe(game.Services.Catalog.Enemies["golem"].Damage);
        Struck("wyrmscale_boots").ShouldBe(bare * 65 / 100);
    }

    /// <summary>Two of the pairs walk faster, on top of the emerald ring.</summary>
    [Test]
    public void TwoPairsWalkFaster()
    {
        player.Boots = "leather_boots";
        player.Speed(600).ShouldBe(5);
        player.Boots = "ember_boots";
        player.Speed(600).ShouldBe(5);
        player.Boots = "springheel_boots";
        player.Speed(600).ShouldBe(5.7f, 0.001f);
        player.Boots = "wyrmscale_boots";
        player.Speed(600).ShouldBe(5.5f, 0.001f);
        player.Ring = "emerald_ring";
        player.Speed(600).ShouldBe(6.3f, 0.001f);
    }

    /// <summary>What is worn is saved, and its guard is worked out again rather than stored.</summary>
    [Test]
    public void BootsAreSaved()
    {
        player.Boots = "wyrmscale_boots";

        string written = game.Services.Json.Write(game.State);
        GameState read = game.Services.Json.Read<GameState>(written);

        read.Players[player.Id].Boots.ShouldBe("wyrmscale_boots");
        read.Players[player.Id].Guard.ShouldBe(35);
        written.ShouldNotContain("\"Guard\"");
    }

    /// <summary>Every pair can be made once its teacher has come.</summary>
    [Test]
    public void EveryPairHasARecipe()
    {
        IEnumerable<ItemInfo> boots = game.Services.Catalog.Items.Values.Where(item => item.Kind == ItemKind.Boots);

        boots.Count().ShouldBeGreaterThanOrEqualTo(12);
        boots.Select(item => item.Id).Except(game.Services.Catalog.Recipes.Select(recipe => recipe.Output)).ShouldBeEmpty();
    }

    private void Equip(int slot)
        => game.Send(player, CommandKind.Equip, number: slot);

    private int Blasted(string? boots, string? ring)
    {
        Dress(boots, ring);
        game.Services.Combat.Blast(game.Context, null, game.Farm.Id, player.X, player.Y, 3);
        return 100 - player.Health;
    }

    private int Struck(string? boots)
    {
        Dress(boots, null);
        // Still resting from a slam, so that what lands is its ordinary blow.
        game.State.Enemies.Add(new EnemyState { Id = 500, Kind = "golem", Map = game.Farm.Id, X = player.X + 0.3f, Y = player.Y, Health = 360, Rest = 5 });
        game.Services.Combat.Update(game.Context, 0.05f);
        game.State.Enemies.Clear();
        return 100 - player.Health;
    }

    private void Dress(string? boots, string? ring)
    {
        player.Boots = boots;
        player.Ring = ring;
        player.Health = 100;
        player.Invulnerable = 0;
    }
}
