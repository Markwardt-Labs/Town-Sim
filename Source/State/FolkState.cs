namespace Markwardt.TownSim;

/// <summary>What the villagers are to one another and what they say about it: ties, gossip, quarrels and the day's occasions.</summary>
internal sealed class FolkState
{
    /// <summary>Gets how many ties the director may change in a day.</summary>
    public static int NudgesPerDay { get; } = 2;

    /// <summary>Gets how many rumors the director may start in a day.</summary>
    public static int SeedsPerDay { get; } = 2;

    /// <summary>Gets how many quarrels may be open at once.</summary>
    public static int OpenDisputes { get; } = 3;

    /// <summary>Gets or sets how the villagers stand with one another.</summary>
    public List<TieState> Ties { get; set; } = [];

    /// <summary>Gets or sets the gossip that has been started.</summary>
    public List<RumorState> Rumors { get; set; } = [];

    /// <summary>Gets or sets the quarrels that have been opened.</summary>
    public List<DisputeState> Disputes { get; set; } = [];

    /// <summary>Gets or sets today's and yesterday's occasions.</summary>
    public List<OccasionState> Occasions { get; set; } = [];

    /// <summary>Gets or sets what players carry between villagers.</summary>
    public List<CarryState> Carries { get; set; } = [];

    /// <summary>Gets or sets the rumors each player has heard, by player.</summary>
    public Dictionary<string, HashSet<string>> Heard { get; set; } = [];

    /// <summary>Gets or sets the last day each scene between villagers was played, by scene.</summary>
    public Dictionary<string, int> Played { get; set; } = [];

    /// <summary>Gets or sets what each player settled or took a side in, as "dispute:player", with what they did.</summary>
    public Dictionary<string, string> Sided { get; set; } = [];

    /// <summary>Gets or sets what each player has done for a pair, by "player:a:b", as a count.</summary>
    public Dictionary<string, int> Help { get; set; } = [];

    /// <summary>Gets or sets the day the director's allowances were last counted.</summary>
    public int AllowanceDay { get; set; }

    /// <summary>Gets or sets how many ties the director has changed today.</summary>
    public int Nudges { get; set; }

    /// <summary>Gets or sets how many rumors the director has started today.</summary>
    public int Seeds { get; set; }

    /// <summary>Gets or sets the scenes between villagers that wait for the villagers to be together, as "scene@phase".</summary>
    public List<string> Pending { get; set; } = [];

    /// <summary>Gets or sets the day each authored line of a villager was last spoken, by "villager|line", so that a line rests before it is spoken again. It is kept only by the host and only as long as the game runs.</summary>
    [JsonIgnore]
    public Dictionary<string, int> Said { get; set; } = [];

    /// <summary>Finds the tie between two villagers.</summary>
    /// <param name="one">One villager.</param>
    /// <param name="other">Another.</param>
    /// <returns>The tie, or null when they have none.</returns>
    public TieState? Tie(string one, string other)
        => Ties.FirstOrDefault(tie => tie.Joins(one, other));

    /// <summary>Finds the gossip of a topic.</summary>
    /// <param name="id">The topic.</param>
    /// <returns>The rumor, or null when it has not started.</returns>
    public RumorState? Rumor(string id)
        => Rumors.FirstOrDefault(rumor => rumor.Id == id);

    /// <summary>Finds the quarrel of a dispute.</summary>
    /// <param name="id">The dispute.</param>
    /// <returns>The quarrel, or null when it has not been opened.</returns>
    public DisputeState? Dispute(string id)
        => Disputes.FirstOrDefault(dispute => dispute.Id == id);
}
