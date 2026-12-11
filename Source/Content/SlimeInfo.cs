namespace Markwardt.TownSim;

/// <summary>A colour of slime that can be kept in the hutch.</summary>
internal sealed record SlimeInfo
{
    /// <summary>Gets the colour, which also names its sprite and its jar.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the item it gives.</summary>
    public required string Product { get; init; }

    /// <summary>Gets how many it gives at a time.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the fed days between gifts.</summary>
    public required int Days { get; init; }

    /// <summary>Gets the kind of wild monster that is this colour when jarred, or null when it only comes of breeding.</summary>
    public string? Wild { get; init; }

    /// <summary>Gets whether the wild one is only found in the mine (true) or only outside it (false); null for either.</summary>
    public bool? Underground { get; init; }

    /// <summary>Gets the two colours that can have a young one of this colour, or none.</summary>
    public IReadOnlyList<string> Parents { get; init; } = [];

    /// <summary>Gets the chance in a hundred, each night, that the two have one.</summary>
    public int Chance { get; init; }

    /// <summary>Gets what the journal says of it before one has been raised.</summary>
    public required string Hint { get; init; }
}
