namespace Markwardt.TownSim;

/// <summary>A place a villager spends part of a phase of the day.</summary>
internal sealed class ScheduleEntry
{
    /// <summary>Gets or sets the phase of the day it belongs to.</summary>
    public DayPhase Phase { get; set; }

    /// <summary>Gets or sets the named place.</summary>
    public string Place { get; set; } = "";

    /// <summary>Gets or sets what they are doing there, in a few words.</summary>
    public string Activity { get; set; } = "";

    /// <summary>Sets the phase from a minute of the day, which is how saves from before the days stood in phases told it.</summary>
    public int Minute
    {
        set => Phase = DayPhase.At(value);
    }
}
