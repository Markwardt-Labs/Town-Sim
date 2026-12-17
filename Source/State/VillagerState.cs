namespace Markwardt.TownSim;

/// <summary>A villager's life in this save.</summary>
internal sealed class VillagerState : IPlaced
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

    /// <summary>Gets or sets how much of what the villager asks for before their home is raised has been brought.</summary>
    public int RequestGiven { get; set; }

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

    /// <summary>Gets or sets the minute that stands for the phase of the day they set out with that farmer in.</summary>
    public int FollowingSince { get; set; }

    /// <summary>Gets or sets how long until they next look for a way to help.</summary>
    [JsonIgnore]
    public float Chore { get; set; }

    /// <summary>Gets or sets the way they face.</summary>
    public Direction Facing { get; set; }

    /// <summary>Gets or sets a value indicating whether they walked in the last step.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets today's plan: one or two places for each phase of the day, in the order of the day.</summary>
    public List<ScheduleEntry> Schedule { get; set; } = [];

    /// <summary>Gets or sets how many times they have drifted on to their other place this phase, which picks the place they are at.</summary>
    public int Turn { get; set; }

    /// <summary>Gets or sets the phase they last set out for, or null when they have not yet today.</summary>
    [JsonIgnore]
    public DayPhase? Settled { get; set; }

    /// <summary>Gets or sets the seconds they have stayed at their current place.</summary>
    [JsonIgnore]
    public float Stay { get; set; }

    /// <summary>Gets or sets the seconds they have been on their way to the current place.</summary>
    [JsonIgnore]
    public float Journey { get; set; }

    /// <summary>Gets or sets the seconds until they look again for a way through to a place they could not reach.</summary>
    [JsonIgnore]
    public float Retry { get; set; }

    /// <summary>Gets or sets what they are saying aloud.</summary>
    public string Bubble { get; set; } = "";

    /// <summary>Gets or sets the seconds the bubble stays.</summary>
    public float BubbleSeconds { get; set; }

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
}

/// <summary>What a villager's plan says about a phase of the day.</summary>
internal static class VillagerStateExtensions
{
    extension(VillagerState villager)
    {
        /// <summary>Gets the places planned for a phase, which with no plan of its own is the last place planned before it.</summary>
        /// <param name="phase">The phase.</param>
        /// <returns>One or two entries, or none when nothing is planned at all.</returns>
        public IReadOnlyList<ScheduleEntry> Stops(DayPhase phase)
        {
            for (int index = (int)phase; index >= 0; index--)
            {
                List<ScheduleEntry> planned = [.. villager.Schedule.Where(entry => entry.Phase == (DayPhase)index)];

                if (planned.Count > 0)
                {
                    return index == (int)phase ? planned : [planned[^1]];
                }
            }

            return villager.Schedule.Count > 0 ? [villager.Schedule[0]] : [];
        }

        /// <summary>Finds where they are meant to be in a phase, given how often they have drifted on.</summary>
        /// <param name="phase">The phase.</param>
        /// <returns>The entry, or null with no plan.</returns>
        public ScheduleEntry? Stop(DayPhase phase)
        {
            // The view asks every frame for every villager, so the entry is found without listing the stops.
            for (int index = (int)phase; index >= 0; index--)
            {
                int count = 0;
                ScheduleEntry? last = null;

                foreach (ScheduleEntry entry in villager.Schedule)
                {
                    if (entry.Phase == (DayPhase)index)
                    {
                        count++;
                        last = entry;
                    }
                }

                if (count == 0)
                {
                    continue;
                }

                if (index != (int)phase)
                {
                    return last;
                }

                int wanted = villager.Turn % count;

                foreach (ScheduleEntry entry in villager.Schedule)
                {
                    if (entry.Phase == phase && wanted-- == 0)
                    {
                        return entry;
                    }
                }
            }

            return villager.Schedule.Count > 0 ? villager.Schedule[0] : null;
        }

        /// <summary>Gets how long they stay at a place before drifting on to the next, from 40 to 90 seconds; it depends on who they are, the phase and how often they have moved, so every machine agrees on it.</summary>
        /// <param name="phase">The phase.</param>
        /// <returns>The seconds.</returns>
        public int Dwell(DayPhase phase)
        {
            uint hash = 2166136261;

            foreach (char letter in villager.Id)
            {
                hash = unchecked((hash ^ letter) * 16777619);
            }

            hash = unchecked((hash ^ (uint)((int)phase + 1)) * 16777619);
            hash = unchecked((hash ^ (uint)villager.Turn) * 16777619);
            return 40 + (int)(hash % 51);
        }
    }
}
