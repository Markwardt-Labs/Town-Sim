namespace Markwardt.TownSim;

/// <summary>Tests that the director's limits for a day do not follow into another game.</summary>
internal sealed class DirectorLimitTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A new director starts with the day's news unspent.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ANewGameStartsTheLimitsAfresh()
    {
        TestGame game = new();

        for (int news = 0; news < 4; news++)
        {
            game.Services.Director.Announce(game.Context, "News.").ShouldBe("Announced.");
        }

        game.Services.Director.Announce(game.Context, "More.").ShouldNotBe("Announced.");

        await using IStoryDirector director = new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, game.Services.Director,
            new IAiStoryteller.Factory(new FakePrompter(), game.Services.Director, game.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, "unused");

        game.Services.Director.Announce(game.Context, "More.").ShouldBe("Announced.");
    }
}
