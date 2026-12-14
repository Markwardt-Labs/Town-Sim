namespace Markwardt.TownSim;

/// <summary>A note in the shared mailbox.</summary>
internal sealed class Letter
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets who wrote it.</summary>
    public string From { get; set; } = "";

    /// <summary>Gets or sets the words.</summary>
    public string Text { get; set; } = "";

    /// <summary>Gets or sets an enclosed item, or null.</summary>
    public string? Gift { get; set; }

    /// <summary>Gets or sets how many of the enclosed item there are.</summary>
    public int Count { get; set; } = 1;

    /// <summary>Gets or sets the day it came.</summary>
    public int Day { get; set; }

    /// <summary>Gets or sets a value indicating whether someone has read it.</summary>
    public bool Read { get; set; }

    /// <summary>Gets or sets the one player it is for, or null when whoever opens the mailbox may have it.</summary>
    public string? To { get; set; }
}
