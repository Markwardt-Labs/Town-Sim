namespace Markwardt.TownSim;

/// <summary>The input of the letter tool.</summary>
internal sealed record LetterInput
{
    /// <summary>Gets the from.</summary>
    public required string From { get; init; }

    /// <summary>Gets the text.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the gift.</summary>
    public string? Gift { get; init; }
}
