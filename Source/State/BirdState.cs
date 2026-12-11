namespace Markwardt.TownSim;

/// <summary>A bird perched at a feeder for a while.</summary>
internal sealed class BirdState
{
    /// <summary>Gets or sets the number that tells it from the others.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the kind of bird.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the column of the feeder it is on.</summary>
    public int X { get; set; }

    /// <summary>Gets or sets the row of the feeder it is on.</summary>
    public int Y { get; set; }

    /// <summary>Gets or sets the part of the day it came in, which it stays through.</summary>
    public DayPhase Phase { get; set; }

    /// <summary>Gets or sets a value indicating whether somebody has watched it, which they can only do once.</summary>
    public bool Watched { get; set; }
}
