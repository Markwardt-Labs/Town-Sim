namespace Markwardt.TownSim;

/// <summary>A letter the authored storyteller writes when the settlement stands a certain way: every condition given must hold.</summary>
internal sealed record RumorInfo
{
    /// <summary>Gets the rumor's identifier, which also marks when it was last sent.</summary>
    public required string Id { get; init; }

    /// <summary>Gets who the letter is from.</summary>
    public required string From { get; init; }

    /// <summary>Gets what the letter says.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the small present sent with it, if any.</summary>
    public string? Gift { get; init; }

    /// <summary>Gets the days that pass before it may be sent again.</summary>
    public int Rest { get; init; } = 40;

    /// <summary>Gets the season it belongs to, if it belongs to one.</summary>
    public Season? Season { get; init; }

    /// <summary>Gets the weather it needs, if it needs one.</summary>
    public Weather? Weather { get; init; }

    /// <summary>Gets the neighbor who must live here, usually the writer.</summary>
    public string? Resident { get; init; }

    /// <summary>Gets the second neighbor who must live here, for a letter about two of them.</summary>
    public string? Alongside { get; init; }

    /// <summary>Gets the island whose outpost must have reached <see cref="Level" />.</summary>
    public string? Island { get; init; }

    /// <summary>Gets the outpost level the island needs.</summary>
    public int Level { get; init; }

    /// <summary>Gets the boss that must have been felled.</summary>
    public string? Boss { get; init; }

    /// <summary>Gets the boss that must still stand, not yet having been felled.</summary>
    public string? Unfelled { get; init; }

    /// <summary>Gets the song someone must have learned.</summary>
    public string? Song { get; init; }

    /// <summary>Gets the honor, a perk, that someone playing must have chosen.</summary>
    public string? Perk { get; init; }

    /// <summary>Gets the offering whose boon must have been granted.</summary>
    public string? Boon { get; init; }

    /// <summary>Gets the refit level the ships must have reached.</summary>
    public int Ships { get; init; }

    /// <summary>Gets how many neighbors from the islands must live here.</summary>
    public int Islanders { get; init; }

    /// <summary>Gets how many neighbors must live here.</summary>
    public int Residents { get; init; }

    /// <summary>Gets how many bosses must have been felled.</summary>
    public int Bosses { get; init; }

    /// <summary>Gets how many lost books must have been found.</summary>
    public int Books { get; init; }

    /// <summary>Gets how many times someone must have joined a festival or gathering.</summary>
    public int Festivals { get; init; }

    /// <summary>Gets how many island outposts must have been raised in full.</summary>
    public int Outposts { get; init; }

    /// <summary>Gets how many island docks must have been reached by ship.</summary>
    public int Docks { get; init; }

    /// <summary>Gets a value indicating whether someone playing must be wearing armor.</summary>
    public bool Armored { get; init; }
}
