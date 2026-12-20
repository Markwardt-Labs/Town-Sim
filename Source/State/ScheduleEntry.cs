namespace Markwardt.TownSim;

/// <summary>A stretch of a villager's day: where they go, from when, and what they do there.</summary>
internal sealed class ScheduleEntry
{
    /// <summary>Gets or sets the minute of the day they set out for the place, which is also the minute the one before it ends.</summary>
    public int Start { get; set; }

    /// <summary>Gets or sets the minute the stretch is over.</summary>
    public int End { get; set; } = 1440;

    /// <summary>Gets or sets the activity of the catalog it was drawn from, or empty for one that was written by hand.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the named place.</summary>
    public string Place { get; set; } = "";

    /// <summary>Gets or sets what they are doing there, in a few words.</summary>
    public string Activity { get; set; } = "";

    /// <summary>Gets or sets the neighbors they spend it with, each of whom has the same stretch naming them and the others.</summary>
    public List<string> Companions { get; set; } = [];

    /// <summary>Gets or sets the part of the day it begins in; setting it makes the entry fill that whole part, and setting what is no part of the day leaves it before the day begins.</summary>
    [JsonIgnore]
    public DayPhase Phase
    {
        get => DayPhase.At(Start);
        set => (Start, End) = Enum.IsDefined(value) ? (value.Begins, Math.Min(value.Ends, 1440)) : (-1, -1);
    }
}
