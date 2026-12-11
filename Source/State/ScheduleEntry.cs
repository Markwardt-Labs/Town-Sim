namespace Markwardt.TownSim;

/// <summary>Where a villager wants to be from some time of day.</summary>
internal sealed class ScheduleEntry
{
    /// <summary>Gets or sets the minute of the day it starts.</summary>
    public int Minute { get; set; }

    /// <summary>Gets or sets the named place.</summary>
    public string Place { get; set; } = "";

    /// <summary>Gets or sets what they are doing there, in a few words.</summary>
    public string Activity { get; set; } = "";
}
