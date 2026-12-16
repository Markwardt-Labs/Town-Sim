namespace Markwardt.TownSim;

/// <summary>Something that stands somewhere on a map.</summary>
internal interface IPlaced
{
    /// <summary>Gets the identifier of the map it is on.</summary>
    string Map { get; }

    /// <summary>Gets the column position.</summary>
    float X { get; }

    /// <summary>Gets the row position.</summary>
    float Y { get; }
}
