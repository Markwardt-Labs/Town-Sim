namespace Markwardt.TownSim;

/// <summary>Tests that a late, busy game saved to disk comes back as it was.</summary>
internal sealed class SaveLoadTests(Node testScene) : TestClass(testScene)
{
    /// <summary>What is read back is what was written, taking it up again changes only what nobody is in the middle of any more, and taking the same save up twice plays on alike.</summary>
    [Test]
    [Timeout(120000)]
    public void ALateGameComesBackAsItWasLeft()
    {
        TestServices services = new();
        using TempFolder folder = new();
        SaveStore saves = new(services.Json, folder.Data);
        using SoakWorld world = new(int.TryParse(OS.GetEnvironment("SOAK_FIRST"), out int seed) ? seed : 4);
        world.Play(2, 120);
        world.Faults.ShouldBeEmpty(string.Join("\n", world.Faults.Take(5)));

        saves.Save("late", world.Game);
        GameState loaded = saves.Load("late").ShouldNotBeNull();
        string written = services.Json.Write(world.Game);
        services.Json.Write(loaded).ShouldBe(written);

        services.Simulations.Create(loaded);
        List<string> changed = [];
        Differ(JsonNode.Parse(written), JsonNode.Parse(services.Json.Write(loaded)), "", changed);

        // Farmers are no longer at the game, so nobody is talking, at table, out on a walk or half way through anything.
        string[] passing = ["Connected", "Conversation", "Hooked", "InMenu", "ReadyToMoveOn", "Dash", "Act", "ActSeconds", "Activity"];
        changed.Where(path => !(path.Split('.') is ["Players", _, string member, ..] && passing.Contains(member))
            && !(path.Split('.') is ["Villagers", _, "Following" or "FollowingSince" or "Map" or "X" or "Y" or "Moving" or "Schedule", ..])
            && !path.StartsWith("Matches", StringComparison.Ordinal) && !path.StartsWith("Arena", StringComparison.Ordinal) && !path.StartsWith("Enemies", StringComparison.Ordinal))
            .ShouldBeEmpty();

        string first = Played(services, written);
        Played(services, written).ShouldBe(first);
    }

    // A while of the loaded game with its first farmer walking about.
    private string Played(TestServices services, string saved)
    {
        ISimulation simulation = services.Simulations.Create(services.Json.Read<GameState>(saved));
        string player = simulation.Context.State.Players.Keys.First();
        simulation.Resume(player, "key " + player);
        simulation.Apply(player, new PlayerCommand { Kind = CommandKind.Move, X = 1 });

        for (int step = 0; step < 600; step++)
        {
            simulation.Step(0.1f);
            simulation.Context.Events.Clear();
        }

        return services.Json.Write(simulation.Context.State);
    }

    private void Differ(JsonNode? before, JsonNode? after, string path, List<string> changed)
    {
        if (before is JsonObject mine && after is JsonObject other)
        {
            foreach (string key in mine.Select(pair => pair.Key).Union(other.Select(pair => pair.Key)))
            {
                Differ(mine[key], other[key], path.Length > 0 ? $"{path}.{key}" : key, changed);
            }
        }
        else if (before is JsonArray list && after is JsonArray copied && list.Count == copied.Count)
        {
            for (int index = 0; index < list.Count; index++)
            {
                Differ(list[index], copied[index], $"{path}.{index}", changed);
            }
        }
        else if (before?.ToJsonString() != after?.ToJsonString())
        {
            changed.Add(path);
        }
    }
}
