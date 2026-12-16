namespace Markwardt.TownSim;

internal sealed class RecitalTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell harp = TestAt.Of("settlement", 30, 30);
    private readonly Cell piano = TestAt.Of("settlement", 32, 30);
    private readonly Cell drum = TestAt.Of("settlement", 31, 32);

    [Test]
    public void PlayingAnInstrumentSoundsItAndOccupiesThePlayer()
    {
        TestGame game = Set();

        Interact(game, harp);

        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Sound && happened.Text == "tune_harp").ShouldBe(1);
        game.Player.Act.ShouldBe(PlayerAct.Performing);
    }

    [Test]
    public void OnePlayerPlaysOneHandInstrumentAtATime()
    {
        TestGame game = Set();

        Interact(game, harp);
        Interact(game, harp);
        Interact(game, piano);

        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Sound && happened.Text.StartsWith("tune_", StringComparison.Ordinal)).ShouldBe(1);

        game.Run(5);
        Interact(game, piano);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Text == "tune_piano");
    }

    [Test]
    public void WalkingOffStopsAnInstrument()
    {
        TestGame game = Set();
        Interact(game, harp);

        game.Walk(game.Player, 0, 1);
        game.Run(0.2f);

        game.Player.Act.ShouldBe(PlayerAct.None);
        game.State.Sounding.ShouldBeEmpty();
    }

    [Test]
    public void MusicDoesNotCarryIntoAnotherGame()
    {
        TestGame game = Set();
        Interact(game, harp);
        game.State.Sounding.ShouldHaveSingleItem();

        SimContext other = new(game.Services.Simulations.NewWorld(9), game.Services.Catalog, new Random(9));
        game.Services.Recital.Play(other, game.Player, other.State.MapOf("settlement")!, harp, new MapObject { Kind = ObjectKind.Placed, Item = "harp" });

        other.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Text == "tune_harp");
        game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State)).Sounding.ShouldBeEmpty();
        game.Run(5);
        game.State.Sounding.ShouldBeEmpty();
    }

    [Test]
    public void ThreeKindsSoundingTogetherMakeABand()
    {
        TestGame game = Set("Ada", "Ben", "Cy");

        Interact(game, harp, "Ada");
        game.World.Total("bands").ShouldBe(0);
        Interact(game, piano, "Ben");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "revel");
        Interact(game, drum, "Cy");

        game.World.Total("bands").ShouldBe(1);
        game.Messages.ShouldContain("A whole band! Feet are tapping.");
    }

    [Test]
    public void ANeighborInEarshotWarmsToTheMusicOnceADay()
    {
        TestGame game = Set();
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Map = game.Player.Map;
        (rowan.X, rowan.Y) = (harp.X + 2.5f, harp.Y + 0.5f);

        Interact(game, harp);
        int points = game.Player.Relationship("rowan").Points;
        points.ShouldBeGreaterThan(0);
        game.Player.Serenaded.ShouldBe(game.World.Day);

        game.Context.Events.Clear();
        rowan.Bubble = "";
        game.Simulation.Step(5);
        rowan.Map = game.Player.Map;
        (rowan.X, rowan.Y) = (harp.X + 2.5f, harp.Y + 0.5f);
        Interact(game, harp);

        game.Player.Relationship("rowan").Points.ShouldBe(points);
    }

    private TestGame Set(params string[] players)
    {
        TestGame game = new(7, players);
        game.Clear(game.Farm, harp, 6);
        game.Farm.Objects[game.Farm.Index(harp)] = new MapObject { Kind = ObjectKind.Placed, Item = "harp" };
        game.Farm.Objects[game.Farm.Index(piano)] = new MapObject { Kind = ObjectKind.Placed, Item = "piano" };
        game.Farm.Objects[game.Farm.Index(drum)] = new MapObject { Kind = ObjectKind.Placed, Item = "hand_drum" };
        return game;
    }

    private void Interact(TestGame game, Cell cell, string? name = null)
    {
        PlayerState player = name is null ? game.Player : game.State.Players.Values.First(found => found.Name == name);
        game.Stand(player, new Cell(cell.X, cell.Y + 1));
        game.Send(player, CommandKind.Interact, cell);
    }
}
