namespace Markwardt.TownSim;

/// <summary>Picnics on a blanket.</summary>
internal sealed class PicnicTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;
    private MapObject blanket = null!;

    /// <summary>Spreads a blanket on a clear patch of the farm with a tired farmer beside it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ann", "Bo");
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Stand(Other, TestAt.Of("settlement", 40, 34));
        blanket = new MapObject { Kind = ObjectKind.Placed, Item = "picnic_blanket", Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = blanket;
        player.Fullness = 10;
    }

    private PlayerState Other => game.State.Players.Values.First(other => other.Id != game.Player.Id);

    private int Helping => game.Services.Catalog.Items["omelet"].Fill;

    /// <summary>Dishes are set out one at a time up to four, after which a full hand just sits down.</summary>
    [Test]
    public void DishesAreSetOutUpToFour()
    {
        game.Hold(player, "omelet", 5);

        for (int dish = 0; dish < 4; dish++)
        {
            Touch();
        }

        Laid.ShouldBe(4);
        player.Activity.ShouldBe(PlayerActivity.Idle);

        Touch();

        player.Activity.ShouldBe(PlayerActivity.Sitting);
        player.Inventory.CountOf("omelet").ShouldBe(1);
        game.Messages.ShouldContain("There is no more room on the blanket.");
    }

    /// <summary>Settling down takes one helping, and only one however long the sit.</summary>
    [Test]
    public void SittingDownTakesOneHelping()
    {
        Lay("omelet", 2);
        Sit();

        Laid.ShouldBe(1);
        player.Act.ShouldBe(PlayerAct.Eating);
        player.Fullness.ShouldBeGreaterThanOrEqualTo(10 + Helping);
        int after = player.Fullness;

        game.Services.Seating.Update(game.Context, player, 30);

        Laid.ShouldBe(1);
        player.Fullness.ShouldBe(after);
    }

    /// <summary>A helping taken with someone near is worth half as much again.</summary>
    [Test]
    public void FoodIsBetterShared()
    {
        game.Stand(Other, new Cell(spot.X + 2, spot.Y));
        Lay("omelet", 1);
        player.Rested = (game.State.World.Day * 3) + (int)game.State.Phase + 1;
        Sit();

        player.Fullness.ShouldBe(10 + (Helping * 3 / 2));
    }

    /// <summary>A neighbor near the blanket joins in, and is gladder of it only once a day.</summary>
    [Test]
    public void ANeighborJoinsOnceADay()
    {
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        (rowan.Map, rowan.X, rowan.Y) = (game.Farm.Id, spot.X + 1.5f, spot.Y + 0.5f);
        Lay("omelet", 2);
        int before = player.Relationship("rowan").Points;
        Sit();
        int once = player.Relationship("rowan").Points;
        game.Services.Seating.Rise(player);
        player.Fullness = 10;
        Sit();

        once.ShouldBeGreaterThan(before);
        player.Relationship("rowan").Points.ShouldBe(once);
        Laid.ShouldBe(0);
    }

    /// <summary>Someone who is full leaves the food where it is.</summary>
    [Test]
    public void AFullFarmerLeavesTheFood()
    {
        player.Fullness = player.MaxFullness;
        player.Health = player.MaxHealth;
        Lay("bread", 1);
        Sit();

        Laid.ShouldBe(1);
        game.Messages.ShouldContain("You are too full for the picnic just now.");
    }

    /// <summary>Taking the blanket up brings what was left on it along, and a chest command cannot reach the food.</summary>
    [Test]
    public void TheBlanketComesUpWithItsFood()
    {
        Lay("omelet", 2);
        game.Hold(player, "omelet", 3);
        game.Send(player, CommandKind.ChestStack, spot);

        Laid.ShouldBe(2);
        player.Inventory.CountOf("omelet").ShouldBe(3);

        game.Hold(player, "axe");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        (game.Context.State.Drops.Where(drop => drop.Item == "omelet").Sum(drop => drop.Count) + player.Inventory.CountOf("omelet")).ShouldBe(2);
    }

    /// <summary>A farmer carried off somewhere else does not stay sat down or fishing.</summary>
    [Test]
    public void TravellingEndsASitOrACast()
    {
        foreach (PlayerActivity activity in (ReadOnlySpan<PlayerActivity>)[PlayerActivity.Sitting, PlayerActivity.Casting, PlayerActivity.Reeling, PlayerActivity.Soaking])
        {
            player.Activity = activity;

            game.Services.Actions.Travel(game.Context, player, "home", null);

            player.Activity.ShouldBe(PlayerActivity.Idle);
        }
    }

    private int Laid => blanket.Contents?.Count(dish => dish is not null) ?? 0;

    private void Touch()
        => game.Send(player, CommandKind.Interact, spot);

    private void Lay(string dish, int count)
    {
        game.Hold(player, dish, count);

        for (int laid = 0; laid < count; laid++)
        {
            Touch();
        }

        game.Hold(player, null);
    }

    private void Sit()
    {
        Touch();
        game.Services.Seating.Update(game.Context, player, 6);
    }
}
