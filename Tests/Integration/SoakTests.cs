namespace Markwardt.TownSim;

/// <summary>Tests that many days of play, whatever is done in them, leave the game sound.</summary>
internal sealed class SoakTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Farmers who do anything at all, day after day, break nothing. Setting SOAK_FIRST, SOAK_COUNT and SOAK_DAYS plays other and longer games.</summary>
    [Test]
    public void ManyDaysOfRandomPlayKeepTheGameSound()
    {
        int first = int.TryParse(OS.GetEnvironment("SOAK_FIRST"), out int from) ? from : 1;
        int count = int.TryParse(OS.GetEnvironment("SOAK_COUNT"), out int many) ? many : 2;
        int days = int.TryParse(OS.GetEnvironment("SOAK_DAYS"), out int length) ? length : 3;
        List<string> faults = [];
        HashSet<CommandKind> done = [];

        for (int seed = first; seed < first + count; seed++)
        {
            SoakWorld world = new(seed);
            world.Play(days, 260);
            done.UnionWith(world.Done.Keys);
            faults.AddRange(world.Faults.Select(fault => $"seed {seed}: {fault}"));
            GD.Print($"Soaked seed {seed}: {world.Faults.Count} faults.");

            foreach (string fault in world.Faults)
            {
                GD.Print($"seed {seed}: {(fault.Length > 1200 ? fault[..1200] : fault)}");
            }
        }

        done.ShouldContain(CommandKind.Use, "the soak must really use things");
        done.ShouldContain(CommandKind.Interact, "the soak must really interact");
        done.ShouldContain(CommandKind.Craft, "the soak must really craft");
        done.ShouldContain(CommandKind.ChestPut, "the soak must really use chests");
        faults.ShouldBeEmpty(string.Join("\n", faults.Take(10).Select(fault => fault.Length > 600 ? fault[..600] : fault)));
    }
}
