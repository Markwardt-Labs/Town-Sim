namespace Markwardt.TownSim;

/// <summary>Tests of wishing at the village well.</summary>
internal sealed class WishTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell well;

    /// <summary>Starts a world with the well dug and the farmer beside it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.World.Projects.Add("well");
        BuildingState building = new() { Id = "well", Sprite = "well", X = TestAt.Of("settlement", 27, 26).X, Y = TestAt.Of("settlement", 27, 26).Y, Width = 2, Height = 2 };
        game.Farm.Buildings.Add(building);
        well = building.Door;
        game.Stand(player, new Cell(well.X, well.Y + 1));
        game.World.Money = 1000;
    }

    /// <summary>A wish costs a coin and is heard once a day by each farmer.</summary>
    [Test]
    public void OneWishADay()
    {
        game.Send(player, CommandKind.Interact, well);
        player.Wished.ShouldBe(game.World.Day);
        game.World.Total("wishes").ShouldBe(1);
        int money = game.World.Money;
        money.ShouldBeOneOf(950, 1100);

        game.Send(player, CommandKind.Interact, well);
        game.World.Money.ShouldBe(money);
        game.Messages.ShouldContain("One wish a day is all the well will hear.");
    }

    /// <summary>The well is no door: walking into it spends nothing.</summary>
    [Test]
    public void WalkingIntoTheWellWishesNothing()
    {
        game.State.Pets.Clear();
        game.Walk(player, 0, -1);
        game.Run(1);

        player.Wished.ShouldBe(0);
        game.World.Money.ShouldBe(1000);
        player.Y.ShouldBeGreaterThan(well.Y + 1);
    }

    /// <summary>Food that brings the boost already wished for does not cut it short.</summary>
    [Test]
    public void FoodNeverShortensAWish()
    {
        player.Feed(BuffKind.Speed, 1, 1560, 0);
        player.Inventory[20] = new ItemStack { Item = "oat_cookies", Count = 1 };
        player.Inventory[21] = new ItemStack { Item = "cornbread", Count = 1 };

        game.Send(player, CommandKind.Eat, number: 20);
        player.BuffEnds(BuffKind.Speed).ShouldBe(1560);

        game.Send(player, CommandKind.Eat, number: 21);
        player.Potency(BuffKind.Miner, game.State.Minutes).ShouldBe(1);
        player.BuffEnds(BuffKind.Miner).ShouldBe(DayPhase.Evening.Begins);
    }

    /// <summary>An empty purse buys no wish.</summary>
    [Test]
    public void AWishNeedsACoin()
    {
        game.World.Money = 49;
        game.Send(player, CommandKind.Interact, well);

        player.Wished.ShouldBe(0);
        game.World.Money.ShouldBe(49);
        game.Messages.ShouldContain("A wish costs 50g.");
    }

    /// <summary>Over many days a wish brings each kind of luck, and costs more than it gives back.</summary>
    [Test]
    public void LuckComesInSeveralKinds()
    {
        HashSet<BuffKind> buffs = [];
        int gems = 0;
        game.World.Money = 100000;

        for (int day = 0; day < 200; day++)
        {
            game.World.Day++;
            player.Buffs.Clear();
            game.Send(player, CommandKind.Interact, well);
            buffs.Add(player.ActiveBuffs(game.State.Minutes).Select(active => active.Kind).FirstOrDefault());
            gems += player.Inventory.CountOf("amethyst") + player.Inventory.CountOf("topaz");
            player.Inventory.Remove("amethyst", player.Inventory.CountOf("amethyst"));
            player.Inventory.Remove("topaz", player.Inventory.CountOf("topaz"));
        }

        buffs.ShouldBe([BuffKind.None, BuffKind.Speed, BuffKind.Might, BuffKind.Angler, BuffKind.Miner], ignoreOrder: true);
        gems.ShouldBeGreaterThan(0);
        game.World.Money.ShouldBe(100000 - (200 * 50));
    }
}
