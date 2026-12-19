namespace Markwardt.TownSim;

/// <summary>A small one-day gathering on the calendar: each player hands a neighbor something fitting once in the evening, and takes something home.</summary>
internal sealed record GatheringInfo
{
    /// <summary>Gets the name the calendar gives the day.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what the day's invitation says.</summary>
    public required string Invitation { get; init; }

    /// <summary>Gets the words that lead what a player may do in the evening, followed by the neighbor's name.</summary>
    public required string Prompt { get; init; }

    /// <summary>Gets what is told of a player's part, after their name and before the neighbor's.</summary>
    public required string Done { get; init; }

    /// <summary>Gets what a neighbor says when they have no words of their own for the day.</summary>
    public required string Reply { get; init; }

    /// <summary>Gets what is told when the day ends, if anyone took part.</summary>
    public required string Closing { get; init; }

    /// <summary>Gets what is told when the day ends and nobody did.</summary>
    public required string Quiet { get; init; }

    /// <summary>Gets the kinds of thing a neighbor takes.</summary>
    public IReadOnlyList<ItemKind> Kinds { get; init; } = [];

    /// <summary>Gets the particular things a neighbor takes.</summary>
    public IReadOnlyList<string> Items { get; init; } = [];

    /// <summary>Gets what a neighbor gives back, one of them drawn.</summary>
    public required IReadOnlyList<string> Returns { get; init; }

    /// <summary>Gets what each player who took part is given as the day ends.</summary>
    public required string Prize { get; init; }

    /// <summary>Gets how many of the prize each player is given.</summary>
    public int PrizeCount { get; init; } = 1;

    /// <summary>Gets the regard a neighbor gains for a part taken.</summary>
    public int Warmth { get; init; } = 80;

    /// <summary>Gets what particular neighbors say over a part taken, by villager.</summary>
    public IReadOnlyDictionary<string, string> Words { get; init; } = new Dictionary<string, string>();

    /// <summary>Works out whether a neighbor takes what is held.</summary>
    /// <param name="held">What is held.</param>
    /// <returns>True when it is one of the kinds or things the day asks for.</returns>
    public bool Accepts(ItemInfo held)
        => Kinds.Contains(held.Kind) || Items.Contains(held.Id);
}
