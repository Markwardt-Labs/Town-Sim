namespace Markwardt.TownSim;

/// <summary>Tests that every member of the game's state survives being saved, sent and read back.</summary>
internal sealed class RoundTripTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();
    private readonly StatePopulator populator = new();

    /// <summary>Every type of the state is written and read with no member left behind.</summary>
    [Test]
    public void EveryStateTypeHasOnlyMembersThatAreRead()
    {
        List<string> lost = [];

        foreach (Type type in typeof(GameState).Assembly.GetTypes().Where(type => type.IsClass && !type.IsAbstract && type.Namespace == "Markwardt.TownSim" && StateTypes().Contains(type)))
        {
            lost.AddRange(populator.Lost(type).Select(property => $"{type.Name}.{property.Name}"));
        }

        lost.ShouldBeEmpty();
        StateTypes().ShouldContain(typeof(SupperState));
        StateTypes().ShouldContain(typeof(CommissionState));
        StateTypes().ShouldContain(typeof(Letter));
    }

    /// <summary>A game with every member set is the same after a save and a load.</summary>
    [Test]
    public void AGameWithEveryMemberSetSurvivesJson()
    {
        GameState state = Full();

        services.Json.Write(state).ShouldContain("\"Honors\":[\"word\"]");
        GameState read = services.Json.Read<GameState>(services.Json.Write(state));

        services.Json.Write(read).ShouldBe(services.Json.Write(state));
        Compare(state, read, "GameState");
    }

    /// <summary>Every piece of the game sent to a joined player arrives whole.</summary>
    [Test]
    public void EveryMessageSurvivesTheWire()
    {
        GameState state = Full();
        PlayerState player = state.Players.Values.First();
        VillagerState villager = state.Villagers.Values.First();
        MapState map = state.Maps.Values.First();
        Snapshot snapshot = new()
        {
            Minutes = 400,
            Arena = state.Arena,
            Supper = state.Supper,
            Matches = state.Matches,
            Seek = state.Seek,
            Players = [],
            Villagers = [],
            Enemies = state.Enemies,
            Animals = state.Animals,
            Slimes = state.Slimes,
            Pets = state.Pets,
            Critters = state.Critters,
            Birds = state.Birds,
            Balloons = state.Balloons,
            Shoals = state.Shoals,
            Glints = state.Glints,
            Arrows = state.Arrows,
            Shots = state.Shots,
            Drops = state.Drops,
            Bombs = state.Bombs,
        };

        foreach (NetMessage message in (NetMessage[])[new() { State = state, PlayerId = "x" }, new() { World = state.World }, new() { Player = player }, new() { Villager = villager }, new() { Map = map }, new() { Snapshot = snapshot }])
        {
            NetMessage? unpacked = services.Wire.Unpack(services.Wire.Pack(message), 64 * 1024 * 1024);

            unpacked.ShouldNotBeNull();
            services.Json.Write(unpacked).ShouldBe(services.Json.Write(message));
        }
    }

    /// <summary>Everything that is in the game is sent to a joined player, either whole or among what moves.</summary>
    [Test]
    public void EveryPartOfTheGameIsSent()
    {
        string[] whole = [nameof(GameState.World), nameof(GameState.Players), nameof(GameState.Villagers), nameof(GameState.Maps), nameof(GameState.Phase), nameof(GameState.Minutes)];
        string[] hostOnly = [nameof(GameState.Netted), nameof(GameState.SlimeDay), nameof(GameState.SlimeVisits), nameof(GameState.SlimeSeconds), nameof(GameState.Sounding)];
        string[] snapshot = [.. typeof(Snapshot).GetProperties().Select(property => property.Name)];

        string[] missing = [.. typeof(GameState).GetProperties().Select(property => property.Name).Where(name => !whole.Contains(name) && !hostOnly.Contains(name) && !snapshot.Contains(name))];

        missing.ShouldBeEmpty();
    }

    /// <summary>A late game on the host is seen alike by a player who joins it, apart from what moves.</summary>
    [Test]
    public void AJoinedPlayerSeesTheSameGame()
    {
        GameState state = Full();
        state.Players.Clear();
        state.Players["ada"] = new PlayerState { Id = "ada", Name = "Ada", Map = "settlement", Connected = true };
        NetMessage message = new() { State = state, PlayerId = "bo" };

        GameState seen = services.Wire.Unpack(services.Wire.Pack(message), 64 * 1024 * 1024)!.State!;

        services.Json.Fingerprint(seen).ShouldBe(services.Json.Fingerprint(state));
    }

    /// <summary>A save made before the newest additions is brought up to a world that can be played on.</summary>
    [Test]
    public void AnOldSaveIsBroughtUp()
    {
        TestGame game = new(11, "Ada", "Bo");
        GameState state = game.State;
        string[] added = ["arena", "tavern_room", "headland", "seacave", "reef", "volcano", "frostpeak", "isle", "dunes", "marsh", "highlands", "coast"];

        foreach (string map in added)
        {
            state.Maps.Remove(map);
        }

        state.Villagers.Remove("ione");
        GameState old = services.Json.Read<GameState>(services.Json.Write(state));

        ISimulation simulation = services.Simulations.Create(old);

        foreach (string map in added)
        {
            old.Maps.ShouldContainKey(map);
        }

        old.Villagers.Count.ShouldBe(services.Catalog.Villagers.Count);

        for (int step = 0; step < 20; step++)
        {
            simulation.Step(0.1f);
        }

        old.Players.Values.ShouldAllBe(player => float.IsFinite(player.X) && float.IsFinite(player.Y));
    }

    private GameState Full()
    {
        GameState state = (GameState)populator.Make(typeof(GameState))!;
        TestGame game = new(5, "Ada");
        state.Maps = game.State.Maps;
        state.Maps.Values.First().Objects[3] = (MapObject)populator.Make(typeof(MapObject))!;
        state.Maps.Values.First().Soil[4] = (SoilState)populator.Make(typeof(SoilState))!;
        return state;
    }

    private HashSet<Type> StateTypes()
    {
        HashSet<Type> found = [];
        Queue<Type> queue = new([typeof(GameState), typeof(NetMessage), typeof(Snapshot)]);

        while (queue.TryDequeue(out Type? type))
        {
            if (!found.Add(type))
            {
                continue;
            }

            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.GetCustomAttribute<JsonIgnoreAttribute>() is null))
            {
                foreach (Type inner in Inner(property.PropertyType))
                {
                    queue.Enqueue(inner);
                }
            }
        }

        return found;
    }

    private IEnumerable<Type> Inner(Type type)
    {
        Type real = Nullable.GetUnderlyingType(type) ?? type;

        if (real.IsGenericType)
        {
            return real.GetGenericArguments().SelectMany(Inner);
        }

        return real.IsArray ? Inner(real.GetElementType()!) : real.Namespace == "Markwardt.TownSim" && (real.IsClass || real.IsValueType) && !real.IsEnum ? [real] : [];
    }

    private void Compare(object expected, object actual, string path)
    {
        foreach (PropertyInfo property in populator.Settable(expected.GetType()))
        {
            string json = services.Json.Write(property.GetValue(expected));
            services.Json.Write(property.GetValue(actual)).ShouldBe(json, $"{path}.{property.Name}");
        }
    }
}
