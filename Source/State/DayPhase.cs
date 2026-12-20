namespace Markwardt.TownSim;

/// <summary>The part of the day the settlement is in, which holds until the players choose to move on.</summary>
internal enum DayPhase
{
    /// <summary>The bright start of the day.</summary>
    Morning,

    /// <summary>The warm middle of the day.</summary>
    Afternoon,

    /// <summary>Dusk and after, until bed.</summary>
    Evening,
}

/// <summary>What the phases of the day look like to the rules that were written in minutes.</summary>
internal static class DayPhaseExtensions
{
    extension(DayPhase phase)
    {
        /// <summary>Gets the minute of the day that stands for the whole phase: 8 am, 2 pm and 8 pm.</summary>
        public int Minute
            => phase switch { DayPhase.Morning => 480, DayPhase.Afternoon => 840, _ => 1200 };

        /// <summary>Gets the first minute that belongs to the phase, as the villagers' plans count it.</summary>
        public int Begins
            => phase switch { DayPhase.Morning => 360, DayPhase.Afternoon => 720, _ => 1080 };

        /// <summary>Gets the name shown to players.</summary>
        public string Label
            => phase switch { DayPhase.Morning => "Morning", DayPhase.Afternoon => "Afternoon", _ => "Evening" };

        /// <summary>Gets the name of the picture that stands for it.</summary>
        public string Icon
            => phase switch { DayPhase.Morning => "ui_morning", DayPhase.Afternoon => "ui_afternoon", _ => "ui_evening" };

        /// <summary>Gets the phase after this one, or null at the end of the day.</summary>
        public DayPhase? Following
            => phase switch { DayPhase.Morning => DayPhase.Afternoon, DayPhase.Afternoon => DayPhase.Evening, _ => null };

        /// <summary>Gets the minute the phase is over: where the next begins, or the day's end.</summary>
        public int Ends
            => phase.Following?.Begins ?? 1560;

        /// <summary>Gets the minute a boost taken in this phase wears off, when it lasts the rest of the phase and the whole of the next one, or until the day ends.</summary>
        public int BoostEnds
            => phase == DayPhase.Morning ? DayPhase.Evening.Begins : 1560;
    }

    extension(DayPhase)
    {
        /// <summary>Finds the phase a minute of the day belongs to, which is how older saves told the time.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>The phase.</returns>
        public static DayPhase At(float minutes)
            => minutes < 720 ? DayPhase.Morning : minutes < 1080 ? DayPhase.Afternoon : DayPhase.Evening;
    }
}
