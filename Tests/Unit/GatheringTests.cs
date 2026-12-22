namespace Markwardt.TownSim;

/// <summary>Tests of chopping, mining, foraging and placing through player commands.</summary>
internal sealed class GatheringTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear tile.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A tree falls into wood and a stump, and the stump gives a little more.</summary>
    [Test]
    public void TreesAreFelledAndTheirWoodPickedUp()
    {
        Put(ObjectKind.Tree, "tree_oak", 6);
        game.Hold(player, "axe");

        Swing(5);
        game.Farm.ObjectAt(spot)!.Kind.ShouldBe(ObjectKind.Tree);
        Swing(1);
        game.Farm.ObjectAt(spot)!.Kind.ShouldBe(ObjectKind.Stump);
        Swing(3);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.Run(2);
        player.Inventory.CountOf("wood").ShouldBeInRange(11, 15);
        game.World.Total("wood").ShouldBe(player.Inventory.CountOf("wood"));
        player.Fullness.ShouldBe(player.MaxFullness - 54);
    }

    /// <summary>An iron axe fells much faster for less effort.</summary>
    [Test]
    public void BetterToolsHitHarder()
    {
        Put(ObjectKind.Tree, "tree_oak", 6);
        game.Hold(player, "axe_2");

        Swing(2);

        game.Farm.ObjectAt(spot)!.Kind.ShouldBe(ObjectKind.Stump);
        player.Fullness.ShouldBe(player.MaxFullness - 4);
    }

    /// <summary>Bushes give fiber and berries, saplings nothing, and weeds fall to any tool.</summary>
    [Test]
    public void SmallPlantsAreCleared()
    {
        Put(ObjectKind.Bush, "bush", 1);
        game.Hold(player, "axe");
        Swing(1);
        player.Inventory.CountOf("fiber").ShouldBe(3);
        player.Inventory.CountOf("blackberry").ShouldBe(2);
        Put(ObjectKind.Sapling, "sapling", 1);
        Swing(1);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.State.Drops.ShouldBeEmpty();
        player.Inventory.CountOf("fiber").ShouldBe(3);

        Put(ObjectKind.Weed, "weed", 1);
        game.Hold(player, "hoe");
        Swing(1);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("fiber").ShouldBe(4);
    }

    /// <summary>A bush is two tiles wide: its right half blocks, and picking or chopping there works on the whole of it.</summary>
    [Test]
    public void ABushStandsOnTwoTiles()
    {
        Cell east = spot with { X = spot.X + 1 };
        Put(ObjectKind.Bush, "bush", 1);
        game.Stand(player, spot with { X = spot.X + 2 });

        game.Farm.ObjectAt(east).ShouldBeSameAs(game.Farm.ObjectAt(spot));
        game.Farm.Anchor(east).ShouldBe(spot);
        game.Farm.IsBlocked(east).ShouldBeTrue();

        game.Send(player, CommandKind.Interact, east);
        player.Inventory.CountOf("blackberry").ShouldBeGreaterThan(0);
        game.Farm.ObjectAt(spot)!.Yield.ShouldBe(game.World.Day);

        game.Hold(player, "axe");
        game.Use(player, east);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.Farm.ObjectAt(east).ShouldBeNull();
        game.Run(2);
        player.Inventory.CountOf("fiber").ShouldBe(3);
    }

    /// <summary>A tea bush takes two open tiles to plant, and then stands on both.</summary>
    [Test]
    public void ATeaBushNeedsTwoTiles()
    {
        Cell east = spot with { X = spot.X + 1 };
        game.Hold(player, "tea_sapling");
        game.Farm.Objects[game.Farm.Index(east)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };

        game.Use(player, spot);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.Messages.ShouldContain("A tea bush needs two open tiles.");

        game.Farm.Objects.Remove(game.Farm.Index(east));
        game.Use(player, spot);

        game.Farm.ObjectAt(spot)!.Item.ShouldBe("tea");
        game.Farm.ObjectAt(east).ShouldBeSameAs(game.Farm.ObjectAt(spot));
        player.Inventory.CountOf("tea_sapling").ShouldBe(0);
    }

    /// <summary>Rocks give stone, ore rocks their ore as well, and an axe does nothing to them.</summary>
    [Test]
    public void RocksAreMined()
    {
        Put(ObjectKind.Rock, "rock", 2);
        game.Hold(player, "axe");
        Swing(3);
        game.Farm.ObjectAt(spot)!.Health.ShouldBe(2);

        game.Hold(player, "pickaxe");
        Swing(2);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.World.Total("stone").ShouldBeInRange(1, 3);

        Put(ObjectKind.Ore, "ore_copper", 1);
        Swing(1);
        game.Run(2);
        player.Inventory.CountOf("copper_ore").ShouldBeInRange(2, 4);

        Put(ObjectKind.Ore, "ore_crystal", 1);
        Swing(1);
        game.Run(2);
        player.Inventory.CountOf("crystal").ShouldBe(1);
    }

    /// <summary>Breaking the last rock of a mine floor shows the ladder down.</summary>
    [Test]
    public void TheLastRockOfAFloorShowsTheLadder()
    {
        MapState mine = game.Services.Actions.Map(game.Context, "mine1");
        Cell rock = new(15, 18);
        mine.Objects.Clear();
        game.State.Enemies.Clear();
        mine.Objects[mine.Index(rock)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
        game.Stand(player, new Cell(15, 19), "mine1");
        game.Hold(player, "pickaxe");

        game.Use(player, rock);

        mine.ObjectAt(rock)!.Kind.ShouldBe(ObjectKind.LadderDown);
        game.Stand(player, new Cell(15, 19), "mine1");
        game.Send(player, CommandKind.Interact, rock);
        player.Map.ShouldBe("mine2");
        game.World.Total("depth").ShouldBe(2);
    }

    /// <summary>Forage is picked by hand and counted, doubled now and then once the herbalist lives here.</summary>
    [Test]
    public void ForageIsPickedUp()
    {
        Put(ObjectKind.Forage, "daffodil", 1);
        game.Send(player, CommandKind.Interact, spot);
        player.Inventory.CountOf("daffodil").ShouldBe(1);
        game.World.Total("forage").ShouldBe(1);

        game.Arrive("elowen");
        game.State.Villagers["elowen"].Map = "overworld";

        for (int pick = 0; pick < 30; pick++)
        {
            Put(ObjectKind.Forage, "daffodil", 1);
            game.Send(player, CommandKind.Interact, spot);
        }

        player.Inventory.CountOf("daffodil").ShouldBeGreaterThan(31);
    }

    /// <summary>What a player places can be taken back, but a chest only when empty.</summary>
    [Test]
    public void PlacedThingsCanBeReclaimed()
    {
        game.Hold(player, "chest");
        game.Use(player, spot);
        game.Farm.ObjectAt(spot)!.Item.ShouldBe("chest");
        player.Held.ShouldBeNull();

        game.Send(player, CommandKind.Interact, spot);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenChest && happened.Player == player.Id);
        player.Inventory[11] = new ItemStack { Item = "wood", Count = 3 };
        game.Send(player, CommandKind.ChestPut, spot, 11);
        game.Farm.ObjectAt(spot)!.Contents!.CountOf("wood").ShouldBe(3);
        player.Inventory.CountOf("wood").ShouldBe(0);

        game.Hold(player, "axe");
        Swing(1);
        game.Farm.ObjectAt(spot).ShouldNotBeNull();
        game.Messages.ShouldContain("Empty the chest first.");

        game.Send(player, CommandKind.ChestTake, spot, 0);
        player.Inventory.CountOf("wood").ShouldBe(3);
        Swing(1);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.Run(1);
        player.Inventory.CountOf("chest").ShouldBe(1);
    }

    /// <summary>A chest can only be used from beside it and within its slots.</summary>
    [Test]
    public void ChestsCannotBeReachedFromAfar()
    {
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "wood", Count = 1 }] };

        game.Send(player, CommandKind.ChestTake, spot, -1);
        game.Send(player, CommandKind.ChestTake, spot, 99);
        game.Stand(player, new Cell(spot.X - 8, spot.Y));
        game.Send(player, CommandKind.ChestTake, spot, 0);

        player.Inventory.CountOf("wood").ShouldBe(0);
    }

    /// <summary>Nothing is placed on what is taken, in the mine or out of reach.</summary>
    [Test]
    public void PlacingNeedsFreeGroundWithinReach()
    {
        Put(ObjectKind.Rock, "rock", 2);
        game.Hold(player, "fence");
        game.Use(player, spot);
        game.Farm.ObjectAt(spot)!.Item.ShouldBe("rock");

        game.Use(player, new Cell(spot.X + 6, spot.Y));
        player.Held.ShouldBe("fence");

        game.Services.Actions.Map(game.Context, "mine1");
        game.Stand(player, new Cell(15, 19), "mine1");
        game.State.Maps["mine1"].Objects.Clear();
        game.Use(player, new Cell(15, 18));
        player.Held.ShouldBe("fence");
    }

    /// <summary>A treasure chest pays out once.</summary>
    [Test]
    public void TreasureOpensOnce()
    {
        Put(ObjectKind.Treasure, "chest", 1);
        int money = game.World.Money;

        game.Send(player, CommandKind.Interact, spot);
        game.Send(player, CommandKind.Interact, spot);

        game.World.Money.ShouldBeInRange(money + 100, money + 399);
        game.Farm.ObjectAt(spot).ShouldBeNull();
    }

    private void Put(ObjectKind kind, string item, int health)
        => game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = kind, Item = item, Health = health };

    private void Swing(int times)
    {
        for (int swing = 0; swing < times; swing++)
        {
            game.Use(player, spot);
        }
    }
}
