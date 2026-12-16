namespace Markwardt.TownSim;

/// <summary>Tests of wearing rings and what each does.</summary>
internal sealed class RingTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A ring is worn from the pack, swapped for another and taken off again.</summary>
    [Test]
    public void ARingIsWornSwappedAndTakenOff()
    {
        player.Inventory[15] = new ItemStack { Item = "ruby_ring", Count = 1 };
        player.Inventory[16] = new ItemStack { Item = "topaz_ring", Count = 1 };

        Equip(15);
        player.Ring.ShouldBe("ruby_ring");
        player.Inventory[15].ShouldBeNull();

        Equip(16);
        player.Ring.ShouldBe("topaz_ring");
        player.Inventory[16]!.Item.ShouldBe("ruby_ring");

        Equip(-1);
        player.Ring.ShouldBeNull();
        player.Inventory.CountOf("topaz_ring").ShouldBe(1);

        Equip(-1);
        player.Inventory.CountOf("topaz_ring").ShouldBe(1);
    }

    /// <summary>Only rings are worn, and slots outside the pack are ignored.</summary>
    [Test]
    public void OnlyRingsAreWorn()
    {
        player.Inventory[15] = new ItemStack { Item = "wood", Count = 5 };

        Equip(15);
        Equip(30);
        Equip(99);
        Equip(-2);

        player.Ring.ShouldBeNull();
        player.Inventory[15]!.Count.ShouldBe(5);
    }

    /// <summary>With a full pack a worn ring stays on, and a single ring can still be swapped.</summary>
    [Test]
    public void AFullPackKeepsTheRingOn()
    {
        player.Ring = "ruby_ring";
        Fill();

        Equip(-1);

        player.Ring.ShouldBe("ruby_ring");
        game.Messages.ShouldContain("Your pack is full.");

        player.Inventory[15] = new ItemStack { Item = "topaz_ring", Count = 1 };
        Equip(15);
        player.Ring.ShouldBe("topaz_ring");
        player.Inventory[15]!.Item.ShouldBe("ruby_ring");
    }

    /// <summary>Wearing one of a stack needs room for the ring taken off.</summary>
    [Test]
    public void AStackOfRingsNeedsRoomForTheOldOne()
    {
        player.Ring = "ruby_ring";
        Fill();
        player.Inventory[15] = new ItemStack { Item = "topaz_ring", Count = 2 };

        Equip(15);

        player.Ring.ShouldBe("ruby_ring");
        player.Inventory[15]!.Count.ShouldBe(2);
        game.Messages.ShouldContain("Your pack is full.");

        player.Inventory[16] = null;
        Equip(15);
        player.Ring.ShouldBe("topaz_ring");
        player.Inventory[15]!.Count.ShouldBe(1);
        player.Inventory[16]!.Item.ShouldBe("ruby_ring");
    }

    /// <summary>The ruby ring makes the sword hit five harder.</summary>
    [Test]
    public void ARubyHitsHarder()
    {
        int bare = Strike(null);
        int worn = Strike("ruby_ring");

        worn.ShouldBe(bare + 5);
    }

    /// <summary>The topaz ring takes three tenths off what monsters do.</summary>
    [Test]
    public void ATopazSoftensBlows()
    {
        game.Services.Combat.Blast(game.Context, null, game.Farm.Id, player.X, player.Y, 3);
        player.Health.ShouldBe(80);

        player.Health = 100;
        player.Invulnerable = 0;
        player.Ring = "topaz_ring";
        game.Services.Combat.Blast(game.Context, null, game.Farm.Id, player.X, player.Y, 3);
        player.Health.ShouldBe(86);
    }

    /// <summary>The emerald ring walks a little faster.</summary>
    [Test]
    public void AnEmeraldWalksFaster()
    {
        player.Speed(600).ShouldBe(5);
        player.Ring = "emerald_ring";
        player.Speed(600).ShouldBe(5.8f, 0.001f);

        float start = player.X;
        game.Walk(player, 1, 0);
        game.Run(0.5f);
        (player.X - start).ShouldBe(2.9f, 0.05f);
    }

    /// <summary>The amethyst ring draws things in from twice as far.</summary>
    [Test]
    public void AnAmethystReachesFurther()
    {
        game.Context.Drop("wood", 1, game.Farm.Id, player.X + 4, player.Y);
        DropState drop = game.State.Drops[^1];

        game.Run(0.2f);
        drop.X.ShouldBe(player.X + 4);

        player.Ring = "amethyst_ring";
        game.Run(0.2f);
        drop.X.ShouldBeLessThan(player.X + 3);
        game.Run(1);
        player.Inventory.CountOf("wood").ShouldBe(1);
    }

    /// <summary>The diamond ring brings luck even to a beginner.</summary>
    [Test]
    public void ADiamondBringsLuck()
    {
        Count().ShouldBe(0);
        player.Ring = "diamond_ring";
        Count().ShouldBeInRange(40, 180);
    }

    private int Count()
        => Enumerable.Range(0, 1000).Count(_ => game.Services.Skills.Lucky(game.Context, player, SkillKind.Farming, 3));

    private void Equip(int slot)
        => game.Send(player, CommandKind.Equip, number: slot);

    private void Fill()
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "axe", Count = 1 };
        }
    }

    private int Strike(string? ring)
    {
        player.Ring = ring;
        game.State.Enemies.Clear();
        EnemyState enemy = new() { Id = 500, Kind = "golem", Map = game.Farm.Id, X = player.X + 0.8f, Y = player.Y, Health = 360 };
        game.State.Enemies.Add(enemy);
        game.Hold(player, "sword");
        game.Use(player, new Cell((int)player.X + 1, (int)player.Y));
        return 360 - enemy.Health;
    }
}
