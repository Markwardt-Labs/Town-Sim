namespace Markwardt.TownSim;

/// <summary>A weather balloon adrift, waiting for somebody to fly into it.</summary>
internal sealed class BalloonState : IPlaced
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the map it is over.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the column of the ground under it.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the row of the ground under it.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the colour, which tells what hangs from it.</summary>
    public string Colour { get; set; } = "red";
}
