namespace Markwardt.TownSim;

/// <summary>One running game: its state, what changed since players were last told, and the shared helpers of the rules.</summary>
internal interface ISimContext
{
    /// <summary>Gets the state.</summary>
    GameState State { get; }

    /// <summary>Gets the content.</summary>
    ICatalog Catalog { get; }

    /// <summary>Gets the source of chance.</summary>
    Random Random { get; }

    /// <summary>Gets the events not yet sent.</summary>
    List<SimEvent> Events { get; }

    /// <summary>Gets the answers villagers owe.</summary>
    List<TalkRequest> Talks { get; }

    /// <summary>Gets the changed tiles not yet sent.</summary>
    HashSet<(string Map, int Index)> ChangedCells { get; }

    /// <summary>Gets the maps that changed as a whole and are not yet sent.</summary>
    HashSet<string> ChangedMaps { get; }

    /// <summary>Gets the players being played now.</summary>
    IEnumerable<PlayerState> Active { get; }

    /// <summary>Gets the areas that are live: those a player is in and those touching them, where everything moves, and outside which the world is only kept as data.</summary>
    IReadOnlySet<string> Live { get; }

    /// <summary>Works out again which areas are live, from where the players are now.</summary>
    void Rouse();

    /// <summary>Marks a tile as changed.</summary>
    /// <param name="map">The map.</param>
    /// <param name="cell">The tile.</param>
    void Touch(MapState map, Cell cell);

    /// <summary>Marks a whole map as changed.</summary>
    /// <param name="map">The map.</param>
    void Touch(MapState map);

    /// <summary>Tells whether a player is still where they were let at a screen: by the bed, the supplies or the lift, or for any other where they stood when it was opened or talked of.</summary>
    /// <param name="player">The player.</param>
    /// <returns>True when they are within reach of it, or have opened none.</returns>
    bool Stands(PlayerState player);

    /// <summary>Lets a player at the business of a screen or of whom they are talking with, from where they stand.</summary>
    /// <param name="player">The player.</param>
    /// <param name="at">What they are at, as <see cref="PlayerState.Visiting"/> names it.</param>
    void Visit(PlayerState player, string at);

    /// <summary>Notes a gain or a piece of news in a short message, which no screen draws, since nothing is announced over the world.</summary>
    /// <param name="player">The only player it concerns, or null for everyone.</param>
    /// <param name="text">The message.</param>
    void Toast(string? player, string text);

    /// <summary>Tells a player why what they just tried in the world was refused, which their screen shows for a moment.</summary>
    /// <param name="player">The only player to tell.</param>
    /// <param name="words">The fact that stands in the way, in a few words.</param>
    void Refuse(PlayerState player, string words);

    /// <summary>Tells a player what something they looked at says, on a page of its own, since short messages are not drawn over the world.</summary>
    /// <param name="player">The only player to tell.</param>
    /// <param name="title">What was looked at.</param>
    /// <param name="facts">What it says, a line each.</param>
    void Read(PlayerState player, string title, params IReadOnlyList<string> facts);

    /// <summary>Opens a shop or the message board for a player, who may then use it.</summary>
    /// <param name="player">The player.</param>
    /// <param name="screen">What is to be opened, naming the keeper of a shop in its text.</param>
    void Show(PlayerState player, SimEvent screen);

    /// <summary>Shows a banner to everyone and writes it in the journal.</summary>
    /// <param name="text">The news.</param>
    void Announce(string text);

    /// <summary>Plays a sound at a place.</summary>
    /// <param name="name">The sound.</param>
    /// <param name="map">The map.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    void Sound(string name, string map, float x, float y);

    /// <summary>Shows an effect at a place.</summary>
    /// <param name="name">The effect.</param>
    /// <param name="map">The map.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <param name="value">A number that goes with it, such as the harm a blow did.</param>
    void Effect(string name, string map, float x, float y, int value = 0);

    /// <summary>Leaves an item on the ground.</summary>
    /// <param name="item">The item.</param>
    /// <param name="count">How many.</param>
    /// <param name="map">The map.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    void Drop(string item, int count, string map, float x, float y);

    /// <summary>Puts an item in a player's inventory, or at their feet when it is full.</summary>
    /// <param name="player">The player.</param>
    /// <param name="item">The item.</param>
    /// <param name="count">How many.</param>
    void Give(PlayerState player, string item, int count = 1);

    /// <summary>Hands out a prize as the day ends, sending it by mail when the pack is full, as its winner may not be there to pick it up.</summary>
    /// <param name="player">The winner.</param>
    /// <param name="giver">Who sends it, should it go by mail.</param>
    /// <param name="item">The prize.</param>
    /// <param name="count">How many.</param>
    void Prize(PlayerState player, string giver, string item, int count = 1);
}

/// <inheritdoc />
internal sealed class SimContext(GameState state, ICatalog catalog, Random random) : ISimContext
{
    private readonly IAreas areas = new Areas();

    private readonly List<string> occupied = [];

    private IReadOnlySet<string>? live;

    private int layout;

    private readonly Dictionary<string, (string Map, float X, float Y)> opened = [];

    /// <inheritdoc />
    public GameState State { get; } = state;

    /// <inheritdoc />
    public ICatalog Catalog { get; } = catalog;

    /// <inheritdoc />
    public Random Random { get; } = random;

    /// <inheritdoc />
    public List<SimEvent> Events { get; } = [];

    /// <inheritdoc />
    public List<TalkRequest> Talks { get; } = [];

    /// <inheritdoc />
    public HashSet<(string Map, int Index)> ChangedCells { get; } = [];

    /// <inheritdoc />
    public HashSet<string> ChangedMaps { get; } = [];

    /// <inheritdoc />
    public IEnumerable<PlayerState> Active => State.Players.Values.Where(player => player.Connected);

    /// <inheritdoc />
    public IReadOnlySet<string> Live => live ?? Load();

    private IReadOnlySet<string> Load()
    {
        occupied.Clear();

        foreach (PlayerState player in State.Players.Values)
        {
            if (player.Connected)
            {
                occupied.Add(State.AreaOf(player));
            }
        }

        layout = Layout();
        return live = areas.Loaded(State, occupied);
    }

    private bool Unchanged()
    {
        int index = 0;

        foreach (PlayerState player in State.Players.Values)
        {
            if (player.Connected && (index >= occupied.Count || occupied[index++] != State.AreaOf(player)))
            {
                return false;
            }
        }

        return index == occupied.Count && Layout() == layout;
    }

    private int Layout()
    {
        HashCode shape = new();

        foreach (MapState map in State.Maps.Values)
        {
            shape.Add(map.Id);
            shape.Add(map.Areas.Count);
            shape.Add(map.Warps.Count);
            shape.Add(map.Buildings.Count);
        }

        return shape.ToHashCode();
    }

    /// <inheritdoc />
    public void Rouse()
    {
        if (live is not null && !Unchanged())
        {
            live = null;
        }
    }

    /// <inheritdoc />
    public void Touch(MapState map, Cell cell)
    {
        ChangedCells.Add((map.Id, map.Index(cell)));
        // Something wide is kept at its first tile, which is the one that has to be sent.
        ChangedCells.Add((map.Id, map.Index(map.Anchor(cell))));
    }

    /// <inheritdoc />
    public void Touch(MapState map)
        => ChangedMaps.Add(map.Id);

    /// <inheritdoc />
    public void Show(PlayerState player, SimEvent screen)
    {
        string? at = screen.Kind switch
        {
            SimEventKind.OpenShop => screen.Text,
            SimEventKind.OpenBoard => "board",
            SimEventKind.OpenTown => "town",
            SimEventKind.OpenSite => "site",
            SimEventKind.OpenVoyage => "airship",
            SimEventKind.OpenChart => "chart",
            SimEventKind.OpenLift => "lift",
            SimEventKind.OpenWorkshop => "workshop",
            SimEventKind.OpenResident => screen.Text,
            SimEventKind.OpenBed => "bed",
            SimEventKind.OpenSupplies => "supplies",
            SimEventKind.OpenStop => screen.Text,
            _ => null,
        };
        Events.Add(screen);

        if (at is not null)
        {
            Visit(player, at);

            // These are asked after by the thing itself, which may be used from a little way off.
            if (screen.Kind is SimEventKind.OpenBed or SimEventKind.OpenSupplies or SimEventKind.OpenLift)
            {
                opened[player.Id] = (player.Map, screen.X, screen.Y);
            }
        }
    }

    /// <inheritdoc />
    public void Visit(PlayerState player, string at)
    {
        player.Visiting = at;
        opened[player.Id] = (player.Map, player.X - 0.5f, player.Y - 0.5f);
    }

    /// <inheritdoc />
    public bool Stands(PlayerState player)
        => !opened.TryGetValue(player.Id, out (string Map, float X, float Y) at)
            || (player.Map == at.Map && MathF.Abs(at.X + 0.5f - player.X) <= 4 && MathF.Abs(at.Y + 0.5f - player.Y) <= 4);

    /// <inheritdoc />
    public void Toast(string? player, string text)
        => Events.Add(new SimEvent { Kind = SimEventKind.Toast, Player = player, Text = text });

    /// <inheritdoc />
    public void Refuse(PlayerState player, string words)
    {
        // A key held down asks many times before anyone is told, and is answered once.
        if (!Events.Any(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == words))
        {
            Events.Add(new SimEvent { Kind = SimEventKind.Refused, Player = player.Id, Text = words });
        }
    }

    /// <inheritdoc />
    public void Read(PlayerState player, string title, params IReadOnlyList<string> facts)
    {
        foreach (string fact in facts)
        {
            Toast(player.Id, fact);
        }

        Show(player, new SimEvent { Kind = SimEventKind.OpenReading, Player = player.Id, Map = player.Map, Text = string.Join('\n', [title, .. facts]) });
    }

    /// <inheritdoc />
    public void Announce(string text)
    {
        State.World.Record(text);
        Events.Add(new SimEvent { Kind = SimEventKind.Announce, Text = text });
    }

    /// <inheritdoc />
    public void Sound(string name, string map, float x, float y)
        => Events.Add(new SimEvent { Kind = SimEventKind.Sound, Text = name, Map = map, X = x, Y = y });

    /// <inheritdoc />
    public void Effect(string name, string map, float x, float y, int value = 0)
        => Events.Add(new SimEvent { Kind = SimEventKind.Effect, Text = name, Map = map, X = x, Y = y, Value = value });

    /// <inheritdoc />
    public void Drop(string item, int count, string map, float x, float y)
        => State.Drops.Add(new DropState { Id = State.World.NextId++, Item = item, Count = count, Map = map, X = x, Y = y });

    /// <inheritdoc />
    public void Give(PlayerState player, string item, int count = 1)
    {
        if (!player.Inventory.Add(Catalog.Items[item], count))
        {
            Drop(item, count, player.Map, player.X, player.Y + 1.2f);
            Refuse(player, "Your pack is full.");
        }
    }

    /// <inheritdoc />
    public void Prize(PlayerState player, string giver, string item, int count = 1)
    {
        if (player.Inventory.Add(Catalog.Items[item], count))
        {
            return;
        }

        string prize = $"{Catalog.Items[item].Name}{(count > 1 ? $" x{count}" : "")}";
        State.World.Letters.Add(new Letter { Id = State.World.NextId++, From = giver, Text = $"There was no room in your pack for your prize, so here it is: {prize}.", Gift = item, Count = count, Day = State.World.Day + 1, To = player.Id });
        Toast(player.Id, "Your pack is full, so your prize was sent by mail.");
    }
}

/// <summary>Questions about a game that many rules ask.</summary>
internal static class SimContextExtensions
{
    extension(ISimContext context)
    {
        /// <summary>Tells whether something stands where the world is live.</summary>
        /// <param name="placed">The farmer, beast or the like.</param>
        /// <returns>True when its area is live.</returns>
        public bool IsLive(IPlaced placed)
            => context.Live.Contains(context.State.AreaOf(placed));

        /// <summary>Tells whether a position is where the world is live.</summary>
        /// <param name="map">The identifier of the map.</param>
        /// <param name="x">The column position.</param>
        /// <param name="y">The row position.</param>
        /// <returns>True when its area is live.</returns>
        public bool IsLive(string map, float x, float y)
            => context.Live.Contains(context.State.AreaAt(map, x, y));

        /// <summary>Tells whether anyone living is on a tile: a farmer, a neighbor, an animal, a slime or a pet.</summary>
        /// <param name="map">The map.</param>
        /// <param name="cell">The tile.</param>
        /// <returns>Whether something solid coming up there would bury them.</returns>
        public bool Occupied(MapState map, Cell cell)
            => context.Active.Any(player => player.Map == map.Id && player.Stands(cell))
                || context.State.HasVillagerOn(map, cell)
                || context.State.Seek.Hiders.Any(hider => hider.Map == map.Id && hider.Spot == cell)
                || context.State.HasBeastOn(map, cell);

        /// <summary>Gets whether a farmer has beside them a friend who helps in a certain way.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="knack">The way of helping.</param>
        /// <returns>True when such a friend is out with them, in the same place.</returns>
        public bool Accompanied(PlayerState player, CompanionKnack knack)
            => context.Catalog.Companions.Any(companion => companion.Knack == knack
                && context.State.Villagers.TryGetValue(companion.Villager, out VillagerState? friend) && friend.Following == player.Id && friend.Map == player.Map);

        /// <summary>Writes a dish into the settlement's cookbook, the first time anyone cooks it.</summary>
        /// <param name="player">Who cooked it.</param>
        /// <param name="dish">The dish's item.</param>
        public void Cooked(PlayerState player, string dish)
        {
            if (context.State.World.Dishes.Add(dish))
            {
                context.State.World.Count("dishes");

                if (context.Catalog.Items[dish].Buffs.Any(buff => buff.Kind is BuffKind.Warmth or BuffKind.Coolness or BuffKind.Sight))
                {
                    context.State.World.Count("dishes_ward");
                }

                context.Toast(player.Id, $"A first for the cookbook: {context.Catalog.Items[dish].Name.InSentence}.");
            }
        }

        /// <summary>Counts crops brought in toward everything a harvest counts for, whoever or whatever picked them: the harvests, those of the kind, the kinds grown and the heirlooms.</summary>
        /// <param name="crop">The crop.</param>
        /// <param name="count">How many pickings it counts for.</param>
        public void Harvested(string crop, int count = 1)
        {
            WorldFacts world = context.State.World;
            world.Count("harvest", count);

            if (world.Total("harvested_" + crop) == 0)
            {
                world.Count("crop_kinds");
            }

            world.Count("harvested_" + crop, count);

            if (context.Catalog.Crops[crop].Heirloom)
            {
                world.Count("heirlooms", count);
            }
        }

        /// <summary>Takes one of what a farmer holds and hands it to a beast that stands at a point, for all to see.</summary>
        /// <param name="player">The farmer, holding the food.</param>
        /// <param name="map">The map the beast is on.</param>
        /// <param name="x">Where it stands, across.</param>
        /// <param name="y">Where it stands, down.</param>
        public void Feed(PlayerState player, string map, float x, float y)
        {
            ItemStack stack = player.Inventory[player.Selected]!;
            stack.Count--;

            if (stack.Count <= 0)
            {
                player.Inventory[player.Selected] = null;
            }

            player.Do(PlayerAct.Gifting, 0.6f, stack.Item);
            context.Effect("treat_" + stack.Item, map, x, y - 1);
            context.Effect("heart", map, x, y - 1);
            context.State.World.Count("treats");
        }
    }
}
