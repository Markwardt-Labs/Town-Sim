namespace Markwardt.TownSim;

internal sealed partial class ArenaState
{
    /// <summary>Gets or sets the id of the format the next or current bout follows; empty is the plain waves.</summary>
    public string Format { get; set; } = "";

    /// <summary>Gets or sets the foes of the champion wave that are bosses still to be felled in a boss rush.</summary>
    public int Rush { get; set; }
}
