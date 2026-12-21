namespace Markwardt.TownSim;

/// <summary>A piece of gossip going round the settlement.</summary>
internal sealed class RumorState
{
    /// <summary>Gets or sets the topic of the catalog it was drawn from.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the day it began.</summary>
    public int Born { get; set; }

    /// <summary>Gets or sets the villagers who know it, each with the version of the story they tell: 0 is as it happened, and each retelling may stretch it a little further.</summary>
    public Dictionary<string, int> Knowers { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether it has been set straight, after which nobody tells it.</summary>
    public bool Cleared { get; set; }

    /// <summary>Gets or sets how many times it has been passed on.</summary>
    public int Spread { get; set; }
}
