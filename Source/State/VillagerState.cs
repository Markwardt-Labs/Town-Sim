namespace Markwardt.TownSim;

/// <summary>A villager's life in this save.</summary>
internal sealed class VillagerState
{
    /// <summary>Gets or sets the identifier.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether they live in the settlement.</summary>
    public bool Arrived { get; set; }

    /// <summary>Gets or sets the day they moved in.</summary>
    public int ArrivalDay { get; set; }

    /// <summary>Gets or sets the day they first could have moved in, or zero.</summary>
    public int EligibleDay { get; set; }

    /// <summary>Gets or sets how grand their home is, from 0 (tent) to 3.</summary>
    public int HomeTier { get; set; }

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the farmer they are out with for the day, if anyone.</summary>
    public string? Following { get; set; }

    /// <summary>Gets or sets the time of day they set out with that farmer.</summary>
    public int FollowingSince { get; set; }

    /// <summary>Gets or sets how long until they next look for a way to help.</summary>
    [JsonIgnore]
    public float Chore { get; set; }

    /// <summary>Gets or sets the way they face.</summary>
    public Direction Facing { get; set; }

    /// <summary>Gets or sets a value indicating whether they walked in the last step.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets today's plan.</summary>
    public List<ScheduleEntry> Schedule { get; set; } = [];

    /// <summary>Gets or sets what they are saying aloud.</summary>
    public string Bubble { get; set; } = "";

    /// <summary>Gets or sets the seconds the bubble stays.</summary>
    public float BubbleSeconds { get; set; }

    /// <summary>Gets or sets their mood today, in a word or two.</summary>
    public string Mood { get; set; } = "content";

    /// <summary>Gets or sets what they remember, newest last.</summary>
    public List<string> Memories { get; set; } = [];

    /// <summary>Gets or sets the tiles still to walk.</summary>
    [JsonIgnore]
    public List<Cell> Path { get; set; } = [];

    /// <summary>Gets or sets the tile being walked to.</summary>
    [JsonIgnore]
    public Cell Goal { get; set; }

    /// <summary>Gets or sets the player they are courting or married to, or null.</summary>
    public string? Partner { get; set; }

    /// <summary>Gets or sets the AI session that voices them.</summary>
    public string? SessionId { get; set; }

    /// <summary>Keeps something that happened, letting the oldest fade past fourteen.</summary>
    /// <param name="memory">What happened.</param>
    public void Remember(string memory)
    {
        Memories.Add(memory);

        if (Memories.Count > 14)
        {
            Memories.RemoveRange(0, Memories.Count - 14);
        }
    }
}
