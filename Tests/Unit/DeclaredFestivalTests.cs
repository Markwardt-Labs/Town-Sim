namespace Markwardt.TownSim;

/// <summary>Tests of taking part in a festival the storyteller called.</summary>
internal sealed class DeclaredFestivalTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] favors = ["bread", "salad", "berry_tart", "energy_tonic", "maple_candy"];
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell rowan;

    /// <summary>Declares a fair and stands a player beside the carpenter.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        rowan = game.Meet(player, "rowan");
        game.Arrive("finn");
        game.Hold(player, null);
        game.Services.Director.Festival(game.Context, "Lantern Night", "Come").ShouldStartWith("Declared.");
        game.State.Phase = DayPhase.Evening;
    }

    /// <summary>Joining in the evening shares a bite and warms the friendship, once.</summary>
    [Test]
    public void ABiteIsSharedWithANeighbor()
    {
        game.State.Phase = DayPhase.Afternoon;
        Join().ShouldBeFalse("it starts in the evening");
        game.State.Phase = DayPhase.Evening;
        int carried = favors.Sum(player.Inventory.CountOf);

        game.Send(player, CommandKind.Interact, rowan);

        favors.Sum(player.Inventory.CountOf).ShouldBe(carried + 1);
        player.Relationship("rowan").Points.ShouldBe(80);
        game.State.Villagers["rowan"].Bubble.ShouldBe("Come, have a bite!");
        game.Messages.ShouldContain($"{player.Name} celebrated Lantern Night with Rowan.");
        game.World.Attended.ShouldBe([player.Id]);
        Join().ShouldBeFalse();
    }

    /// <summary>A held present is given as usual instead.</summary>
    [Test]
    public void AHeldPresentIsStillAPresent()
    {
        game.Hold(player, "wood");

        Join().ShouldBeFalse();

        game.World.Attended.ShouldBeEmpty();
    }

    /// <summary>One declared on a fourteenth under another name is not mistaken for the season's own.</summary>
    [Test]
    public void TheSeasonalRulesDoNotApply()
    {
        game.World.Day = 70;
        game.Hold(player, "hoe");
        int money = game.World.Money;

        Join().ShouldBeTrue();

        game.World.Money.ShouldBe(money);
        game.State.Villagers["rowan"].Bubble.ShouldBe("Come, have a bite!");
    }

    /// <summary>A declared festival on a summer day has no derby and no closing prize.</summary>
    [Test]
    public void NoDerbyOrFeastFollows()
    {
        game.World.Day = 30;
        game.Services.Festivals.Caught(game.Context, player, "carp", 1);
        game.Services.Festivals.Update(game.Context);
        game.Services.Festivals.Conclude(game.Context);

        game.World.Derby.ShouldBeEmpty();
        game.World.FestivalClosed.ShouldBeFalse();
    }

    private bool Join()
        => game.Services.Festivals.Join(game.Context, player, "rowan");
}
