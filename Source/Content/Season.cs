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

        /// <summary>Gets the festival the calendar holds on a day of the season: the two of each season, and Lantern Night on the nineteenth of summer.</summary>
        /// <param name="day">The day within the season, from 1.</param>
        /// <returns>The name, or null on an ordinary day.</returns>
        public string? FestivalOn(int day)
            => day switch { 14 => season.Festival, 24 => season.Fair, 19 when season == Season.Summer => "Lantern Night", _ => null };
    }
}
