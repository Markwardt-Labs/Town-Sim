namespace Markwardt.TownSim;

/// <summary>How much of the moon shows, one phase to each day of an eight day cycle.</summary>
internal enum MoonPhase
{
    /// <summary>No moon at all, and the darkest night.</summary>
    New,

    /// <summary>A thin sliver on the right.</summary>
    WaxingCrescent,

    /// <summary>The right half.</summary>
    FirstQuarter,

    /// <summary>More than half, on the right.</summary>
    WaxingGibbous,

    /// <summary>The whole disc, and the brightest night.</summary>
    Full,

    /// <summary>More than half, on the left.</summary>
    WaningGibbous,

    /// <summary>The left half.</summary>
    LastQuarter,

    /// <summary>A thin sliver on the left.</summary>
    WaningCrescent,
}

/// <summary>What the phases of the moon look like to the rules and the screen.</summary>
internal static class MoonPhaseExtensions
{
    extension(MoonPhase moon)
    {
        /// <summary>Gets the words for the phase, as in "the moon is full".</summary>
        public string Label
            => moon switch
            {
                MoonPhase.New => "new",
                MoonPhase.WaxingCrescent => "a waxing crescent",
                MoonPhase.FirstQuarter => "at its first quarter",
                MoonPhase.WaxingGibbous => "a waxing gibbous",
                MoonPhase.Full => "full",
                MoonPhase.WaningGibbous => "a waning gibbous",
                MoonPhase.LastQuarter => "at its last quarter",
                _ => "a waning crescent",
            };

        /// <summary>Gets the name of the picture that shows it.</summary>
        public string Icon
            => "ui_moon_" + (int)moon;

        /// <summary>Gets how much brighter or darker the evening is under it: below 0 for the dark of the new moon, up to 0.4 for the full.</summary>
        public float Glow
            => moon switch
            {
                MoonPhase.New => -0.15f,
                MoonPhase.WaxingCrescent or MoonPhase.WaningCrescent => 0.1f,
                MoonPhase.FirstQuarter or MoonPhase.LastQuarter => 0.2f,
                MoonPhase.WaxingGibbous or MoonPhase.WaningGibbous => 0.3f,
                _ => 0.4f,
            };

        /// <summary>Gets what the calendar says of a day with this moon, or null for a day with nothing to mark.</summary>
        public string? Occasion
            => moon switch { MoonPhase.Full => "a full moon", MoonPhase.New => "a new moon, the darkest night", _ => null };
    }
}
