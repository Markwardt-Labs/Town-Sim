namespace Markwardt.TownSim;

/// <summary>What the state says about the ferries and caravans, which the host's rules and a player's page both ask.</summary>
internal static class TravelRules
{
    extension(GameState state)
    {
        /// <summary>Tells whether everything a stop needs has been cleared or reached, so that it is open to use and to go to.</summary>
        /// <param name="stop">The stop.</param>
        /// <returns>True when it is.</returns>
        public bool IsOpen(StopInfo stop)
            => stop.Needs.All(need => need.StartsWith("fact:", StringComparison.Ordinal) ? state.World.Total("fact_" + need[5..]) > 0 : state.World.Cleared.Contains(need));

        /// <summary>Finds whether the ferry or caravan of a stop is there to board now: it runs at set parts of the day, and a storm keeps it at its mooring, as does snow in winter for the ferry.</summary>
        /// <param name="stop">The stop.</param>
        /// <returns>Whether it runs, and in words when it will.</returns>
        public StopService ServiceOf(StopInfo stop)
        {
            WorldFacts world = state.World;
            bool ferry = stop.Kind == StopKind.Ferry;

            if (world.Weather == Weather.Storm || (ferry && world.Season == Season.Winter && world.Weather == Weather.Snow))
            {
                return new StopService(false, ferry ? "Not sailing today." : "Not running today.");
            }

            bool runs = state.Phase == DayPhase.Morning || (ferry && state.Phase == DayPhase.Afternoon);

            return runs
                ? new StopService(true, ferry ? "The ferry is at the landing." : "The caravan is waiting.")
                : new StopService(false, ferry ? "Sails again tomorrow morning." : "Leaves again tomorrow morning.");
        }

        /// <summary>Says why a stop cannot be gone to, if it cannot.</summary>
        /// <param name="to">The stop to go to.</param>
        /// <returns>The reason in plain words, or null when it can be gone to.</returns>
        public string? Barred(StopInfo to)
            => !state.IsOpen(to) ? "Not open yet." : to.Id == "highland_wagon" && state.World.DriftDay > 0 ? "The pass is snowed in." : null;

        /// <summary>Gets the gold each traveler pays to be taken to a stop, which a repaired ferry halves.</summary>
        /// <param name="to">The stop to go to.</param>
        /// <param name="off">The percent the town's renown takes off.</param>
        /// <returns>The fare.</returns>
        public int FareTo(StopInfo to, int off = 0)
            => (to.Kind == StopKind.Ferry && state.World.Total("ferry_fare") > 0 ? (to.Fare + 1) / 2 : to.Fare) * (100 - off) / 100;
    }
}
