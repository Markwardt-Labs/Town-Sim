namespace Markwardt.TownSim;

/// <summary>Something a villager can spend a stretch of the day on, alone or with others, at a place that may not exist yet.</summary>
internal sealed record ActivityInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the places it can be done at, one of which is taken: a named place of the settlement, "building:" and a building's identifier, "door" for the villager's own doorstep, "home", or a name ending in "*" for any such place that exists ("landmark:*" for the small sights of the wild round the settlement).</summary>
    public required IReadOnlyList<string> Places { get; init; }

    /// <summary>Gets the wordings it is told in, one of which is taken; "{place}" is the place by its name.</summary>
    public required IReadOnlyList<string> Texts { get; init; }

    /// <summary>Gets the interests it suits: with none it suits anyone, and with some it suits only those who share one, the more of them the better.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];

    /// <summary>Gets what must exist for it to happen, as "project:", "building:", "area:", "villager:" or "work:" and the identifier.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the seasons it belongs to, or none for all of them.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets the days of the season it is for, or none for every day.</summary>
    public IReadOnlyList<int> Days { get; init; } = [];

    /// <summary>Gets the weather it is for, or none for the fair-weather rule of its cover: a fair day for the open, rain or better for the roofed and anything for the indoors. With some, the weather decides alone and its texts do not shelter from it.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets the fixed point of the day it is for.</summary>
    public DayPart Part { get; init; }

    /// <summary>Gets the earliest minute of the day it can begin.</summary>
    public int From { get; init; } = 360;

    /// <summary>Gets the latest minute of the day it can begin.</summary>
    public int To { get; init; } = 1380;

    /// <summary>Gets the fewest minutes it takes.</summary>
    public int Shortest { get; init; } = 45;

    /// <summary>Gets the most minutes it takes.</summary>
    public int Longest { get; init; } = 150;

    /// <summary>Gets how likely it is against the others that suit.</summary>
    public int Weight { get; init; } = 10;

    /// <summary>Gets how well its place keeps off the weather.</summary>
    public Cover Cover { get; init; }

    /// <summary>Gets the fewest villagers it takes, which is more than one for something done together.</summary>
    public int Fewest { get; init; } = 1;

    /// <summary>Gets the most villagers it takes.</summary>
    public int Most { get; init; } = 1;

    /// <summary>Gets what those doing it say to one another now and then.</summary>
    public IReadOnlyList<string> Lines { get; init; } = [];
}
