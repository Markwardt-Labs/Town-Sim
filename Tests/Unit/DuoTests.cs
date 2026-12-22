namespace Markwardt.TownSim;

/// <summary>Tests of deeds done side by side, which pay a pair and pay a lone farmer a little.</summary>
internal sealed class DuoTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Two farmers who do the same deed close together are both paid, and every kind of deed pays.</summary>
    [Test]
    public void APairIsPaidForEveryKindOfDeed()
    {
        foreach (DuoInfo duo in new Catalog().Duos)
        {
            TestGame game = new(7, "Ada", "Bo");
            PlayerState first = game.Player;
            PlayerState second = game.State.Players.Values.Last();
            game.Stand(first, TestAt.Of("settlement", 34, 41));
            game.Stand(second, TestAt.Of("settlement", 35, 41));
            int before = first.Inventory.CountOf(duo.Item);

            game.Context.Deed(first, duo.Id);
            first.Inventory.CountOf(duo.Item).ShouldBe(before, duo.Id);
            game.Context.Deed(second, duo.Id);

            first.Inventory.CountOf(duo.Item).ShouldBe(before + duo.Count, duo.Id);
            second.Inventory.CountOf(duo.Item).ShouldBeGreaterThanOrEqualTo(duo.Count, duo.Id);
            game.World.Total("duo_" + duo.Id).ShouldBe(1);
            game.World.Total("duos").ShouldBe(1);
        }
    }

    /// <summary>A farmer playing alone in a valley with no neighbor yet has been beside nobody, so nothing is paid or counted.</summary>
    [Test]
    public void ALoneFarmerWithoutNeighborsIsPaidNothing()
    {
        TestGame game = new();
        int money = game.World.Money;

        game.Context.Deed(game.Player, "rocks");

        game.World.Money.ShouldBe(money);
        game.World.Total("duos").ShouldBe(0);
    }

    /// <summary>A farmer playing alone is paid less for each deed, and only a couple of times a day.</summary>
    [Test]
    public void ALoneFarmerIsPaidALittle()
    {
        TestGame game = new();
        game.Arrive("rowan");
        DuoInfo duo = game.Services.Catalog.Duos.First(known => known.Id == "net");
        int before = game.Player.Inventory.CountOf(duo.Item);
        long money = game.World.Money;

        for (int deed = 0; deed < 5; deed++)
        {
            game.Context.Deed(game.Player, duo.Id);
        }

        game.Player.Inventory.CountOf(duo.Item).ShouldBe(before + 2);
        (game.World.Money - money).ShouldBe(2 * (duo.Money / 4));
        game.World.Total("duos").ShouldBe(2);
    }

    /// <summary>Two farmers far apart, or a long while apart, are not a pair.</summary>
    [Test]
    public void FarApartIsNotAPair()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState first = game.Player;
        PlayerState second = game.State.Players.Values.Last();
        game.Stand(first, TestAt.Of("settlement", 20, 41));
        game.Stand(second, TestAt.Of("settlement", 45, 41));

        game.Context.Deed(first, "harvest");
        game.Context.Deed(second, "harvest");
        game.World.Total("duos").ShouldBe(0);

        game.Stand(second, TestAt.Of("settlement", 21, 41));
        game.State.Minutes += 60;
        game.Context.Deed(second, "harvest");
        game.World.Total("duos").ShouldBe(0);
    }
}
