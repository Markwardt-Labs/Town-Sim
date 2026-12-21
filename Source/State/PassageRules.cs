namespace Markwardt.TownSim;

/// <summary>What the seasons and the weather make of the ways across the land, which the host and every page work out alike.</summary>
internal static class PassageRules
{
    extension(WorldFacts world)
    {
        /// <summary>Gets the ground a water crossing has today: ice in winter, a dry bed in the later part of summer, and in spring the flood over what is a ford the rest of the year.</summary>
        /// <param name="crossing">"river" or "marsh".</param>
        /// <returns>The ground its tiles are given.</returns>
        public Ground CrossingToday(string crossing)
            => crossing == "marsh"
                ? world.Season == Season.Spring ? Ground.Water : Ground.Mud
                : world.Season == Season.Winter ? Ground.Ice : world.Season == Season.Summer && world.DayOfSeason >= 15 ? Ground.Mud : Ground.Water;

        /// <summary>Tells whether a way across is in its seasonal state today.</summary>
        /// <param name="info">The way.</param>
        /// <returns>True when the season has changed it and, for the pass, the snow has fallen on it.</returns>
        public bool IsSo(PassageInfo info)
            => world.Season == info.Season && world.DayOfSeason >= info.From && (info.Id != "pass_drift" || world.DriftDay > 0);
    }
}
