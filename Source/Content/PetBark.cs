namespace Markwardt.TownSim;

/// <summary>What a pet does when it is petted, which fits its kind and how it is feeling about the farmer and the day.</summary>
internal sealed record PetBark
{
    /// <summary>Gets the kind of pet.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets how fond of the farmer it must be, as its affection.</summary>
    public int Affection { get; init; }

    /// <summary>Gets what else must hold, as the story conditions word it.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the words, with "{name}" for the pet's own name.</summary>
    public required string Text { get; init; }
}
