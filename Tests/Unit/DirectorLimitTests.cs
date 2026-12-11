namespace Markwardt.TownSim;

/// <summary>Tests that the director's limits for a day belong to the world and the day.</summary>
internal sealed class DirectorLimitTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Saving and loading does not give the day's news back, but the next day does, and another game is its own.</summary>
    [Test]
    public void TheLimitsStayWithTheDay()
    {
        TestGame game = new();

        for (int news = 0; news < 4; news++)
        {
            game.Services.Director.Announce(game.Context, "News.").ShouldBe("Announced.");
        }

        game.Services.Director.Announce(game.Context, "More.").ShouldNotBe("Announced.");

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        game.Services.Director.Announce(new SimContext(loaded, game.Services.Catalog, new Random(1)), "More.").ShouldNotBe("Announced.");
        game.Services.Director.Announce(new TestGame().Context, "More.").ShouldBe("Announced.");

        game.Services.Days.Advance(game.Context, false);
        game.Services.Director.Announce(game.Context, "More.").ShouldBe("Announced.");
    }
}
