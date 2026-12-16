namespace Markwardt.TownSim;

/// <summary>Tests of putting packs and chests in order.</summary>
internal sealed class SortingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell ahead = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player with an empty pack in a clear field.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = null;
        }
    }

    /// <summary>Sorting merges stacks and orders what is below the hotbar, which stays put.</summary>
    [Test]
    public void SortKeepsTheHotbar()
    {
        player.Inventory[5] = Stack("wood", 3);
        player.Inventory[0] = Stack("stone", 2);
        player.Inventory[35] = Stack("wood", 4);
        player.Inventory[20] = Stack("potato", 1);
        player.Inventory[30] = Stack("fiber", 6);

        game.Send(player, CommandKind.Sort);

        player.Inventory[0].ShouldNotBeNull().Item.ShouldBe("stone");
        player.Inventory[5].ShouldNotBeNull().Count.ShouldBe(7);
        player.Inventory[12].ShouldNotBeNull().Item.ShouldBe("potato", "produce comes before materials");
        player.Inventory[13].ShouldNotBeNull().Item.ShouldBe("fiber");
        player.Inventory.Skip(14).ShouldAllBe(slot => slot == null);
    }

    /// <summary>A chest within reach can be sorted, and one far off cannot.</summary>
    [Test]
    public void SortsAChestWithinReach()
    {
        List<ItemStack?> contents = Chest();
        contents[7] = Stack("wood", 1);
        contents[9] = Stack("wood", 2);

        game.Stand(player, new Cell(here.X - 5, here.Y));
        game.Send(player, CommandKind.Sort, ahead, number: 1);
        contents[7].ShouldNotBeNull();

        game.Stand(player, here);
        game.Send(player, CommandKind.Sort, ahead, number: 1);
        contents[0].ShouldNotBeNull().Count.ShouldBe(3);
        contents.Skip(1).ShouldAllBe(slot => slot == null);
    }

    /// <summary>Only what the chest already holds goes in.</summary>
    [Test]
    public void AddsToTheStacksOfAChest()
    {
        List<ItemStack?> contents = Chest();
        contents[0] = Stack("wood", 1);
        contents[1] = Stack("axe", 1);
        player.Inventory[0] = Stack("axe", 1);
        player.Inventory[2] = Stack("wood", 5);
        player.Inventory[14] = Stack("stone", 5);

        game.Send(player, CommandKind.ChestStack, ahead);

        contents[0].ShouldNotBeNull().Count.ShouldBe(6);
        player.Inventory[2].ShouldBeNull();
        player.Inventory[0].ShouldNotBeNull("tools do not stack");
        player.Inventory[14].ShouldNotBeNull();
        contents.CountOf("stone").ShouldBe(0);
    }

    private ItemStack Stack(string item, int count)
        => new() { Item = item, Count = count };

    private List<ItemStack?> Chest()
    {
        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)] };
        game.Farm.Objects[game.Farm.Index(ahead)] = chest;
        return chest.Contents;
    }
}
