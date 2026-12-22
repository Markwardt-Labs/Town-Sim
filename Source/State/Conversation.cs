namespace Markwardt.TownSim;

/// <summary>The talk a player is having with a villager.</summary>
internal sealed class Conversation
{
    /// <summary>Gets or sets the villager.</summary>
    public string Villager { get; set; } = "";

    /// <summary>Gets or sets what the villager last said.</summary>
    public string Line { get; set; } = "";

    /// <summary>Gets or sets the answers offered.</summary>
    public List<string> Choices { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether the villager is still thinking.</summary>
    public bool Thinking { get; set; }

    /// <summary>Gets or sets the exchanges so far.</summary>
    public int Turns { get; set; }

    /// <summary>Gets or sets the number of the newest request, so a late answer to an older one is dropped.</summary>
    public int Ticket { get; set; }

    /// <summary>Gets or sets the villager who said the line, when it is not the one talked to, or nothing.</summary>
    public string Speaker { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether this is a scene being played out, where the lines come one at a time and the answers, if any, are gestures.</summary>
    public bool Staged { get; set; }

    /// <summary>Gets or sets the other villagers who have come to stand in the scene, whom every machine draws with their work put down.</summary>
    public List<string> Cast { get; set; } = [];

    /// <summary>Gets or sets the encounter in the open country being played, or nothing; its choices are answered by the host rather than a villager.</summary>
    public string Encounter { get; set; } = "";

    /// <summary>Gets or sets where the encounter stands, as its map, column and row, so that it can be put away once it is through.</summary>
    public string Spot { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether the encounter has been decided and only its last line is left to read.</summary>
    public bool Closing { get; set; }
}
