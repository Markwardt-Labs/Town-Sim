namespace Markwardt.TownSim;

/// <summary>Something a neighbor has asked the settlement for.</summary>
internal sealed class RequestState
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets who asked.</summary>
    public string Villager { get; set; } = "";

    /// <summary>Gets or sets the item wanted.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets how many.</summary>
    public int Count { get; set; }

    /// <summary>Gets or sets the money paid.</summary>
    public int Reward { get; set; }

    /// <summary>Gets or sets the words of the request.</summary>
    public string Text { get; set; } = "";

    /// <summary>Gets or sets the last day it can be filled.</summary>
    public int LastDay { get; set; }

    /// <summary>Gets or sets the monster a bounty is on, or null for a request for items.</summary>
    public string? Enemy { get; set; }

    /// <summary>Gets or sets the monsters of a bounty felled so far.</summary>
    public int Progress { get; set; }
}
