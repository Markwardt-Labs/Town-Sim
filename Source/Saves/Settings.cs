namespace Markwardt.TownSim;

/// <summary>What this machine remembers between games.</summary>
internal sealed record Settings
{
    /// <summary>Gets the player's name.</summary>
    public string Name { get; init; } = "Farmer";

    /// <summary>Gets the storyteller used when hosting.</summary>
    public AiSettings Ai { get; init; } = new();

    /// <summary>Gets the last address joined.</summary>
    public string Address { get; init; } = "127.0.0.1";

    /// <summary>Gets whether friends can join games hosted here.</summary>
    public bool Open { get; init; } = true;

    /// <summary>Gets whether music plays.</summary>
    public bool Music { get; init; } = true;

    /// <summary>Gets whether sound effects play.</summary>
    public bool Sounds { get; init; } = true;

    /// <summary>Gets how this player's characters look when a game does not know them yet, or null before the creator was ever used.</summary>
    public Appearance? Look { get; init; }

    /// <summary>Gets the secret that marks the characters played from this machine as its own.</summary>
    public string Key { get; init; } = "";
}
