namespace Markwardt.TownSim;

/// <summary>What one villager thinks of one player.</summary>
internal sealed class Relationship
{
    /// <summary>Gets or sets the regard everything done with them builds, 250 to a heart; it decides when they offer the personal task for the next level, which is the only way up.</summary>
    public int Points { get; set; }

    /// <summary>Gets or sets how well they know the player, from 0 (a stranger) to 5, which only a personal task raises.</summary>
    public int Level { get; set; }

    /// <summary>Gets or sets the personal task they have asked of the player, or null.</summary>
    public PersonalTask? Task { get; set; }

    /// <summary>Gets or sets the courtship.</summary>
    public RelationshipStatus Status { get; set; }

    /// <summary>Gets or sets a value indicating whether they have talked today.</summary>
    public bool TalkedToday { get; set; }

    /// <summary>Gets or sets a value indicating whether a gift was given today.</summary>
    public bool GiftedToday { get; set; }

    /// <summary>Gets or sets a value indicating whether a spell out together has counted today.</summary>
    public bool WalkedToday { get; set; }

    /// <summary>Gets or sets how often they have fed the player today, while out together.</summary>
    public int Servings { get; set; }

    /// <summary>Gets or sets the answers given today that moved the friendship.</summary>
    public int Chats { get; set; }

    /// <summary>Gets or sets the gifts given this week.</summary>
    public int GiftsThisWeek { get; set; }

    /// <summary>Gets or sets how many of the villager's presents for friends have been handed over.</summary>
    public int Rewarded { get; set; }

    /// <summary>Gets or sets how many of the villager's confidences have been heard.</summary>
    public int Heard { get; set; }

    /// <summary>Gets what the level counts for in everything that asks how close they are, from 0 to 10: two to a level.</summary>
    [JsonIgnore]
    public int Hearts => Math.Clamp(Level, 0, 5) * 2;

    /// <summary>Gets a value indicating whether they are close enough to give up a day to come along.</summary>
    [JsonIgnore]
    public bool Companionable => Hearts >= 5;
}
