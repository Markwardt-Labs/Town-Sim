namespace Markwardt.TownSim;

/// <summary>What is known of wild things from their item names.</summary>
internal static class WildExtensions
{
    extension(string item)
    {
        /// <summary>Tells whether the item grows wild in a season, where it grows at all; only those that go missing for part of the year are named.</summary>
        /// <param name="season">The season.</param>
        /// <returns>True when it does.</returns>
        public bool IsInSeason(Season season)
            => item switch
            {
                "lotus" => season == Season.Summer,
                "coconut" or "edelweiss" or "cattail" => season != Season.Winter,
                "cloudberry" => season is Season.Summer or Season.Fall,
                _ => true,
            };
    }
}
