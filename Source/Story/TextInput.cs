namespace Markwardt.TownSim;

/// <summary>The input carrying words.</summary>
internal sealed record TextInput
{
    /// <summary>Gets the text.</summary>
    public required string Text { get; init; }
}
