namespace Markwardt.TownSim;

/// <summary>A villager's life in this save.</summary>
internal sealed partial class VillagerState : IPlaced
{
    /// <summary>Gets how many days without a meal make a villager too unhappy to help.</summary>
    public static int UnhappyAfter { get; } = 3;

    /// <summary>Gets or sets the identifier.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether they live in the settlement.</summary>
    public bool Arrived { get; set; }

    /// <summary>Gets or sets the day they moved in.</summary>
    public int ArrivalDay { get; set; }

    /// <summary>Gets or sets how grand their home is, from 0 (tent) to 3.</summary>
    public int HomeTier { get; set; }

    /// <summary>Gets or sets the last day they were given what they need to eat, or zero.</summary>
    public int FedDay { get; set; }

    /// <summary>Gets or sets how many days in a row they have gone without.</summary>
    public int Neglect { get; set; }

    /// <summary>Gets a value indicating whether they have gone without so long that what they offer is withheld.</summary>
    [JsonIgnore]
    public bool Unhappy => Neglect >= UnhappyAfter;

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the farmer they are out with for the day, if anyone.</summary>
    public string? Following { get; set; }

    /// <summary>Gets or sets the minute the phase of the day they set out with that farmer in ends, from which the spell together has seen the day move on.</summary>
    public int FollowingSince { get; set; }

    /// <summary>Gets or sets a value indicating whether what they keep a shop or a service with is shut for now, because they are away from their post or it is not their hours.</summary>
    public bool Closed { get; set; }

    /// <summary>Gets or sets a value indicating whether they are away from their post but out and about, selling only what they carry with them.</summary>
    public bool Road { get; set; }

    /// <summary>Gets or sets how long until they next look for a way to help.</summary>
    [JsonIgnore]
    public float Chore { get; set; }

    /// <summary>Gets or sets the way they face.</summary>
    public Direction Facing { get; set; }

    /// <summary>Gets or sets a value indicating whether they walked in the last step.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets today's plan: where they spend each stretch of the day, in the order of the day.</summary>
    public List<ScheduleEntry> Schedule { get; set; } = [];

    /// <summary>Gets or sets the stretch of the plan they last set out for, or null when they have not yet.</summary>
    [JsonIgnore]
    public ScheduleEntry? Aimed { get; set; }

    /// <summary>Gets or sets the tile they were sent to for it.</summary>
    [JsonIgnore]
    public Cell Spot { get; set; }

    /// <summary>Gets or sets the seconds until they next say something to those they spend the stretch with.</summary>
    [JsonIgnore]
    public float Chat { get; set; }

    /// <summary>Gets or sets the seconds until they look again for a way through to a place they could not reach.</summary>
    [JsonIgnore]
    public float Retry { get; set; }

    /// <summary>Gets or sets what they are saying aloud.</summary>
    public string Bubble { get; set; } = "";

    /// <summary>Gets or sets the seconds the bubble stays.</summary>
    public float BubbleSeconds { get; set; }

    /// <summary>Gets or sets what they will answer a neighbor with once the seconds are up, or empty for nothing.</summary>
    [JsonIgnore]
    public string Retort { get; set; } = "";

    /// <summary>Gets or sets the seconds until the retort is said.</summary>
    [JsonIgnore]
    public float RetortSeconds { get; set; }

    /// <summary>Gets or sets the flower wreath last set on them.</summary>
    public string? Wreath { get; set; }

    /// <summary>Gets or sets the day it was set on them, the only day they wear it.</summary>
    public int Crowned { get; set; }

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


    /// <summary>Says something aloud, which stays up for as long as it takes to read.</summary>
    /// <param name="words">What is said.</param>
    public void Say(string words)
    {
        Bubble = words;
        BubbleSeconds = ReadingSeconds(words);
    }

    /// <summary>Gets how long a line takes to read: a couple of seconds at the least, and more the longer it is.</summary>
    /// <param name="words">The line.</param>
    /// <returns>The seconds.</returns>
    public float ReadingSeconds(string words)
        => MathF.Min(12, 2.5f + (words.Length * 0.05f));
}

/// <summary>What a villager's plan says about the time of day.</summary>
internal static class VillagerStateExtensions
{
    extension(VillagerState villager)
    {
        /// <summary>Tells whether they have turned in: the last stretch of their day is at home, their own or their farmer's, and they have had half an hour of it to wind down.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>True from then until the day ends.</returns>
        public bool Abed(float minutes)
            => villager.Doing(minutes) is { Place: "home" or "player_home", End: 1440 } night && minutes >= night.Start + 30;

        /// <summary>Tells whether they are asleep in the home they live in, their own or their farmer's.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>True when they have turned in and are indoors.</returns>
        public bool Asleep(float minutes)
            // Their own house is matched in two halves rather than joined up, as this is asked of everyone every frame.
            => villager.Abed(minutes) && (villager.Doing(minutes)!.Place == "home"
                ? villager.Map.Length == villager.Id.Length + 6 && villager.Map.StartsWith("house_", StringComparison.Ordinal) && villager.Map.EndsWith(villager.Id, StringComparison.Ordinal)
                : villager.Map == "home");

        /// <summary>Finds what they are meant to be doing at a minute: the stretch that began last, which with a plan that stops short is the last one.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>The entry, or null with no plan.</returns>
        public ScheduleEntry? Doing(float minutes)
        {
            // The view asks every frame for every villager, so the entry is found without listing anything.
            ScheduleEntry? found = null;

            foreach (ScheduleEntry entry in villager.Schedule)
            {
                if (entry.Start <= minutes && (found is null || entry.Start >= found.Start))
                {
                    found = entry;
                }
            }

            return found ?? (villager.Schedule.Count > 0 ? villager.Schedule[0] : null);
        }
    }
}
