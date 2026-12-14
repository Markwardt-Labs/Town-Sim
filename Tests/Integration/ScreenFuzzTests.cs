namespace Markwardt.TownSim;

/// <summary>
/// A game screen used at random with keys, gamepad and mouse while the game changes underneath it.
/// Setting FUZZ_FIRST, FUZZ_COUNT and FUZZ_STEPS plays other and longer runs.
/// </summary>
internal sealed class ScreenFuzzTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Nothing that is pressed or happens throws, strands a player in a panel, sends input two ways, leaves a page out of date or leaks nodes.</summary>
    /// <returns>A task for the runs.</returns>
    [Test]
    [Timeout(600000)]
    public async Task TheGameScreenSurvivesRandomUse()
    {
        List<string> faults = [];
        int first = Setting("FUZZ_FIRST", 1);

        for (int seed = first; seed < first + Setting("FUZZ_COUNT", 1); seed++)
        {
            using ScreenFuzz fuzz = new(screens, TestScene, seed);
            await fuzz.Play(Setting("FUZZ_STEPS", 700));
            faults.AddRange(fuzz.Faults.Select(fault => $"seed {seed}: {fault}"));
        }

        foreach (string fault in faults)
        {
            GD.Print(fault);
        }

        faults.ShouldBeEmpty(string.Join("\n\n", faults.Take(5)));
    }

    /// <summary>The same for the title screen, the character creator and the coming and going of games, while games fail to start, hosts are lost and files cannot be written.</summary>
    /// <returns>A task for the runs.</returns>
    [Test]
    [Timeout(600000)]
    public async Task TheTitleScreensSurviveRandomUse()
    {
        List<string> faults = [];
        int first = Setting("FUZZ_FIRST", 1);

        for (int seed = first; seed < first + Setting("FUZZ_COUNT", 1); seed++)
        {
            TitleFuzz fuzz = new(screens, TestScene, seed);
            await fuzz.Play(Setting("FUZZ_STEPS", 700));
            faults.AddRange(fuzz.Faults.Select(fault => $"seed {seed}: {fault}"));
        }

        foreach (string fault in faults)
        {
            GD.Print(fault);
        }

        faults.ShouldBeEmpty(string.Join("\n\n", faults.Take(5)));
    }

    /// <summary>The runs above can see the errors they look for.</summary>
    [Test]
    public void AnErrorTheEngineReportsIsCaught()
    {
        ErrorCatcher errors = new();

        GD.PushError("Raised on purpose, to show that it is caught.");

        errors.Errors.ShouldHaveSingleItem().ShouldContain("Raised on purpose");
        errors.Clear();
        errors.Errors.ShouldBeEmpty();
    }

    private int Setting(string name, int otherwise)
        => int.TryParse(OS.GetEnvironment(name), out int set) ? set : otherwise;
}
