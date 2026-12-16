namespace Markwardt.TownSim;

/// <summary>Tests of dressing the characters of a save from before appearances.</summary>
internal sealed class AppearanceUpgradeTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>Dressing is done once: a look chosen since is never put back, and loading the same save again changes nothing.</summary>
    [Test]
    public void ALookChosenIsLeftAlone()
    {
        GameState state = Old(_ => { });
        services.Upgrade.Apply(state);
        PlayerState player = state.Players.Values.First();
        player.Appearance = new Appearance { Hair = 15, Outfit = 7 };

        services.Upgrade.Apply(state);

        player.Appearance.ShouldBe(new Appearance { Hair = 15, Outfit = 7 });
    }

    /// <summary>A save written now carries every look, and is not touched when it is loaded.</summary>
    [Test]
    public void ACurrentSaveKeepsItsLooks()
    {
        TestGame game = new(3, "Ada", "Bo");
        string written = services.Json.Write(game.State);
        GameState read = services.Json.Read<GameState>(written);

        read.Players.Values.ShouldAllBe(player => player.Dressed);
        services.Json.Read<GameState>(written).Players["bo"].Appearance.ShouldBe(game.State.Players["bo"].Appearance);

        services.Upgrade.Apply(read);

        services.Json.Write(read).ShouldBe(written);
    }

    private GameState Old(Action<TestGame> prepare)
    {
        TestGame game = new(9, "Ada", "Bo", "Cy");
        prepare(game);
        System.Text.Json.Nodes.JsonNode root = System.Text.Json.Nodes.JsonNode.Parse(services.Json.Write(game.State))!;

        foreach (System.Text.Json.Nodes.JsonNode? node in Nodes(root).ToList())
        {
            if (node is System.Text.Json.Nodes.JsonObject made)
            {
                made.Remove("Appearance");
            }
        }

        return services.Json.Read<GameState>(root.ToJsonString());
    }

    private IEnumerable<System.Text.Json.Nodes.JsonNode?> Nodes(System.Text.Json.Nodes.JsonNode root)
    {
        foreach (System.Text.Json.Nodes.JsonNode? player in root["Players"]!.AsObject().Select(pair => pair.Value))
        {
            yield return player;
        }

        foreach (System.Text.Json.Nodes.JsonNode? child in root["World"]!["Children"]!.AsArray())
        {
            yield return child;
        }

        foreach (System.Text.Json.Nodes.JsonNode? diner in root["Supper"]!["Diners"]!.AsArray())
        {
            yield return diner;
        }
    }
}
