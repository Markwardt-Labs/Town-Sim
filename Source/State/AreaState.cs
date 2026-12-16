namespace Markwardt.TownSim;

/// <summary>A region of a map that is loaded, simulated and let go of as one. Which tiles belong to it is kept by the map.</summary>
internal sealed class AreaState
{
    /// <summary>Gets or sets the identifier, which no other area of the world shares.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the tile that the place was laid out from: the corner that the coordinates a place was authored in count from.</summary>
    public Cell Origin { get; set; }

    /// <summary>Gets or sets the identifiers of the areas of the same map that it touches.</summary>
    public List<string> Borders { get; set; } = [];
}
