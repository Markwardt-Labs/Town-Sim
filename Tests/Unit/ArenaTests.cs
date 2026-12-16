namespace Markwardt.TownSim;

/// <summary>Tests the warden's arena: its waves, its pot, what it costs to fall and why it cannot be farmed.</summary>
internal sealed class ArenaTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell gong = new(10, 4);
    private readonly Cell chest = new(15, 4);
    private TestGame game = null!;
    private PlayerState player = null!;

    private ArenaState Bout => game.State.Arena;

    private IEnumerable<EnemyState> Foes => game.State.Enemies.Where(enemy => enemy.Map == "arena");

    /// <summary>Starts a world with Sable moved in and the farmer on the sand beside the gong.</summary>
    [Setup]
    public void Start()
    {
        game = new TestGame();
        game.Arrive("sable");
        game.State.Enemies.Clear();
        player = game.Player;
        game.Stand(player, new Cell(gong.X, gong.Y + 1), "arena");
    }

    /// <summary>The gate in the forest stays barred until there is a warden, and then lets farmers in.</summary>
    [Test]
    public void TheGateNeedsAWarden()
    {
        game = new TestGame();
        player = game.Player;
        Cell door = game.State.Maps["forest"].Buildings.Single(building => building.Id == "arena_gate").Door;
        game.Clear(game.State.Maps["forest"], new Cell(door.X, door.Y + 2), 1);
        game.Stand(player, new Cell(door.X, door.Y + 1), "forest");

        game.Send(player, CommandKind.Interact, door);
        player.Map.ShouldBe("forest");

        game.Arrive("sable");
        game.Send(player, CommandKind.Interact, door);
        player.Map.ShouldBe("arena");
    }

    /// <summary>Pets and friends wait at the gate while their farmer is on the sand.</summary>
    [Test]
    public void FriendsAndPetsWaitAtTheGate()
    {
        PetState dog = new() { Id = 900, Kind = "dog", Name = "Bracken", Map = "forest", Follows = player.Id, Affection = 100 };
        game.State.Pets.Add(dog);
        game.Run(1);

        dog.Map.ShouldBe("forest");
        Cell door = game.State.Maps["forest"].Buildings.Single(building => building.Id == "arena_gate").Door;
        dog.Y.ShouldBeGreaterThan(door.Y);
    }

    /// <summary>The way out leads back to the foot of the gate.</summary>
    [Test]
    public void TheWayOutLeadsToTheForest()
    {
        game.Stand(player, new Cell(12, 17), "arena");
        game.Walk(player, 0, 1);
        game.Run(1);

        player.Map.ShouldBe("forest");
    }

    /// <summary>The gong brings the first wave after a moment, and does nothing more while it is fought.</summary>
    [Test]
    public void TheGongStartsABout()
    {
        Ring();
        Bout.Running.ShouldBeTrue();
        Bout.Fighting.ShouldBeFalse();
        Foes.ShouldBeEmpty();

        Pass(5.2f);
        Bout.Wave.ShouldBe(1);
        Bout.Fighting.ShouldBeTrue();
        int count = Foes.Count();
        count.ShouldBe(3);

        Ring();
        Take();
        Bout.Wave.ShouldBe(1);
        Bout.Running.ShouldBeTrue();
        Foes.Count().ShouldBe(count);
    }

    /// <summary>A wave won fills the pot, which is paid into the shared purse when it is taken.</summary>
    [Test]
    public void TheWinningsAreTakenBetweenWaves()
    {
        Ring();
        Fight();
        Win();
        Bout.Pot.ShouldBe(40);
        game.World.Money.ShouldBe(500);

        Ring();
        Pass(1.2f);
        Bout.Wave.ShouldBe(2);
        Win();
        Bout.Pot.ShouldBe(100);

        Take();
        game.World.Money.ShouldBe(600);
        Bout.Running.ShouldBeFalse();
        Bout.Pot.ShouldBe(0);
        game.World.Total("arena_best").ShouldBe(2);
        Bout.Champions.ShouldBe("Ada");

        Take();
        game.World.Money.ShouldBe(600);
    }

    /// <summary>A spit still in the air when the wave is won goes out with it.</summary>
    [Test]
    public void AWonWaveLeavesNothingInTheAir()
    {
        Ring();
        Fight();
        game.State.Shots.Add(new ShotState { Id = game.World.NextId++, Map = "arena", Kind = "spit", X = player.X, Y = player.Y, Life = 5, Power = 500 });
        Win();

        game.State.Shots.ShouldBeEmpty();
        Bout.Running.ShouldBeTrue();
    }

    /// <summary>The strongbox and the gong only answer a farmer standing beside them in the arena.</summary>
    [Test]
    public void NothingIsClaimedFromAfar()
    {
        Ring();
        Fight();
        Win();
        game.Stand(player, new Cell(5, 15), "arena");

        game.Send(player, CommandKind.Interact, chest);
        Bout.Running.ShouldBeTrue();
        game.World.Money.ShouldBe(500);
    }

    /// <summary>Falling loses the pot, but costs no fee and gets the farmer up at the gate at once.</summary>
    [Test]
    public void FallingLosesThePotAndNothingElse()
    {
        Ring();
        Fight();
        Win();
        Ring();
        Pass(1.2f);
        Knock(player);
        game.Run(0.2f);

        Bout.Running.ShouldBeFalse();
        Bout.Pot.ShouldBe(0);
        Foes.ShouldBeEmpty();
        game.World.Money.ShouldBe(500);
        player.Map.ShouldBe("forest");
        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Health.ShouldBe(player.MaxHealth / 2);
    }

    /// <summary>A friend can help up whoever falls while they fight on, and one left lying is carried out for free.</summary>
    [Test]
    public void FriendsHelpEachOtherUp()
    {
        PlayerState bo = game.Simulation.Join("Bo");
        game.Stand(bo, new Cell(gong.X + 1, gong.Y + 1), "arena");
        Ring();
        Fight();
        Foes.Count().ShouldBe(5);

        Knock(bo);
        game.Run(0.2f);
        Bout.Fighting.ShouldBeTrue();

        Cell lying = new((int)bo.X, (int)bo.Y);
        game.Send(player, CommandKind.Interact, lying);
        bo.Activity.ShouldBe(PlayerActivity.Idle);

        Knock(bo);
        Pass(26);
        bo.Activity.ShouldBe(PlayerActivity.Idle);
        bo.Map.ShouldBe("forest");
        Bout.Running.ShouldBeTrue();
        game.World.Money.ShouldBe(500);
    }

    /// <summary>Walking out between waves takes the pot along; walking out on a wave loses it.</summary>
    [Test]
    public void LeavingEndsTheBout()
    {
        Ring();
        Fight();
        Win();
        game.Stand(player, new Cell(3, 3), "forest");
        game.Run(0.2f);
        game.World.Money.ShouldBe(540);
        Bout.Running.ShouldBeFalse();

        game.Stand(player, new Cell(gong.X, gong.Y + 1), "arena");
        Ring();
        Fight();
        Win();
        Ring();
        Pass(1.2f);
        game.Stand(player, new Cell(3, 3), "forest");
        game.Run(0.2f);
        game.World.Money.ShouldBe(540);
        Bout.Running.ShouldBeFalse();
        Foes.ShouldBeEmpty();
    }

    /// <summary>A farmer who disconnects is out of the arena, and the bout ends with the last of them.</summary>
    [Test]
    public void DisconnectingEndsTheBout()
    {
        Ring();
        Fight();
        game.Simulation.Leave(player.Id);

        Bout.Running.ShouldBeFalse();
        Foes.ShouldBeEmpty();
        player.Map.ShouldBe("forest");
        game.World.Money.ShouldBe(500);

        game.Simulation.Join("Ada").Map.ShouldBe("forest");
    }

    /// <summary>The day's end pays what was won and clears the sand.</summary>
    [Test]
    public void TheDaysEndPaysThePot()
    {
        Ring();
        Fight();
        Win();
        Ring();
        Pass(1.2f);
        EndDay();

        game.World.Day.ShouldBe(2);
        Bout.Running.ShouldBeFalse();
        Bout.PaidDay.ShouldBe(1);
        Bout.Paid.ShouldBe(40);
        Foes.ShouldBeEmpty();
        player.Map.ShouldBe("home");
    }

    /// <summary>The gong answers in every part of the day.</summary>
    [Test]
    public void TheGongAnswersAtAnyPartOfTheDay()
    {
        foreach (DayPhase phase in Enum.GetValues<DayPhase>())
        {
            game.State.Phase = phase;
            Ring();

            Bout.Running.ShouldBeTrue(phase.Label);
            Take();
            Bout.Running.ShouldBeFalse(phase.Label);
        }
    }

    /// <summary>Nothing hurries a wave: the next one waits for the gong however long the pot is left, and the gong calls it at once.</summary>
    [Test]
    public void TheNextWaveWaitsForTheGong()
    {
        Ring();
        Fight();
        Win();

        Pass(120);
        Bout.Wave.ShouldBe(1);
        Bout.Fighting.ShouldBeFalse();
        Bout.Running.ShouldBeTrue();
        Foes.ShouldBeEmpty();
        Bout.Pot.ShouldBe(40);

        Ring();
        Pass(1.2f);
        Bout.Wave.ShouldBe(2);
        Bout.Fighting.ShouldBeTrue();
    }

    /// <summary>A game saved between waves pays out on loading, and one saved mid-wave does not.</summary>
    [Test]
    public void ASavedBoutIsSettled()
    {
        Ring();
        Fight();
        Win();
        GameState between = Reload();
        between.World.Money.ShouldBe(540);
        between.Arena.Running.ShouldBeFalse();
        between.Players["ada"].Map.ShouldBe("forest");

        Ring();
        Pass(1.2f);
        GameState during = Reload();
        during.World.Money.ShouldBe(500);
        during.Arena.Running.ShouldBeFalse();
        during.Enemies.ShouldNotContain(enemy => enemy.Map == "arena");
        during.Players["ada"].Map.ShouldBe("forest");
    }

    /// <summary>Sable's purse runs out for the day, whoever asks and however the game is reloaded, and fills again overnight.</summary>
    [Test]
    public void TheDaysPurseIsBounded()
    {
        Ring();

        for (int wave = 1; wave <= 12; wave++)
        {
            Fight();
            Win();
        }

        Bout.Pot.ShouldBe(1500);
        Take();
        Bout.Paid.ShouldBe(1500);
        int money = game.World.Money;
        int practice = player.Practice.GetValueOrDefault(SkillKind.Combat);

        PlayerState other = game.Simulation.Join("Someone Else");
        game.Simulation.Leave(player.Id);
        game.Stand(other, new Cell(gong.X, gong.Y + 1), "arena");
        game.Send(other, CommandKind.Interact, gong);
        Pass(5.2f);
        Win();
        Bout.Pot.ShouldBe(0);
        other.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBe(0);
        game.World.Money.ShouldBe(money);
        player.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBe(practice);

        EndDay();
        game.Stand(other, new Cell(gong.X, gong.Y + 1), "arena");
        other.Invulnerable = 0;
        game.Send(other, CommandKind.Interact, gong);
        Pass(5.2f);
        Win();
        Bout.Pot.ShouldBe(40);
    }

    /// <summary>Sable's beasts drop nothing, count toward no tally or bounty and cannot be jarred.</summary>
    [Test]
    public void TheBeastsCannotBeFarmed()
    {
        game.World.Requests.Add(new RequestState { Id = 1, Villager = "sable", Enemy = "slime", Count = 3 });
        game.Hold(player, "slime_jar");
        Ring();

        for (int wave = 1; wave <= 10; wave++)
        {
            Fight();
            Win();
        }

        Fight();
        EnemyState weakened = Foes.First();
        weakened.Kind = "slime";
        weakened.Health = 1;
        game.Stand(player, new Cell((int)weakened.X, (int)weakened.Y), "arena");
        game.Send(player, CommandKind.Use, new Cell((int)weakened.X, (int)weakened.Y));
        Foes.ShouldContain(weakened);

        game.State.Drops.ShouldBeEmpty();
        game.World.Total("slain").ShouldBe(0);
        game.World.Total("slain_slime").ShouldBe(0);
        game.World.Requests.Single(request => request.Id == 1).Progress.ShouldBe(0);
        player.Inventory.CountOf("slime_jar").ShouldBe(1);
    }

    /// <summary>A champion leads every fifth wave, and what it wins is handed out only once.</summary>
    [Test]
    public void ChampionsBringRewards()
    {
        Ring();

        for (int wave = 1; wave <= 15; wave++)
        {
            Fight();

            if (wave % 5 == 0)
            {
                EnemyState champion = Foes.Single(enemy => enemy.Id == Bout.Champion);
                champion.Kind.ShouldBe(wave == 10 ? "iron_champion" : "pit_brute");
                champion.Health.ShouldBe(Bout.ChampionHealth);
            }

            Win();
        }

        player.Inventory.CountOf("champion_helm").ShouldBe(1);
        player.Inventory.CountOf("champion_standard").ShouldBe(1);
        player.Inventory.CountOf("gladius").ShouldBe(1);
        game.World.Achievements.ShouldContain("arena");
        game.World.Achievements.ShouldContain("arena_big");

        player.Inventory.Remove("champion_helm");
        player.Inventory.Remove("champion_standard");
        player.Inventory.Remove("gladius");

        for (int wave = 16; wave <= 20; wave++)
        {
            Fight();
            Win();
        }

        player.Inventory.CountOf("champion_helm").ShouldBe(0);
        player.Inventory.CountOf("champion_standard").ShouldBe(0);
        player.Inventory.CountOf("gladius").ShouldBe(0);
    }

    /// <summary>Later waves hit harder and take more felling.</summary>
    [Test]
    public void WavesGrowHarder()
    {
        Ring();

        for (int wave = 1; wave <= 5; wave++)
        {
            Fight();

            if (wave < 5)
            {
                Win();
            }
        }

        Foes.ShouldAllBe(enemy => enemy.Fierce == 16);
        Foes.ShouldContain(enemy => enemy.Health > game.Services.Catalog.Enemies[enemy.Kind].Health);
    }

    /// <summary>Nothing can be left on the sand to wall the beasts off.</summary>
    [Test]
    public void NothingIsPlacedOnTheSand()
    {
        Cell spot = new(gong.X, gong.Y + 3);
        game.Hold(player, "chest");
        game.Use(player, spot);

        game.State.Maps["arena"].ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("chest").ShouldBe(1);
    }

    /// <summary>The gladius cuts wide and costs no energy.</summary>
    [Test]
    public void TheGladiusIsAWeapon()
    {
        game.Hold(player, "gladius");
        int energy = player.Energy;
        EnemyState beside = new() { Id = 900, Kind = "gladiator", Map = "arena", X = player.X + 1.5f, Y = player.Y, Health = 200 };
        game.State.Enemies.Add(beside);

        game.Send(player, CommandKind.Use, new Cell((int)player.X, (int)player.Y + 1));

        beside.Health.ShouldBe(162);
        player.Energy.ShouldBe(energy);
    }

    /// <summary>A save from before the arena gains it, with whatever stood where the gate rises set aside.</summary>
    [Test]
    public void OlderSavesGainTheGate()
    {
        game = new TestGame();
        MapState forest = game.State.Maps["forest"];
        forest.Buildings.RemoveAll(building => building.Id == "arena_gate");
        game.State.Maps.Remove("arena");
        Cell taken = new(41, 16);
        MapObject chestPlaced = new() { Kind = ObjectKind.Placed, Item = "chest" };
        forest.Objects[forest.Index(taken)] = chestPlaced;
        game.Stand(game.Player, new Cell(40, 16), "forest");

        game.Services.Upgrade.Apply(game.State);
        game.Services.Upgrade.Apply(game.State);

        game.State.Maps.ShouldContainKey("arena");
        forest.Buildings.Count(building => building.Id == "arena_gate").ShouldBe(1);
        forest.Objects.Values.ShouldContain(chestPlaced);
        forest.BuildingAt(taken).ShouldNotBeNull();
        forest.ObjectAt(taken).ShouldBeNull();
        forest.IsBlocked(new Cell(41, 18)).ShouldBeFalse();
        game.Services.Movement.Fits(forest, game.Player.X, game.Player.Y).ShouldBeTrue();
    }

    /// <summary>Losing the pot on purpose does not buy more combat practice than the day's purse is worth.</summary>
    [Test]
    public void LostPotsEarnNoEndlessPractice()
    {
        Ring();

        for (int wave = 1; wave <= 12; wave++)
        {
            Fight();
            Win();
        }

        Ring();
        Pass(1.2f);
        Knock(player);
        game.Run(0.2f);
        Bout.Running.ShouldBeFalse();
        Bout.Paid.ShouldBe(0);
        int practice = player.Practice.GetValueOrDefault(SkillKind.Combat);

        game.Stand(player, new Cell(gong.X, gong.Y + 1), "arena");
        Ring();
        Fight();
        Win();

        Bout.Pot.ShouldBe(40);
        player.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBe(practice);

        EndDay();
        game.Stand(player, new Cell(gong.X, gong.Y + 1), "arena");
        Ring();
        Fight();
        Win();

        player.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBeGreaterThan(practice);
    }

    /// <summary>The standard goes to a farmer with room for it, and one left lying is never cleared away.</summary>
    [Test]
    public void TheStandardIsNotLost()
    {
        PlayerState bo = game.Simulation.Join("Bo");
        game.Stand(bo, new Cell(gong.X + 1, gong.Y + 1), "arena");
        Fill(player);
        Ring();

        for (int wave = 1; wave <= 10; wave++)
        {
            Fight();
            Win();
        }

        bo.Inventory.CountOf("champion_standard").ShouldBe(1);

        // Left on the sand by farmers with no room to pick it up again.
        bo.Inventory.Remove("champion_standard");
        Fill(bo);
        game.Context.Drop("champion_standard", 1, "arena", bo.X, bo.Y);
        Take();

        for (int count = 0; count < 80; count++)
        {
            game.Context.Drop("stone", 1, "settlement", 20, 20);
        }

        EndDay();

        game.State.Drops.ShouldContain(drop => drop.Item == "champion_standard");

        // Nor is any other award, though it lies under a heap of newer things.
        game.Context.Drop("racing_trophy", 1, "settlement", bo.X, bo.Y);

        for (int spare = 0; spare < 61; spare++)
        {
            game.Context.Drop("wood", 1, "settlement", bo.X, bo.Y);
        }

        game.Services.Days.Advance(game.Context);
        game.State.Drops.ShouldContain(drop => drop.Item == "racing_trophy");
    }

    /// <summary>A farmer lying on the sand pays no fee, even when the others' going to bed is what ends the day.</summary>
    [Test]
    public void BedtimeChargesNothingForAFallOnTheSand()
    {
        PlayerState bo = game.Simulation.Join("Bo");
        game.Stand(bo, new Cell(2, 3), "home");
        game.Send(bo, CommandKind.Interact, new Cell(2, 2));
        Ring();
        Knock(player);
        game.Send(player, CommandKind.Menu, number: 1);
        game.Send(bo, CommandKind.Menu, number: 1);

        game.Simulation.Step(0.05f);

        game.World.Day.ShouldBe(2);
        game.World.Money.ShouldBe(500);
    }

    private void EndDay()
    {
        game.State.Phase = DayPhase.Evening;

        foreach (PlayerState one in game.Context.Active)
        {
            game.Send(one, CommandKind.MoveOn, number: 1);
        }

        Pass(0.5f);
    }

    private void Fill(PlayerState farmer)
    {
        for (int slot = 0; slot < farmer.Inventory.Count; slot++)
        {
            farmer.Inventory[slot] ??= new ItemStack { Item = "sword", Count = 1 };
        }
    }

    private void Ring()
        => game.Send(player, CommandKind.Interact, gong);

    private void Take()
    {
        (float x, float y) = (player.X, player.Y);
        game.Stand(player, new Cell(chest.X, chest.Y + 1), "arena");
        game.Send(player, CommandKind.Interact, chest);
        (player.X, player.Y) = (x, y);
    }

    private void Knock(PlayerState fallen)
    {
        fallen.Health = 0;
        fallen.Activity = PlayerActivity.Downed;
        fallen.ActivitySeconds = 25;
    }

    // Time passes with whoever is on their feet kept out of harm's way.
    private void Pass(float seconds)
    {
        foreach (PlayerState one in game.State.Players.Values)
        {
            one.Invulnerable = 999;
        }

        game.Run(seconds);
    }

    private void Fight()
    {
        if (Bout.Running && !Bout.Fighting && Bout.Countdown <= 0)
        {
            Ring();
        }

        for (int step = 0; step < 400 && !Bout.Fighting; step++)
        {
            Pass(0.1f);
        }

        Bout.Fighting.ShouldBeTrue();
    }

    private void Win()
    {
        PlayerState fighter = game.Context.Active.First(one => one.Map == "arena");

        foreach (EnemyState foe in Foes.ToList())
        {
            game.Services.Combat.Wound(game.Context, fighter, foe, 100000);
        }

        Pass(0.1f);
        Bout.Fighting.ShouldBeFalse();
    }

    private GameState Reload()
    {
        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        game.Services.Simulations.Create(read);
        return read;
    }
}
