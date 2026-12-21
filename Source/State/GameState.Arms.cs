namespace Markwardt.TownSim;

/// <summary>The patches of ground the great beasts have marked, which only they make.</summary>
internal sealed partial class GameState
{
    /// <summary>Gets or sets the warnings and hazards on the ground.</summary>
    public List<ZoneState> Zones { get; set; } = [];
}
