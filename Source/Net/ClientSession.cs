namespace Markwardt.TownSim;

/// <summary>The session of a player who joined: a copy of the game kept up to date by the host.</summary>
internal sealed class ClientSession(ITransport transport, IWire wire, IMovement movement, string? name, string key, Attires? look = null, string password = "") : IGameSession
{
    private (float X, float Y) heading;
    private bool sprint;
    // Where the host last had this player, to tell a lunge or a shove from walking.
    private (string Map, float X, float Y) heard = ("", 0, 0);
    private readonly float leap = 1.2f;
    private readonly string garbled = "The host sent something this game could not read.";
    private float waited;

    /// <inheritdoc />
    public GameState? State { get; private set; }

    /// <inheritdoc />
    public string PlayerId { get; private set; } = "";

    /// <inheritdoc />
    public bool IsHost => false;

    /// <inheritdoc />
    public bool IsShared => false;

    /// <inheritdoc />
    public string? Failure { get; private set; }

    /// <inheritdoc />
    public bool NeedsCharacter { get; private set; }

    /// <inheritdoc />
    public string Trouble => "";

    /// <inheritdoc />
    public string Status => State is null ? "Connecting to the host..." : "Joined a friend's game.";

    /// <inheritdoc />
    public int MapRevision { get; private set; }

    /// <inheritdoc />
    public string? Share(int port, string password)
        => "Only the host can let players join.";

    /// <inheritdoc />
    public void Unshare()
    {
    }

    /// <inheritdoc />
    public void Kick(string player)
    {
    }

    /// <inheritdoc />
    public void Send(PlayerCommand command)
    {
        if (command.Kind == CommandKind.Move)
        {
            heading = (command.X, command.Y);
            sprint = command.Number != 0;
        }

        transport.Send(1, wire.Pack(new NetMessage { Command = command }));
    }

    /// <inheritdoc />
    public void Retell(AiSettings choice)
    {
        // The storyteller is the host's.
    }

    /// <inheritdoc />
    public void Introduce(Newcomer character)
    {
        if (NeedsCharacter)
        {
            NeedsCharacter = false;
            waited = 0;
            Greet(character.Name, character.Look);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<SimEvent> Update(float seconds)
    {
        List<SimEvent> events = [];

        foreach (TransportEvent happened in transport.Poll())
        {
            switch (happened.Kind)
            {
                case TransportEventKind.Connected:
                    Greet(name, look);
                    break;
                case TransportEventKind.Disconnected:
                    Failure ??= State is null && !NeedsCharacter ? "Could not reach the host." : "The connection to the host was lost.";
                    break;
                case TransportEventKind.Data when wire.Unpack(happened.Data, 8_000_000) is { } message:
                    Apply(message, events);
                    break;
            }
        }

        if (State is null)
        {
            // However long the player takes over their character, only the host's silence counts.
            waited += NeedsCharacter ? 0 : seconds;

            if (waited > 15)
            {
                Failure ??= "The host did not answer.";
            }

            return events;
        }

        Predict(seconds);
        return events;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        transport.Dispose();
        return ValueTask.CompletedTask;
    }

    private void Greet(string? called, Attires? appearance)
        => transport.Send(1, wire.Pack(new NetMessage { Version = HostSession.Version, Password = password, Name = called, Key = key, Look = appearance }));

    private void Predict(float seconds)
    {
        // The player's own steps are taken at once and corrected by the host, so walking never feels delayed.
        if (!State!.Players.TryGetValue(PlayerId, out PlayerState? self) || self.Activity != PlayerActivity.Idle || self.Conversation is not null
            || (heading.X == 0 && heading.Y == 0) || !State.Maps.TryGetValue(self.Map, out MapState? map))
        {
            return;
        }

        float length = MathF.Max(1, MathF.Sqrt((heading.X * heading.X) + (heading.Y * heading.Y)));
        self.Sprinting = sprint && self.CanSprint;
        float speed = self.Speed(State);
        self.Facing = Direction.Heading(heading.X, heading.Y);
        (float x, float y) = movement.Move(map, self.X, self.Y, heading.X / length * speed * seconds, heading.Y / length * speed * seconds, self.Afloat, close: true, aloft: self.Flying);
        self.Moving = x != self.X || y != self.Y;
        self.Sprinting &= self.Moving;
        (self.X, self.Y) = (x, y);
    }

    private void Apply(NetMessage message, List<SimEvent> events)
    {
        if (message.Rejected is not null)
        {
            Failure = message.Rejected;
        }

        if (message.Stranger is true)
        {
            NeedsCharacter = true;
        }

        // Nothing is taken from a message that does not fit the game held, or the screen would trip over it from then on.
        if (message.State is not null)
        {
            if (!message.State.HoldsTogether || !message.State.Players.TryGetValue(message.PlayerId ?? "", out PlayerState? mine) || !message.State.Maps.ContainsKey(mine.Map))
            {
                Failure ??= garbled;
                return;
            }

            State = message.State;
            PlayerId = mine.Id;
            MapRevision++;
            return;
        }

        if (State is null)
        {
            return;
        }

        if (!Fits(message))
        {
            Failure ??= garbled;
            return;
        }

        if (message.Map is { } map)
        {
            if (map.Held.Count > 0 && State.Maps.TryGetValue(map.Id, out MapState? have))
            {
                have.Merge(map);
            }
            else
            {
                State.Maps[map.Id] = map;
            }

            MapRevision++;
        }

        if (message.Cells is { } cells)
        {
            foreach (CellUpdate cell in cells)
            {
                if (State.Maps.TryGetValue(cell.Map, out MapState? target))
                {
                    target.Tiles[cell.Index] = (byte)cell.Ground;

                    if (cell.Object is null)
                    {
                        target.Objects.Remove(cell.Index);
                    }
                    else
                    {
                        target.Objects[cell.Index] = cell.Object;
                    }

                    if (cell.Soil is null)
                    {
                        target.Soil.Remove(cell.Index);
                    }
                    else
                    {
                        target.Soil[cell.Index] = cell.Soil;
                    }
                }
            }

            MapRevision++;
        }

        if (message.Gone is { } gone)
        {
            if (State.Maps.ContainsKey(gone))
            {
                State.Maps.Remove(gone);
            }
            else
            {
                foreach (MapState part in State.Maps.Values.Where(part => part.Has(gone) && part.Held.Contains(gone)).ToList())
                {
                    if (!part.Drop(gone))
                    {
                        State.Maps.Remove(part.Id);
                    }
                }
            }

            MapRevision++;
        }

        if (message.Minutes is { } minutes)
        {
            State.Tell(minutes);
        }

        if (message.World is { } world)
        {
            State.World = world;
        }

        if (message.Folk is { } folk)
        {
            State.Folk = folk;
        }

        if (message.Player is { } player)
        {
            if (player.Id == PlayerId && State.Players.TryGetValue(PlayerId, out PlayerState? self) && self.Map == player.Map && Close(self, player.X, player.Y))
            {
                (player.X, player.Y, player.Facing) = (self.X, self.Y, self.Facing);
            }

            State.Players[player.Id] = player;
        }

        if (message.Villager is { } villager)
        {
            State.Villagers[villager.Id] = villager;
        }

        if (message.Snapshot is { } snapshot)
        {
            Move(snapshot);
        }

        if (message.Events is not null)
        {
            events.AddRange(message.Events);
        }
    }

    private bool Fits(NetMessage message)
        => (message.Map is not { } map || map.IsWhole)
            && (message.Cells is not { } cells || cells.All(cell => !State!.Maps.TryGetValue(cell.Map, out MapState? target) || target.Holds(cell.Index)))
            && (message.Player is not { } player || player.IsWhole)
            && (message.Snapshot is not { } snapshot || snapshot.Matches.All(match => match.IsWhole));

    // The host's word is always a little old, and the faster the walker the further behind it lies.
    private bool Close(PlayerState self, float x, float y)
    {
        float leeway = MathF.Max(1.3f, self.Speed(State!) * 0.35f);
        return MathF.Abs(self.X - x) < leeway && MathF.Abs(self.Y - y) < leeway;
    }

    private void Move(Snapshot snapshot)
    {
        State!.TrapSeconds = snapshot.TrapSeconds;
        State.Tell(snapshot.Minutes);
        State.Arena = snapshot.Arena;
        State.Supper = snapshot.Supper;
        State.Seek = snapshot.Seek;
        State.Matches = [.. snapshot.Matches];
        State.Enemies = snapshot.Enemies;
        State.Drops = snapshot.Drops;
        State.Animals = snapshot.Animals;
        State.Slimes = snapshot.Slimes;
        State.Pets = snapshot.Pets;
        State.Critters = snapshot.Critters;
        State.Birds = snapshot.Birds;
        State.Balloons = snapshot.Balloons;
        State.Shoals = snapshot.Shoals;
        State.Glints = snapshot.Glints;
        State.Arrows = snapshot.Arrows;
        State.Shots = snapshot.Shots;
        State.Bombs = snapshot.Bombs;
        State.Zones = snapshot.Zones;

        foreach (PlayerState player in State.Players.Values)
        {
            player.Connected = snapshot.Players.Any(mover => mover.Id == player.Id);
        }

        foreach (Mover mover in snapshot.Players)
        {
            if (!State.Players.TryGetValue(mover.Id, out PlayerState? player))
            {
                continue;
            }

            bool own = mover.Id == PlayerId;
            bool leapt = own && heard.Map == mover.Map && MathF.Max(MathF.Abs(mover.X - heard.X), MathF.Abs(mover.Y - heard.Y)) > leap;

            if (own)
            {
                heard = (mover.Map, mover.X, mover.Y);
            }

            if (own && !leapt && player.Map == mover.Map && Close(player, mover.X, mover.Y) && mover.Activity == PlayerActivity.Idle)
            {
                // Drift gently toward the host's position; more firmly once standing still.
                float pull = heading.X == 0 && heading.Y == 0 ? 0.35f : 0.04f;
                player.X += (mover.X - player.X) * pull;
                player.Y += (mover.Y - player.Y) * pull;

                if (heading.X == 0 && heading.Y == 0)
                {
                    // Only a scene walks someone whose keys are still, and they are to be seen walking.
                    (player.Facing, player.Moving, player.Sprinting) = (mover.Facing, player.Conversation is { Staged: true } && mover.Moving, false);
                }
            }
            else
            {
                (player.Map, player.X, player.Y, player.Facing, player.Moving, player.Sprinting) = (mover.Map, mover.X, mover.Y, mover.Facing, mover.Moving, mover.Sprinting);
            }

            (player.Activity, player.ActivitySeconds, player.Invulnerable, player.Health, player.Fullness) = (mover.Activity, mover.Seconds, mover.Invulnerable, mover.Health, mover.Fullness);
            (player.Act, player.ActSeconds, player.ActItem, player.Swings) = (mover.Act, mover.ActSeconds, mover.ActItem, mover.Swings);
            (player.Mounted, player.Ride, player.Afloat) = (mover.Mounted, mover.Ride, mover.Afloat);
            player.DashSeconds = mover.DashSeconds;
            (player.Ailments, player.Charge, player.Guarding, player.Rolling, player.Stunned) = (AilmentState.Unpack(mover.Ailments), mover.Charge, mover.Guarding, mover.Rolling, mover.Stunned);
        }

        foreach (Mover mover in snapshot.Villagers)
        {
            if (State.Villagers.TryGetValue(mover.Id, out VillagerState? villager))
            {
                (villager.Map, villager.X, villager.Y, villager.Facing, villager.Moving) = (mover.Map, mover.X, mover.Y, mover.Facing, mover.Moving);
            }
        }
    }
}
