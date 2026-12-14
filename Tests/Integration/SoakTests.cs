namespace Markwardt.TownSim;

/// <summary>Tests that many days of play, whatever is done in them, leave the game sound.</summary>
internal sealed class SoakTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Farmers who do anything at all, day after day, break nothing. Setting SOAK_FIRST, SOAK_COUNT and SOAK_DAYS plays other and longer games.</summary>
    [Test]
    public void ManyDaysOfRandomPlayKeepTheGameSound()
    {
        (HashSet<CommandKind> done, List<string> faults) = Soak(false, 2, 2, 260);

        done.ShouldContain(CommandKind.Use, "the soak must really use things");
        done.ShouldContain(CommandKind.Interact, "the soak must really interact");
        done.ShouldContain(CommandKind.Craft, "the soak must really craft");
        done.ShouldContain(CommandKind.ChestPut, "the soak must really use chests");
        faults.ShouldBeEmpty(Told(faults));
    }

    /// <summary>A friend who joins sees the same game as the host after everything done. The same settings play other and longer games.</summary>
    [Test]
    public void AJoinedFriendSeesEverythingThatIsDone()
    {
        (HashSet<CommandKind> done, List<string> faults) = Soak(true, 1, 1, 160);

        done.ShouldContain(CommandKind.Use, "the soak must really use things");
        faults.ShouldBeEmpty(Told(faults));
    }

    private (HashSet<CommandKind> Done, List<string> Faults) Soak(bool shared, int count, int days, int turns)
    {
        int first = Setting("SOAK_FIRST", 1);
        List<string> faults = [];
        HashSet<CommandKind> done = [];

        for (int seed = first; seed < first + Setting("SOAK_COUNT", count); seed++)
        {
            using SoakWorld world = new(seed, shared);
            world.Play(Setting("SOAK_DAYS", days), turns);
            done.UnionWith(world.Done.Keys);
            faults.AddRange(world.Faults.Select(fault => $"seed {seed}: {fault}"));
            GD.Print($"Soaked seed {seed}{(shared ? " with a friend" : "")}: {world.Faults.Count} faults, game {world.Mark}.");

            foreach (string fault in world.Faults)
            {
                GD.Print($"seed {seed}: {(fault.Length > 1200 ? fault[..1200] : fault)}");
            }
        }

        return (done, faults);
    }

    private int Setting(string name, int otherwise)
        => int.TryParse(OS.GetEnvironment(name), out int set) ? set : otherwise;

    private string Told(List<string> faults)
        => string.Join("\n", faults.Take(10).Select(fault => fault.Length > 600 ? fault[..600] : fault));
}
