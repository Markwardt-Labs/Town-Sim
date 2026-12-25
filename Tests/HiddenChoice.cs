namespace Markwardt.TownSim;

/// <summary>Options of one axis that paint exactly alike, either on their own or under an option of another axis that hides what tells them apart.</summary>
internal sealed record HiddenChoice
{
    /// <summary>Gets the name of the axis whose options are alike.</summary>
    public required string Axis { get; init; }

    /// <summary>Gets the names of the options that are alike, two or more.</summary>
    public required IReadOnlyList<string> Alike { get; init; }

    /// <summary>Gets the name of the axis of the option that hides them, or null when they are alike on their own.</summary>
    public string? UnderAxis { get; init; }

    /// <summary>Gets the name of the option that hides them, or null when they are alike on their own.</summary>
    public string? Under { get; init; }

    /// <inheritdoc />
    public override string ToString()
        => Under is null ? $"{Axis}: {string.Join(" = ", Alike)}" : $"{UnderAxis} {Under} hides {Axis}: {string.Join(" = ", Alike)}";
}
