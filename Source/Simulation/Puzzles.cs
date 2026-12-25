namespace Markwardt.TownSim;

/// <summary>The puzzles of the dungeons and the wild country: laying their pieces out, turning and lighting them, and paying whoever solves one.</summary>
internal interface IPuzzles
{
    /// <summary>Lays out each puzzle of the wild country that is still unsolved and not already standing.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Lays one puzzle's pieces and stele clustered on open ground of an area.</summary>
    /// <param name="context">The game.</param>
    /// <param name="zone">The area, or a dungeon floor.</param>
    /// <param name="puzzle">The puzzle.</param>
    /// <returns>True when its pieces were put down.</returns>
    bool Lay(ISimContext context, Zone zone, PuzzleInfo puzzle);

    /// <summary>Works a piece: lights a brazier or turns a dial a quarter.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who works it.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile of the piece.</param>
    /// <param name="fixture">The piece.</param>
    void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture);

    /// <summary>Tells whether every piece of a puzzle on a map stands as the answer asks.</summary>
    /// <param name="map">The map.</param>
    /// <param name="puzzle">The puzzle.</param>
    /// <returns>True when it is solved.</returns>
    bool Solved(MapState map, PuzzleInfo puzzle);
}

/// <inheritdoc />
internal sealed class Puzzles(ILanding landing) : IPuzzles
{
    private readonly string[] glyphs = ["sun", "moon", "star", "leaf"];
    private readonly string[] facing = ["n", "e", "s", "w"];

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (PuzzleInfo puzzle in context.Catalog.Puzzles.Where(found => found.Area is not null && !context.State.World.Lore.Contains("puzzle_" + found.Id)))
        {
            if (context.State.ZoneOf(puzzle.Area!) is { } zone && !zone.Objects.Any(pair => pair.Value.Kind == ObjectKind.Fixture && pair.Value.Text?.StartsWith(puzzle.Id + "|", StringComparison.Ordinal) == true)
                && !context.Catalog.Obstacles.Any(obstacle => obstacle.Area == puzzle.Area && !context.State.World.Cleared.Contains(obstacle.Id)))
            {
                Lay(context, zone, puzzle);
            }
        }
    }

    /// <inheritdoc />
    public bool Lay(ISimContext context, Zone zone, PuzzleInfo puzzle)
    {
        List<MapObject> laid = [.. puzzle.Parts.Select((_, index) => Piece(context, puzzle, index)), new MapObject { Kind = ObjectKind.Fixture, Item = "stele", Health = 1, Text = "puzzle_" + puzzle.Id }];
        int next = 0;
        return landing.Place(context, zone, laid.Count, () => laid[next++], true) == laid.Count;
    }

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture)
    {
        string[] parts = fixture.Text?.Split('|') ?? [];

        if (parts.Length != 2 || !int.TryParse(parts[1], out int index) || context.Catalog.Puzzles.FirstOrDefault(found => found.Id == parts[0]) is not { } puzzle || index < 0 || index >= puzzle.Parts.Count)
        {
            return;
        }

        if (fixture.Age > 0)
        {
            context.Refuse(player, $"{puzzle.Name} is solved.");
            return;
        }

        if (puzzle.Kind == PuzzleKind.Sequence)
        {
            Light(context, player, map, puzzle, index, fixture);
        }
        else
        {
            fixture.Look = (fixture.Look + 1) % 4;
            fixture.Item = "puzzle_dial_" + facing[fixture.Look];
            context.Sound("pick", map.Id, target.X, target.Y);
            context.Touch(map);
        }

        if (Pieces(map, puzzle).Count == puzzle.Parts.Count && Solved(map, puzzle))
        {
            Solve(context, player, map, target, puzzle);
        }
    }

    /// <inheritdoc />
    public bool Solved(MapState map, PuzzleInfo puzzle)
    {
        List<(int Index, MapObject Piece)> pieces = Pieces(map, puzzle);

        if (pieces.Count != puzzle.Parts.Count)
        {
            return false;
        }

        return puzzle.Kind == PuzzleKind.Sequence
            ? puzzle.Answer.All(position => pieces.First(piece => piece.Index == position).Piece.Health == 0)
            : pieces.All(piece => piece.Piece.Look == puzzle.Answer[piece.Index]);
    }

    private MapObject Piece(ISimContext context, PuzzleInfo puzzle, int index)
    {
        if (puzzle.Kind == PuzzleKind.Sequence)
        {
            return new MapObject { Kind = ObjectKind.Fixture, Item = "puzzle_" + puzzle.Parts[index], Health = 1, Text = $"{puzzle.Id}|{index}" };
        }

        DayDice dice = new(context.State.World.Seed, context.State.World.Day);
        int start = dice.Below(4, "dial", puzzle.Id, index);

        if (start == puzzle.Answer[index])
        {
            start = (start + 1) % 4;
        }

        return new MapObject { Kind = ObjectKind.Fixture, Item = "puzzle_dial_" + facing[start], Health = 1, Look = start, Text = $"{puzzle.Id}|{index}" };
    }

    private List<(int Index, MapObject Piece)> Pieces(MapState map, PuzzleInfo puzzle)
        => [.. map.Objects.Values.Where(found => found.Kind == ObjectKind.Fixture && found.Text?.StartsWith(puzzle.Id + "|", StringComparison.Ordinal) == true)
            .Select(found => (int.Parse(found.Text!.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture), found))];

    private void Light(ISimContext context, PlayerState player, MapState map, PuzzleInfo puzzle, int index, MapObject fixture)
    {
        List<(int Index, MapObject Piece)> pieces = Pieces(map, puzzle);
        int lit = pieces.Count(piece => piece.Piece.Health == 0);

        if (fixture.Health == 0)
        {
            context.Refuse(player, "The brazier is lit.");
            return;
        }

        if (puzzle.Answer[lit] == index)
        {
            fixture.Health = 0;
            fixture.Item = $"puzzle_{puzzle.Parts[index]}_lit";
            context.Toast(player.Id, $"The brazier of the {puzzle.Parts[index]} burns.");
            context.Sound("sizzle", map.Id, player.X, player.Y);
            context.Touch(map);
            return;
        }

        foreach ((int _, MapObject piece) in pieces)
        {
            piece.Health = 1;
            piece.Item = "puzzle_" + puzzle.Parts[int.Parse(piece.Text!.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture)];
        }

        // The flare stings, never below 10 health, and never mends whoever is already under that.
        player.Health = Math.Min(player.Health, Math.Max(10, player.Health - 8));
        context.Sound("gust", map.Id, player.X, player.Y);
        context.Toast(player.Id, "The braziers go out.");
        context.Touch(map);
    }

    private void Solve(ISimContext context, PlayerState player, MapState map, Cell target, PuzzleInfo puzzle)
    {
        WorldFacts world = context.State.World;

        foreach ((int _, MapObject piece) in Pieces(map, puzzle))
        {
            piece.Age = 1;
        }

        world.Lore.Add("puzzle_" + puzzle.Id);
        world.Count("puzzles");
        world.Money += puzzle.Money;

        if (puzzle.Item is { } item)
        {
            context.Give(player, item, puzzle.Count);
        }

        for (int chest = 0; chest < puzzle.Chests; chest++)
        {
            Cell spot = map.OpenNear(new Cell(target.X + context.Random.Next(-2, 3), target.Y + context.Random.Next(-2, 3)));
            map.Objects[map.Index(spot)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 1 };
        }

        context.Effect("glitter", map.Id, target.X + 0.5f, target.Y - 0.5f);
        context.Sound("fanfare", map.Id, target.X, target.Y);
        context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Puzzle Solved" });
        context.Announce($"{player.Name} solved {puzzle.Name}.");
        context.Touch(map);
    }
}
