namespace Markwardt.TownSim;

/// <summary>A quarter of the year.</summary>
internal enum Season
{
    /// <summary>Spring.</summary>
    Spring,

    /// <summary>Summer.</summary>
    Summer,

    /// <summary>Fall.</summary>
    Fall,

    /// <summary>Winter.</summary>
    Winter,
}

/// <summary>What goes with a season.</summary>
internal static class SeasonExtensions
{
    extension(Season season)
    {
        /// <summary>Gets the name of the season's festival, held on its fourteenth day.</summary>
        public string Festival => season switch
        {
            Season.Spring => "Blossom Dance",
            Season.Summer => "Fishing Derby",
            Season.Fall => "Harvest Fair",
            _ => "Starlight Feast",
        };

        /// <summary>Gets the name of the season's second festival, held on its twenty-fourth day.</summary>
        public string Fair => season switch
        {
            Season.Spring => "Egg Hunt",
            Season.Summer => "Potluck",
            Season.Fall => "Spirit Night",
            _ => "Gift Exchange",
        };

        /// <summary>Gets the name of the season's small gathering, held on its gathering day.</summary>
        public string Gathering => season switch
        {
            Season.Spring => "Seed Swap",
            Season.Summer => "Tide Day",
            Season.Fall => "Cider Day",
            _ => "Hearth Night",
        };

        /// <summary>Gets the day of the season on which its small gathering is held.</summary>
        public int GatheringDay => season switch
        {
            Season.Spring => 9,
            Season.Summer => 3,
            Season.Fall => 10,
            _ => 8,
        };

        /// <summary>Gets the season's further small gatherings, each with the day of the season it is held on.</summary>
        public IReadOnlyList<(int Day, string Name)> MoreGatherings => season switch
        {
            Season.Spring => [(4, "Seedling Market"), (17, "Kite Day"), (6, "Blossom Walk"), (12, "Egg Rolling"), (21, "Bee Walk")],
            Season.Summer => [(10, "Ribbon Parade"), (27, "Melon Fair"), (6, "Sandcastle Day"), (16, "Catch Supper"), (22, "Star Watch")],
            Season.Fall => [(3, "Scarecrow Contest"), (20, "Mushroom Fair"), (6, "Harvest Boughs"), (16, "Apple Press Day"), (27, "Owl Night")],
            _ => [(3, "Lamp Market"), (18, "Snow Games"), (5, "Wreath Day"), (12, "Soup Night"), (22, "Starlit Skate")],
        };

        /// <summary>Gets the festival the calendar holds on a day of the season: the two of each season, Lantern Night on the nineteenth of summer, and the season's small gatherings.</summary>
        /// <param name="day">The day within the season, from 1.</param>
        /// <returns>The name, or null on an ordinary day.</returns>
        public string? FestivalOn(int day)
            => day switch { 14 => season.Festival, 24 => season.Fair, 19 when season == Season.Summer => "Lantern Night", _ when day == season.GatheringDay => season.Gathering, _ => season.MoreGatherings.Where(more => more.Day == day).Select(more => more.Name).FirstOrDefault() };
    }
}
