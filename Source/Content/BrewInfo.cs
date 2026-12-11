namespace Markwardt.TownSim;

/// <summary>One mix that a cauldron makes something of, which stays unknown until somebody brews it.</summary>
internal sealed record BrewInfo
{
    /// <summary>Gets the item that comes out.</summary>
    public required string Id { get; init; }

    /// <summary>Gets what drinking it does.</summary>
    public required BrewKind Effect { get; init; }

    /// <summary>Gets what goes in, one of each, in no particular order.</summary>
    public required IReadOnlyList<string> Ingredients { get; init; }

    /// <summary>Gets what drinking it does, as the farmer is told it.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the villager who gives away clues to it.</summary>
    public required string Teacher { get; init; }

    /// <summary>Gets the riddle written in the brew book while it is unknown.</summary>
    public required string Riddle { get; init; }

    /// <summary>Gets the hearts with the teacher at which they name one of the parts, which is the first.</summary>
    public required int Hearts { get; init; }
}
