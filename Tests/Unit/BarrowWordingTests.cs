namespace Markwardt.TownSim;

/// <summary>Tests of what is said about the barrow's dead and the new orchard, and what the storyteller is told of them.</summary>
internal sealed class BarrowWordingTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The wardens write of "an" urn spirit.</summary>
    [Test]
    public void TheWardensWriteOfAnUrnSpirit()
    {
        game.World.Count("slain_urn_spirit", 20);
        game.World.Count("slain_mummy", 20);

        game.Services.Achievements.Check(game.Context);

        game.World.Letters.ShouldContain(letter => letter.Text.StartsWith("An urn spirit has", StringComparison.Ordinal));
        game.World.Letters.ShouldContain(letter => letter.Text.StartsWith("A barrow mummy has", StringComparison.Ordinal));
    }

    /// <summary>A bush that bears in three seasons lists them as a sentence would.</summary>
    [Test]
    public void TheTeaBushNamesItsSeasons()
    {
        Cell cell = TestAt.Of("settlement", 14, 33);
        game.Clear(game.Farm, TestAt.Of("settlement", 14, 34));
        MapObject bush = new() { Kind = ObjectKind.FruitTree, Item = "tea", Age = 10 };
        game.Farm.Objects[game.Farm.Index(cell)] = bush;
        game.Stand(player, TestAt.Of("settlement", 14, 34));

        game.Send(player, CommandKind.Interact, cell);

        game.Messages.ShouldContain("Nothing to pick now. This one bears in spring, summer and fall.");
    }

    /// <summary>The storyteller is told which dungeon floors there are to make things happen on.</summary>
    [Test]
    public void TheStorytellerIsToldTheFloorsOfTheDay()
    {
        game.World.Cleared.Add("barrowdoor");
        game.Services.Digest.World(game.Context).ShouldNotContain("\"barrow2\"");

        game.Services.Actions.Travel(game.Context, player, "barrow2", null);

        game.Services.Digest.World(game.Context).ShouldContain("\"floorsToday\":[\"barrow2\"]");
    }
}
