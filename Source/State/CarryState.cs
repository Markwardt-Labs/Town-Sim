namespace Markwardt.TownSim;

/// <summary>Something one villager has given a player to hand to another.</summary>
internal sealed class CarryState
{
    /// <summary>Gets or sets the player who carries it.</summary>
    public string Player { get; set; } = "";

    /// <summary>Gets or sets who gave it.</summary>
    public string From { get; set; } = "";

    /// <summary>Gets or sets who it is for.</summary>
    public string To { get; set; } = "";

    /// <summary>Gets or sets the item.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets the day it was given.</summary>
    public int Day { get; set; }
}
