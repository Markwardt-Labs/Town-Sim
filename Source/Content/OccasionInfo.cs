namespace Markwardt.TownSim;

/// <summary>Something that happens at a place and a part of the day, which a player has to be there for, and which comes round again.</summary>
internal sealed record OccasionInfo
{
    /// <summary>Gets the identifier, which names the scene played at it unless that is given.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name, as it is listed.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the villager who hosts it, or empty for the one whose birthday it is.</summary>
    public string? Host { get; init; }

    /// <summary>Gets the villagers who go, besides the host.</summary>
    public IReadOnlyList<string> Guests { get; init; } = [];

    /// <summary>Gets the named place it is held at, where the host is found.</summary>
    public required string Place { get; init; }

    /// <summary>Gets the part of the day it is held in.</summary>
    public required DayPhase Phase { get; init; }

    /// <summary>Gets the minute it begins, within its part of the day.</summary>
    public required int From { get; init; }

    /// <summary>Gets the minute it ends.</summary>
    public required int To { get; init; }

    /// <summary>Gets the days of the week it is held, as the day number modulo seven.</summary>
    public IReadOnlyList<int> Weekdays { get; init; } = [];

    /// <summary>Gets the seasons it is held in, or none for all of them.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets what must hold for it to be held.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets a value indicating whether it is a birthday party, held at the door of whoever has a birthday.</summary>
    public bool Birthday { get; init; }

    /// <summary>Gets what the villager doing it is doing there, in a few words.</summary>
    public required string Doing { get; init; }

    /// <summary>Gets how it is worded where it is posted, in the settlement's own words, without a clock.</summary>
    public required string Notice { get; init; }

    /// <summary>Gets what those who were not there are told of it the next day.</summary>
    public required string Recap { get; init; }

    /// <summary>Gets what coming away from it earns, worded as the outcomes of a story's answers are.</summary>
    public IReadOnlyList<string> Rewards { get; init; } = [];

    /// <summary>Gets the rumor it starts, or empty for none.</summary>
    public string? Gossip { get; init; }

    /// <summary>Gets how much warmer it leaves the guests with the host and with one another.</summary>
    public int Cheer { get; init; } = 4;
}
