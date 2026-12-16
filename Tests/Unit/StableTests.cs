namespace Markwardt.TownSim;

/// <summary>Tests of the stable and riding the horse.</summary>
internal sealed class StableTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player on a clear patch of a farm with a stable.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 6);
        game.Stand(player, spot);
        game.World.Projects.Add("stable");
    }

    /// <summary>The project builds a stable once its keeper lives here.</summary>
    [Test]
    public void TheStableIsBuilt()
    {
        game.World.Projects.Clear();
        game.World.Projects.Add("board");
        game.Arrive("rowan", "hazel");
        game.World.Money = 10_000;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 100 };
        player.Inventory[21] = new ItemStack { Item = "iron_bar", Count = 5 };

        game.Send(player, CommandKind.Build, text: "stable");

        game.World.Projects.ShouldContain("stable");
        game.Farm.Buildings.ShouldContain(building => building.Id == "stable");
        game.World.Money.ShouldBe(6000);
    }

    /// <summary>There is no horse without a stable.</summary>
    [Test]
    public void NoStableNoHorse()
    {
        game.World.Projects.Clear();
        game.World.Projects.Add("board");

        Mount();

        player.Mounted.ShouldBeFalse();
        game.Messages.ShouldContain("You have no horse. The carpenter can build a stable.");
    }

    /// <summary>The horse does not come indoors.</summary>
    [Test]
    public void NoHorseIndoors()
    {
        game.Stand(player, new Cell(3, 4), "home");

        Mount();

        player.Mounted.ShouldBeFalse();
        game.Messages.ShouldContain("The horse will not come in here.");
    }

    /// <summary>A rider is faster, and gets down again on asking.</summary>
    [Test]
    public void RidingIsFaster()
    {
        Mount();
        player.Mounted.ShouldBeTrue();
        player.Speed(600).ShouldBe(8);
        player.Energy = 0;
        player.Speed(600).ShouldBe(8, "the horse is not tired");
        float start = player.X;

        game.Walk(player, 1, 0);
        game.Run(0.5f);

        (player.X - start).ShouldBe(4, 0.05f);
        Mount();
        player.Mounted.ShouldBeFalse();
    }

    /// <summary>Busy players do not mount.</summary>
    [Test]
    public void BusyPlayersStayAfoot()
    {
        player.Activity = PlayerActivity.Casting;
        Mount();
        player.Mounted.ShouldBeFalse();

        player.Activity = PlayerActivity.Idle;
        player.Conversation = new Conversation { Villager = "rowan" };
        Mount();
        player.Mounted.ShouldBeFalse();
    }

    /// <summary>Using what is held gets down from the horse.</summary>
    [Test]
    public void UsingGetsDown()
    {
        Mount();
        game.Hold(player, "hoe");

        game.Send(player, CommandKind.Use, new Cell(spot.X + 1, spot.Y));

        player.Mounted.ShouldBeFalse();
    }

    /// <summary>Going indoors leaves the horse outside.</summary>
    [Test]
    public void GoingInGetsDown()
    {
        Mount();

        game.Services.Actions.Travel(game.Context, player, "home", null);

        player.Mounted.ShouldBeFalse();

        game.Stand(player, spot);
        Mount();
        game.Services.Actions.Travel(game.Context, player, "overworld", TestAt.Of("forest", 20, 20));
        player.Mounted.ShouldBeTrue("the forest is out of doors");
        game.Services.Actions.Travel(game.Context, player, "mine1", null);
        player.Mounted.ShouldBeFalse();
    }

    /// <summary>Being downed, leaving, rejoining and a new day all end the ride.</summary>
    [Test]
    public void TheRideEnds()
    {
        Mount();
        player.Health = 5;
        game.Services.Combat.Blast(game.Context, null, game.Farm.Id, player.X, player.Y, 3);
        player.Activity.ShouldBe(PlayerActivity.Downed);
        player.Mounted.ShouldBeFalse();

        player.Activity = PlayerActivity.Idle;
        Mount();
        game.Simulation.Leave(player.Id);
        player.Mounted.ShouldBeFalse();

        player.Mounted = true;
        game.Simulation.Join("Ada");
        player.Mounted.ShouldBeFalse();

        game.Stand(player, spot);
        Mount();
        game.Services.Days.Advance(game.Context);
        player.Mounted.ShouldBeFalse();
    }

    private void Mount()
        => game.Send(player, CommandKind.Mount);
}
