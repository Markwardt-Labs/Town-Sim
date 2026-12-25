namespace Markwardt.TownSim;

/// <summary>Tests that villagers are only ever sent where they can be met, and speak of the right time of day.</summary>
internal sealed class VillagerPlaceTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] places = ["work", "plaza", "pond", "farm", "tavern", "well", "market", "board", "forest_edge", "mine_entrance", "river_path", "ruins_gate", "ranch"];

    private TestGame game = null!;

    /// <summary>Starts a world with every villager living in it and nobody at home to watch them walk.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive([.. game.State.Villagers.Keys]);
        game.State.Enemies.Clear();
        game.Player.Map = "overworld";
    }

    /// <summary>Whoever is sent wherever it may be, each villager stands on open ground of their own and never on the way out to another map.</summary>
    [Test]
    public void EveryPlaceHasRoomForEveryVillager()
    {
        foreach (bool tavern in (ReadOnlySpan<bool>)[false, true])
        {
            if (tavern)
            {
                game.World.Projects.Add("tavern");
            }

            foreach (string place in places)
            {
                Send(place);
                List<Cell> stood = [];

                foreach (VillagerState villager in game.State.Villagers.Values)
                {
                    Cell at = new((int)villager.X, (int)villager.Y);
                    game.Farm.IsBlocked(at).ShouldBeFalse($"{villager.Id} at {place}");
                    game.Farm.Warps.ShouldNotContain(warp => warp.From == at, $"{villager.Id} at {place}");
                    stood.Add(at);
                }

                // Somebody at work may share a tile when what grew on theirs sends them to the next one over.
                if (place != "work")
                {
                    stood.Distinct().Count().ShouldBe(stood.Count, place);
                }
            }
        }
    }

    /// <summary>With the bridge still broken nobody waits beyond it.</summary>
    [Test]
    public void NobodyWaitsBeyondTheBrokenBridge()
    {
        game.World.Cleared.ShouldNotContain("bridge");
        Send("river_path");
        Pathfinder pathfinder = new();

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            pathfinder.Find(game.Farm, game.Farm.PlaceOf("settlement", "plaza"), new Cell((int)villager.X, (int)villager.Y)).ShouldNotBeEmpty(villager.Id);
        }
    }

    /// <summary>In every season, weather and time of day each villager's own day leads to open ground, and no two of them share a tile.</summary>
    [Test]
    public void EveryAuthoredDayCanBeLived()
    {
        foreach (Season season in Enum.GetValues<Season>())
        {
            foreach (Weather weather in Enum.GetValues<Weather>())
            {
                foreach (bool festival in (ReadOnlySpan<bool>)[false, true])
                {
                    game.World.Day = ((int)season * 28) + 3;
                    game.World.Weather = weather;
                    game.World.Projects.Add("tavern");
                    game.Services.Villagers.Plan(game.Context);

                    if (festival)
                    {
                        game.World.Festival = "Potluck";
                        game.Services.Festivals.Gather(game.Context, "plaza");
                    }

                    foreach (int minute in (ReadOnlySpan<int>)[360, 480, 600, 735, 800, 930, 1090, 1180, 1340])
                    {
                        game.State.Tell(minute);
                        game.State.Villagers.Values.ToList().ForEach(villager => villager.Aimed = null);
                        game.Services.Villagers.Update(game.Context, 0.01f);
                        HashSet<(string, Cell)> stood = [];

                        foreach (VillagerState villager in game.State.Villagers.Values)
                        {
                            Cell at = new((int)villager.X, (int)villager.Y);
                            string told = $"{villager.Id} {season} {weather} {minute}";
                            MapState map = game.State.Maps[villager.Map];
                            // Indoors they may be in their own bed or on their own chair, and nowhere else that is solid.
                            (map.IsBlocked(at) && !(villager.Map == "house_" + villager.Id && map.ObjectAt(at) is { Kind: ObjectKind.Bed } or { Item: "chair" })).ShouldBeFalse(told);
                            stood.Add((villager.Map, at)).ShouldBeTrue(told);
                        }
                    }
                }
            }
        }
    }

    /// <summary>Kept in by the weather, nobody is said to be doing in the morning or afternoon what belongs to the evening.</summary>
    [Test]
    public void AWetMorningIsNotCalledEvening()
    {
        game.World.Weather = Weather.Rain;
        game.Services.Villagers.Plan(game.Context);

        foreach (ScheduleEntry entry in game.State.Villagers.Values.SelectMany(villager => villager.Schedule).Where(entry => entry.Phase != DayPhase.Evening))
        {
            foreach (string late in (ReadOnlySpan<string>)["turning in", "dinner", "the dark", "evening", "bedtime"])
            {
                entry.Activity.ShouldNotContain(late);
            }
        }
    }

    /// <summary>A contest won by a single find counts it in the singular.</summary>
    [Test]
    public void OneEggIsOneEgg()
    {
        game.World.Day = 24;
        game.World.Festival = "Egg Hunt";
        game.World.Derby[game.Player.Id] = 1;

        game.Services.Festivals.Conclude(game.Context);

        game.Messages.ShouldContain($"{game.Player.Name} wins the Egg Hunt with 1 egg: bunny ears!");
    }

    /// <summary>A fence set down across a villager's way is walked round, not through.</summary>
    [Test]
    public void AFenceAcrossTheWayIsWalkedRound()
    {
        game.Player.Map = "overworld";
        VillagerState villager = game.State.Villagers["rowan"];
        Cell start = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, start);
        (villager.X, villager.Y) = (start.X + 0.5f, start.Y + 0.6f);
        villager.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = "plaza", Activity = "waiting" }];
        (villager.Aimed, villager.Map, villager.Goal) = (null, "settlement", default);
        game.Services.Villagers.Update(game.Context, 0.01f);
        villager.Path.Count.ShouldBeGreaterThan(4);
        Cell fenced = villager.Path[3];
        game.Farm.Objects[game.Farm.Index(fenced)] = new MapObject { Kind = ObjectKind.Placed, Item = "fence", Health = 1 };

        for (int step = 0; step < 60; step++)
        {
            game.Services.Villagers.Update(game.Context, 0.1f);
            new Cell((int)villager.X, (int)villager.Y).ShouldNotBe(fenced);
        }

        new Cell((int)villager.X, (int)villager.Y).ShouldNotBe(start);
    }

    // Everyone is planned to the one place and set there, as the storyteller may plan them.
    private void Send(string place)
    {
        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            villager.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = place, Activity = "waiting" }];
            (villager.Aimed, villager.Map, villager.Goal) = (null, "settlement", default);
        }

        game.Services.Villagers.Update(game.Context, 0.01f);
    }
}
