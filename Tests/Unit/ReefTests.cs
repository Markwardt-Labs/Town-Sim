namespace Markwardt.TownSim;

/// <summary>Tests the sunken reef: getting down, breathing, what lives there and what older saves get.</summary>
internal sealed class ReefTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world with the sailboat mended and the island's monkeys gone.</summary>
    [Setup]
    public void Start()
    {
        game = new TestGame();
        game.World.Cleared.Add("skiff");
        game.State.Enemies.Clear();
    }

    /// <summary>The raft off the island lets nobody down without a helmet.</summary>
    [Test]
    public void DivingNeedsTheHelmet()
    {
        PlayerState player = game.Player;
        Cell pier = game.State.Maps["isle"].Places["surface"];
        game.Stand(player, pier, "isle");
        game.Send(player, CommandKind.Interact, new Cell(pier.X - 1, pier.Y));

        player.Map.ShouldBe("isle");
        game.State.CanDive.ShouldBeFalse();

        Dive(player);

        player.Map.ShouldBe("reef");
        game.State.CanDive.ShouldBeTrue();
    }

    /// <summary>Air runs down on the sea floor and comes back beside a vent.</summary>
    [Test]
    public void VentsTopUpTheAir()
    {
        PlayerState player = game.Player;
        Dive(player);
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(21, 10), "reef");

        game.Run(20);
        player.Air.ShouldBe(player.AirLimit - 20, 0.5f);

        game.Stand(player, new Cell(18, 7), "reef");
        game.Run(2);

        player.AirUsed.ShouldBe(0);
    }

    /// <summary>Running out of air costs some health and nothing else, and never knocks anyone down.</summary>
    [Test]
    public void RunningOutHaulsTheDiverUp()
    {
        PlayerState player = game.Player;
        Dive(player);
        game.State.Enemies.Clear();
        game.Context.Give(player, "pearl", 3);
        game.Stand(player, new Cell(21, 10), "reef");
        player.Health = 10;

        game.Run(player.AirLimit + 1);

        player.Map.ShouldBe("isle");
        new Cell((int)player.X, (int)(player.Y - 0.1f)).ShouldBe(game.State.Maps["isle"].Places["surface"]);
        player.Health.ShouldBe(1);
        player.Activity.ShouldNotBe(PlayerActivity.Downed);
        player.AirUsed.ShouldBe(0);
        player.Inventory.CountOf("pearl").ShouldBe(3);
        player.Inventory.CountOf("diving_helmet").ShouldBe(1);
    }

    /// <summary>A pearl ring gives a longer breath.</summary>
    [Test]
    public void ThePearlRingStretchesTheAir()
    {
        PlayerState player = game.Player;
        float bare = player.AirLimit;
        player.Ring = "pearl_ring";

        player.AirLimit.ShouldBeGreaterThan(bare * 1.4f);
    }

    /// <summary>Each diver breathes their own air, and one up on the island loses none.</summary>
    [Test]
    public void EachDiverHasTheirOwnAir()
    {
        game = new TestGame(7, "Ada", "Ben");
        game.World.Cleared.Add("skiff");
        game.State.Enemies.Clear();
        PlayerState ada = game.State.Players["ada"];
        PlayerState ben = game.State.Players["ben"];
        Dive(ada);
        game.Stand(ada, new Cell(21, 10), "reef");
        game.Stand(ben, new Cell(10, 19), "isle");
        game.State.Enemies.Clear();

        game.Run(10);

        ada.AirUsed.ShouldBe(10, 0.5f);
        ben.AirUsed.ShouldBe(0);
    }

    /// <summary>A night's sleep brings a diver home with a full breath.</summary>
    [Test]
    public void TheDayEndsWithFullAir()
    {
        PlayerState player = game.Player;
        Dive(player);
        game.State.Enemies.Clear();
        player.AirUsed = 30;

        game.State.Minutes = 1559.9f;
        game.Run(2);

        player.Map.ShouldBe("home");
        player.AirUsed.ShouldBe(0);
    }

    /// <summary>Nothing is set down, set off or played under the sea.</summary>
    [Test]
    public void NothingStaysPutUnderwater()
    {
        PlayerState player = game.Player;
        Dive(player);
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(21, 10), "reef");
        MapState reef = game.State.Maps["reef"];
        Cell ahead = new(21, 11);

        game.Hold(player, "waystone");
        game.Use(player, ahead);
        game.Hold(player, "bomb");
        game.Use(player, ahead);

        reef.ObjectAt(ahead).ShouldBeNull();
        game.State.Bombs.ShouldBeEmpty();
        player.Inventory.CountOf("bomb").ShouldBe(1);
    }

    /// <summary>Pets wait on the pier for a diver.</summary>
    [Test]
    public void PetsWaitOnThePier()
    {
        PlayerState player = game.Player;
        PetState dog = new() { Id = 900, Kind = "dog", Name = "Bracken", Map = "isle", Follows = player.Id };
        game.State.Pets.Add(dog);

        Dive(player);
        game.State.Enemies.Clear();
        game.Run(1);

        dog.Map.ShouldBe("isle");
    }

    /// <summary>The generated reef can be swum from the anchor line to the wreck and every vent.</summary>
    [Test]
    public void TheReefIsConnected()
    {
        Pathfinder pathfinder = new();

        foreach (int seed in (int[])[1, 7, 42, 99, 1234])
        {
            MapState reef = game.Services.Generator.Reef(seed);
            Cell spawn = reef.Places["spawn"];
            List<Cell> vents = [.. Enumerable.Range(0, reef.Width * reef.Height).Select(reef.CellAt).Where(cell => reef.GroundAt(cell) == Ground.Vent)];

            vents.Count.ShouldBe(6);
            vents.Append(reef.Places["wreck"]).Concat(reef.Warps.Select(warp => warp.From))
                .ShouldAllBe(cell => pathfinder.Find(reef, spawn, cell).Count > 0, $"seed {seed}");
        }
    }

    /// <summary>The director leaves the reef alone until someone can get there.</summary>
    [Test]
    public void TheDirectorWaitsForADiver()
    {
        game.Services.Director.Encounter(game.Context, "monsters", "reef", 2, "").ShouldBe("Nobody can get down to the reef yet.");

        game.Context.Give(game.Player, "diving_helmet", 1);

        game.Services.Director.Encounter(game.Context, "monsters", "reef", 2, "").ShouldBe("It happened.");
        game.Services.Director.Encounter(game.Context, "meteor", "reef", 1, "").ShouldNotBe("It happened.");
        game.State.Enemies.ShouldContain(enemy => enemy.Map == "reef" && enemy.Kind == "jellyfish");
    }

    /// <summary>A save from before the reef gains it, the raft and the pier, once.</summary>
    [Test]
    public void AnOldSaveGetsTheReef()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("reef");
        state.Enemies.RemoveAll(enemy => enemy.Map == "reef");
        MapState isle = state.Maps["isle"];
        isle.Buildings.RemoveAll(building => building.Id == "dive_raft");
        isle.Places.Remove("pier");
        isle.Places.Remove("surface");

        foreach (Cell cell in from y in Enumerable.Range(19, 2) from x in Enumerable.Range(1, 5) select new Cell(x, y))
        {
            isle.SetGround(cell, Ground.Water);
            isle.Objects.Remove(isle.Index(cell));
        }

        MapObject pot = new() { Kind = ObjectKind.Placed, Item = "crab_pot" };
        isle.Objects[isle.Index(new Cell(3, 20))] = pot;

        game.Services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("reef");
        isle.Buildings.ShouldContain(building => building.Id == "dive_raft");
        isle.GroundAt(new Cell(3, 20)).ShouldBe(Ground.Bridge);
        isle.Places.ShouldContainKey("surface");
        isle.Places.ShouldContainKey("pier");
        Cell moved = isle.CellAt(isle.Objects.Single(pair => ReferenceEquals(pair.Value, pot)).Key);
        isle.GroundAt(moved).ShouldBe(Ground.Water);

        string once = game.Services.Json.Write(state);
        game.Services.Upgrade.Apply(state);
        game.Services.Json.Write(state).ShouldBe(once);
    }

    /// <summary>The raft is boarded off either row of the pier.</summary>
    [Test]
    public void TheRaftIsBoardedFromEitherRow()
    {
        PlayerState player = game.Player;
        game.Context.Give(player, "diving_helmet", 1);
        game.Stand(player, new Cell(3, 19), "isle");
        game.Send(player, CommandKind.Interact, new Cell(2, 19));

        player.Map.ShouldBe("reef");
    }

    /// <summary>Nothing the currents bring takes the place of the chest by the wreck.</summary>
    [Test]
    public void TheWrecksSpotIsKeptForItsChest()
    {
        MapState reef = game.State.Maps["reef"];
        Cell wreck = reef.Places["wreck"];
        game.World.Day = 3;

        for (int night = 0; night < 600; night++)
        {
            reef.Objects.Clear();
            game.Services.Diving.NewDay(game.Context);
            game.State.Enemies.Clear();

            reef.ObjectAt(wreck).ShouldBeNull();
        }
    }

    /// <summary>Mined out veins and broken rocks come back, as they do elsewhere.</summary>
    [Test]
    public void TheReefsVeinsGrowBack()
    {
        MapState reef = game.State.Maps["reef"];
        reef.Objects.Clear();

        for (int night = 0; night < 40; night++)
        {
            game.Services.Diving.NewDay(game.Context);
            game.State.Enemies.Clear();
        }

        reef.Objects.Values.Count(found => found.Kind == ObjectKind.Ore).ShouldBe(8);
        reef.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Rock);
    }

    /// <summary>A pearl an eel was sitting on counts towards the pearls brought up.</summary>
    [Test]
    public void AnEelsPearlCounts()
    {
        PlayerState player = game.Player;

        for (int eel = 0; eel < 200; eel++)
        {
            game.Services.Combat.Spawn(game.Context, "moray", game.State.Maps["reef"], new Cell(21, 10));
            game.Services.Combat.Wound(game.Context, player, game.State.Enemies[^1], 1000);
        }

        int dropped = game.State.Drops.Where(drop => drop.Item == "pearl").Sum(drop => drop.Count);
        dropped.ShouldBeGreaterThan(0);
        game.World.Total("pearls").ShouldBe(dropped);
    }

    /// <summary>The rocks under the sea hold geodes.</summary>
    [Test]
    public void ReefRocksGiveGeodes()
    {
        MapState reef = game.State.Maps["reef"];
        Cell cell = new(18, 10);

        for (int rock = 0; rock < 200; rock++)
        {
            game.Services.Quarry.Break(game.Context, game.Player, reef, cell, new MapObject { Kind = ObjectKind.Rock, Item = "rock" });
        }

        game.State.Drops.ShouldContain(drop => drop.Item == "geode");
    }

    /// <summary>A rainbow overhead does nothing for what is picked up under the sea.</summary>
    [Test]
    public void NoRainbowReachesTheSeaFloor()
    {
        PlayerState player = game.Player;
        Dive(player);
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(21, 10), "reef");
        MapState reef = game.State.Maps["reef"];
        Cell ahead = new(21, 11);
        game.World.Sky = SkyEvent.Rainbow;
        game.World.Weather = Weather.Sunny;
        game.State.Overhead.ShouldBe(SkyEvent.Rainbow);

        for (int picked = 0; picked < 30; picked++)
        {
            player.Practice.Clear();
            reef.Objects[reef.Index(ahead)] = new MapObject { Kind = ObjectKind.Forage, Item = "starfish", Health = 1 };
            game.Send(player, CommandKind.Interact, ahead);
        }

        player.Inventory.CountOf("starfish").ShouldBe(30);
    }

    /// <summary>A keepsake lying where the pier goes in is set down elsewhere, and still looked for where it is.</summary>
    [Test]
    public void ThePierMovesALostKeepsake()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("reef");
        MapState isle = state.Maps["isle"];
        isle.Buildings.RemoveAll(building => building.Id == "dive_raft");
        Cell lay = new(5, 19);
        isle.SetGround(lay, Ground.Sand);
        MapObject keepsake = new() { Kind = ObjectKind.Keepsake, Item = "rowan" };
        isle.Objects[isle.Index(lay)] = keepsake;
        (state.World.LostBy, state.World.LostMap, state.World.LostCell) = ("rowan", "isle", isle.Index(lay));

        game.Services.Upgrade.Apply(state);

        isle.ObjectAt(lay).ShouldBeNull();
        isle.Objects.GetValueOrDefault(state.World.LostCell).ShouldBeSameAs(keepsake);
    }

    // Gives the helmet and steps off the raft.
    private void Dive(PlayerState player)
    {
        game.Context.Give(player, "diving_helmet", 1);
        Cell pier = game.State.Maps["isle"].Places["surface"];
        game.Stand(player, pier, "isle");
        game.Send(player, CommandKind.Interact, new Cell(pier.X - 1, pier.Y));
    }
}
