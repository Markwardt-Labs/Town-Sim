namespace Markwardt.TownSim;

/// <summary>Tests of coming back to a game for the character made there before.</summary>
internal sealed class RejoinTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A name cut off in the middle of an emoji still finds its character in the loaded save.</summary>
    [Test]
    public void ALongNameWithAnEmojiKeepsItsCharacter()
    {
        TestGame game = new();
        string name = "abcdefghijklmno\U0001F600";
        PlayerState first = game.Simulation.Join(name, "key");
        game.Simulation.Leave(first.Id);

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        int players = loaded.Players.Count;
        PlayerState again = game.Services.Simulations.Create(loaded).Join(name, "key");

        loaded.Players.Count.ShouldBe(players);
        again.Name.ShouldBe("abcdefghijklmno");
    }
}
