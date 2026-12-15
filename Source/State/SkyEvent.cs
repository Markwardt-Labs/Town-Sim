namespace Markwardt.TownSim;

/// <summary>Something that happens overhead in one part of a day.</summary>
internal enum SkyEvent
{
    /// <summary>An ordinary sky.</summary>
    None,

    /// <summary>An evening of falling stars, whose shards can be gathered.</summary>
    MeteorShower,

    /// <summary>Northern lights on a winter evening.</summary>
    Aurora,

    /// <summary>A rainbow over the afternoon of a clear day after rain.</summary>
    Rainbow,

    /// <summary>Mist over the morning.</summary>
    Fog,

    /// <summary>A pod of sky whales drifting over on a clear afternoon.</summary>
    Whales,
}

/// <summary>When each sky event can happen and which part of the day it shows in: mist in the morning, a rainbow or sky whales in the afternoon, and stars and lights in the evening.</summary>
internal static class SkyEventExtensions
{
    extension(SkyEvent sky)
    {
        /// <summary>Gets a value indicating whether it waits for the evening.</summary>
        public bool IsNightly => sky is SkyEvent.MeteorShower or SkyEvent.Aurora;

        /// <summary>Gets what the astronomer says of it.</summary>
        public string Omen => sky switch
        {
            SkyEvent.MeteorShower => "stars will fall as the evening begins",
            SkyEvent.Aurora => "the northern lights will come out in the evening",
            SkyEvent.Rainbow => "a rainbow will stand over the afternoon, with easy fish and generous woods",
            SkyEvent.Fog => "mist will lie over the morning, and fish bite quickly in it",
            SkyEvent.Whales => "sky whales will drift over in the afternoon, and they answer whoever dances below",
            _ => "a quiet sky, with nothing to mark",
        };

        /// <summary>Gets its name in the corner of the screen.</summary>
        public string Label => sky switch
        {
            SkyEvent.MeteorShower => "Falling stars",
            SkyEvent.Aurora => "Aurora",
            SkyEvent.Rainbow => "Rainbow",
            SkyEvent.Fog => "Morning mist",
            SkyEvent.Whales => "Sky whales",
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
                SkyEvent.Whales => weather == Weather.Sunny && season != Season.Winter,
                _ => true,
            };
    }

    extension(GameState state)
    {
        /// <summary>Gets what can be seen overhead in this part of the day.</summary>
        public SkyEvent Overhead => state.World.Sky switch
        {
            SkyEvent.MeteorShower or SkyEvent.Aurora when state.Phase == DayPhase.Evening => state.World.Sky,
            SkyEvent.Rainbow when state.Phase == DayPhase.Afternoon => SkyEvent.Rainbow,
            SkyEvent.Fog when state.Phase == DayPhase.Morning => SkyEvent.Fog,
            SkyEvent.Whales when state.Phase == DayPhase.Afternoon => SkyEvent.Whales,
            _ => SkyEvent.None,
        };
    }
}
