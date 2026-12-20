namespace Markwardt.TownSim;

/// <summary>The part of the day the settlement is in, which follows the clock or the players moving on.</summary>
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
        /// <summary>Gets a minute inside the phase that stands for the whole of it: 8 am, 2 pm and 8 pm, where the clock is put when the phase is set from outside it.</summary>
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
        /// <summary>Finds the phase a minute of the day belongs to.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>The phase.</returns>
        public static DayPhase At(float minutes)
            => minutes < 720 ? DayPhase.Morning : minutes < 1080 ? DayPhase.Afternoon : DayPhase.Evening;

        /// <summary>Writes a minute of the day as a time on a twelve hour clock, such as "7:45 am".</summary>
        /// <param name="minutes">The minute of the day; one past midnight reads as the small hours.</param>
        /// <returns>The time.</returns>
        public static string Format(float minutes)
        {
            int whole = (int)MathF.Floor(minutes) % 1440;
            int hour = whole / 60;
            return $"{(hour % 12 == 0 ? 12 : hour % 12)}:{whole % 60:00} {(hour < 12 ? "am" : "pm")}";
        }

        /// <summary>Finds how dark the sky is at a minute: nothing in the day, rising through the dusk and full once night has settled.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>From 0 to 1, with 1 for night.</returns>
        public static float Nightfall(float minutes)
            => Math.Clamp((minutes - 1050) / 120, 0, 1);

        /// <summary>Finds the color the daylight lays on the open air at a minute, which eases from one look to the next as the clock runs, with the dusk from 5:30 pm to 7:30 pm and the night deepening toward 11 pm.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <param name="snowy">Whether the ground is under snow, which keeps the night a little bluer and brighter.</param>
        /// <returns>The color the world is multiplied by.</returns>
        public static Color Tint(float minutes, bool snowy)
        {
            Color morning = new(0.9f, 0.97f, 1.04f);
            Color afternoon = new(1, 0.84f, 0.6f);
            Color evening = snowy ? new Color(0.27f, 0.33f, 0.53f) : new Color(0.23f, 0.25f, 0.48f);
            Color deep = evening.Lerp(snowy ? new Color(0.17f, 0.2f, 0.38f) : new Color(0.14f, 0.16f, 0.34f), Math.Clamp((minutes - 1200) / 180, 0, 1));
            return minutes < 1050 ? morning.Lerp(afternoon, Math.Clamp((minutes - 600) / 180, 0, 1)) : afternoon.Lerp(deep, Nightfall(minutes));
        }
    }
}
