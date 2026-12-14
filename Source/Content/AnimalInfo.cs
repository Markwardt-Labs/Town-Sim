namespace Markwardt.TownSim;

/// <summary>A kind of farm animal.</summary>
internal sealed record AnimalInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the building it lives in, "coop" or "barn".</summary>
    public required string Home { get; init; }

    /// <summary>Gets what it costs.</summary>
    public required int Price { get; init; }

    /// <summary>Gets the item it gives.</summary>
    public required string Product { get; init; }

    /// <summary>Gets the finer item a happy one sometimes gives, or null.</summary>
    public string? FineProduct { get; init; }

    /// <summary>Gets the fed days between products.</summary>
    public required int Days { get; init; }

    /// <summary>Gets a value indicating whether it finds what it gives out of doors, so only on a day it can graze.</summary>
    public bool Roots { get; init; }

    /// <summary>Gets the sound it makes.</summary>
    public required string Call { get; init; }

    /// <summary>Gets the foods it is fondest of being handed.</summary>
    public required IReadOnlyList<string> Treats { get; init; }
}
