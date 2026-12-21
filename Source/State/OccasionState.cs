namespace Markwardt.TownSim;

/// <summary>A happening of the day that players have to be in the right place and part of the day for.</summary>
internal sealed class OccasionState
{
    /// <summary>Gets or sets the occasion of the catalog.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the day it is held.</summary>
    public int Day { get; set; }

    /// <summary>Gets or sets the villager who hosts it, which for a birthday party is the one whose birthday it is.</summary>
    public string Host { get; set; } = "";

    /// <summary>Gets or sets the villagers who go to it.</summary>
    public List<string> Guests { get; set; } = [];

    /// <summary>Gets or sets the players who were there, which are held for the recap of a day after.</summary>
    public HashSet<string> Attended { get; set; } = [];
}
