namespace Markwardt.TownSim;

/// <summary>Tests of dressing the characters of a save from before appearances.</summary>
internal sealed class AppearanceUpgradeTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>Each old look becomes the appearance made for it.</summary>
    [Test]
    public void OldPlayersTakeTheNearestLook()
    {
        GameState state = Old(game =>
        {
            foreach ((PlayerState player, int look) in game.State.Players.Values.Select((player, index) => (player, index)))
            {
                player.Look = look;
            }
        });

        state.Players.Values.ShouldAllBe(player => !player.Dressed);

        services.Upgrade.Apply(state);

        state.Players.Values.ShouldAllBe(player => player.Dressed);

        foreach ((PlayerState player, int look) in state.Players.Values.Select((player, index) => (player, index)))
        {
            player.Appearance.ShouldBe(Appearances.Farmer(look));
        }
    }

    /// <summary>Children are dressed in their parents' colouring, as the boy and the girl they were.</summary>
    [Test]
    public void OldChildrenTakeAfterTheirParents()
    {
        GameState state = Old(game =>
        {
            game.World.Children.Add(new ChildState { Id = 4, Name = "Pip", Player = "ada", Villager = "rowan", Look = 0 });
            game.World.Children.Add(new ChildState { Id = 5, Name = "Posy", Player = "ada", Villager = "rowan", Look = 1 });
        });

        services.Upgrade.Apply(state);

        ChildState boy = state.World.Children[0];
        ChildState girl = state.World.Children[1];
        boy.Dressed.ShouldBeTrue();
        boy.Appearance.Child.ShouldBeTrue();
        boy.Appearance.Gender.ShouldBe(Gender.Masculine);
        girl.Appearance.Gender.ShouldBe(Gender.Feminine);
        girl.Appearance.Child.ShouldBeTrue();
        boy.Appearance.ShouldBe(Appearances.Child(false, state.Players["ada"].Appearance, services.Catalog.Villager("rowan")!.Look, 4));
    }

    /// <summary>A traveller already at a table is given the look of their kind.</summary>
    [Test]
    public void OldDinersAreDressed()
    {
        GameState state = Old(game =>
        {
            game.State.Supper.Diners.Add(new DinerState { Id = 3, Name = "A pilgrim", Sprite = "char_pilgrim" });
            game.State.Supper.Diners.Add(new DinerState { Id = 4, Villager = "rowan", Name = "Rowan" });
        });

        services.Upgrade.Apply(state);

        DinerState pilgrim = state.Supper.Diners[0];
        pilgrim.Dressed.ShouldBeTrue();
        pilgrim.Appearance.ShouldBe(Appearances.Diner(services.Catalog.SupperGuests.Single(guest => guest.Sprite == "char_pilgrim").Look, 3));
        state.Supper.Diners[1].Dressed.ShouldBeFalse();
    }

    /// <summary>Dressing is done once: a look chosen since is never put back, and loading the same save again changes nothing.</summary>
    [Test]
    public void ALookChosenIsLeftAlone()
    {
        GameState state = Old(_ => { });
        services.Upgrade.Apply(state);
        PlayerState player = state.Players.Values.First();
        player.Appearance = new Appearance { Hair = 15, Top = 11 };

        services.Upgrade.Apply(state);

        player.Appearance.ShouldBe(new Appearance { Hair = 15, Top = 11 });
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

    /// <summary>A world loaded for play dresses its old characters before anyone moves.</summary>
    [Test]
    public void RunningAnOldSaveDressesIt()
    {
        GameState state = Old(game => game.State.Players.Values.First().Look = 5);

        ISimulation simulation = services.Simulations.Create(state);

        simulation.Join("Ada").Appearance.ShouldBe(Appearances.Farmer(5));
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
