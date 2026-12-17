namespace Markwardt.TownSim;

/// <summary>What this machine remembers between games.</summary>
internal sealed record Settings
{
    /// <summary>Gets the storyteller used when hosting.</summary>
    public AiSettings Ai
    {
        get;
        init => field = value ?? new();
    } = new();

    /// <summary>Gets the last address joined.</summary>
    public string Address
    {
        get;
        init => field = value ?? "127.0.0.1";
    } = "127.0.0.1";

    /// <summary>Gets whether friends can join games hosted here.</summary>
    public bool Open { get; init; } = true;

    /// <summary>Gets whether music plays.</summary>
    public bool Music { get; init; } = true;

    /// <summary>Gets whether sound effects play.</summary>
    public bool Sounds { get; init; } = true;

    /// <summary>Gets the parts of a character's look that randomizing leaves as they are, which with a locked body also keeps it to what suits that body.</summary>
    public AppearancePart Locks { get; init; }

    /// <summary>Gets the secret that marks the characters played from this machine as its own.</summary>
    public string Key
    {
        get;
        init => field = value ?? "";
    } = "";
}
