namespace Markwardt.TownSim;

/// <summary>Tests of what the storyteller leaves unsaid, and of where the journal says slimes are.</summary>
internal sealed class BugHuntTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A request or bounty posted without words still says what is wanted, on the board and in a talk.</summary>
    [Test]
    public void AWordlessNoticeStillSaysWhatIsWanted()
    {
        game.Arrive("rowan", "sable");

        game.Services.Director.PostRequest(game.Context, "rowan", "wood", 5, null!).ShouldBe("Posted.");
        game.Services.Director.PostBounty(game.Context, "sable", "slime", 3, " \n ").ShouldBe("Posted.");

        game.World.Requests[0].Text.ShouldContain("wood x5");
        game.World.Requests[1].Text.ShouldContain("slimes");
        TalkRequest request = new() { Player = player.Id, Villager = "rowan", Said = "Do you need anything?", Ticket = 1 };
        game.Services.Scripted.Talk(game.Context, request).Line.ShouldContain("wood x5");
    }

    /// <summary>A letter with no sender and a festival with no invitation are not left with a gap where the words go.</summary>
    [Test]
    public void AWordlessLetterAndFestivalAreFilledIn()
    {
        game.Arrive("rowan", "marigold");

        game.Services.Director.SendLetter(game.Context, "  ", "Hello.", null).ShouldBe("Sent.");
        game.Services.Director.Festival(game.Context, "Plum Night", null!).ShouldStartWith("Declared.");

        game.World.Letters[^1].From.ShouldBe("A neighbor");
        game.Messages.ShouldContain("Plum Night: Everyone is welcome this evening.");
    }

    /// <summary>The journal does not send a farmer looking for slimes on a farm that a warden keeps them off.</summary>
    [Test]
    public void TheSlimeHintAllowsForTheWarden()
        => game.Services.Catalog.Slimes.Single(slime => slime.Id == "green").Hint.ShouldContain("warden");

    /// <summary>What the storyteller washes up on a beach lands on its sand.</summary>
    [Test]
    public void ForageLandsOnTheBeach()
    {
        MapState coast = game.State.MapOf("coast")!;
        game.World.Cleared.UnionWith(game.Services.Catalog.Obstacles.Select(obstacle => obstacle.Id));

        for (int wave = 0; wave < 5; wave++)
        {
            game.Services.Director.Encounter(game.Context, "forage", "coast", 5, "");
        }

        coast.Objects.Where(pair => pair.Value.Kind == ObjectKind.Forage).ShouldContain(pair => coast.AreaAt(coast.CellAt(pair.Key)) == "coast" && coast.GroundAt(coast.CellAt(pair.Key)) == Ground.Sand);
    }
}
