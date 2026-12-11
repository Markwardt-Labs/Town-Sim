namespace Markwardt.TownSim;

/// <summary>What the whole settlement shares: the calendar, the purse and its progress.</summary>
internal sealed class WorldFacts
{
    /// <summary>Gets or sets the name of the settlement.</summary>
    public string Name { get; set; } = "Fernhollow";

    /// <summary>Gets or sets the seed the world was made from.</summary>
    public int Seed { get; set; }

    /// <summary>Gets or sets the day, counted from 1.</summary>
    public int Day { get; set; } = 1;

    /// <summary>Gets or sets the weather today.</summary>
    public Weather Weather { get; set; }

    /// <summary>Gets or sets the weather tomorrow.</summary>
    public Weather Forecast { get; set; }

    /// <summary>Gets or sets the shared money.</summary>
    public int Money { get; set; } = 500;

    /// <summary>Gets or sets the settlement's size, from 1 (camp) to 4 (town).</summary>
    public int Tier { get; set; } = 1;

    /// <summary>Gets or sets how grand the players' home is, from 0 (tent) to 3.</summary>
    public int HomeTier { get; set; }

    /// <summary>Gets or sets the projects built.</summary>
    public HashSet<string> Projects { get; set; } = [];

    /// <summary>Gets or sets the obstacles cleared.</summary>
    public HashSet<string> Cleared { get; set; } = [];

    /// <summary>Gets or sets running totals, such as wood gathered.</summary>
    public Dictionary<string, int> Totals { get; set; } = [];

    /// <summary>Gets or sets the open requests.</summary>
    public List<RequestState> Requests { get; set; } = [];

    /// <summary>Gets or sets the mail, newest last.</summary>
    public List<Letter> Letters { get; set; } = [];

    /// <summary>Gets or sets what has happened, newest last.</summary>
    public List<string> Journal { get; set; } = [];

    /// <summary>Gets or sets today's festival, or empty.</summary>
    public string Festival { get; set; } = "";

    /// <summary>Gets or sets the next identifier for things in the world.</summary>
    public int NextId { get; set; } = 1;

    /// <summary>Gets or sets which AI the stored sessions belong to.</summary>
    public string AiSignature { get; set; } = "";

    /// <summary>Gets or sets the last day the storyteller planned.</summary>
    public int PlannedDay { get; set; }

    /// <summary>Gets or sets the AI session that directs the world.</summary>
    public string? DirectorSessionId { get; set; }

    /// <summary>Gets the season.</summary>
    [JsonIgnore]
    public Season Season => (Season)((Day - 1) / 28 % 4);

    /// <summary>Gets the day within the season, from 1.</summary>
    [JsonIgnore]
    public int DayOfSeason => ((Day - 1) % 28) + 1;

    /// <summary>Gets the year, from 1.</summary>
    [JsonIgnore]
    public int Year => ((Day - 1) / 112) + 1;

    /// <summary>Reads a running total.</summary>
    /// <param name="key">The total.</param>
    /// <returns>The value, or zero.</returns>
    public int Total(string key)
        => Totals.GetValueOrDefault(key);

    /// <summary>Adds to a running total.</summary>
    /// <param name="key">The total.</param>
    /// <param name="amount">The amount.</param>
    public void Count(string key, int amount = 1)
        => Totals[key] = Total(key) + amount;

    /// <summary>Records something that happened, keeping the newest sixty.</summary>
    /// <param name="entry">What happened.</param>
    public void Record(string entry)
    {
        Journal.Add($"Day {Day}: {entry}");

        if (Journal.Count > 60)
        {
            Journal.RemoveAt(0);
        }
    }
}
