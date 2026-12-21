namespace Markwardt.TownSim;

/// <summary>A quarrel between two villagers that the players may help to settle.</summary>
internal sealed class DisputeState
{
    /// <summary>Gets or sets the dispute of the catalog.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the day it was opened.</summary>
    public int Day { get; set; }

    /// <summary>Gets or sets the players who have heard each side, as "player:villager".</summary>
    public HashSet<string> Heard { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether it has been settled.</summary>
    public bool Settled { get; set; }

    /// <summary>Gets or sets how it was settled: the resolution of the catalog, or empty while it is open.</summary>
    public string Outcome { get; set; } = "";

    /// <summary>Gets or sets the player who settled it.</summary>
    public string Mediator { get; set; } = "";
}
