namespace Markwardt.TownSim;

/// <summary>Tests of presents sent to neighbors by post.</summary>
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

    /// <summary>One present a day, whether posted or handed over, and only to someone who lives here, from the mailbox, with the fare.</summary>
    [Test]
    public void TheLimitsOfGivingHold()
    {
        TestGame game = Mailing("iron_bar");

        game.Send(game.Player, CommandKind.SendParcel, text: "marigold");
        game.Player.Visiting = null;
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");
        game.Player.Visiting = "mail";
        game.World.Money = 0;
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");

        game.World.Parcels.ShouldBeEmpty();

        game.World.Money = 100;
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");
        game.Send(game.Player, CommandKind.SendParcel, text: "rowan");

        game.World.Parcels.ShouldHaveSingleItem();
        game.Services.Social.Give(game.Context, game.Player, "rowan").ShouldBeFalse();
    }

    private TestGame Mailing(string item)
    {
        TestGame game = new();
        game.Arrive("rowan");
        game.Hold(game.Player, item, 2);
        game.Player.Visiting = "mail";
        return game;
    }
}
