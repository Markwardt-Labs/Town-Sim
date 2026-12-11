namespace Markwardt.TownSim;

/// <summary>What one villager thinks of one player.</summary>
internal sealed class Relationship
{
    /// <summary>Gets or sets the friendship, 250 to a heart.</summary>
    public int Points { get; set; }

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

    /// <summary>Gets the whole hearts, from 0 to 10.</summary>
    [JsonIgnore]
    public int Hearts => Math.Clamp(Points / 250, 0, 10);

    /// <summary>Gets a value indicating whether they are close enough to give up a day to come along.</summary>
    [JsonIgnore]
    public bool Companionable => Hearts >= 5;
}
