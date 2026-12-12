namespace Markwardt.TownSim;

/// <summary>Something the host tells players.</summary>
internal sealed record SimEvent
{
    /// <summary>Gets what happened.</summary>
    public required SimEventKind Kind { get; init; }

    /// <summary>Gets the only player it concerns, or null for everyone.</summary>
    public string? Player { get; init; }

    /// <summary>Gets words or a name.</summary>
    public string Text { get; init; } = "";

    /// <summary>Gets the map it happened on, or empty.</summary>
    public string Map { get; init; } = "";

    /// <summary>Gets the column.</summary>
    public float X { get; init; }

    /// <summary>Gets the row.</summary>
    public float Y { get; init; }

    /// <summary>Gets a number that goes with it.</summary>
    public int Value { get; init; }

    /// <summary>Gets a value indicating whether a sunken chest came up with a bite.</summary>
    public bool Chest { get; init; }
}
