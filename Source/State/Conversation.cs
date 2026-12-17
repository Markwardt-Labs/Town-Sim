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

    /// <summary>Gets or sets the hearts of the confidence being told and waiting for an answer, or 0.</summary>
    public int Scene { get; set; }

    /// <summary>Gets or sets the exchanges so far.</summary>
    public int Turns { get; set; }

    /// <summary>Gets or sets the number of the newest request, so a late answer to an older one is dropped.</summary>
    public int Ticket { get; set; }

    /// <summary>Gets or sets a value indicating whether this is a task's event, told line by line to everyone in it, with nothing else on offer.</summary>
    public bool Staged { get; set; }
}
