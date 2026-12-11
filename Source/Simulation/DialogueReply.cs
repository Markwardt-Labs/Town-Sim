namespace Markwardt.TownSim;

/// <summary>What a villager answers.</summary>
internal sealed record DialogueReply
{
    // A model may send null for anything it leaves out, which reads as empty rather than losing the whole answer.

    /// <summary>Gets the words spoken.</summary>
    public required string Line
    {
        get;
        init => field = value ?? "";
    }

    /// <summary>Gets up to three things the player might say back.</summary>
    public IReadOnlyList<string> Choices
    {
        get;
        init => field = value is null ? [] : [.. value.OfType<string>()];
    } = [];

    /// <summary>Gets the villager's mood after it, in a word or two.</summary>
    public string Mood
    {
        get;
        init => field = value ?? "";
    } = "";

    /// <summary>Gets how the friendship changed, from -10 to 15.</summary>
    public int Affinity { get; init; }

    /// <summary>Gets something worth remembering about the exchange, or empty.</summary>
    public string Memory
    {
        get;
        init => field = value ?? "";
    } = "";
}
