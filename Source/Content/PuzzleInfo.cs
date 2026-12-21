namespace Markwardt.TownSim;

/// <summary>A puzzle laid in a dungeon floor's room or in the wild country: the pieces to work, the stele that gives the answer, and what solving it pays.</summary>
internal sealed record PuzzleInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name, which is the title of its journal page.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the kind.</summary>
    public required PuzzleKind Kind { get; init; }

    /// <summary>Gets the pieces: the glyphs of a sequence (sun, moon, star or leaf) or the names of the dials.</summary>
    public required IReadOnlyList<string> Parts { get; init; }

    /// <summary>Gets the answer: the order the pieces are lit in, as their positions, or the direction each dial is left facing, from 0 to 3 for north, east, south and west.</summary>
    public required IReadOnlyList<int> Answer { get; init; }

    /// <summary>Gets what the stele beside the pieces says.</summary>
    public required string Clue { get; init; }

    /// <summary>Gets what the journal says of the puzzle once it is solved.</summary>
    public required string Page { get; init; }

    /// <summary>Gets the wild area it stands in for good until solved, or null for one that a dungeon room lays for the day.</summary>
    public string? Area { get; init; }

    /// <summary>Gets how many chests it lays when solved, in a dungeon.</summary>
    public int Chests { get; init; }

    /// <summary>Gets the money added to the shared purse when it is solved.</summary>
    public int Money { get; init; }

    /// <summary>Gets the item the solver is given, or null for none.</summary>
    public string? Item { get; init; }

    /// <summary>Gets how many of the item.</summary>
    public int Count { get; init; } = 1;
}
