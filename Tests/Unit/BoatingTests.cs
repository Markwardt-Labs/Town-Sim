namespace Markwardt.TownSim;

/// <summary>Tests of the rowboat and what drifts within its reach.</summary>
internal sealed class BoatingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell water = new(38, 41);
    private readonly Cell bank = new(35, 41);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player at the settlement's pond with the boat in hand.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Farm.GroundAt(water).ShouldBe(Ground.Water);
        game.Clear(game.Farm, bank, 2);
        game.Clear(game.Farm, water, 4);
        game.Stand(player, bank);
        player.Facing = Direction.Right;
        game.Hold(player, "rowboat");
    }

    /// <summary>The boat goes on the water ahead, is rowed about it, and lands again.</summary>
    [Test]
    public void TheBoatIsLaunchedRowedAndLanded()
    {
        game.Use(player, water);
        player.Afloat.ShouldBeTrue();
        game.Farm.GroundAt(Under()).ShouldBe(Ground.Water);

        float from = player.X;
        game.Walk(player, 1, 0);
        game.Run(0.5f);
        game.Walk(player, -1, 0);
        game.Run(5);
        game.Walk(player, 0, 0);
        game.Farm.GroundAt(Under()).ShouldBe(Ground.Water);
        player.X.ShouldBeLessThan(from + 0.1f);

        game.Use(player, bank);
        player.Afloat.ShouldBeFalse();
        game.Farm.GroundAt(Under()).ShouldNotBe(Ground.Water);
        player.Inventory.CountOf("rowboat").ShouldBe(1);
    }

    /// <summary>Using it away from water says so, and in it other things wait for the shore.</summary>
    [Test]
    public void TheBoatKeepsToWaterAndItsRowerToTheBoat()
    {
        game.Clear(game.Farm, new Cell(20, 20), 4);
        game.Stand(player, new Cell(20, 20));
        game.Use(player, new Cell(21, 20));
        player.Afloat.ShouldBeFalse();
        game.Messages.ShouldContain("There is no water here to launch a boat on.");

        game.Stand(player, bank);
        game.Use(player, water);
        game.Hold(player, "hoe");
        game.Use(player, bank);
        game.Messages.ShouldContain("Row ashore first.");
        game.Farm.Soil.ContainsKey(game.Farm.Index(bank)).ShouldBeFalse();

        game.Send(player, CommandKind.Mount);
        player.Afloat.ShouldBeFalse();
        player.Mounted.ShouldBeFalse();
    }

    /// <summary>Interacting with the bank steps ashore, and travelling leaves the boat behind.</summary>
    [Test]
    public void SteppingAshoreAndTravellingLeaveTheWater()
    {
        game.Use(player, water);
        game.Send(player, CommandKind.Interact, bank);
        player.Afloat.ShouldBeFalse();

        game.Use(player, water);
        player.Afloat.ShouldBeTrue();
        game.Services.Actions.Travel(game.Context, player, "forest", new Cell(3, 3));
        player.Afloat.ShouldBeFalse();
    }

    /// <summary>A rower knocked out washes up on the bank, not standing on the water.</summary>
    [Test]
    public void AKnockedOutRowerWashesAshore()
    {
        game.Use(player, water);
        player.Health = 1;
        game.State.Enemies.Add(new EnemyState { Id = 900, Kind = "slime", Map = "settlement", X = player.X, Y = player.Y, Health = 99 });
        game.Simulation.Step(0.1f);

        player.Activity.ShouldBe(PlayerActivity.Downed);
        player.Afloat.ShouldBeFalse();
        game.Farm.GroundAt(Under()).ShouldNotBe(Ground.Water);
    }

    /// <summary>What floats is gathered by rowing to it, and counts toward the town's tally.</summary>
    [Test]
    public void FloatingFindsAreGatheredByRowingToThem()
    {
        game.Use(player, water);
        Cell near = Under();
        game.Farm.Objects[game.Farm.Index(near)] = new MapObject { Kind = ObjectKind.Forage, Item = "water_lily", Health = 1 };

        game.Walk(player, 1, 0);
        game.Run(0.1f);
        game.Walk(player, 0, 0);

        player.Inventory.CountOf("water_lily").ShouldBe(1);
        game.World.Total("drifted").ShouldBe(1);
        player.Afloat.ShouldBeTrue();
    }

    /// <summary>A line cast from the boat is taken sooner than one from the bank.</summary>
    [Test]
    public void FishBiteSoonerFromTheBoat()
    {
        float Wait(bool boat)
        {
            TestGame other = new();
            PlayerState angler = other.Player;
            other.Clear(other.Farm, bank, 2);
            other.Stand(angler, bank);
            angler.Facing = Direction.Right;

            if (boat)
            {
                other.Hold(angler, "rowboat");
                other.Use(angler, water);
            }

            other.Hold(angler, "rod");
            other.Send(angler, CommandKind.Use, new Cell((int)angler.X + 2, (int)angler.Y));
            angler.Activity.ShouldBe(PlayerActivity.Casting);
            return angler.ActivitySeconds;
        }

        Wait(true).ShouldBeLessThan(Wait(false));
    }

    /// <summary>Each day a few things drift in far from any bank, and never more than a handful.</summary>
    [Test]
    public void FindsDriftOnOpenWater()
    {
        game.Hold(player, null);

        for (int day = 0; day < 8; day++)
        {
            game.Sleep();
        }

        int found = 0;

        foreach (MapState map in game.State.Maps.Values.Where(map => !map.IsIndoors))
        {
            List<Cell> adrift = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Forage && map.GroundAt(map.CellAt(pair.Key)) == Ground.Water).Select(pair => map.CellAt(pair.Key))];
            adrift.Count.ShouldBeLessThanOrEqualTo(5);
            found += adrift.Count;

            foreach (Cell cell in adrift)
            {
                map.GroundAt(new Cell(cell.X - 2, cell.Y)).ShouldBe(Ground.Water);
                map.GroundAt(new Cell(cell.X + 2, cell.Y)).ShouldBe(Ground.Water);
                map.GroundAt(new Cell(cell.X, cell.Y - 2)).ShouldBe(Ground.Water);
                map.GroundAt(new Cell(cell.X, cell.Y + 2)).ShouldBe(Ground.Water);
            }
        }

        found.ShouldBeGreaterThan(0);
    }

    /// <summary>Nobody is asked for what floats until there is a boat to fetch it in.</summary>
    [Test]
    public void FloatingFindsAreOnlyAskedForOnceThereIsABoat()
    {
        IProvisions provisions = game.Services.Provisions;

        provisions.Requestable(game.Context, "watercress").ShouldBeTrue();
        provisions.Requestable(game.Context, "water_lily").ShouldBeFalse();

        player.Inventory[11] = null;

        provisions.Requestable(game.Context, "watercress").ShouldBeFalse();
    }

    /// <summary>A rower may land beyond a closed way, but the road on stays shut until the way is cleared.</summary>
    [Test]
    public void TheBoatDoesNotCarryAnyonePastAClosedWay()
    {
        foreach ((string from, string to, string obstacle) in new[] { ("river", "coast", "causeway"), ("coast", "isle", "skiff"), ("coast", "dunes", "dunegate"), ("isle", "volcano", "craterpath") })
        {
            MapState map = game.State.Maps[from];
            Warp way = map.Warps.First(warp => warp.Map == to);
            game.Stand(player, way.From, from);
            game.Walk(player, 0.01f, 0);
            game.Run(0.1f);
            game.Run(0.1f);
            game.Walk(player, 0, 0);
            player.Map.ShouldBe(from);
            game.Messages.ShouldContain("The way there is still closed.");
            game.Context.Events.Clear();

            game.World.Cleared.Add(obstacle);
            game.Walk(player, 0.01f, 0);
            game.Run(0.1f);
            game.Walk(player, 0, 0);
            player.Map.ShouldBe(to);
        }

    }

    private Cell Under()
        => new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));
}
