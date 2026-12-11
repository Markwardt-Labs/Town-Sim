namespace Markwardt.TownSim;

/// <summary>Something that happens overhead for a day or a night.</summary>
internal enum SkyEvent
{
    /// <summary>An ordinary sky.</summary>
    None,

    /// <summary>A night of falling stars, whose shards can be gathered.</summary>
    MeteorShower,

    /// <summary>Northern lights on a winter night.</summary>
    Aurora,

    /// <summary>A rainbow on a clear day after rain.</summary>
    Rainbow,

    /// <summary>Mist over the morning.</summary>
    Fog,
}

/// <summary>When each sky event can happen and when it shows.</summary>
internal static class SkyEventExtensions
{
    extension(SkyEvent sky)
    {
        /// <summary>Gets a value indicating whether it waits for evening.</summary>
        public bool IsNightly => sky is SkyEvent.MeteorShower or SkyEvent.Aurora;

        /// <summary>Gets what the astronomer says of it.</summary>
        public string Omen => sky switch
        {
            SkyEvent.MeteorShower => "stars will fall after eight in the evening",
            SkyEvent.Aurora => "the northern lights will come out after eight in the evening",
            SkyEvent.Rainbow => "a rainbow will stand until six, with easy fish and generous woods",
            SkyEvent.Fog => "mist will lie until eleven, and fish bite quickly in it",
            _ => "a quiet sky, with nothing to mark",
        };

        /// <summary>Gets its name on the clock.</summary>
        public string Label => sky switch
        {
            SkyEvent.MeteorShower => "Falling stars",
            SkyEvent.Aurora => "Aurora",
            SkyEvent.Rainbow => "Rainbow",
            SkyEvent.Fog => "Morning mist",
            _ => "",
        };

        /// <summary>Tells whether a day's weather leaves room for it.</summary>
        /// <param name="season">The season of the day.</param>
        /// <param name="before">The weather of the day before.</param>
        /// <param name="weather">The weather of the day.</param>
        /// <returns>Whether it can happen.</returns>
        public bool Suits(Season season, Weather before, Weather weather)
            => sky switch
            {
                SkyEvent.MeteorShower => weather == Weather.Sunny,
                SkyEvent.Aurora => weather == Weather.Sunny && season == Season.Winter,
                SkyEvent.Rainbow => weather == Weather.Sunny && season != Season.Winter && before is Weather.Rain or Weather.Storm,
                SkyEvent.Fog => weather == Weather.Sunny && season is Season.Spring or Season.Fall,
                _ => true,
            };
    }

    extension(GameState state)
    {
        /// <summary>Gets what can be seen overhead at this hour.</summary>
        public SkyEvent Overhead => state.World.Sky switch
        {
            SkyEvent.MeteorShower or SkyEvent.Aurora when state.Minutes >= 1200 => state.World.Sky,
            SkyEvent.Rainbow when state.Minutes < 1080 => SkyEvent.Rainbow,
            SkyEvent.Fog when state.Minutes < 660 => SkyEvent.Fog,
            _ => SkyEvent.None,
        };
    }
}
