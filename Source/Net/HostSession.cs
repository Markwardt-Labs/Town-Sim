namespace Markwardt.TownSim;

/// <summary>The session that runs the game, saves it, and keeps the other players up to date.</summary>
internal sealed class HostSession : IGameSession
{
    private readonly ISimulation simulation;
    private readonly IStoryDirector director;
    private readonly ITransport? transport;
    private readonly IWire wire;
    private readonly IGameJson json;
    private readonly ISaveStore saves;
    private readonly string save;
    private readonly Dictionary<int, string> peers = [];
    private readonly HashSet<int> refused = [];
    // Connections that have said nothing that could be read, and for how long, each of which holds one of the few places.
    private readonly Dictionary<int, float> silent = [];
    private readonly float patience = 10;
    // Newcomers told to make a character, who may take their time over it but not for ever.
    private readonly Dictionary<int, float> creating = [];
    private readonly float creatingPatience = 900;
    private readonly Dictionary<string, string> sent = [];
    private readonly Dictionary<string, string> placed = [];
    private readonly IAreas areas = new Areas();
    // The maps each joined player holds a copy of: the one they stand on and those connected to it.
    private readonly Dictionary<int, HashSet<string>> held = [];
    private float stoneSeconds;
    private float snapshotSeconds;
    private float syncSeconds;
    private (int Day, DayPhase Phase) told = (1, DayPhase.Morning);

    /// <summary>Starts hosting.</summary>
    /// <param name="simulation">The game.</param>
    /// <param name="director">Its storyteller.</param>
    /// <param name="transport">The connection for other players, or null to play alone.</param>
    /// <param name="wire">The packing of messages.</param>
    /// <param name="json">The writing of state.</param>
    /// <param name="saves">Where the game is saved.</param>
    /// <param name="save">The name of the save.</param>
    /// <param name="player">The name to play under, or null to take up the character the host has in the game.</param>
    /// <param name="key">The secret of the host's machine, which keeps their character theirs.</param>
    /// <param name="look">How the host's character looks if the save does not know them yet, or null to be given one.</param>
    public HostSession(ISimulation simulation, IStoryDirector director, ITransport? transport, IWire wire, IGameJson json, ISaveStore saves, string save, string? player, string key, Appearance? look = null)
    {
        this.simulation = simulation;
        this.director = director;
        this.transport = transport;
        this.wire = wire;
        this.json = json;
        this.saves = saves;
        this.save = save;
        GameState state = simulation.Context.State;
        // A save from before characters were claimed has the host's first, under no machine's secret.
        string? own = player is null ? simulation.Own(key) ?? state.Players.Values.FirstOrDefault(found => found.Key is null)?.Id : null;
        PlayerId = (own is null ? simulation.Join(player ?? "Farmer", key, look) : simulation.Resume(own, key)).Id;
        state.World.Host = PlayerId;
    }

    /// <summary>Gets the version both sides must share.</summary>
    public static string Version => "TownSim/61";

    /// <inheritdoc />
    public GameState State => simulation.Context.State;

    /// <inheritdoc />
    public string PlayerId { get; }

    /// <inheritdoc />
    public bool IsHost => true;

    /// <inheritdoc />
    public bool IsShared => transport is not null;

    /// <inheritdoc />
    public string? Failure => null;

    /// <inheritdoc />
    public bool NeedsCharacter => false;

    /// <inheritdoc />
    public string Status => $"{(transport is null ? "Playing alone" : $"Hosting, {peers.Count} joined")}. {director.Status}";

    /// <inheritdoc />
    public int MapRevision { get; private set; }

    /// <inheritdoc />
    public string Trouble { get; private set; } = "";

    /// <summary>Saves the game now.</summary>
    /// <returns>False when it could not be written.</returns>
    public bool Save()
    {
        try
        {
            saves.Save(save, State);
            return true;
        }
        // Writing the state can fail for more than the disk's reasons, and shutting down must not stop short for any of them.
        catch (Exception failure)
        {
            GD.PushWarning($"The game could not be saved: {failure.Message}");
            return false;
        }
    }

    /// <inheritdoc />
    public void Send(PlayerCommand command)
        => simulation.Apply(PlayerId, command);

    /// <inheritdoc />
    public void Introduce(Newcomer character)
    {
        // The host's character is settled before the session starts.
    }

    /// <inheritdoc />
    public IReadOnlyList<SimEvent> Update(float seconds)
    {
        Receive(seconds);
        simulation.Step(seconds);
        director.Update(simulation, seconds);
        Remember(seconds);
        ISimContext context = simulation.Context;
        List<SimEvent> events = [.. context.Events];
        context.Events.Clear();

        // Only what changes on the map the host is looking at needs its view drawn again.
        string shown = State.Players.TryGetValue(PlayerId, out PlayerState? self) ? self.Map : "";

        if (context.ChangedMaps.Contains(shown) || context.ChangedCells.Any(cell => cell.Map == shown))
        {
            MapRevision++;
        }

        Publish(events, seconds);
        context.ChangedCells.Clear();
        context.ChangedMaps.Clear();

        if (simulation.DayEnded && !Save())
        {
            // Said with the next update, so that the players can see to it while the game still runs.
            context.Toast(null, "The game could not be saved. Check the disk and the saves folder.");
        }

        return [.. events.Where(happened => happened.Player is null || happened.Player == PlayerId)];
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        try
        {
            foreach (string player in peers.Values)
            {
                simulation.Leave(player);
            }

            if (!Save())
            {
                Trouble = "The game could not be saved. Check the disk and the saves folder.";
            }
        }
        finally
        {
            transport?.Dispose();
            await director.DisposeAsync();
        }
    }

    // Where the waystones stand goes in the shared facts, so that a player whose copy lacks the map of a stone still sees it on the list.
    private void Remember(float seconds)
    {
        stoneSeconds -= seconds;

        if (stoneSeconds > 0)
        {
            return;
        }

        stoneSeconds = 1;
        List<string> stones = [.. State.Maps.Values.OrderBy(map => map.Id, StringComparer.Ordinal).SelectMany(map => map.Objects
            .Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "waystone" })
            .Select(pair => map.CellAt(pair.Key))
            .OrderBy(cell => cell.Y).ThenBy(cell => cell.X)
            .Select(cell => $"{map.Id}|{cell.X}|{cell.Y}"))];

        if (!stones.SequenceEqual(State.World.Stones))
        {
            State.World.Stones = stones;
        }
    }

    private void Receive(float seconds)
    {
        if (transport is null)
        {
            return;
        }

        foreach (TransportEvent happened in transport.Poll())
        {
            if (happened.Kind == TransportEventKind.Disconnected)
            {
                refused.Remove(happened.Peer);
                silent.Remove(happened.Peer);
                creating.Remove(happened.Peer);

                held.Remove(happened.Peer);

                if (peers.Remove(happened.Peer, out string? gone))
                {
                    simulation.Leave(gone);
                }

                continue;
            }

            if (happened.Kind == TransportEventKind.Connected)
            {
                silent[happened.Peer] = 0;
                continue;
            }

            // Whatever one already turned away still had on the way is not listened to.
            if (happened.Kind != TransportEventKind.Data || refused.Contains(happened.Peer) || wire.Unpack(happened.Data, 16384) is not { } message)
            {
                continue;
            }

            silent.Remove(happened.Peer);

            // Greeting again without a character does not start the time to make one afresh.
            if (message.Name is not null || peers.ContainsKey(happened.Peer))
            {
                creating.Remove(happened.Peer);
            }

            if (peers.TryGetValue(happened.Peer, out string? player))
            {
                if (message.Command is { } command)
                {
                    simulation.Apply(player, command);
                }
            }
            else if (message.Version != Version)
            {
                Refuse(happened.Peer, "The host runs a different version of the game.");
            }
            else
            {
                // A greeting without a name asks for the character this machine already has here.
                string? returning = message.Name is { } asked ? simulation.Playing(asked, message.Key, peers.ContainsValue) : simulation.Own(message.Key, peers.ContainsValue);

                if (message.Name is null && returning is null)
                {
                    transport.Send(happened.Peer, wire.Pack(new NetMessage { Stranger = true }));
                    creating.TryAdd(happened.Peer, 0);
                    continue;
                }

                // A machine that dropped out and came back before it was missed takes up where it was.
                if (returning is not null && peers.FirstOrDefault(peer => peer.Value == returning) is { Value: not null } stale)
                {
                    peers.Remove(stale.Key);
                    held.Remove(stale.Key);
                    simulation.Leave(returning);
                    Refuse(stale.Key, "You joined again from this computer.");
                }

                if (returning is null && message.Name is { } unknown && !simulation.Room(unknown, message.Key))
                {
                    Refuse(happened.Peer, "This campaign has no room for another farmer.");
                    continue;
                }

                PlayerState joined = message.Name is { } name ? simulation.Join(name, message.Key, message.Look) : simulation.Resume(returning!, message.Key);
                peers[happened.Peer] = joined.Id;
                MapRevision++;
                // The newcomer's copy may differ from what was last sent, so a change back to that must go out again.
                sent.Clear();
                HashSet<string> wanted = [.. areas.Loaded(State, [joined.Map])];
                held[happened.Peer] = wanted;
                transport.Send(happened.Peer, Whole(joined.Id, wanted));
            }
        }

        // A newcomer may take as long as they like making a character, which comes after their first word.
        foreach (int peer in silent.Keys.ToList())
        {
            if ((silent[peer] += seconds) > patience)
            {
                silent.Remove(peer);
                Refuse(peer, "Nothing was heard from you.");
            }
        }

        foreach (int peer in creating.Keys.ToList())
        {
            if ((creating[peer] += seconds) > creatingPatience)
            {
                creating.Remove(peer);
                Refuse(peer, "You took too long to make your character.");
            }
        }
    }

    // Told why, and then let go, so that they do not go on holding one of the few places.
    private void Refuse(int peer, string reason)
    {
        refused.Add(peer);
        transport!.Send(peer, wire.Pack(new NetMessage { Rejected = reason }));
        transport.Disconnect(peer);
    }

    private void Publish(List<SimEvent> events, float seconds)
    {
        snapshotSeconds -= seconds;
        syncSeconds -= seconds;

        if (transport is null || peers.Count == 0)
        {
            return;
        }

        ISimContext context = simulation.Context;

        // The new hour goes ahead of the maps, or what a night cleared away would be seen there as breaking now.
        if (told != (State.World.Day, State.Phase))
        {
            told = (State.World.Day, State.Phase);
            Broadcast(new NetMessage { Minutes = State.Minutes, World = State.World });
        }

        // Only those holding a map are told what changes in it; the others are given it whole when they come to need it.
        foreach (string id in context.ChangedMaps)
        {
            if (State.Maps.TryGetValue(id, out MapState? map))
            {
                Broadcast(new NetMessage { Map = map }, holders: id);
            }
        }

        List<CellUpdate> cells = [.. context.ChangedCells
            .Where(cell => !context.ChangedMaps.Contains(cell.Map) && State.Maps.TryGetValue(cell.Map, out MapState? touched) && touched.Holds(cell.Index))
            .Select(cell => new CellUpdate { Map = cell.Map, Index = cell.Index, Ground = (Ground)State.Maps[cell.Map].Tiles[cell.Index], Object = State.Maps[cell.Map].Objects.GetValueOrDefault(cell.Index), Soil = State.Maps[cell.Map].Soil.GetValueOrDefault(cell.Index) })];

        foreach ((int peer, HashSet<string> maps) in held)
        {
            if (cells.Where(cell => maps.Contains(cell.Map)).ToList() is { Count: > 0 } theirs)
            {
                transport.Send(peer, wire.Pack(new NetMessage { Cells = theirs }));
            }
        }

        List<(int Peer, string Map)> dropped = Stream();

        List<string> gone = [.. context.ChangedMaps.Where(id => !State.Maps.ContainsKey(id))];

        // A player who changed map is told at once, or the door they came through is heard on a map they think they are not on.
        bool moved = State.Players.Values.Any(player => placed.GetValueOrDefault(player.Id) != player.Map);

        // Changes of state go out first, so an event that opens something finds it already there.
        if (syncSeconds <= 0 || gone.Count > 0 || moved || events.Any(happened => happened.Kind is not (SimEventKind.Sound or SimEventKind.Effect)))
        {
            syncSeconds = 0.1f;
            Sync("world", State.World, new NetMessage { World = State.World });

            foreach (PlayerState player in State.Players.Values)
            {
                Sync("p:" + player.Id, player, new NetMessage { Player = player });
                placed[player.Id] = player.Map;
            }

            foreach (VillagerState villager in State.Villagers.Values)
            {
                Sync("v:" + villager.Id, villager, new NetMessage { Villager = villager });
            }
        }

        // Only after the players, so that nobody is still thought to stand in what is thrown away.
        foreach (string id in gone)
        {
            Broadcast(new NetMessage { Gone = id });
        }

        foreach ((int peer, string id) in dropped)
        {
            transport.Send(peer, wire.Pack(new NetMessage { Gone = id }));
        }

        foreach ((int peer, string player) in peers)
        {
            List<SimEvent> theirs = [.. events.Where(happened => happened.Player is null || happened.Player == player)];

            if (theirs.Count > 0)
            {
                transport.Send(peer, wire.Pack(new NetMessage { Events = theirs }));
            }
        }

        if (snapshotSeconds <= 0)
        {
            snapshotSeconds = 0.05f;
            Dictionary<string, Snapshot> taken = [];

            foreach ((int peer, HashSet<string> maps) in held)
            {
                string key = string.Join('|', maps.Order(StringComparer.Ordinal));

                if (!taken.TryGetValue(key, out Snapshot? snapshot))
                {
                    taken[key] = snapshot = Capture(maps);
                }

                transport.Send(peer, wire.Pack(new NetMessage { Snapshot = snapshot }), false);
            }
        }
    }

    // A copy of the whole game for someone just joined, holding only the maps they have a use for.
    private byte[] Whole(string player, HashSet<string> maps)
    {
        Dictionary<string, MapState> all = State.Maps;
        State.Maps = all.Where(pair => maps.Contains(pair.Key)).ToDictionary();

        try
        {
            return wire.Pack(new NetMessage { PlayerId = player, State = State });
        }
        finally
        {
            State.Maps = all;
        }
    }

    // Brings each player's copy in line with where they stand: maps they have come near are sent whole before anything moves them there, and those they have left behind are let go once they have gone.
    private List<(int Peer, string Map)> Stream()
    {
        List<(int Peer, string Map)> dropped = [];

        foreach ((int peer, string player) in peers)
        {
            if (!held.TryGetValue(peer, out HashSet<string>? have) || !State.Players.TryGetValue(player, out PlayerState? self))
            {
                continue;
            }

            HashSet<string> wanted = [.. areas.Loaded(State, [self.Map])];

            foreach (string id in wanted.Where(id => !have.Contains(id)))
            {
                transport!.Send(peer, wire.Pack(new NetMessage { Map = State.Maps[id] }));
            }

            dropped.AddRange(have.Where(id => !wanted.Contains(id) && State.Maps.ContainsKey(id)).Select(id => (peer, id)));
            held[peer] = wanted;
        }

        return dropped;
    }

    private void Sync<T>(string key, T value, NetMessage message)
    {
        string now = json.Fingerprint(value);

        if (sent.GetValueOrDefault(key) != now)
        {
            sent[key] = now;
            Broadcast(message);
        }
    }

    private void Broadcast(NetMessage message, bool reliable = true, string? holders = null)
    {
        byte[] packet = wire.Pack(message);

        foreach (int peer in peers.Keys.Where(peer => holders is null || (held.TryGetValue(peer, out HashSet<string>? maps) && maps.Contains(holders))))
        {
            transport!.Send(peer, packet, reliable);
        }
    }

    private Snapshot Capture(HashSet<string> maps)
        => new()
        {
            Minutes = State.Minutes,
            TrapSeconds = State.TrapSeconds,
            Players = [.. State.Players.Values.Where(player => player.Connected).Select(player => new Mover
            {
                Id = player.Id, Map = player.Map, X = player.X, Y = player.Y, Facing = player.Facing, Moving = player.Moving, Sprinting = player.Sprinting,
                Activity = player.Activity, Seconds = player.ActivitySeconds, Act = player.Act, ActSeconds = player.ActSeconds, ActItem = player.ActItem, Swings = player.Swings, Invulnerable = player.Invulnerable, Health = player.Health, Energy = player.Energy, Mounted = player.Mounted, Ride = player.Ride, Afloat = player.Afloat, DashSeconds = player.DashSeconds,
            })],
            Villagers = [.. State.Villagers.Values.Where(villager => villager.Arrived).Select(villager => new Mover
            {
                Id = villager.Id, Map = villager.Map, X = villager.X, Y = villager.Y, Facing = villager.Facing, Moving = villager.Moving,
            })],
            Arena = State.Arena,
            Supper = State.Supper,
            Matches = State.Matches,
            Seek = State.Seek,
            Enemies = [.. State.Enemies.Where(enemy => maps.Contains(enemy.Map))],
            Drops = [.. State.Drops.Where(drop => maps.Contains(drop.Map))],
            Animals = [.. State.Animals.Where(animal => maps.Contains(animal.Map))],
            Slimes = State.Slimes,
            Pets = [.. State.Pets.Where(pet => maps.Contains(pet.Map))],
            Critters = [.. State.Critters.Where(critter => maps.Contains(critter.Map))],
            Birds = [.. State.Birds.Where(bird => maps.Contains(bird.Map))],
            Balloons = [.. State.Balloons.Where(balloon => maps.Contains(balloon.Map))],
            Shoals = State.Shoals.Where(pair => maps.Contains(pair.Key)).ToDictionary(),
            Glints = State.Glints.Where(pair => maps.Contains(pair.Key)).ToDictionary(),
            Arrows = [.. State.Arrows.Where(arrow => maps.Contains(arrow.Map))],
            Shots = [.. State.Shots.Where(shot => maps.Contains(shot.Map))],
            Bombs = [.. State.Bombs.Where(bomb => maps.Contains(bomb.Map))],
        };
}
