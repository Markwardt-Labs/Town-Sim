namespace Markwardt.TownSim;

/// <summary>The bout under way in the warden's arena, and what her purse has paid out today.</summary>
internal sealed partial class ArenaState
{
    /// <summary>Gets or sets a value indicating whether a bout is under way, fighting or catching breath.</summary>
    public bool Running { get; set; }

    /// <summary>Gets or sets the wave being fought, or the last one won; 0 before the first.</summary>
    public int Wave { get; set; }

    /// <summary>Gets or sets a value indicating whether a wave's foes are on the sand.</summary>
    public bool Fighting { get; set; }

    /// <summary>Gets or sets the seconds left before a wave that has been called comes out, or 0 while the next wave waits for the gong.</summary>
    public float Countdown { get; set; }

    /// <summary>Gets or sets the money won this bout and not yet taken.</summary>
    public int Pot { get; set; }

    /// <summary>Gets or sets the champion of the wave under way, or 0 when it has none.</summary>
    public int Champion { get; set; }

    /// <summary>Gets or sets the health that champion came out with.</summary>
    public int ChampionHealth { get; set; }

    /// <summary>Gets or sets the day money was last paid out.</summary>
    public int PaidDay { get; set; }

    /// <summary>Gets or sets what was paid out on that day.</summary>
    public int Paid { get; set; }

    /// <summary>Gets or sets the day waves were last won.</summary>
    public int TrainedDay { get; set; }

    /// <summary>Gets or sets the prizes won on that day, whether or not they were ever paid out.</summary>
    public int Trained { get; set; }

    /// <summary>Gets or sets who stood in the best bout yet.</summary>
    public string Champions { get; set; } = "";
}
