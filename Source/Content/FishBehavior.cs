namespace Markwardt.TownSim;

/// <summary>How a fish fights on the line, which decides how it moves in the reeling contest.</summary>
internal enum FishBehavior
{
    /// <summary>Wanders to a nearby height now and then.</summary>
    Steady,

    /// <summary>Flicks about in short, sharp dashes with hardly a pause.</summary>
    Darting,

    /// <summary>Keeps sinking and kicks upward now and then.</summary>
    Sinking,

    /// <summary>Makes long runs from one end of the line to the other, then rests.</summary>
    Running,

    /// <summary>Lies calm, then bolts a long way at once.</summary>
    Bursting,

    /// <summary>Changes its mind every moment, a little each time.</summary>
    Erratic,

    /// <summary>Keeps rising toward the top and dives now and then.</summary>
    Rising,

    /// <summary>Sways up and down in a steady swing about a slowly moving middle.</summary>
    Swaying,
}

/// <summary>What is said of a fish's way of fighting.</summary>
internal static class FishBehaviorExtensions
{
    extension(FishBehavior behavior)
    {
        /// <summary>Gets the adjective that names the way it fights.</summary>
        public string Word
            => behavior switch
            {
                FishBehavior.Darting => "darts",
                FishBehavior.Sinking => "sinks",
                FishBehavior.Running => "runs",
                FishBehavior.Bursting => "bursts",
                FishBehavior.Erratic => "twists",
                FishBehavior.Rising => "rises",
                FishBehavior.Swaying => "sways",
                _ => "pulls steadily",
            };

        /// <summary>Gets the name of the fishing cup that favors it.</summary>
        public string Cup
            => behavior switch
            {
                FishBehavior.Darting => "Darters' Cup",
                FishBehavior.Sinking => "Deepwater Cup",
                FishBehavior.Running => "Runners' Cup",
                FishBehavior.Bursting => "Bolters' Cup",
                FishBehavior.Erratic => "Twisters' Cup",
                FishBehavior.Rising => "Surface Cup",
                FishBehavior.Swaying => "Swayers' Cup",
                _ => "Anglers' Cup",
            };
    }
}
