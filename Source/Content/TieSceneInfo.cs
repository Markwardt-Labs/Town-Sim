namespace Markwardt.TownSim;

/// <summary>A small moment between two villagers that happens when their tie stands right for it, seen in the plans of their day, in what they say to one another and in what is said of it after.</summary>
internal sealed record TieSceneInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the villager who speaks first.</summary>
    public required string A { get; init; }

    /// <summary>Gets the villager who answers.</summary>
    public required string B { get; init; }

    /// <summary>Gets the ties it suits.</summary>
    public required IReadOnlyList<TieKind> Kinds { get; init; }

    /// <summary>Gets the lowest warmth it suits.</summary>
    public int Min { get; init; } = -100;

    /// <summary>Gets the highest warmth it suits.</summary>
    public int Max { get; init; } = 100;

    /// <summary>Gets the part of the day they have it in.</summary>
    public required DayPhase Phase { get; init; }

    /// <summary>Gets the named place they have it at.</summary>
    public required string Place { get; init; }

    /// <summary>Gets what they are doing there, in a few words.</summary>
    public required string Doing { get; init; }

    /// <summary>Gets what the first says.</summary>
    public required string Opening { get; init; }

    /// <summary>Gets what the second answers.</summary>
    public required string Reply { get; init; }

    /// <summary>Gets how much warmer (or colder) it leaves them.</summary>
    public int Delta { get; init; }

    /// <summary>Gets what they become to one another once it is over, or null for no change.</summary>
    public TieKind? Becomes { get; init; }

    /// <summary>Gets the rumor it starts, or empty for none.</summary>
    public string? Gossip { get; init; }

    /// <summary>Gets the seasons it belongs to, or none for all of them.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets what must hold in the settlement for it to happen.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets how many days must pass before the same scene is played again.</summary>
    public int Rest { get; init; } = 14;
}
