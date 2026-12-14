namespace Markwardt.TownSim;

/// <summary>One picture that can be painted: a view in a mood.</summary>
internal sealed record PaintingInfo
{
    /// <summary>Gets the identifier, which is that of the item.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the view it shows.</summary>
    public required ViewInfo View { get; init; }

    /// <summary>Gets what was caught of the view.</summary>
    public required PaintingMood Mood { get; init; }

    /// <summary>Gets the display name.</summary>
    public string Name => $"{(Mood == PaintingMood.Rain ? "Rainy" : Mood.ToString())} {View.Short} Painting";
}
