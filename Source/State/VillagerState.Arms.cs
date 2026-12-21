namespace Markwardt.TownSim;

internal sealed partial class VillagerState
{
    /// <summary>Gets or sets what a companion has been told to do: 0 follows and fights, 1 attacks at a distance, 2 holds fire and 3 stays where they stand.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets how many times today a companion has helped a fallen farmer up.</summary>
    public int Helped { get; set; }
}
