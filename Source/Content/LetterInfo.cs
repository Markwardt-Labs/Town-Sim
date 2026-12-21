namespace Markwardt.TownSim;

/// <summary>A letter a villager sends on a certain day of a season, in the words of the season and of what the farmers have done.</summary>
internal sealed record LetterInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the villager who writes it.</summary>
    public required string From { get; init; }

    /// <summary>Gets the season it comes in.</summary>
    public required Season Season { get; init; }

    /// <summary>Gets the day of that season it comes on.</summary>
    public required int Day { get; init; }

    /// <summary>Gets what must hold for it to be sent, as the catalog words conditions.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the words, with the places a writer leaves for what the farmers have done.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the small thing enclosed, or null for none.</summary>
    public string? Gift { get; init; }
}
