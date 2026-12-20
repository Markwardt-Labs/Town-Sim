namespace Markwardt.TownSim;

/// <summary>A stretch of the clock that villagers have their own words for and events their own times in.</summary>
internal enum HourWindow
{
    /// <summary>From first light to eight in the morning.</summary>
    Dawn,

    /// <summary>The middle of the day, from eleven to two.</summary>
    Midday,

    /// <summary>The slow hours from four to six.</summary>
    LateAfternoon,

    /// <summary>The red hours from six to eight in the evening.</summary>
    Dusk,

    /// <summary>From nine at night on.</summary>
    Night,
}

/// <summary>Where the stretches of the clock lie.</summary>
internal static class HourWindowExtensions
{
    extension(HourWindow window)
    {
        /// <summary>Gets the first minute of the day that belongs to the stretch.</summary>
        public int Begins
            => window switch { HourWindow.Dawn => 360, HourWindow.Midday => 660, HourWindow.LateAfternoon => 960, HourWindow.Dusk => 1080, _ => 1260 };

        /// <summary>Gets the minute the stretch is over.</summary>
        public int Ends
            => window switch { HourWindow.Dawn => 480, HourWindow.Midday => 840, HourWindow.LateAfternoon => 1080, HourWindow.Dusk => 1200, _ => 1560 };

        /// <summary>Tells whether a minute of the day falls in the stretch.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>True when it does.</returns>
        public bool Holds(float minutes)
            => minutes >= window.Begins && minutes < window.Ends;
    }

    extension(HourWindow)
    {
        /// <summary>Finds the stretch a minute of the day falls in.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>The stretch, or null for the hours between them.</returns>
        public static HourWindow? At(float minutes)
            => Enum.GetValues<HourWindow>().Cast<HourWindow?>().FirstOrDefault(window => window!.Value.Holds(minutes));
    }
}
