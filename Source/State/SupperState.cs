namespace Markwardt.TownSim;

/// <summary>The tavern's bill of fare and the supper service, running or last held.</summary>
internal sealed class SupperState
{
    /// <summary>Gets or sets a value indicating whether a service is under way.</summary>
    public bool Running { get; set; }

    /// <summary>Gets or sets the day a service was last opened.</summary>
    public int Day { get; set; }

    /// <summary>Gets or sets the day the bill of fare was last chalked up.</summary>
    public int MenuDay { get; set; }

    /// <summary>Gets or sets the dishes diners may ask for that day.</summary>
    public List<string> Menu { get; set; } = [];

    /// <summary>Gets or sets who is at the tables.</summary>
    public List<DinerState> Diners { get; set; } = [];

    /// <summary>Gets or sets how many diners have sat down tonight.</summary>
    public int Arrived { get; set; }

    /// <summary>Gets or sets how many diners tonight is to bring, as things stand.</summary>
    public int Covers { get; set; }

    /// <summary>Gets or sets how many have been served.</summary>
    public int Served { get; set; }

    /// <summary>Gets or sets how many left without their supper.</summary>
    public int Walkouts { get; set; }

    /// <summary>Gets or sets how many have been served since anyone last left hungry.</summary>
    public int Streak { get; set; }

    /// <summary>Gets or sets the money paid for dishes.</summary>
    public int Takings { get; set; }

    /// <summary>Gets or sets the money left as tips.</summary>
    public int Tips { get; set; }

    /// <summary>Gets or sets the seconds until the next diner comes in.</summary>
    public float Next { get; set; }

    /// <summary>Gets or sets how long the room has been without a farmer, in seconds.</summary>
    public float Unattended { get; set; }

    /// <summary>Gets or sets the villagers who have sat down tonight.</summary>
    public HashSet<string> Dined { get; set; } = [];

    /// <summary>Gets whether a villager is at the supper, so their own plans wait: a diner, or the innkeeper hosting.</summary>
    /// <param name="villager">The villager.</param>
    /// <returns>True while they are in the room for the service.</returns>
    public bool Holds(string villager)
        => Running && (villager == "juniper" || Diners.Any(diner => diner.Villager == villager));
}
