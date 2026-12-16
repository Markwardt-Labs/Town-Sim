namespace Markwardt.TownSim;

/// <summary>Tests of the aquarium and the terrarium, which keep what was caught.</summary>
internal sealed class TankTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>Fish go into an aquarium one at a time up to three, and come out again last first.</summary>
    [Test]
    public void AnAquariumKeepsThreeFish()
    {
        MapObject tank = Set("aquarium");

        game.Hold(player, "carp", 2);
        Touch();
        Touch();
        game.Hold(player, "salmon", 2);
        Touch();
        Touch();

        Kept(tank).ShouldBe(["carp", "carp", "salmon"]);
        player.Inventory.CountOf("salmon").ShouldBe(1);
        game.Messages.ShouldContain("There is no room for another.");

        // Emptying the hand throws away the spare, so what comes back is the only one.
        game.Hold(player, null);
        Touch();

        Kept(tank).ShouldBe(["carp", "carp"]);
        player.Inventory.CountOf("salmon").ShouldBe(1);
    }

    /// <summary>Each tank only houses its own sort of creature, and says so when empty.</summary>
    [Test]
    public void EachTankHousesItsOwn()
    {
        MapObject glass = Set("terrarium");

        game.Hold(player, "carp");
        Touch();

        Kept(glass).ShouldBeEmpty();
        player.Inventory.CountOf("carp").ShouldBe(1);
        game.Messages.ShouldContain("Hold an insect to let it live here.");

        game.Hold(player, "monarch");
        Touch();

        Kept(glass).ShouldBe(["monarch"]);
        player.Inventory.CountOf("monarch").ShouldBe(0);
        game.Services.Displays.Houses(game.Services.Catalog, "aquarium", "old_boot").ShouldBeFalse();
        game.Services.Displays.Houses(game.Services.Catalog, "aquarium", "monarch").ShouldBeFalse();
    }

    /// <summary>A tank with something living in it is not taken up, and an empty one is.</summary>
    [Test]
    public void AStockedTankStaysPut()
    {
        Set("aquarium");
        game.Hold(player, "carp");
        Touch();

        game.Hold(player, "axe");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldNotBeNull().Item.ShouldBe("aquarium");
        game.Messages.ShouldContain("Take the fish out first.");

        game.Hold(player, null);
        Touch();
        game.Hold(player, "axe");
        player.Activity = PlayerActivity.Idle;
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
    }

    /// <summary>A chest command cannot slip things into a tank past the rule for what may live there.</summary>
    [Test]
    public void ATankIsNotAChest()
    {
        MapObject tank = Set("aquarium");
        game.Hold(player, "carp");
        Touch();
        game.Hold(player, "carp", 5);

        game.Send(player, CommandKind.ChestStack, spot);
        game.Send(player, CommandKind.ChestPut, spot, player.Selected);

        tank.Contents.ShouldNotBeNull().CountOf("carp").ShouldBe(1);
        Kept(tank).ShouldBe(["carp"]);
        player.Inventory.CountOf("carp").ShouldBe(5);
    }

    private MapObject Set(string item)
    {
        MapObject tank = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = tank;
        return tank;
    }

    private void Touch()
        => game.Send(player, CommandKind.Interact, spot);

    private IReadOnlyList<string> Kept(MapObject tank)
        => [.. (tank.Contents ?? []).OfType<ItemStack>().Select(stack => stack.Item)];
}
