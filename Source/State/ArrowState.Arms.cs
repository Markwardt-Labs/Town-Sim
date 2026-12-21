namespace Markwardt.TownSim;

/// <summary>What a bolt carries beyond harm.</summary>
internal sealed partial class ArrowState
{
    /// <summary>Gets or sets the kind of bolt it is, which names its picture.</summary>
    public string Kind { get; set; } = "arrow";

    /// <summary>Gets or sets the status it may leave.</summary>
    public string Status { get; set; } = "";

    /// <summary>Gets or sets the chance in percent that it leaves it.</summary>
    public int Chance { get; set; }

    /// <summary>Gets or sets how many foes it goes through before it stops.</summary>
    public int Pierce { get; set; }
}
