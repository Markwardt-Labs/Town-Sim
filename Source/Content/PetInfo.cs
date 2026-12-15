namespace Markwardt.TownSim;

/// <summary>A kind of pet the kennel keeper can give a home.</summary>
internal sealed record PetInfo
{
    /// <summary>Gets the kind, which also names its sprites.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the name it comes with.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what sort of creature it is called, when its kind does not read well.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the villager who builds one at the tinker's workshop, or none for one the kennel keeper rehomes.</summary>
    public string? Builder { get; init; }

    /// <summary>Gets what goes into building one, besides the price.</summary>
    public IReadOnlyDictionary<string, int>? Materials { get; init; }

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

/// <summary>Questions asked of a kind of pet.</summary>
internal static class PetInfoExtensions
{
    extension(PetInfo pet)
    {
        /// <summary>Gets what it is called in a sentence.</summary>
        public string Species => pet.Title ?? pet.Kind;
    }
}
