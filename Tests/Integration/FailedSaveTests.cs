namespace Markwardt.TownSim;

/// <summary>Tests of a host whose game cannot be saved.</summary>
internal sealed class FailedSaveTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();
    private TempFolder folder = null!;

    /// <summary>Makes an empty folder.</summary>
    [Setup]
    public void Setup()
        => folder = new TempFolder();

    /// <summary>Removes the folder.</summary>
    [Cleanup]
    public void Cleanup()
        => folder.Dispose();

    /// <summary>A save that cannot be written is told at the end of the day, and again as the game is left.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task AFailedSaveIsToldAndDoesNotThrow()
    {
        TestGame game = new();
        game.Simulation.Leave("ada");
        FakeDirector director = new();
        HostSession host = new(game.Simulation, director, null, services.Wire, services.Json, Blocked(), "town", "Ada", "ada-key");
        string told = "The game could not be saved. Check the disk and the saves folder.";

        host.Save().ShouldBeFalse();
        host.Trouble.ShouldBeEmpty();
        game.State.Phase = DayPhase.Evening;

        foreach (PlayerState player in game.State.Players.Values)
        {
            player.ReadyToMoveOn = true;
        }

        host.Update(0.1f);

        host.Update(0.1f).ShouldContain(happened => happened.Kind == SimEventKind.Toast && happened.Text == told);

        await host.DisposeAsync();
        host.Trouble.ShouldBe(told);
        director.Disposed.ShouldBeTrue("the rest is still closed");
    }

    /// <summary>A save that is written leaves no trouble.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task AGoodSaveLeavesNoTrouble()
    {
        TestGame game = new();
        game.Simulation.Leave("ada");
        SaveStore saves = new(services.Json, folder.Data);
        HostSession host = new(game.Simulation, new FakeDirector(), null, services.Wire, services.Json, saves, "town", "Ada", "ada-key");

        host.Save().ShouldBeTrue();
        await host.DisposeAsync();

        host.Trouble.ShouldBeEmpty();
        saves.Load("town").ShouldNotBeNull();
    }

    // The data folder is a file, so no folder of saves can be made in it.
    private SaveStore Blocked()
    {
        string path = Path.Combine(folder.Root, "taken");
        File.WriteAllText(path, "");
        return new SaveStore(services.Json, new DataFolder { Root = path });
    }
}
