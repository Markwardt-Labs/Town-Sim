namespace Markwardt.TownSim;

/// <summary>Tests of what the storyteller may make happen in the highlands.</summary>
internal sealed class HighlandsEncounterTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private MapState highlands = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        highlands = game.State.Maps["highlands"];
        game.Services.Director.NewDay();
    }

    /// <summary>Nothing happens up there before the rockfall is cleared.</summary>
    [Test]
    public void TheHighlandsStartCutOff()
    {
        Encounter("monsters").ShouldBe("The highlands are still cut off.");
    }

    /// <summary>Monsters up there are rams.</summary>
    [Test]
    public void MonstersAreRams()
    {
        game.World.Cleared.Add("rockfall");
        int rams = game.State.Enemies.Count(enemy => enemy.Kind == "ram");

        Encounter("monsters").ShouldBe("It happened.");

        game.State.Enemies.Count(enemy => enemy.Kind == "ram" && enemy.Map == "highlands").ShouldBe(rams + 2);
    }

    /// <summary>Forage up there is alpine, and really appears.</summary>
    [Test]
    public void ForageAppears()
    {
        game.World.Cleared.Add("rockfall");
        highlands.Objects.Clear();

        Encounter("forage").ShouldBe("It happened.");

        highlands.Objects.Count.ShouldBe(4);
        highlands.Objects.Values.ShouldAllBe(found => found.Item == "edelweiss" || found.Item == "cloudberry");
    }

    /// <summary>Treasure and meteors land up there too.</summary>
    [Test]
    public void TreasureAndMeteorsLand()
    {
        game.World.Cleared.Add("rockfall");
        highlands.Objects.Clear();

        Encounter("treasure");
        Encounter("meteor");

        highlands.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure).ShouldBe(1);
        highlands.Objects.Values.Count(found => found.Kind == ObjectKind.Ore).ShouldBe(2);
    }

    /// <summary>Bounties may ask for rams and hawks once the way is open.</summary>
    [Test]
    public void RamsAndHawksBecomePrey()
    {
        game.Arrive("rowan");
        game.Services.Director.PostBounty(game.Context, "rowan", "ram", 2, "x").ShouldNotBe("Posted.");
        game.World.Cleared.Add("rockfall");

        game.Services.Director.PostBounty(game.Context, "rowan", "ram", 2, "x").ShouldBe("Posted.");
    }

    private string Encounter(string kind)
        => game.Services.Director.Encounter(game.Context, kind, "highlands", 2, "");
}
