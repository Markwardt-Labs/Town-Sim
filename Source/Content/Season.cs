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
    }
}
