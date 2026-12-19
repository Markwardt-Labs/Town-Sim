namespace Markwardt.TownSim;

/// <summary>Tests of the three favors each villager does in turn.</summary>
internal sealed class KindnessVarietyTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>The favors offered go round a villager's three in catalog order, and start over.</summary>
    [Test]
    public void FavorsGoRoundInTurn()
    {
        ICatalog catalog = game.Services.Catalog;
        List<KindnessInfo> rowan = [.. catalog.Kindnesses.Where(kindness => kindness.Villager == "rowan")];
        INeighbors neighbors = game.Services.Neighbors;
        Talk("rowan");

        for (int round = 0; round < 4; round++)
        {
            neighbors.Open(catalog, player, "rowan", game.World.Day).ShouldBe(rowan[round % 3]);
            Ask("rowan");
            game.World.Day += neighbors.Rest;
        }

        player.Favors["rowan"].ShouldBe(4);
    }

    /// <summary>Each player has their own place in the turn.</summary>
    [Test]
    public void EachPlayerHasTheirOwnTurn()
    {
        ICatalog catalog = game.Services.Catalog;
        PlayerState other = new() { Id = "other" };
        Talk("rowan");
        Ask("rowan");

        game.Services.Neighbors.Open(catalog, player, "rowan", game.World.Day + 7).ShouldBe(catalog.Kindnesses.Where(kindness => kindness.Villager == "rowan").ElementAt(1));
        other.Relationship("rowan").Level = 5;
        other.Relationship("rowan").Points = 2500;
        game.Services.Neighbors.Open(catalog, other, "rowan", game.World.Day).ShouldBe(catalog.Kindnesses.First(kindness => kindness.Villager == "rowan"));
    }

    /// <summary>A favor with nothing to work on keeps its place in the turn.</summary>
    [Test]
    public void AnUnusedFavorKeepsItsPlace()
    {
        Talk("marigold");
        Ask("marigold");

        player.Favors.ShouldNotContainKey("marigold");
        game.Services.Neighbors.Open(game.Services.Catalog, player, "marigold", game.World.Day)!.Kind.ShouldBe(KindnessKind.Water);
    }

    /// <summary>Asking before the rest is over does not use up a turn.</summary>
    [Test]
    public void AskingTooSoonDoesNotAdvance()
    {
        Talk("rowan");
        Ask("rowan");
        Ask("rowan");
        Ask("rowan");

        player.Favors["rowan"].ShouldBe(1);
        player.Inventory.CountOf("plank").ShouldBe(0);
    }

    /// <summary>The second and third favors of a villager are done in their own way.</summary>
    [Test]
    public void LaterFavorsAreDone()
    {
        Talk("hazel");
        game.World.Day += 7;
        player.Favors["hazel"] = 1;
        Ask("hazel");
        player.Inventory.CountOf("milk").ShouldBe(3);

        game.World.Day += 7;
        Ask("hazel");
        player.Inventory.CountOf("cheese").ShouldBe(2);
        player.Favors["hazel"].ShouldBe(3);

        Talk("lark");
        player.Favors["lark"] = 2;
        player.Health = 1;
        Ask("lark");
        player.Health.ShouldBe(player.MaxHealth);
    }

    private void Talk(string villager)
    {
        player.Relationship(villager).Points = 2500;
        player.Relationship(villager).Level = 5;
        player.Conversation = new Conversation { Villager = villager, Line = "Hello.", Ticket = 1 };
    }

    private void Ask(string villager)
        => game.Send(player, CommandKind.Kindness, text: villager);
}
