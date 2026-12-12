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

    /// <summary>One who drops out in the middle of a tune or a bite does not come back still at it.</summary>
    [Test]
    public void ComingBackDoesNotCarryOnWithWhatWasBeingDone()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState bo = game.State.Players["bo"];
        bo.Do(PlayerAct.Performing, 4);
        game.Simulation.Leave("bo");
        game.Run(10);
        game.Simulation.Join("Bo");

        bo.Act.ShouldBe(PlayerAct.None);
        bo.ActSeconds.ShouldBe(0);
    }

    /// <summary>A host who quits with a companion does not find them still tagging along in the loaded save.</summary>
    [Test]
    public void ACompanionHasGoneHomeWhenTheSaveIsLoaded()
    {
        TestGame game = new();
        game.Arrive("rowan");
        game.State.Villagers["rowan"].Following = game.Player.Id;

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        ISimulation simulation = game.Services.Simulations.Create(loaded);
        simulation.Join("Ada");
        simulation.Step(0.1f);

        loaded.Villagers["rowan"].Following.ShouldBeNull();
    }
}
