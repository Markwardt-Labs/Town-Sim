namespace Markwardt.TownSim;

/// <summary>What the state says about the shared projects, which the host's rules and a player's page both ask.</summary>
internal static class CrewRules
{
    extension(GameState state)
    {
        /// <summary>Tells whether a shared project is on offer now: what it asks to have happened has, and it is neither under way nor too lately done.</summary>
        /// <param name="info">The project.</param>
        /// <returns>True when it can be begun.</returns>
        public bool Offers(CrewProjectInfo info)
        {
            WorldFacts world = state.World;
            string[] need = info.Requires.Split(':');
            bool open = info.Requires.Length == 0 || (need.Length == 2 && need[0] switch
            {
                "cleared" => world.Cleared.Contains(need[1]),
                "villager" => state.Villagers.TryGetValue(need[1], out VillagerState? living) && living.Arrived,
                "fact" => world.Total("fact_" + need[1]) > 0,
                "depth" => int.TryParse(need[1], out int floor) && world.Total("depth") >= floor,
                _ => false,
            });

            return open && (!world.Crew.TryGetValue(info.Id, out CrewState? known) || (known.Finished > 0 && info.Again > 0 && world.Day - known.Finished >= info.Again));
        }

        /// <summary>Tells whether a step can be worked on today by a player: it needs no role, or the player has it, or a neighbor covers it for the day.</summary>
        /// <param name="player">The player.</param>
        /// <param name="info">The project.</param>
        /// <param name="step">The step.</param>
        /// <returns>True when they may bring things to it.</returns>
        public bool May(PlayerState player, CrewProjectInfo info, CrewStepInfo step)
            => step.Role is null || player.Role == step.Role || (state.World.Crew.TryGetValue(info.Id, out CrewState? crew) && crew.Hired.GetValueOrDefault(step.Id) == state.World.Day);
    }
}
