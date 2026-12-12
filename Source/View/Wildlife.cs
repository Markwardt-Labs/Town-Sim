namespace Markwardt.TownSim;

/// <summary>The small animals that live on a map. They are only to be looked at, so each machine has its own.</summary>
internal interface IWildlife
{
    /// <summary>Gets how many are about.</summary>
    int Count { get; }

    /// <summary>Takes every animal away.</summary>
    void Clear();

    /// <summary>Moves them on, bringing out more where there are too few.</summary>
    /// <param name="layer">The node they stand in.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <param name="delta">The seconds since the last call.</param>
    void Step(Node2D layer, GameState state, MapState map, float delta);
}

/// <inheritdoc />
internal sealed class Wildlife(IArt art) : IWildlife
{
    private readonly Dictionary<string, string[]> homes = new()
    {
        ["settlement"] = ["bird", "rabbit"],
        ["forest"] = ["bird", "rabbit"],
        ["river"] = ["frog", "bird"],
        ["coast"] = ["gull"],
        ["marsh"] = ["frog"],
        ["dunes"] = ["lizard"],
        ["isle"] = ["parrot", "gull"],
        ["highlands"] = ["bird"],
        ["frostpeak"] = ["bird"],
        ["headland"] = ["gull"],
        ["hollow"] = ["bird"],
        ["ruins"] = ["lizard"],
        ["reef"] = ["angelfish", "bluetang", "seahorse", "turtle"],
        ["volcano"] = ["lizard"],
    };

    private readonly List<Creature> creatures = [];
    private readonly Random random = new();
    private float wait;
    private bool stocked;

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
    }

    /// <inheritdoc />
    public void Step(Node2D layer, GameState state, MapState map, float delta)
    {
        List<Vector2> people = [.. state.Players.Values.Where(player => player.Connected && player.Map == map.Id).Select(player => new Vector2(player.X * 16, player.Y * 16))];
        string[] kinds = homes.TryGetValue(map.Id, out string[]? found) ? [.. found.Where(kind => IsOut(kind, state, map.Id == "volcano"))] : [];
        wait -= delta;

        // The sea is fuller of life than any field.
        int crowd = map.Id == "reef" ? 14 : 5;

        // A map is stocked when first seen; after that, ones that were chased off drift back slowly.
        if (wait <= 0 && kinds.Length > 0)
        {
            for (int wanted = !stocked ? crowd : creatures.Count < crowd ? 1 : 0; wanted > 0; wanted--)
            {
                Arrive(layer, map, kinds[random.Next(kinds.Length)], people);
            }

            stocked = true;
            wait = 6;
        }

        for (int index = creatures.Count - 1; index >= 0; index--)
        {
            Creature creature = creatures[index];
            creature.Move(map, people, random, delta);

            if (creature.Gone || !kinds.Contains(creature.Kind))
            {
                creature.Node.QueueFree();
                creatures.RemoveAt(index);
            }
        }
    }

    // Birds roost in the evening, and cold-blooded things sleep the winter through.
    private bool IsOut(string kind, GameState state, bool volcanic)
        => kind switch
        {
            "bird" or "gull" or "parrot" => state.Phase != DayPhase.Evening,
            "frog" => state.World.Season != Season.Winter,
            // The volcano stays warm enough for lizards all year.
            "lizard" => state.World.Season != Season.Winter || volcanic,
            _ => true,
        };

    // Whatever swims passes over coral and chasm alike.
    private static bool Open(MapState map, Cell cell)
        => map.Id == "reef" ? map.Contains(cell) : !map.IsBlocked(cell);

    private void Arrive(Node2D layer, MapState map, string kind, List<Vector2> people)
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            Cell cell = new(random.Next(map.Width), random.Next(map.Height));
            Vector2 feet = new((cell.X * 16) + 8, (cell.Y * 16) + 12);

            if (Open(map, cell) && people.All(person => person.DistanceTo(feet) > 80))
            {
                Rect2 region = art.Region("wild_" + kind);
                Vector2 frame = new(region.Size.X / 2, region.Size.Y);
                Sprite2D node = new()
                {
                    Texture = art.Sheet,
                    RegionEnabled = true,
                    RegionRect = new Rect2(region.Position, frame),
                    Position = feet,
                    Offset = new Vector2(0, 3 - (frame.Y / 2)),
                };

                // What lives on land has a small shadow under it; a fish has only the sea below.
                if (map.Id != "reef")
                {
                    node.AddChild(new Sprite2D { Name = "WildShadow", Texture = art.Get("shadow"), Position = new Vector2(0, 1), Scale = new Vector2(0.6f, 0.8f), ShowBehindParent = true });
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
        private Vector2 target = node.Position;
        private Vector2 away;
        private float rest;
        private float clock;
        private float fled;

        public string Kind => kind;

        public Sprite2D Node => node;

        public bool Gone => fled > 1.5f;

        private bool Swims => Kind is "angelfish" or "bluetang" or "seahorse" or "turtle";

        public void Move(MapState map, List<Vector2> people, Random random, float delta)
        {
            clock += delta;

            if (fled == 0 && people.FirstOrDefault(person => person.DistanceTo(node.Position) < 36, Vector2.Inf) is { } near && near != Vector2.Inf)
            {
                away = near.DistanceTo(node.Position) < 1 ? Vector2.Right : (node.Position - near).Normalized();
                fled = delta;
            }

            if (fled > 0)
            {
                Flee(delta);
                return;
            }

            rest -= delta;

            if (node.Position.DistanceTo(target) < 1)
            {
                if (rest <= 0)
                {
                    Vector2 next = node.Position + new Vector2((random.NextSingle() * 48) - 24, (random.NextSingle() * 32) - 16);
                    rest = 1 + (random.NextSingle() * 4);

                    if (Open(map, new Cell((int)MathF.Floor(next.X / 16), (int)MathF.Floor((next.Y - 4) / 16))))
                    {
                        target = next;
                    }
                }

                // A bird at rest still pecks now and then, and a fish never stops finning.
                Show(Swims ? (int)(clock * 3) % 2 == 1 : Kind is "bird" or "gull" or "parrot" && (int)(clock * 2) % 5 == 0);
                return;
            }

            node.FlipH = target.X > node.Position.X;
            node.Position = node.Position.MoveToward(target, Kind switch { "frog" => 30, "lizard" => 26, "seahorse" => 6, "turtle" => 10, _ => 16 } * delta);
            Show((int)(clock * 6) % 2 == 1);
        }

        private void Flee(float delta)
        {
            fled += delta;
            node.FlipH = away.X > 0;

            // Birds take to the air; the rest run for it.
            Vector2 heading = Kind is "bird" or "gull" or "parrot" ? (away + new Vector2(0, -1.2f)).Normalized() : away;
            node.Position += heading * 90 * delta;

            // Once in the air it leaves its shadow behind.
            if (Kind is "bird" or "gull" or "parrot" && shadow is not null)
            {
                shadow.Visible = false;
            }
            node.Modulate = new Color(1, 1, 1, Math.Clamp(2 - (fled * 1.4f), 0, 1));
            node.ZIndex = Kind is "bird" or "gull" or "parrot" ? 4 : 0;
            Show((int)(clock * 10) % 2 == 1);
        }

        private void Show(bool second)
            => node.RegionRect = new Rect2(corner + new Vector2(second ? frame.X : 0, 0), frame);
    }
}
