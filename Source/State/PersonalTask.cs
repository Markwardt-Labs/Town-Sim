namespace Markwardt.TownSim;

/// <summary>What a villager has asked one player to bring them to know them better.</summary>
internal sealed class PersonalTask
{
    /// <summary>Gets or sets the item wanted.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets how many of it.</summary>
    public int Count { get; set; }
}
