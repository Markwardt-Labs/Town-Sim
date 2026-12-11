namespace Markwardt.TownSim;

/// <summary>A way a gem set into one kind of tool changes how it serves its owner.</summary>
internal sealed record EnchantInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the kind of tool it goes into, of which only one can be in place at a time.</summary>
    public required string Tool { get; init; }

    /// <summary>Gets the gem it takes.</summary>
    public required string Gem { get; init; }

    /// <summary>Gets how many gems it takes.</summary>
    public required int Count { get; init; }

    /// <summary>Gets what the setting costs.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets what it does, as the farmer is told it.</summary>
    public required string Description { get; init; }
}
