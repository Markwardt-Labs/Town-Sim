namespace Markwardt.TownSim;

/// <summary>Tests of written signposts and display pedestals.</summary>
internal sealed class DisplayTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 32, 24);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with the player beside a clear tile.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        player.Facing = Direction.Right;
    }

    /// <summary>A pedestal takes one of what is held and gives it back, and tools stay in the pack.</summary>
    [Test]
    public void APedestalShowsOneThing()
    {
        Put("pedestal");
        game.Hold(player, "axe");
        Touch();
        game.Farm.ObjectAt(spot)!.Text.ShouldBeNull();

        game.Hold(player, "parsnip", 3);
        Touch();
        game.Farm.ObjectAt(spot)!.Text.ShouldBe("parsnip");
        player.Inventory.CountOf("parsnip").ShouldBe(2);

        Touch();
        game.Farm.ObjectAt(spot)!.Text.ShouldBeNull();
        player.Inventory.CountOf("parsnip").ShouldBe(3);
    }

    /// <summary>An empty pedestal touched with empty hands changes its look instead.</summary>
    [Test]
    public void AnEmptyPedestalChangesItsLook()
    {
        Put("pedestal");
        game.Hold(player, null);
        Touch();

        game.Farm.ObjectAt(spot)!.Look.ShouldBe(1);
        game.Farm.ObjectAt(spot)!.Text.ShouldBeNull();
    }

    /// <summary>Whatever the catalog says can be restyled changes its look when touched empty-handed, and wraps round.</summary>
    [Test]
    public void EveryRestylableThingTakesAnotherLook()
    {
        game.Hold(player, null);

        foreach ((string item, int looks) in game.Services.Catalog.Looks)
        {
            Put(item);

            for (int touch = 1; touch <= looks; touch++)
            {
                Touch();
                game.Farm.ObjectAt(spot)!.Look.ShouldBe(touch % looks, item);
            }
        }
    }

    /// <summary>A full pack leaves the thing on show, and the pedestal cannot be taken up from under it.</summary>
    [Test]
    public void APedestalIsNeverEmptiedIntoNothing()
    {
        Put("pedestal");
        game.Hold(player, "diamond");
        Touch();

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] ??= new ItemStack { Item = "axe", Count = 1 };
        }

        Touch();
        game.Farm.ObjectAt(spot)!.Text.ShouldBe("diamond");

        game.Hold(player, "pickaxe");
        game.Use(player, spot);
        game.Farm.ObjectAt(spot)!.Item.ShouldBe("pedestal");
        game.Messages.ShouldContain("Take what is on show first.");
    }

    /// <summary>What is on show is out of reach of everything that handles chests.</summary>
    [Test]
    public void APedestalIsNoChest()
    {
        Put("pedestal");
        game.Hold(player, "wood", 5);
        Touch();

        game.Send(player, CommandKind.ChestTake, spot);
        game.Send(player, CommandKind.ChestPut, spot, number: 11);

        player.Inventory.CountOf("wood").ShouldBe(4);
        game.Farm.ObjectAt(spot)!.Contents.ShouldBeNull();
    }

    /// <summary>A signpost holds one short line, which anyone beside it may change or wipe.</summary>
    [Test]
    public void ASignpostIsWrittenOn()
    {
        Put("signpost");
        Touch();
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenSign);

        Write(player, "  Mind the\n parsnips  ");
        game.Farm.ObjectAt(spot)!.Text.ShouldBe("Mind the parsnips");

        Write(player, new string('a', 59) + "\U0001F600");
        game.Farm.ObjectAt(spot)!.Text.ShouldBe(new string('a', 59));

        PlayerState other = game.State.Players["bo"];
        game.Stand(other, new Cell(spot.X + 8, spot.Y));
        Write(other, "From afar");
        game.Farm.ObjectAt(spot)!.Text.ShouldNotBe("From afar");

        game.Stand(other, new Cell(spot.X + 1, spot.Y));
        Write(other, "   ");
        game.Farm.ObjectAt(spot)!.Text.ShouldBeNull();
    }

    /// <summary>No separator a modified game might send can stack a sign's words into a tower of lines.</summary>
    [Test]
    public void ASignpostStaysOneLine()
    {
        Put("signpost");

        Write(player, "a\u2028\u2028b\u2029c\u0085d");

        game.Farm.ObjectAt(spot)!.Text.ShouldBe("abcd");
    }

    /// <summary>Only a signpost takes writing.</summary>
    [Test]
    public void OnlySignpostsAreWrittenOn()
    {
        Put("pedestal");
        Write(player, "diamond");
        game.Farm.ObjectAt(spot)!.Text.ShouldBeNull();
    }

    private void Put(string item)
        => game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = item };

    private void Touch()
        => game.Send(player, CommandKind.Interact, spot);

    private void Write(PlayerState writer, string words)
        => game.Send(writer, CommandKind.Write, spot, text: words);
}
