namespace Markwardt.TownSim;

/// <summary>Tests of hide and seek with the neighbors.</summary>
internal sealed class HideAndSeekTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    private SeekState Seek => game.State.Seek;

    /// <summary>A fair morning with three playful neighbors in the valley.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.World.Weather = Weather.Sunny;
        game.State.Phase = DayPhase.Morning;
        game.Arrive("finn", "marigold", "tamsin");
    }

    /// <summary>Asking begins a count, after which the neighbors are out of sight and nowhere to be talked to.</summary>
    [Test]
    public void AskingSendsThemIntoHiding()
    {
        Ask(game.Player, "finn");

        Seek.Hiders.Select(hider => hider.Villager).Order().ShouldBe(["finn", "marigold", "tamsin"]);
        Seek.Total.ShouldBe(3);
        Seek.Count.ShouldBeGreaterThan(0);
        game.Player.Conversation.ShouldBeNull();
        game.Messages.ShouldContain(message => message.StartsWith("Finn: ", StringComparison.Ordinal));
        Seek.Hiders.ShouldAllBe(hider => game.State.Villagers[hider.Villager].Map == "hiding");

        // Nobody is found while the count runs.
        HiderState first = Seek.Hiders[0];
        Look(game.Player, first);
        first.Found.ShouldBeFalse();

        game.Run(9);
        Seek.Count.ShouldBe(0);
        Seek.Running.ShouldBeTrue();
        game.Messages.ShouldContain(message => message.StartsWith("Ready or not!", StringComparison.Ordinal));
        Seek.Hiders.ShouldAllBe(hider => game.State.Villagers[hider.Villager].Map == "hiding");
    }

    /// <summary>Whoever finds a hider is warmed to, handed a present and credited, and the neighbor steps out.</summary>
    [Test]
    public void FindingIsRewarded()
    {
        Begin();
        HiderState hider = Seek.Hiders[0];
        string villager = hider.Villager;
        int before = game.Player.Relationship(villager).Points;
        int held = Carried(game.Player);

        Look(game.Player, hider);

        hider.Found.ShouldBeTrue();
        Seek.Found.ShouldBe(1);
        game.Player.Relationship(villager).Points.ShouldBe(before + 40);
        Carried(game.Player).ShouldBe(held + 1);
        game.World.Total("hiders_found").ShouldBe(1);
        game.World.HidingPlaces.ShouldBe([hider.Place]);
        game.State.Villagers[villager].Map.ShouldBe(hider.Map);
        game.State.Villagers[villager].Bubble.ShouldBe(game.Services.Catalog.Hiders.First(info => info.Villager == villager).Found);

        // A second look is only a word with them, and in a moment they are about their own day again.
        Look(game.Player, hider);
        Seek.Found.ShouldBe(1);
        game.Send(game.Player, CommandKind.EndTalk);
        game.Run(7);
        Seek.Holds(villager).ShouldBeFalse();
        game.State.Villagers[villager].Map.ShouldNotBe("hiding");
    }

    /// <summary>A look from too far off, or at some other tile, finds nobody.</summary>
    [Test]
    public void OnlyAnAimedLookNearbyFinds()
    {
        Begin();
        HiderState hider = Seek.Hiders[0];
        game.Stand(game.Player, new Cell(hider.Spot.X, hider.Spot.Y + 6), hider.Map);
        game.Send(game.Player, CommandKind.Interact, hider.Spot);
        hider.Found.ShouldBeFalse();

        game.Stand(game.Player, hider.Spot, hider.Map);
        game.Services.HideAndSeek.Find(game.Context, game.Player, new Cell(hider.Spot.X, hider.Spot.Y)).ShouldBeTrue();
    }

    /// <summary>Any farmer may do the finding, and the game goes on while any is left to play.</summary>
    [Test]
    public void AnyNumberOfFarmersSeek()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        Begin();

        foreach (HiderState hider in Seek.Hiders.ToList())
        {
            Look(hider == Seek.Hiders[0] ? game.Player : bo, hider);
        }

        Seek.Found.ShouldBe(3);
        Seek.Running.ShouldBeFalse();
        game.Messages.ShouldContain("Everyone is found. That was a good game!");
        game.Simulation.Leave("bo");
        game.Run(8);
        Seek.Hiders.ShouldBeEmpty();
    }

    /// <summary>One farmer leaving spoils nothing, and the last one leaving ends the game.</summary>
    [Test]
    public void TheGameEndsWhenEverybodyHasLeft()
    {
        game.Simulation.Join("Bo");
        Begin();

        game.Simulation.Leave(game.Player.Id);
        Seek.Hiders.Count.ShouldBe(3);
        game.Simulation.Leave("bo");

        Seek.Hiders.ShouldBeEmpty();
        game.State.Villagers["finn"].Map.ShouldBe("settlement");
    }

    /// <summary>One game a day.</summary>
    [Test]
    public void OnlyOnceADay()
    {
        Begin();
        game.Services.HideAndSeek.Abandon(game.Context);
        Ask(game.Player, "finn");

        Seek.Hiders.ShouldBeEmpty();
        game.Messages.ShouldContain("That was game enough for one day.");

        game.Sleep();
        game.State.SeekRefusal.ShouldNotBe("That was game enough for one day.");
    }

    /// <summary>No game in the evening, in the rain, on a festival or with a neighbor who has other things to do.</summary>
    [Test]
    public void SometimesThereIsNoGame()
    {
        game.State.Phase = DayPhase.Evening;
        Ask(game.Player, "finn");
        game.State.Phase = DayPhase.Morning;
        game.World.Weather = Weather.Rain;
        Ask(game.Player, "finn");
        game.World.Weather = Weather.Sunny;
        game.World.Festival = "Potluck";
        Ask(game.Player, "finn");
        game.World.Festival = "";
        game.State.Villagers["finn"].Following = game.Player.Id;
        Ask(game.Player, "finn");

        Seek.Hiders.ShouldBeEmpty();
        Seek.Day.ShouldBe(0);
        game.Messages.ShouldContain("Finn is busy just now.");

        // Somebody who does not play is not asked.
        game.State.Villagers["finn"].Following = null;
        game.Arrive("bram");
        Ask(game.Player, "bram");
        Seek.Hiders.ShouldBeEmpty();
    }

    /// <summary>The day moving on ends the game, and so does turning in.</summary>
    [Test]
    public void TheDayMovingOnEndsIt()
    {
        Begin();
        game.Send(game.Player, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        Seek.Hiders.ShouldBeEmpty();
        game.State.Villagers["finn"].Map.ShouldBe("settlement");
        game.State.Villagers["finn"].Bubble.ShouldBe("The one that got away!");
        game.Messages.ShouldContain(message => message.StartsWith("Hide and seek is over", StringComparison.Ordinal));

        game.World.Day++;
        game.State.Phase = DayPhase.Morning;
        Begin();
        game.Sleep();
        Seek.Hiders.ShouldBeEmpty();
        game.State.Villagers["finn"].Map.ShouldNotBe("hiding");
    }

    /// <summary>A neighbor wanted elsewhere leaves the game, as does one whose hiding place is taken away.</summary>
    [Test]
    public void SomebodyNeededElsewhereSlipsAway()
    {
        Begin();
        game.State.Villagers["finn"].Following = game.Player.Id;
        game.Run(0.2f);
        Seek.Holds("finn").ShouldBeFalse();

        HiderState other = Seek.Hiders[0];
        MapState map = game.State.Maps[other.Map];

        if (other.Building is { } building)
        {
            map.Buildings.RemoveAll(standing => standing.Id == building);
        }
        else
        {
            map.Objects.Remove(map.Index(other.Cover));
        }

        game.Run(0.2f);
        Seek.Holds(other.Villager).ShouldBeFalse();
        game.State.Villagers[other.Villager].Map.ShouldBe("settlement");
        Seek.Hiders.Count.ShouldBe(1);

        game.World.Festival = "Potluck";
        game.Run(0.2f);
        Seek.Hiders.ShouldBeEmpty();
    }

    /// <summary>A saved game taken up again has nobody in hiding, though the day's game still counts.</summary>
    [Test]
    public void ASavedGameIsTakenUpWithNobodyHiding()
    {
        Begin();
        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        read.Seek.Hiders.Count.ShouldBe(3);

        ISimulation loaded = game.Services.Simulations.Create(read);

        loaded.Context.State.Seek.Hiders.ShouldBeEmpty();
        loaded.Context.State.Seek.Day.ShouldBe(game.World.Day);
        loaded.Context.State.Villagers.Values.ShouldAllBe(villager => villager.Map != "hiding");
    }

    /// <summary>Across many worlds, every place a neighbor could hide can be walked to and has something there to hide behind, on the farm and past the mended bridge.</summary>
    [Test]
    public void EveryHidingPlaceCanBeWalkedTo()
    {
        HashSet<string> kinds = [];

        for (int seed = 1; seed <= 25; seed++)
        {
            TestGame world = new(seed);
            world.Services.HideAndSeek.Spots(world.Context).ShouldAllBe(spot => spot.Map == "settlement");

            foreach (VillagerInfo info in world.Services.Catalog.Villagers)
            {
                Cell door = world.Services.Generator.DoorOf(info.Id);
                BuildingState house = world.Services.Generator.House("house_" + info.Id, "house_" + info.Id, seed % 4, door);
                world.Farm.Buildings.Add(house);

                foreach (Cell cell in Enumerable.Range(house.Y, house.Height).SelectMany(y => Enumerable.Range(house.X, house.Width).Select(x => new Cell(x, y))))
                {
                    world.Farm.Objects.Remove(world.Farm.Index(cell));
                }
            }

            foreach (MapState map in world.State.Maps.Values)
            {
                foreach (int index in map.Objects.Where(pair => pair.Value is { Kind: ObjectKind.Obstacle, Item: "bridge" }).Select(pair => pair.Key).ToList())
                {
                    map.Objects.Remove(index);
                }
            }

            Cell start = world.Farm.OpenNear(world.Farm.Places["plaza"]);
            MapState river = world.State.Maps["river"];
            Warp over = world.Farm.Warps.First(warp => warp.Map == "river");
            world.Services.Pathfinder.Find(world.Farm, start, over.From).ShouldNotBeEmpty($"seed {seed}");
            IReadOnlyList<HiderState> spots = world.Services.HideAndSeek.Spots(world.Context);
            spots.ShouldContain(spot => spot.Map == "river", $"seed {seed}");
            spots.Count(spot => spot.Map == "settlement").ShouldBeGreaterThan(20, $"seed {seed}");

            foreach (HiderState spot in spots)
            {
                MapState map = world.State.Maps[spot.Map];
                string where = $"seed {seed}, {spot.Place} on {spot.Map} at {spot.Spot}";
                Cell from = map == river ? over.To : start;
                (spot.Spot == from || world.Services.Pathfinder.Find(map, from, spot.Spot).Count > 0).ShouldBeTrue(where);
                map.IsBlocked(spot.Spot).ShouldBeFalse(where);
                map.IsBlocked(spot.Cover).ShouldBeTrue(where);
                map.Warps.ShouldNotContain(warp => warp.From == spot.Spot, where);
                kinds.Add(spot.Place);
            }
        }

        kinds.Order().ShouldContain("bush");
        kinds.ShouldContain("tree");
        kinds.ShouldContain("rock");
        kinds.ShouldContain("building");
    }

    /// <summary>Now and then a neighbor asks for a game themselves, calling out when a farmer is by.</summary>
    [Test]
    public void ANeighborNowAndThenAsks()
    {
        int asked = 0;

        for (int day = 2; day < 30; day++)
        {
            game.World.Day = day;
            game.State.Phase = DayPhase.Morning;
            game.Stand(game.Player, new Cell(30, 26));
            game.Services.HideAndSeek.Update(game.Context, 0.1f);

            if (Seek.Inviter is not { } inviter)
            {
                continue;
            }

            asked++;
            VillagerState villager = game.State.Villagers[inviter];
            game.Stand(game.Player, new Cell((int)villager.X, (int)villager.Y + 1));
            villager.Bubble = "";
            game.Services.HideAndSeek.Update(game.Context, 0.1f);
            villager.Bubble.ShouldBe(game.Services.Catalog.Hiders.First(info => info.Villager == inviter).Invite);
        }

        asked.ShouldBeInRange(1, 20);
    }

    /// <summary>Warmth grows as a farmer nears whoever is hidden, and says nothing of a map where nobody is.</summary>
    [Test]
    public void WarmthGrowsWithNearness()
    {
        SeekState seek = new() { Hiders = [new HiderState { Map = "settlement", Spot = new Cell(10, 10) }] };

        seek.Warmth("settlement", 11, 11).ShouldBe(4);
        seek.Warmth("settlement", 17, 10).ShouldBe(3);
        seek.Warmth("settlement", 24, 10).ShouldBe(2);
        seek.Warmth("settlement", 50, 40).ShouldBe(1);
        seek.Warmth("river", 11, 11).ShouldBe(0);
        seek.Hiders[0].Found = true;
        seek.Warmth("settlement", 11, 11).ShouldBe(0);
    }

    /// <summary>The hidden give themselves away with a giggle or a rustle, the more often with a farmer near.</summary>
    [Test]
    public void TheHiddenGiveThemselvesAway()
    {
        Begin();
        HiderState hider = Seek.Hiders[0];
        game.Stand(game.Player, hider.Spot, hider.Map);
        game.Context.Events.Clear();
        game.Run(10);

        List<string> tells = [.. game.Context.Events.Where(happened => happened.Kind == SimEventKind.Effect && happened.Map == hider.Map && happened.X == hider.Cover.X && happened.Y == hider.Cover.Y).Select(happened => happened.Text)];
        tells.ShouldContain("hide_giggle");
        tells.ShouldContain("hide_rustle");
        tells.Count.ShouldBeGreaterThanOrEqualTo(3);
    }

    /// <summary>Nothing is planted where somebody is hiding.</summary>
    [Test]
    public void NoSaplingGoesInOnAHider()
    {
        Begin();
        HiderState hider = Seek.Hiders[0];
        hider.Map.ShouldBe("settlement");
        MapState map = game.State.Maps[hider.Map];
        game.Stand(game.Player, new Cell(hider.Spot.X, hider.Spot.Y + 1), hider.Map);
        // A weed may well be growing where they stand.
        map.Objects.Remove(map.Index(hider.Spot));

        foreach (string seed in (string[])["acorn", "apple_sapling"])
        {
            game.Hold(game.Player, seed);
            game.Send(game.Player, CommandKind.Use, hider.Spot);

            map.ObjectAt(hider.Spot).ShouldBeNull(seed);
            game.Player.Inventory.CountOf(seed).ShouldBe(1);
        }
    }

    private void Ask(PlayerState player, string villager)
    {
        player.Conversation = new Conversation { Villager = villager };
        game.Send(player, CommandKind.HideAndSeek, text: villager);
        player.Conversation = null;
    }

    private void Begin()
    {
        Ask(game.Player, "finn");
        game.Run(9);
        Seek.Running.ShouldBeTrue();
    }

    private void Look(PlayerState player, HiderState hider)
    {
        game.Stand(player, hider.Spot, hider.Map);
        game.Send(player, CommandKind.Interact, hider.Spot);
    }

    private int Carried(PlayerState player)
        => player.Inventory.OfType<ItemStack>().Sum(stack => stack.Count);
}
