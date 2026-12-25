namespace Markwardt.TownSim;

/// <summary>The small animals that live on a map. They are only to be looked at, so each machine has its own.</summary>
internal interface IWildlife
{
    /// <summary>Gets how many are about.</summary>
    int Count { get; }

    /// <summary>Takes every animal away.</summary>
    void Clear();

    /// <summary>Moves them on, bringing out more where there are too few. None comes or goes where it can be seen: one chased off runs or flies somewhere else on the map, and one that is to go, or new, does so out of view.</summary>
    /// <param name="layer">The node they stand in.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <param name="waters">Where that map's open water is, which ducks and fish keep to.</param>
    /// <param name="view">The part of the map on the screen, in the layer's pixels.</param>
    /// <param name="delta">The seconds since the last call.</param>
    /// <param name="area">The area the player stands in, which decides what lives there; the map's own when it has one area.</param>
    void Step(Node2D layer, GameState state, MapState map, IWaters waters, Rect2 view, float delta, string? area = null);
}

/// <inheritdoc />
internal sealed class Wildlife(IArt art, int? seed = null) : IWildlife
{
    private readonly Dictionary<string, string[]> homes = new()
    {
        ["settlement"] = ["bird", "rabbit", "squirrel", "duck", "whiteduck", "hedgehog", "raccoon", "moonhare"],
        ["forest"] = ["bird", "rabbit", "squirrel", "deer", "fox", "duck", "hedgehog", "raccoon", "moonhare"],
        ["river"] = ["frog", "bird", "duck", "whiteduck", "swan", "heron", "otter"],
        ["coast"] = ["gull", "crab", "seal"],
        ["marsh"] = ["frog", "duck", "swan", "heron"],
        ["dunes"] = ["lizard", "fennec"],
        ["isle"] = ["parrot", "gull", "crab"],
        ["highlands"] = ["bird", "deer", "fox", "goat", "moonhare"],
        ["frostpeak"] = ["bird", "fox", "goat", "penguin"],
        ["headland"] = ["gull", "crab", "seal", "puffin"],
        ["hollow"] = ["bird", "capybara"],
        ["skyholm"] = ["bird", "cogmouse"],
        ["ruins"] = ["lizard", "cogmouse"],
        ["reef"] = ["angelfish", "bluetang", "seahorse", "turtle"],
        ["volcano"] = ["lizard"],
        ["corsair"] = ["gull", "crab", "parrot"],
        ["mangrove"] = ["frog", "heron", "duck"],
        ["cinder"] = ["lizard"],
        ["glacier"] = ["penguin", "seal"],
        ["sea"] = ["gull", "seal"],
    };

    // The shyer ones are never seen in a crowd.
    private readonly Dictionary<string, int> scarce = new() { ["deer"] = 2, ["fox"] = 1, ["snowfox"] = 1, ["swan"] = 2, ["heron"] = 1, ["hedgehog"] = 2, ["goat"] = 2, ["raccoon"] = 1, ["seal"] = 2, ["penguin"] = 3, ["otter"] = 1, ["capybara"] = 3, ["fennec"] = 2, ["puffin"] = 3, ["cogmouse"] = 2, ["moonhare"] = 1 };

    // What each will come up for, so that whoever holds it out does not startle it. Ducks and swans are seen to apart.
    private readonly Dictionary<string, string[]> cravings = new()
    {
        ["rabbit"] = ["carrot"],
        ["snowrabbit"] = ["carrot"],
        ["squirrel"] = ["hazelnut", "acorn"],
        ["deer"] = ["apple"],
        ["goat"] = ["turnip", "frost_cabbage"],
        ["hedgehog"] = ["blackberry"],
        ["fox"] = ["egg"],
        ["snowfox"] = ["egg"],
        ["bird"] = ["birdseed"],
        ["parrot"] = ["birdseed"],
        ["gull"] = ["bread"],
        ["raccoon"] = ["cheese"],
        ["seal"] = ["sardine"],
        ["penguin"] = ["smelt"],
        ["otter"] = ["crayfish"],
        ["capybara"] = ["melon"],
        ["fennec"] = ["cactus_fruit"],
        ["puffin"] = ["sardine"],
        ["cogmouse"] = ["coal"],
        ["moonhare"] = ["carrot"],
    };

    private readonly List<Creature> creatures = [];
    private readonly List<Vector2> nearby = [];
    private readonly List<(Vector2 At, string Item)> holding = [];
    private readonly List<Vector2> loaves = [];
    private readonly List<Vector2> claws = [];
    private readonly Random random = seed is { } fixedSeed ? new(fixedSeed) : new();
    private Zone? zone;
    private float wait;
    private float leap = 3;
    private bool stocked;
    private (string, DayPhase, Season, MoonPhase)? kindsFor;
    private string[] kindsNow = [];

    /// <inheritdoc />
    public int Count => creatures.Count;

    /// <inheritdoc />
    public void Clear()
    {
        foreach (Creature creature in creatures)
        {
            creature.Node.QueueFree();
        }

        creatures.Clear();
        wait = 0;
        stocked = false;
        kindsFor = null;
    }

    /// <inheritdoc />
    public void Step(Node2D layer, GameState state, MapState map, IWaters waters, Rect2 view, float delta, string? area = null)
    {
        area ??= map.Id;
        List<Vector2> people = nearby;
        List<(Vector2 At, string Item)> offered = holding;
        List<Vector2> bread = loaves;
        List<Vector2> crayfish = claws;
        people.Clear();
        offered.Clear();
        bread.Clear();
        crayfish.Clear();

        foreach (PlayerState player in state.Players.Values)
        {
            if (!player.Connected || player.Map != map.Id)
            {
                continue;
            }

            Vector2 at = new(player.X * 16, player.Y * 16);
            people.Add(at);

            if (player.Held is { } held)
            {
                offered.Add((at, held));

                if (held == "bread")
                {
                    bread.Add(at);
                }
                else if (held == "crayfish")
                {
                    crayfish.Add(at);
                }
            }
        }

        (string, DayPhase, Season, MoonPhase) season = (area, state.Phase, state.World.Season, state.World.Moon);

        if (kindsFor is null || season != kindsFor.Value)
        {
            kindsFor = season;
            kindsNow = homes.TryGetValue(area, out string[]? found) ? [.. found.Where(kind => IsOut(kind, state, area == "volcano")).Select(kind => Dressed(kind, state, area))] : [];
        }

        string[] kinds = kindsNow;
        wait -= delta;
        Leap(layer, state, map, waters, people, delta);

        // The sea is fuller of life than any field.
        int crowd = map.Id == "reef" ? 14 : 5;

        // A map is stocked when first seen; after that, ones that were chased off drift back slowly.
        if (wait <= 0 && kinds.Length > 0)
        {
            // Ducks keep to the water and are counted apart from whatever is on land, and an otter takes none of their room.
            foreach ((string[] flock, int most) in (ReadOnlySpan<(string[], int)>)[([.. kinds.Where(kind => !Paddles(kind))], crowd), ([.. kinds.Where(kind => Paddles(kind) && kind != "otter")], 3), ([.. kinds.Where(kind => kind == "otter")], 1)])
            {
                int about = creatures.Count(creature => flock.Contains(creature.Kind));

                for (int wanted = flock.Length == 0 ? 0 : !stocked ? most : about < most ? 1 : 0; wanted > 0; wanted--)
                {
                    string[] welcome = [.. flock.Where(kind => !scarce.TryGetValue(kind, out int few) || creatures.Count(creature => creature.Kind == kind) < few)];

                    if (welcome.Length > 0)
                    {
                        Arrive(layer, map, area, waters, welcome[random.Next(welcome.Length)], people, stocked ? view : null);
                    }
                }
            }

            stocked = true;
            wait = 6;
        }

        for (int index = creatures.Count - 1; index >= 0; index--)
        {
            Creature creature = creatures[index];

            // One whose time is over (a bird at dusk, say) makes off, and is only taken away once out of sight.
            if (!kinds.Contains(creature.Kind))
            {
                creature.Leaving = true;
            }

            if (Paddles(creature.Kind))
            {
                creature.Paddle(map, waters, people, creature.Kind == "otter" ? crayfish : bread, random, delta);
            }
            else
            {
                creature.Move(map, people, Offer(creature, offered), view, random, delta);
            }

            if (creature.Gone || (creature.Leaving && !creature.Seen(view)))
            {
                creature.Node.QueueFree();
                creatures.RemoveAt(index);
            }
        }
    }

    // Where the nearest one holds out something it likes, if anybody near it does.
    private Vector2? Offer(Creature creature, List<(Vector2 At, string Item)> offered)
    {
        if (offered.Count == 0 || !cravings.TryGetValue(creature.Kind, out string[]? liked))
        {
            return null;
        }

        Vector2? best = null;
        float nearest = float.MaxValue;

        foreach ((Vector2 at, string item) in offered)
        {
            float away = at.DistanceTo(creature.Node.Position);

            if (away < 112 && away < nearest && Array.IndexOf(liked, item) >= 0)
            {
                best = at;
                nearest = away;
            }
        }

        return best;
    }

    // Birds roost in the evening, and cold-blooded things sleep the winter through.
    private bool IsOut(string kind, GameState state, bool volcanic)
        => kind switch
        {
            "bird" or "gull" or "parrot" => state.Phase != DayPhase.Evening,
            "frog" or "duck" or "whiteduck" or "swan" => state.World.Season != Season.Winter,
            "heron" => state.World.Season != Season.Winter && state.Phase != DayPhase.Evening,
            "otter" => state.World.Season != Season.Winter,
            // The raccoon waits for the light to go, and dozes through the cold.
            "raccoon" => state.Phase == DayPhase.Evening && state.World.Season != Season.Winter,
            // Hedgehogs come out as the light goes, and sleep through the cold.
            "hedgehog" => state.Phase == DayPhase.Evening && state.World.Season != Season.Winter,
            // The volcano stays warm enough for lizards all year.
            "lizard" => state.World.Season != Season.Winter || volcanic,
            "squirrel" => state.Phase != DayPhase.Evening,
            // Deer graze early and late, and the fox goes about at dusk.
            "deer" => state.Phase != DayPhase.Afternoon,
            "fox" => state.Phase == DayPhase.Evening,
            "crab" => state.World.Season != Season.Winter,
            // The fennec lies up through the heat of the day, and the puffin is at sea all winter.
            "fennec" => state.Phase != DayPhase.Afternoon,
            "puffin" => state.World.Season != Season.Winter && state.Phase != DayPhase.Evening,
            // The moon hare is only abroad on the evening of a full moon.
            "moonhare" => state.Phase == DayPhase.Evening && state.World.Moon == MoonPhase.Full,
            _ => true,
        };

    // The hare and the fox turn white where there is snow to hide in.
    private static string Dressed(string kind, GameState state, string map)
    {
        bool snowy = state.World.Season == Season.Winter || map is "frostpeak" or "glacier";
        return kind switch { "rabbit" when snowy => "snowrabbit", "fox" when snowy => "snowfox", _ => kind };
    }

    // Squirrels keep to the trees, and crabs, herons and seals to the water's edge.
    private static bool Suits(MapState map, string kind, Cell cell)
    {
        if (kind is not ("squirrel" or "crab" or "heron" or "seal" or "puffin"))
        {
            return true;
        }

        int reach = kind switch { "crab" or "puffin" => 3, "heron" or "seal" => 2, _ => 1 };

        for (int y = cell.Y - reach; y <= cell.Y + reach; y++)
        {
            for (int x = cell.X - reach; x <= cell.X + reach; x++)
            {
                Cell near = new(x, y);

                if (map.Contains(near) && (kind is "crab" or "heron" or "seal" or "puffin" ? map.GroundAt(near) == Ground.Water : map.ObjectAt(near) is { Kind: ObjectKind.Tree }))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // Now and then a fish jumps clear of open water somewhere near a farmer, except when it is cold.
    private void Leap(Node2D layer, GameState state, MapState map, IWaters waters, List<Vector2> people, float delta)
    {
        leap -= delta;

        if (leap > 0 || people.Count == 0 || map.IsIndoors || state.World.Season == Season.Winter)
        {
            return;
        }

        leap = 1;
        Vector2 near = people[random.Next(people.Count)];

        for (int attempt = 0; attempt < 24; attempt++)
        {
            Vector2 feet = near + new Vector2((random.NextSingle() * 400) - 200, (random.NextSingle() * 220) - 110);

            bool rightward = random.Next(2) == 0;

            // It leaves rings where it springs from and where it drops back, neither of which may lie on a bank.
            Vector2 landing = feet + new Vector2(rightward ? 22 : -22, 0);
            Vector2 ring = new(10, 5);

            if (Deep(map, feet) && Deep(map, feet - new Vector2(16, 0)) && Deep(map, feet + new Vector2(16, 0)) && waters.Holds(feet, ring) && waters.Holds(landing, ring))
            {
                layer.AddChild(new LeapingFish(art.Get("wild_leaper"), feet, rightward) { Position = feet });
                leap = 4 + (random.NextSingle() * 7);
                return;
            }
        }
    }

    private static bool Paddles(string kind)
        => kind is "duck" or "whiteduck" or "swan" or "otter";

    // Whether a duck there has water under all of it, its own ripples included.
    private static bool Swimmable(MapState map, IWaters waters, Vector2 feet)
        => Deep(map, feet) && waters.Holds(feet - new Vector2(0, 1), new Vector2(8, 4));

    // A tile of water with nothing on it.
    private static bool Deep(MapState map, Vector2 feet)
    {
        Cell cell = new((int)MathF.Floor(feet.X / 16), (int)MathF.Floor((feet.Y - 4) / 16));
        return map.Contains(cell) && map.GroundAt(cell) == Ground.Water && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null;
    }

    // Room to run: most of the tiles round it are open, so that nothing is set down in a nook it cannot leave.
    private static bool Roomy(MapState map, Cell cell)
        => Enumerable.Range(-2, 5).Sum(y => Enumerable.Range(-2, 5).Count(x => Open(map, new Cell(cell.X + x, cell.Y + y)))) >= 18;

    // Whatever swims passes over coral and chasm alike.
    private static bool Open(MapState map, Cell cell)
        => map.Contains(cell) && (map.Id == "reef" ? map.BuildingAt(cell) is null : !map.IsBlocked(cell));

    // Where one stands with its feet in the middle of a tile.
    private static Vector2 Feet(Cell cell)
        => new((cell.X * 16) + 8, (cell.Y * 16) + 12);

    private static Cell Under(Vector2 feet)
        => new((int)MathF.Floor(feet.X / 16), (int)MathF.Floor((feet.Y - 4) / 16));

    // A map first seen is stocked all over, as it comes into view with them; one that comes later comes where it is not seen.
    private void Arrive(Node2D layer, MapState map, string area, IWaters waters, string kind, List<Vector2> people, Rect2? hidden)
    {
        Zone place = zone is { } known && known.Map == map && known.Id == area ? known : zone = new Zone(map, area);

        for (int attempt = 0; attempt < 400 && place.Cells.Count > 0; attempt++)
        {
            Cell cell = place.Cells[random.Next(place.Cells.Count)];
            Vector2 feet = Feet(cell);

            if ((Paddles(kind) ? Swimmable(map, waters, feet) && Deep(map, feet + new Vector2(16, 0)) && Deep(map, feet - new Vector2(16, 0)) : Open(map, cell) && Suits(map, kind, cell) && Roomy(map, cell)) && people.All(person => person.DistanceTo(feet) > 80)
                && !(hidden is { } view && view.Grow(32).HasPoint(feet)))
            {
                // Each is one of its kind's colours, which is as much its own as where it sits.
                Rect2 region = art.Region(art.Coat("wild_" + kind, random.Next(64)));
                int pictures = kind switch { "bird" or "gull" or "parrot" => 5, "heron" => 4, "deer" or "goat" or "fox" or "snowfox" or "hedgehog" or "raccoon" or "seal" or "penguin" or "capybara" or "fennec" or "puffin" or "cogmouse" or "moonhare" => 3, _ => 2 };
                Vector2 frame = new(region.Size.X / pictures, region.Size.Y);
                Sprite2D node = new()
                {
                    Name = kind,
                    Texture = art.Sheet,
                    RegionEnabled = true,
                    RegionRect = new Rect2(region.Position, frame),
                    Position = feet,
                    Offset = new Vector2(0, 3 - (frame.Y / 2)),
                };

                // What lives on land has a small shadow under it; a fish has only the sea below.
                if (map.Id != "reef" && !Paddles(kind))
                {
                    node.AddChild(new Sprite2D { Name = "WildShadow", Texture = art.Get("shadow"), Position = new Vector2(0, 1), Scale = new Vector2(frame.X > 16 ? 1.1f : 0.6f, 0.8f), ShowBehindParent = true });
                }

                layer.AddChild(node);
                creatures.Add(new Creature(kind, node, region.Position, frame));
                return;
            }
        }
    }

    private sealed class Creature(string kind, Sprite2D node, Vector2 corner, Vector2 frame)
    {
        private readonly Node2D? shadow = node.GetNodeOrNull<Node2D>("WildShadow");
        private readonly float[] turns = [0f, 0.6f, -0.6f, 1.2f, -1.2f, 1.9f, -1.9f];
        private readonly int[] wingbeat = [1, 3, 4, 3];
        private Vector2 target = node.Position;
        private Vector2 away;
        private float rest;
        private float clock;
        private float lingered;
        private float running;
        private float speed;
        private bool flying;
        private float curled;

        public string Kind => kind;

        public Sprite2D Node => node;

        public bool Leaving { get; set; }

        public bool Gone { get; private set; }

        private bool Swims => Kind is "angelfish" or "bluetang" or "seahorse" or "turtle";

        private bool Flies => Kind is "bird" or "gull" or "parrot" or "heron";

        private float Pace => Kind switch { "frog" => 30, "squirrel" => 40, "lizard" => 26, "deer" or "goat" => 12, "fox" or "snowfox" => 22, "hedgehog" => 14, "heron" or "seal" => 7, "capybara" => 8, "penguin" or "puffin" => 12, "cogmouse" => 34, "seahorse" => 6, "turtle" => 10, _ => 16 };

        private float Dash => Kind switch { "deer" or "goat" => 120, "crab" or "penguin" or "puffin" => 45, "seal" or "capybara" => 30, _ => 90 };

        // Whether any of it could be on the screen.
        public bool Seen(Rect2 view)
            => view.Grow(Math.Max(frame.X, frame.Y) + 8).HasPoint(node.Position);

        public void Move(MapState map, List<Vector2> people, Vector2? offer, Rect2 view, Random random, float delta)
        {
            clock += delta;

            if (flying)
            {
                Fly(map, people, view, random, delta);
                return;
            }

            // Whoever holds out what it likes may come as close as they please.
            bool startled = people.Any(person => person != offer && person.DistanceTo(node.Position) < 36);

            // A hedgehog does not run: it rolls up where it is, and stays so a moment after being left alone.
            if (Kind == "hedgehog")
            {
                curled = startled ? 1.5f : MathF.Max(0, curled - delta);

                if (curled > 0)
                {
                    (running, target) = (0, node.Position);
                    Show(2);
                    return;
                }
            }

            // Chased off, it makes for somewhere well away; sent off, it goes on its way where it will be out of sight.
            if ((startled && (running == 0 || speed < Dash)) || (Leaving && running == 0))
            {
                Vector2 near = people.Count == 0 ? node.Position - Vector2.Right : people.MinBy(person => person.DistanceTo(node.Position));
                away = near.DistanceTo(node.Position) < 1 ? Vector2.Right : (node.Position - near).Normalized();

                if (Flies)
                {
                    TakeOff();
                    return;
                }

                target = Refuge(map, people, view, random, !startled);
                speed = startled ? Dash : Pace * 2;
                running = delta;
            }

            if (offer is { } food && !startled && !Leaving)
            {
                Approach(map, food, delta);
                return;
            }

            if (running > 0)
            {
                Run(map, random, delta);
                return;
            }

            rest -= delta;

            if (node.Position.DistanceTo(target) < 1)
            {
                if (rest <= 0)
                {
                    // A crab goes sideways, hardly ever anywhere else.
                    Vector2 next = node.Position + new Vector2((random.NextSingle() * 48) - 24, Kind == "crab" ? (random.NextSingle() * 4) - 2 : (random.NextSingle() * 32) - 16);
                    rest = 1 + (random.NextSingle() * 4);

                    if (Open(map, Under(next)) && Straight(map, next))
                    {
                        target = next;
                    }
                }

                node.Offset = new Vector2(0, 3 - (frame.Y / 2));
                Show(Idling());
                return;
            }

            node.FlipH = target.X > node.Position.X;
            node.Position = node.Position.MoveToward(target, Pace * delta);
            Step();
        }

        // Walking: a small bird hops on its standing picture, its other one being for flight, and a heron stalks with its neck up.
        private void Step()
        {
            bool hops = Kind is "bird" or "gull" or "parrot";
            node.Offset = new Vector2(0, 3 - (frame.Y / 2) - (hops ? (int)(clock * 8) % 2 : 0));
            Show(hops || Kind == "heron" ? 0 : (int)(clock * 6) % 2);
        }

        // It steps up to what is held out and stops short of the hand, looking at it.
        private void Approach(MapState map, Vector2 food, float delta)
        {
            (running, rest) = (0, 1);
            Vector2 left = food - node.Position;
            float stride = Pace * 1.5f * delta;
            Vector2 heading = left.Length() > 20 ? Clear(map, left.Normalized(), stride) : Vector2.Zero;

            if (heading == Vector2.Zero)
            {
                node.FlipH = left.X > 0;
                Show(0);
            }
            else
            {
                node.FlipH = heading.X > 0;
                node.Position += heading * stride;
                Step();
            }

            target = node.Position;
        }

        // What one does standing still: a fish fins, a bird pecks, a crab waves, a deer puts its head down to graze, a fox, a fennec or a raccoon sits up, a seal barks, a penguin or a puffin flaps, a capybara settles down with its eyes shut, a clockwork mouse stops to look about and a moon hare sits up to look at the moon.
        private int Idling()
            => Kind switch
            {
                _ when Swims => (int)(clock * 3) % 2,
                "bird" or "gull" or "parrot" => (int)(clock * 4) % 10 is 0 or 2 ? 2 : 0,
                "crab" => (int)(clock * 3) % 9 < 2 ? 1 : 0,
                "deer" or "goat" => rest > 0.8f ? 2 : 0,
                "heron" => clock % 6 < 0.6f ? 1 : 0,
                "fox" or "snowfox" or "raccoon" or "fennec" or "capybara" => rest > 1.5f ? 2 : 0,
                "puffin" => clock % 4 < 0.5f ? 2 : 0,
                "cogmouse" => clock % 3 < 0.8f ? 2 : 0,
                "moonhare" => clock % 7 < 5.5f ? 2 : 0,
                "seal" => clock % 5 < 1.2f ? 2 : 0,
                "penguin" => clock % 4 < 0.5f ? 2 : 0,
                _ => 0,
            };

        // A duck drifts about its pond, sidles off from anyone close and comes in to whoever stands about holding bread.
        public void Paddle(MapState map, IWaters waters, List<Vector2> people, List<Vector2> bread, Random random, float delta)
        {
            clock += delta;
            rest -= delta;

            // A paddler cannot walk out of sight, so one that has had its time is simply gone after a while.
            if (Leaving && (lingered += delta) > 25)
            {
                Gone = true;
            }

            Vector2? treat = bread.Cast<Vector2?>().FirstOrDefault(holder => holder!.Value.DistanceTo(node.Position) < 120);
            Vector2? crowding = treat is null ? people.Cast<Vector2?>().FirstOrDefault(person => person!.Value.DistanceTo(node.Position) < 28) : null;

            if (treat is { } food)
            {
                target = food;
            }
            else if (crowding is { } person)
            {
                target = node.Position + ((node.Position - person).Normalized() * 24);
            }
            else if (rest <= 0)
            {
                target = node.Position + new Vector2((random.NextSingle() * 56) - 28, (random.NextSingle() * 32) - 16);
                rest = 2 + (random.NextSingle() * 5);
            }

            Vector2 next = node.Position.MoveToward(target, (treat is null ? 7 : 18) * delta);
            bool moved = Swimmable(map, waters, next) && next != node.Position;

            if (moved)
            {
                node.FlipH = target.X > node.Position.X;
                node.Position = next;
            }

            node.Offset = new Vector2(0, 3 - (frame.Y / 2) + (MathF.Sin(clock * 3) > 0.4f ? 1 : 0));
            // It up-ends to feed now and then, and much oftener where there are crumbs.
            Show(!moved && clock % (treat is null ? 7 : 1.6f) < (treat is null ? 1.2f : 0.7f) ? 1 : 0);
        }

        // Somewhere to run to: well away from everyone and not back past whoever it runs from, or, cornered with nowhere ahead, anywhere well away; for one going for good, the nearest place out of sight. The nearest that will do is taken, so that it does not cross the whole map.
        private Vector2 Refuge(MapState map, List<Vector2> people, Rect2 view, Random random, bool hiding)
        {
            Vector2? best = null;
            float bestRun = float.MaxValue;

            for (int attempt = 0; attempt < 120; attempt++)
            {
                if (attempt == 60 && best is not null)
                {
                    break;
                }

                Cell cell = new(random.Next(map.Width), random.Next(map.Height));
                Vector2 feet = Feet(cell);
                float run = feet.DistanceTo(node.Position);
                bool fits = hiding
                    ? !view.Grow(32).HasPoint(feet)
                    : run >= 96 && people.All(person => person.DistanceTo(feet) >= 160) && (attempt >= 60 || ((feet - node.Position).Normalized().Dot(away) > 0.2f && Straight(map, feet)));

                if (fits && run < bestRun && Open(map, cell) && Suits(map, Kind, cell))
                {
                    best = feet;
                    bestRun = run;
                }
            }

            return best ?? node.Position + (away * 96);
        }

        // Whether it could run there in a line, rather than being cornered behind something on the way.
        private bool Straight(MapState map, Vector2 feet)
            => Enumerable.Range(1, (int)(node.Position.DistanceTo(feet) / 8)).All(pace => Open(map, Under(node.Position.MoveToward(feet, pace * 8))));

        // It runs for its refuge, turning aside from whatever is in the way, and settles there, or wherever it is cornered.
        private void Run(MapState map, Random random, float delta)
        {
            running += delta;
            Vector2 left = target - node.Position;
            float stride = MathF.Min(speed * delta, left.Length());
            Vector2 heading = left.Length() < 2 || running > 8 ? Vector2.Zero : Clear(map, left.Normalized(), stride);

            if (heading == Vector2.Zero)
            {
                running = 0;
                target = node.Position;
                rest = 1 + (random.NextSingle() * 3);
                Show(Idling());
                return;
            }

            node.FlipH = heading.X > 0;
            node.Position += heading * stride;
            Show((int)(clock * (speed > Pace * 2 ? 10 : 6)) % 2);
        }

        // The way nearest the one wanted that is not straight into something.
        private Vector2 Clear(MapState map, Vector2 wanted, float stride)
        {
            foreach (float turn in turns)
            {
                Vector2 way = wanted.Rotated(turn);

                // A dash covers more than the look ahead in one frame, so where the frame's step lands is looked at too.
                if (Open(map, Under(node.Position + (way * 8))) && Open(map, Under(node.Position + (way * stride))))
                {
                    return way;
                }
            }

            return Vector2.Zero;
        }

        // A bird takes to the air and leaves its shadow behind.
        private void TakeOff()
        {
            flying = true;
            node.ZIndex = 4;

            if (shadow is not null)
            {
                shadow.Visible = false;
            }
        }

        // It flies up and away until it is out of sight, and then comes down somewhere else out of sight, unless it is going for good or there is nowhere unseen to land.
        private void Fly(MapState map, List<Vector2> people, Rect2 view, Random random, float delta)
        {
            node.FlipH = away.X > 0;
            node.Position += (away + new Vector2(0, -1.2f)).Normalized() * Dash * delta;
            // A heron has two pictures of its own for flying, and beats slower than a small bird, whose wings go up, level, down and level again.
            Show(Kind == "heron" ? 2 + ((int)(clock * 5) % 2) : wingbeat[(int)(clock * 14) % wingbeat.Length]);

            if (Seen(view))
            {
                return;
            }

            for (int attempt = 0; attempt < 40 && !Leaving; attempt++)
            {
                Cell cell = new(random.Next(map.Width), random.Next(map.Height));
                Vector2 feet = Feet(cell);

                if (!view.Grow(32).HasPoint(feet) && Open(map, cell) && Suits(map, Kind, cell) && people.All(person => person.DistanceTo(feet) > 80))
                {
                    flying = false;
                    node.Position = target = feet;
                    node.ZIndex = 0;
                    rest = 1 + (random.NextSingle() * 3);

                    if (shadow is not null)
                    {
                        shadow.Visible = true;
                    }

                    return;
                }
            }

            Gone = true;
        }

        private void Show(int beat)
            => node.RegionRect = new Rect2(corner + new Vector2(beat * frame.X, 0), frame);
    }
}
