namespace Markwardt.TownSim;

/// <summary>A task's event being told: the villager's lines, which everyone in it is shown together.</summary>
internal sealed class EventState
{
    /// <summary>Gets or sets the task.</summary>
    public string Task { get; set; } = "";

    /// <summary>Gets or sets the villager telling it.</summary>
    public string Villager { get; set; } = "";

    /// <summary>Gets or sets what they say, in order.</summary>
    public List<string> Lines { get; set; } = [];

    /// <summary>Gets or sets the line now being said.</summary>
    public int Step { get; set; }
}
