namespace Markwardt.TownSim;

/// <summary>Tests the volcano: getting there, quenching lava, what lives there and what older saves get.</summary>
internal sealed class VolcanoTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell bank = new(13, 10);
    private TestGame game = null!;

    private MapState Mountain => game.State.Maps["volcano"];

    private Cell Shore => new(bank.X + 1, bank.Y);

    /// <summary>Starts a world with the crater path cleared and nothing about.</summary>
    [Setup]
    public void Start()
    {
        game = new TestGame();
        game.World.Cleared.Add("skiff");
        game.World.Cleared.Add("craterpath");
        game.State.Enemies.Clear();
    }

    /// <summary>The causeway is choked until the stonemason is paid to clear it, and then leads up the mountain.</summary>
    [Test]
    public void TheCraterPathIsClearedWithHelp()
    {
        game = new TestGame();
        game.World.Cleared.Add("skiff");
        game.State.Enemies.Clear();
        PlayerState player = game.Player;
        MapState isle = game.State.Maps["isle"];
        Cell barrier = new(42, 18);
        isle.IsBlocked(barrier).ShouldBeTrue();
        isle.IsBlocked(new Cell(42, 19)).ShouldBeTrue();

        game.Stand(player, new Cell(41, 18), "isle");
        game.Send(player, CommandKind.Interact, barrier);
        isle.IsBlocked(barrier).ShouldBeTrue();

        game.Arrive("orrin");
        game.World.Money = 3000;
        game.Context.Give(player, "stone", 100);
        game.Context.Give(player, "iron_bar", 5);
        game.Context.Give(player, "bomb", 6);
        game.Stand(player, new Cell(41, 18), "isle");
        game.Send(player, CommandKind.Interact, barrier);

        game.World.Cleared.ShouldContain("craterpath");
        game.World.Money.ShouldBe(0);
        isle.IsBlocked(barrier).ShouldBeFalse();
        isle.IsBlocked(new Cell(42, 19)).ShouldBeFalse();

        game.Stand(player, new Cell(44, 18), "isle");
        game.Walk(player, 1, 0);
        game.Run(1);

        player.Map.ShouldBe("volcano");
    }

    /// <summary>The watering can turns lava beside the farmer into stone that can be walked, at the cost of energy.</summary>
    [Test]
    public void TheCanQuenchesLava()
    {
        PlayerState player = Ready("watering_can");
        int energy = player.Energy;
        Mountain.GroundAt(Shore).ShouldBe(Ground.Lava);
        Mountain.IsBlocked(Shore).ShouldBeTrue();

        game.Use(player, Shore);

        Mountain.GroundAt(Shore).ShouldBe(Ground.Basalt);
        Mountain.IsBlocked(Shore).ShouldBeFalse();
        Mountain.GroundAt(new Cell(Shore.X + 1, Shore.Y)).ShouldBe(Ground.Lava);
        player.Energy.ShouldBe(energy - 2 - 4);
        game.World.Total("quenched").ShouldBe(1);
        game.Context.ChangedCells.ShouldContain(("volcano", Mountain.Index(Shore)));
    }

    /// <summary>A better can quenches a longer row, wide enough in gold to cross the river at one pour.</summary>
    [Test]
    public void ABetterCanQuenchesARow()
    {
        PlayerState player = Ready("watering_can_3");

        game.Use(player, Shore);

        Enumerable.Range(Shore.X, 3).ShouldAllBe(column => Mountain.GroundAt(new Cell(column, Shore.Y)) == Ground.Basalt);
        game.World.Total("quenched").ShouldBe(3);

        game.Walk(player, 1, 0);
        game.Run(1);
        player.X.ShouldBeGreaterThan(16);
    }

    /// <summary>The opal ring takes the cost out of quenching.</summary>
    [Test]
    public void TheFireOpalRingSparesTheFarmer()
    {
        PlayerState player = Ready("watering_can");
        player.Ring = "fire_opal_ring";
        int energy = player.Energy;

        game.Use(player, Shore);

        Mountain.GroundAt(Shore).ShouldBe(Ground.Basalt);
        player.Energy.ShouldBe(energy - 2);
    }

    /// <summary>A farmer too tired quenches only as far as their strength goes.</summary>
    [Test]
    public void QuenchingStopsWhenSpent()
    {
        PlayerState player = Ready("watering_can_3");
        player.Energy = 9;

        game.Use(player, Shore);

        Mountain.GroundAt(Shore).ShouldBe(Ground.Basalt);
        Mountain.GroundAt(new Cell(Shore.X + 1, Shore.Y)).ShouldBe(Ground.Basalt);
        Mountain.GroundAt(new Cell(Shore.X + 2, Shore.Y)).ShouldBe(Ground.Lava);
        player.Energy.ShouldBe(0);
        game.Messages.ShouldContain("You are too tired to quench any more lava. Eat something.");
    }

    /// <summary>The host quenches nothing out of reach, without a can in hand, or for one who is down or busy elsewhere.</summary>
    [Test]
    public void QuenchingCannotBeCheated()
    {
        PlayerState player = Ready("watering_can_3");
        Cell far = new(Shore.X + 2, Shore.Y);

        game.Use(player, far);
        Mountain.GroundAt(far).ShouldBe(Ground.Lava);

        foreach (string? item in (string?[])["pickaxe", "hoe", "sword", null])
        {
            game.Hold(player, item);
            game.Use(player, Shore);
            Mountain.GroundAt(Shore).ShouldBe(Ground.Lava, item);
        }

        game.Hold(player, "watering_can");
        player.Activity = PlayerActivity.Downed;
        player.ActivitySeconds = 25;
        game.Use(player, Shore);
        Mountain.GroundAt(Shore).ShouldBe(Ground.Lava);

        player.Activity = PlayerActivity.Idle;
        game.Stand(player, bank, "isle");
        game.Use(player, Shore);
        Mountain.GroundAt(Shore).ShouldBe(Ground.Lava);
        game.World.Total("quenched").ShouldBe(0);
    }

    /// <summary>Overnight the lava flows back, and nobody is left in it, joined or not.</summary>
    [Test]
    public void TheLavaFlowsBackOvernight()
    {
        game = new TestGame(7, "Ada", "Ben");
        game.World.Cleared.Add("skiff");
        game.World.Cleared.Add("craterpath");
        game.State.Enemies.Clear();
        PlayerState ada = game.State.Players["ada"];
        PlayerState ben = game.State.Players["ben"];
        Ready("watering_can_3", ada);
        game.Use(ada, Shore);
        game.Stand(ada, Shore, "volcano");
        game.Stand(ben, new Cell(Shore.X + 1, Shore.Y), "volcano");
        game.Simulation.Leave("ben");
        Cell apart = new(Shore.X, Shore.Y + 4);
        Mountain.SetGround(apart, Ground.Basalt);
        game.State.Drops.Add(new DropState { Id = 900, Item = "obsidian", Count = 1, Map = "volcano", X = apart.X + 0.5f, Y = apart.Y + 0.5f });

        game.State.Phase = DayPhase.Evening;
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Run(0.5f);

        Cells().ShouldNotContain(cell => Mountain.GroundAt(cell) == Ground.Basalt);
        Mountain.GroundAt(Shore).ShouldBe(Ground.Lava);
        ada.Map.ShouldBe("home");
        ben.Map.ShouldBe("home");
        DropState drop = game.State.Drops.Single(found => found.Id == 900);
        Mountain.IsBlocked(new Cell((int)drop.X, (int)drop.Y)).ShouldBeFalse();
    }

    /// <summary>Whoever somehow stands where the lava returns is set down at the way in.</summary>
    [Test]
    public void NobodyWakesInLava()
    {
        PlayerState player = Ready("watering_can");
        game.Use(player, Shore);
        game.Stand(player, Shore, "volcano");

        game.Services.Volcano.NewDay(game.Context);

        player.Map.ShouldBe("volcano");
        new Cell((int)player.X, (int)(player.Y - 0.1f)).ShouldBe(Mountain.Places["spawn"]);
    }

    /// <summary>A save made out on the cooled lava loads as it was left, with nobody stuck.</summary>
    [Test]
    public void CooledLavaSurvivesASave()
    {
        PlayerState player = Ready("watering_can_3");
        game.Use(player, Shore);
        game.Stand(player, new Cell(Shore.X + 1, Shore.Y), "volcano");

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        ISimulation resumed = game.Services.Simulations.Create(loaded);
        PlayerState again = resumed.Join("Ada");

        MapState mountain = loaded.Maps["volcano"];
        again.Map.ShouldBe("volcano");
        mountain.GroundAt(new Cell(Shore.X + 1, Shore.Y)).ShouldBe(Ground.Basalt);
        game.Services.Movement.Fits(mountain, again.X, again.Y).ShouldBeTrue();
    }

    /// <summary>Whatever the seed, all is reachable once the lava is quenched, and the summit not before.</summary>
    [Test]
    public void TheVolcanoIsConnected()
    {
        Pathfinder pathfinder = new();

        foreach (int seed in (int[])[1, 7, 42, 99, 1234, 5, 8, 13, 21, 34])
        {
            MapState dry = game.Services.Generator.Volcano(seed);
            Cell spawn = dry.Places["spawn"];
            pathfinder.Find(dry, spawn, dry.Places["summit"]).ShouldBeEmpty($"seed {seed}");
            dry.Warps.ShouldAllBe(warp => pathfinder.Find(dry, spawn, warp.From).Count > 0, $"seed {seed}");

            for (int index = 0; index < dry.Tiles.Length; index++)
            {
                if ((Ground)dry.Tiles[index] == Ground.Lava)
                {
                    dry.Tiles[index] = (byte)Ground.Basalt;
                }
            }

            // Rocks and seams are no more than a delay to a pickaxe.
            foreach (int index in dry.Objects.Where(pair => pair.Value.Kind is ObjectKind.Rock or ObjectKind.Ore).Select(pair => pair.Key).ToList())
            {
                dry.Objects.Remove(index);
            }

            pathfinder.Find(dry, spawn, dry.Places["summit"]).ShouldNotBeEmpty($"seed {seed}");
            pathfinder.Find(dry, spawn, new Cell(21, 26)).ShouldNotBeEmpty($"seed {seed}");
        }
    }

    /// <summary>No tile of lava juts alone from a pool or the river, where rounded banks would make a knob of it.</summary>
    [Test]
    public void TheLavaHasNoSpurs()
    {
        foreach (int seed in (int[])[1, 7, 42, 99, 1234])
        {
            MapState map = game.Services.Generator.Volcano(seed);

            foreach (Cell cell in Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => map.GroundAt(cell) == Ground.Lava))
            {
                Cell[] sides = [new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)];
                sides.Count(side => map.GroundAt(side) == Ground.Lava).ShouldBeGreaterThan(1, $"seed {seed} at {cell.X},{cell.Y}");
            }
        }
    }

    /// <summary>Lava is dark of its own in daylight and glows once the light has dimmed, and a map without any never does.</summary>
    [Test]
    public void LavaGlowsOnceTheLightDims()
    {
        LavaGlow glow = new();
        glow.Show(Mountain);
        glow.Count.ShouldBeGreaterThan(0);
        glow.Visible.ShouldBeFalse();

        glow.Light(1);
        glow.Visible.ShouldBeTrue();

        glow.Light(0);
        glow.Visible.ShouldBeFalse();

        glow.Show(game.Farm);
        glow.Count.ShouldBe(0);
        glow.Light(1);
        glow.Visible.ShouldBeFalse();
        glow.Free();
    }

    /// <summary>The seams give obsidian and fire opal, and no skill turns one opal into a handful.</summary>
    [Test]
    public void TheSeamsGiveTheirStone()
    {
        PlayerState player = game.Player;
        player.Perks.Add("miner");
        player.Enchants["pickaxe"] = "gleam";
        Cell cell = new(18, 10);

        game.Services.Quarry.Break(game.Context, player, Mountain, cell, new MapObject { Kind = ObjectKind.Ore, Item = "ore_obsidian" });
        game.Services.Quarry.Break(game.Context, player, Mountain, cell, new MapObject { Kind = ObjectKind.Ore, Item = "ore_opal" });

        game.State.Drops.Where(drop => drop.Item == "obsidian").Sum(drop => drop.Count).ShouldBeGreaterThanOrEqualTo(2);
        game.State.Drops.Where(drop => drop.Item == "fire_opal").Sum(drop => drop.Count).ShouldBe(2);
        game.Services.Catalog.Collectibles.ShouldNotContain("fire_opal");
    }

    /// <summary>Nothing can be built on the mountain, though a bomb will still break its rock.</summary>
    [Test]
    public void NothingIsBuiltOnTheVolcano()
    {
        PlayerState player = game.Player;
        game.Clear(Mountain, bank, 2);
        game.Stand(player, new Cell(bank.X - 1, bank.Y), "volcano");

        game.Hold(player, "chest");
        game.Use(player, bank);

        Mountain.ObjectAt(bank).ShouldBeNull();
        player.Inventory.CountOf("chest").ShouldBe(1);

        game.Hold(player, "bomb");
        game.Use(player, bank);
        game.State.Bombs.ShouldHaveSingleItem();
    }

    /// <summary>A salamander goes through lava that stops everything else on foot.</summary>
    [Test]
    public void SalamandersSwimInLava()
    {
        PlayerState player = game.Player;
        game.Clear(Mountain, new Cell(16, 10), 6);
        game.Stand(player, bank, "volcano");
        player.Invulnerable = 100;
        Cell over = new(18, 10);
        game.Services.Combat.Spawn(game.Context, "salamander", Mountain, over);
        game.Services.Combat.Spawn(game.Context, "magma_slime", Mountain, over);

        game.Run(3);

        game.State.Enemies.Single(enemy => enemy.Kind == "salamander").X.ShouldBeLessThan(14);
        game.State.Enemies.Single(enemy => enemy.Kind == "magma_slime").X.ShouldBeGreaterThan(17);
    }

    /// <summary>What is felled out over the lava leaves its goods where they can be picked up.</summary>
    [Test]
    public void LootIsNeverLeftInTheLava()
    {
        PlayerState player = game.Player;
        game.Stand(player, bank, "volcano");
        Cell molten = Enumerable.Range(0, Mountain.Width * Mountain.Height).Select(Mountain.CellAt)
            .First(cell => Mountain.GroundAt(cell) == Ground.Lava && Mountain.GroundAt(new Cell(cell.X + 1, cell.Y)) == Ground.Lava && Mountain.GroundAt(new Cell(cell.X - 1, cell.Y)) == Ground.Lava);

        for (int fallen = 0; fallen < 12; fallen++)
        {
            game.Services.Combat.Spawn(game.Context, "salamander", Mountain, molten);
            game.Services.Combat.Wound(game.Context, player, game.State.Enemies[^1], 1000);
        }

        game.State.Drops.ShouldNotBeEmpty();
        game.State.Drops.ShouldAllBe(drop => !Mountain.IsBlocked(new Cell((int)MathF.Floor(drop.X), (int)MathF.Floor(drop.Y))));
    }

    /// <summary>A chest left by chance on the mountain holds common finds, not the summit's.</summary>
    [Test]
    public void AStrayChestHasNoFireOpals()
    {
        PlayerState player = game.Player;
        game.Clear(Mountain, bank, 2);
        game.Stand(player, new Cell(bank.X - 1, bank.Y), "volcano");

        for (int opened = 0; opened < 30; opened++)
        {
            Mountain.Objects[Mountain.Index(bank)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 2 };
            game.Send(player, CommandKind.Interact, bank);
        }

        Mountain.ObjectAt(bank).ShouldBeNull();
        player.Inventory.CountOf("fire_opal").ShouldBe(0);
    }

    /// <summary>A new day stocks the mountain, and the summit's chest comes back once a week.</summary>
    [Test]
    public void TheMountainIsRestocked()
    {
        Cell summit = Mountain.Places["summit"];
        Mountain.Objects.Clear();
        game.World.Day = 3;

        for (int night = 0; night < 40; night++)
        {
            game.State.Enemies.Clear();
            game.Services.Volcano.NewDay(game.Context);
        }

        Mountain.ObjectAt(summit).ShouldBeNull();
        Mountain.Objects.Values.Count(found => found.Item == "ore_obsidian").ShouldBe(12);
        Mountain.Objects.Values.Count(found => found.Item == "sulfur").ShouldBe(10);
        Mountain.Objects.Values.ShouldContain(found => found.Item == "ore_opal");
        game.State.Enemies.Count(enemy => enemy.Kind == "salamander").ShouldBe(3);

        game.World.Day = 8;
        game.Services.Volcano.NewDay(game.Context);

        Mountain.ObjectAt(summit)!.Kind.ShouldBe(ObjectKind.Treasure);
    }

    /// <summary>The director leaves the volcano alone until its path is clear.</summary>
    [Test]
    public void TheDirectorWaitsForTheWay()
    {
        game.World.Cleared.Remove("craterpath");
        game.Services.Director.Encounter(game.Context, "monsters", "volcano", 2, "").ShouldBe("The volcano is still cut off.");

        game.World.Cleared.Add("craterpath");
        game.Services.Director.Encounter(game.Context, "monsters", "volcano", 2, "").ShouldBe("It happened.");

        game.State.Enemies.ShouldContain(enemy => enemy.Map == "volcano" && enemy.Kind == "magma_slime");
    }

    /// <summary>The mountain has its own tally and milestones.</summary>
    [Test]
    public void TheMountainIsRewarded()
    {
        game.World.Count("quenched", 100);
        game.World.Count("slain_salamander", 15);

        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldContain("lava");
        game.World.Achievements.ShouldContain("salamander");
        game.World.Hunted.ShouldContain("salamander");
    }

    /// <summary>A save from before the volcano gains it and the causeway, once, keeping what was in the way.</summary>
    [Test]
    public void AnOldSaveGetsTheVolcano()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("volcano");
        state.Enemies.RemoveAll(enemy => enemy.Map == "volcano");
        MapState isle = state.Maps["isle"];
        isle.Warps.RemoveAll(warp => warp.Map == "volcano");

        foreach (Cell cell in from y in Enumerable.Range(18, 2) from x in Enumerable.Range(39, 7) select new Cell(x, y))
        {
            isle.SetGround(cell, cell.X < 43 ? Ground.Sand : Ground.Water);
            isle.Objects.Remove(isle.Index(cell));
        }

        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 7 }] };
        MapObject pot = new() { Kind = ObjectKind.Placed, Item = "crab_pot" };
        MapObject keepsake = new() { Kind = ObjectKind.Keepsake, Item = "rowan" };
        isle.Objects[isle.Index(new Cell(42, 18))] = chest;
        isle.Objects[isle.Index(new Cell(43, 19))] = pot;
        isle.Objects[isle.Index(new Cell(40, 19))] = keepsake;
        (state.World.LostBy, state.World.LostMap, state.World.LostCell) = ("rowan", "isle", isle.Index(new Cell(40, 19)));
        state.Players["ada"] = new PlayerState { Id = "ada", Name = "Ada", Map = "isle", Treasure = new TreasureState { Map = "isle", X = 42, Y = 19 } };

        game.Services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("volcano");
        isle.Warps.Where(warp => warp.Map == "volcano").Select(warp => warp.From).ShouldBe([new Cell(45, 18), new Cell(45, 19)]);
        isle.ObjectAt(new Cell(42, 18))!.Kind.ShouldBe(ObjectKind.Obstacle);
        isle.ObjectAt(new Cell(42, 19))!.Kind.ShouldBe(ObjectKind.Obstacle);
        isle.GroundAt(new Cell(45, 18)).ShouldBe(Ground.Basalt);

        Cell kept = isle.CellAt(isle.Objects.Single(pair => ReferenceEquals(pair.Value, chest)).Key);
        kept.ShouldNotBe(new Cell(42, 18));
        isle.GroundAt(kept).ShouldNotBe(Ground.Water);
        chest.Contents![0]!.Count.ShouldBe(7);
        Cell moved = isle.CellAt(isle.Objects.Single(pair => ReferenceEquals(pair.Value, pot)).Key);
        isle.GroundAt(moved).ShouldBe(Ground.Water);
        isle.Objects.GetValueOrDefault(state.World.LostCell).ShouldBeSameAs(keepsake);
        TreasureState hunt = state.Players["ada"].Treasure!;
        isle.GroundAt(new Cell(hunt.X, hunt.Y)).ShouldBe(Ground.Sand);
        isle.ObjectAt(new Cell(hunt.X, hunt.Y)).ShouldBeNull();

        string once = game.Services.Json.Write(state);
        game.Services.Upgrade.Apply(state);
        game.Services.Json.Write(state).ShouldBe(once);
    }

    /// <summary>What the director sends up the mountain lands on its ash, clear of farmers and the summit's chest.</summary>
    [Test]
    public void TheDirectorsGiftsLandOnTheAsh()
    {
        Cell summit = Mountain.Places["summit"];
        Mountain.Objects.Clear();
        PlayerState player = game.Player;
        game.Stand(player, bank, "volcano");

        foreach (string kind in (string[])["treasure", "forage", "meteor"])
        {
            game.Services.Director.Encounter(game.Context, kind, "volcano", 5, "").ShouldBe("It happened.");
        }

        Mountain.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure).ShouldBe(1);
        Mountain.Objects.Values.Count(found => found.Item == "sulfur").ShouldBe(10);
        Mountain.Objects.Values.Count(found => found.Kind == ObjectKind.Ore).ShouldBe(5);
        Mountain.Objects.Keys.ShouldAllBe(index => (Ground)Mountain.Tiles[index] == Ground.Ash && Mountain.CellAt(index) != summit && !player.Stands(Mountain.CellAt(index)));
    }

    /// <summary>A farmer saved on the beach's east edge, where the boulders now lie, wakes on the near side of them.</summary>
    [Test]
    public void AnOldSaveSetsFarmersClearOfTheBoulders()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("volcano");
        MapState isle = state.Maps["isle"];
        isle.Warps.RemoveAll(warp => warp.Map == "volcano");

        foreach (Cell cell in from y in Enumerable.Range(18, 2) from x in Enumerable.Range(39, 7) select new Cell(x, y))
        {
            isle.SetGround(cell, cell.X < 43 ? Ground.Sand : Ground.Water);
            isle.Objects.Remove(isle.Index(cell));
        }

        state.Players["ada"] = new PlayerState { Id = "ada", Name = "Ada", Map = "isle", X = 42.7f, Y = 18.6f };
        state.Players["bo"] = new PlayerState { Id = "bo", Name = "Bo", Map = "isle", X = 42.2f, Y = 19.8f };

        game.Services.Upgrade.Apply(state);

        foreach (PlayerState player in state.Players.Values)
        {
            player.X.ShouldBeLessThan(42);
            game.Services.Movement.Fits(isle, player.X, player.Y).ShouldBeTrue();
        }
    }

    private IEnumerable<Cell> Cells()
        => Enumerable.Range(0, Mountain.Tiles.Length).Select(Mountain.CellAt);

    // Stands a farmer on the near bank of the lava river with something in hand.
    private PlayerState Ready(string item, PlayerState? who = null)
    {
        PlayerState player = who ?? game.Player;
        game.Clear(Mountain, bank, 5);
        game.Stand(player, bank, "volcano");
        game.Hold(player, item);
        return player;
    }
}
