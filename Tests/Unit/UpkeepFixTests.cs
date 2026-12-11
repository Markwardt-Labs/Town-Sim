namespace Markwardt.TownSim;

/// <summary>Tests of mends to the cost of care, spare tools, the treeline, tilled soil and cut off areas.</summary>
internal sealed class UpkeepFixTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Makes a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A friend going to bed leaves a fallen one to wake at home, and it costs nothing.</summary>
    [Test]
    public void TheFallenWakeAtHomeForNothing()
    {
        PlayerState friend = game.Simulation.Join("Friend");
        game.World.Money = 1000;
        friend.Activity = PlayerActivity.Downed;
        friend.ActivitySeconds = 20;
        player.Activity = PlayerActivity.Sleeping;

        game.Run(0.1f);

        game.World.Day.ShouldBe(2);
        game.World.Money.ShouldBe(1000);
    }

    /// <summary>Someone with a better sword is not sold a plain one to carry about for good.</summary>
    [Test]
    public void ABetterToolCountsAsCarried()
    {
        game.Arrive("sable");
        game.World.Money = 1000;
        player.Inventory.Remove("sword");
        game.Context.Give(player, "sword_1");

        game.Send(player, CommandKind.Buy, text: "sword", target: "sable");

        player.Inventory.CountOf("sword").ShouldBe(0);
        game.World.Money.ShouldBe(1000);
    }

    /// <summary>Building a house up against the edge leaves the treeline standing.</summary>
    [Test]
    public void BuildersLeaveTheTreeline()
    {
        int[] edge = [.. Enumerable.Range(0, game.Farm.Height).Where(row => game.Farm.ObjectAt(new Cell(0, row)) is not null)];

        foreach (VillagerInfo info in game.Services.Catalog.Villagers)
        {
            game.Arrive(info.Id);
        }

        game.World.Tier = 4;

        for (int day = 0; day < 40; day++)
        {
            game.Sleep();
        }

        edge.ShouldAllBe(row => game.Farm.ObjectAt(new Cell(0, row)) != null);
    }
}
