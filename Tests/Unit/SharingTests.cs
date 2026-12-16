namespace Markwardt.TownSim;

/// <summary>Tests of handing what is held to another player.</summary>
internal sealed class SharingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState bo = null!;

    /// <summary>Stands two players side by side, one with parsnips in hand.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        ada = game.Player;
        bo = game.State.Players.Values.Last();
        game.Clear(game.Farm, spot);
        game.State.Pets.Clear();
        game.Stand(ada, new Cell(spot.X - 1, spot.Y));
        game.Stand(bo, spot);
        game.Hold(ada, "parsnip", 5);
        game.Context.Events.Clear();
    }

    /// <summary>The whole stack goes across and both are told.</summary>
    [Test]
    public void TheStackIsHandedOver()
    {
        Give();

        ada.Inventory[11].ShouldBeNull();
        bo.Inventory.CountOf("parsnip").ShouldBe(5);
        game.Context.Events.ShouldContain(happened => happened.Player == ada.Id && happened.Text == "You gave Bo Parsnip x5.");
        game.Context.Events.ShouldContain(happened => happened.Player == bo.Id && happened.Text == "Ada gave you Parsnip x5.");
    }

    /// <summary>A stack that has been put away is not handed over.</summary>
    [Test]
    public void APutAwayStackStaysInThePack()
    {
        game.Send(ada, CommandKind.Select, number: 11);

        Give();

        ada.Inventory[11]!.Count.ShouldBe(5);
        bo.Inventory.CountOf("parsnip").ShouldBe(0);
    }

    /// <summary>It works over a path and over a crop that is still growing.</summary>
    [Test]
    public void FriendsCanBeReachedOnPathsAndBeds()
    {
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "path_stone", Health = 1 };
        Give();
        bo.Inventory.CountOf("parsnip").ShouldBe(5);

        game.Farm.Objects.Remove(game.Farm.Index(spot));
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState { Crop = "parsnip" };
        game.Hold(ada, "parsnip", 2);
        Give();
        bo.Inventory.CountOf("parsnip").ShouldBe(7);
    }

    /// <summary>A ripe crop under a friend is picked rather than anything handed over.</summary>
    [Test]
    public void ARipeCropComesFirst()
    {
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState { Crop = "parsnip", Days = 40 };

        Give();

        bo.Inventory.CountOf("parsnip").ShouldBe(0);
        game.Farm.SoilAt(spot)!.Crop.ShouldBeNull();
    }

    /// <summary>A full pack takes nothing and nothing is lost.</summary>
    [Test]
    public void AFullPackTakesNothing()
    {
        for (int slot = 0; slot < bo.Inventory.Count; slot++)
        {
            bo.Inventory[slot] = new ItemStack { Item = "stone", Count = 1 };
        }

        Give();

        ada.Inventory.CountOf("parsnip").ShouldBe(5);
        game.Messages.ShouldContain("Bo's pack is full.");
    }

    /// <summary>Tools stay in hand, and so does everything when nobody is there to take it.</summary>
    [Test]
    public void OnlyStacksGoToThoseThere()
    {
        game.Hold(ada, "hoe");
        Give();
        ada.Inventory[11]!.Item.ShouldBe("hoe");

        game.Hold(ada, "parsnip", 5);
        game.Stand(bo, new Cell(spot.X + 2, spot.Y));
        Give();
        ada.Inventory.CountOf("parsnip").ShouldBe(5);

        game.Stand(bo, spot);
        bo.Connected = false;
        Give();
        ada.Inventory.CountOf("parsnip").ShouldBe(5);
    }

    /// <summary>Someone who is down is helped up first.</summary>
    [Test]
    public void TheFallenAreHelpedFirst()
    {
        bo.Activity = PlayerActivity.Downed;

        Give();

        bo.Activity.ShouldBe(PlayerActivity.Idle);
        ada.Inventory.CountOf("parsnip").ShouldBe(5);
    }

    private void Give()
        => game.Send(ada, CommandKind.Interact, spot);
}
