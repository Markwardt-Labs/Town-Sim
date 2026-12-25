namespace Markwardt.TownSim;

/// <summary>Tests of what the courier carries: presents sent to neighbors, and notes and goods sent to other farmers.</summary>
internal sealed class PostTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A present leaves the pack with its postage, and the next morning warms the neighbor and brings their thanks.</summary>
    [Test]
    public void APresentArrivesInTheMorning()
    {
        TestGame game = Mailing("iron_bar");
        int money = game.World.Money;
        int letters = game.World.Letters.Count;

        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");

        game.Player.Inventory.CountOf("iron_bar").ShouldBe(1);
        game.World.Money.ShouldBe(money - game.Services.Catalog.Postage);
        game.Player.Relationship("rowan").Points.ShouldBe(0);
        game.World.Parcels.ShouldHaveSingleItem();

        game.Services.Days.Advance(game.Context);

        game.World.Parcels.ShouldBeEmpty();
        game.Player.Relationship("rowan").Points.ShouldBe(40);
        Letter thanks = game.World.Letters.Skip(letters).Single(letter => letter.From == "Rowan");
        thanks.To.ShouldBe(game.Player.Id);
        thanks.Text.ShouldContain(game.Services.Catalog.Villager("rowan")!.PostThanks);
    }

    /// <summary>One present a day, whether posted or handed over, and only to someone who lives here, from the courier, with the fare.</summary>
    [Test]
    public void TheLimitsOfGivingHold()
    {
        TestGame game = Mailing("iron_bar");

        game.Send(game.Player, CommandKind.SendParcel, text: "marigold");
        game.Player.Visiting = null;
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");
        game.Player.Visiting = "pell";
        game.World.Money = 0;
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");

        game.World.Parcels.ShouldBeEmpty();

        game.World.Money = 100;
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");

        game.World.Parcels.ShouldHaveSingleItem();
        game.Services.Social.Give(game.Context, game.Player, "rowan").ShouldBeFalse();
    }

    /// <summary>The courier is one of the first neighbors to be recruited, and stands where the post is sorted; the post is handled with nobody else.</summary>
    [Test]
    public void TheCourierIsAFirstNeighbor()
    {
        GameState fresh = new TestServices().Simulations.NewWorld(7);
        MapState outside = fresh.MapOf("settlement")!;

        fresh.Villagers["pell"].Arrived.ShouldBeFalse();
        fresh.Maps["overworld"].Buildings.ShouldNotContain(building => building.Id == "house_pell");
        new TestServices().Catalog.Recruits.Single(recruit => recruit.Villager == "pell").After.ShouldBe(["rowan"]);
        outside.Places.ShouldContainKey("settlement:post");
        outside.Objects.Values.ShouldNotContain(found => found.Item == "mailbox");
        fresh.World.Letters.Select(letter => letter.From).ShouldBe(["the land office"]);

        TestGame game = Mailing("iron_bar");

        game.Player.Visiting = "rowan";
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");
        game.World.Parcels.ShouldBeEmpty();

        game.World.Letters.ShouldAllBe(letter => !letter.Read);
        game.Simulation.Apply(game.Player.Id, new PlayerCommand { Kind = CommandKind.ReadMail });
        game.World.Letters.ShouldAllBe(letter => !letter.Read);

        game.Player.Visiting = "pell";
        game.Send(game.Player, CommandKind.ReadMail);
        game.World.Letters.ShouldAllBe(letter => letter.Read);
    }

    /// <summary>A note and a whole stack leave the pack with the fare and are in the friend's post the next morning, handed over when read.</summary>
    [Test]
    public void GoodsAndNotesReachAnotherFarmer()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState friend = game.State.Players.Values.Last();
        game.Hold(game.Player, "iron_bar", 5);
        game.Player.Visiting = "pell";
        int money = game.World.Money;
        int bars = friend.Inventory.CountOf("iron_bar");

        game.Send(game.Player, CommandKind.SendCargo, text: "For the fence.", target: friend.Id);

        game.Player.Inventory.CountOf("iron_bar").ShouldBe(0);
        game.World.Money.ShouldBe(money - game.Services.Catalog.Freight);
        game.World.Parcels.ShouldHaveSingleItem().Recipient.ShouldBe(friend.Id);
        friend.Inventory.CountOf("iron_bar").ShouldBe(bars);

        game.Services.Days.Advance(game.Context);

        game.World.Parcels.ShouldBeEmpty();
        Letter letter = game.World.Letters.Single(found => found.To == friend.Id && found.Gift == "iron_bar");
        (letter.From, letter.Text, letter.Count).ShouldBe(("Ada", "For the fence.", 5));
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Toast && happened.Player == friend.Id && happened.Text == "Pell has post for you.");

        friend.Visiting = "pell";
        game.Send(friend, CommandKind.ReadMail);

        friend.Inventory.CountOf("iron_bar").ShouldBe(bars + 5);
        letter.Read.ShouldBeTrue();
    }

    /// <summary>A note alone is free, and nothing is sent to oneself, to nobody, empty-handed without words, or without the fare.</summary>
    [Test]
    public void TheLimitsOfSendingHold()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState friend = game.State.Players.Values.Last();
        game.Hold(game.Player, "iron_bar", 2);
        game.Player.Visiting = "pell";
        int money = game.World.Money;

        game.Send(game.Player, CommandKind.SendCargo, text: "Mine.", target: game.Player.Id);
        game.Send(game.Player, CommandKind.SendCargo, text: "Hello?", target: "nobody");
        game.World.Parcels.ShouldBeEmpty();

        game.Hold(game.Player, null);
        game.Send(game.Player, CommandKind.SendCargo, text: "   ", target: friend.Id);
        game.World.Parcels.ShouldBeEmpty();

        game.Send(game.Player, CommandKind.SendCargo, text: "Just a note.", target: friend.Id);
        game.World.Money.ShouldBe(money);
        game.World.Parcels.ShouldHaveSingleItem().Item.ShouldBeNull();

        game.Hold(game.Player, "iron_bar", 2);
        game.World.Money = game.Services.Catalog.Freight - 1;
        game.Send(game.Player, CommandKind.SendCargo, text: "Too dear.", target: friend.Id);
        game.Player.Inventory.CountOf("iron_bar").ShouldBe(2);
        game.World.Parcels.Count.ShouldBe(1);

        game.World.Money = 1000;
        game.Hold(game.Player, "axe");
        game.Send(game.Player, CommandKind.SendCargo, text: "Borrow this.", target: friend.Id);
        game.Player.Inventory[11]!.Item.ShouldBe("axe");
        game.World.Parcels.Count.ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Text == "Tools can't be sent.");
        game.Hold(game.Player, "iron_bar", 2);

        for (int number = 0; number < 12; number++)
        {
            game.Send(game.Player, CommandKind.SendCargo, text: "Again.", target: friend.Id);
        }

        game.World.Parcels.Count(parcel => parcel.Recipient is not null).ShouldBe(8);
    }

    private TestGame Mailing(string item)
    {
        TestGame game = new();
        game.Arrive("rowan", "pell");
        game.Hold(game.Player, item, 2);
        game.Player.Visiting = "pell";
        return game;
    }
}
