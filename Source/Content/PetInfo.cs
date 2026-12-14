namespace Markwardt.TownSim;

/// <summary>A kind of pet the kennel keeper can give a home.</summary>
internal sealed record PetInfo
{
    /// <summary>Gets the kind, which also names its sprites.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the name it comes with.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it costs to take in.</summary>
    public required int Price { get; init; }

    /// <summary>Gets what it does once fond, as the kennel tells it.</summary>
    public required string Knack { get; init; }

    /// <summary>Gets how far across from its owner it walks, in tiles.</summary>
    public required float HeelX { get; init; }

    /// <summary>Gets how far below its owner it walks, in tiles.</summary>
    public float HeelY { get; init; }

    /// <summary>Gets how far across from the front door it waits, in tiles.</summary>
    public required float PorchX { get; init; }

    /// <summary>Gets how far below the front door it waits, in tiles.</summary>
    public float PorchY { get; init; } = 1.6f;

    /// <summary>Gets where it spends the morning, the afternoon and the evening when it stays home, as a named place on the settlement or "home" for the porch.</summary>
    public IReadOnlyList<string> Haunts { get; init; } = ["home", "home", "home"];

    /// <summary>Gets what it may leave on the doorstep.</summary>
    public required IReadOnlyList<string> Presents { get; init; }

    /// <summary>Gets the foods it is fondest of being handed.</summary>
    public required IReadOnlyList<string> Treats { get; init; }
}
