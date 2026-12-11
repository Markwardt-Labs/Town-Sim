namespace Markwardt.TownSim;

/// <summary>What a villager answers.</summary>
internal sealed record DialogueReply
{
    /// <summary>Gets the words spoken.</summary>
    public required string Line { get; init; }

    /// <summary>Gets up to three things the player might say back.</summary>
    public IReadOnlyList<string> Choices { get; init; } = [];

    /// <summary>Gets the villager's mood after it, in a word or two.</summary>
    public string Mood { get; init; } = "";

    /// <summary>Gets how the friendship changed, from -10 to 15.</summary>
    public int Affinity { get; init; }

    /// <summary>Gets something worth remembering about the exchange, or empty.</summary>
    public string Memory { get; init; } = "";
}
