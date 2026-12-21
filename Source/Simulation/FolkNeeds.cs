namespace Markwardt.TownSim;

/// <summary>Questions about whether the settlement stands as a piece of authored folk content asks.</summary>
internal static class FolkNeeds
{
    extension(ISimContext context)
    {
        /// <summary>Tells whether every condition of a list holds: "project:", "work:" and "villager:" and an identifier, "area:" and an opened area, "season:" and a season, "total:" a count of the world and the least it must have reached, and "tie:" two villagers, a kind or "any" and the least warmth.</summary>
        /// <param name="needs">The conditions.</param>
        /// <returns>True when all of them hold, which a list with none does.</returns>
        public bool Holds(IReadOnlyList<string> needs)
            => needs.All(need => context.Holds(need));

        /// <summary>Tells whether a villager lives in the settlement.</summary>
        /// <param name="villager">The villager.</param>
        /// <returns>True when they have moved in.</returns>
        public bool Lives(string villager)
            => context.State.Villagers.GetValueOrDefault(villager) is { Arrived: true };

        public bool Holds(string need)
        {
            string[] parts = need.Split(':');
            WorldFacts world = context.State.World;

            return parts[0] switch
            {
                "project" => world.Projects.Contains(parts[1]),
                "work" => world.Works.Contains(parts[1]),
                "villager" => context.Lives(parts[1]),
                "season" => world.Season.ToString().Equals(parts[1], StringComparison.OrdinalIgnoreCase),
                "area" => parts[1] == "settlement" || world.Cleared.Any(id => context.Catalog.Obstacles.FirstOrDefault(obstacle => obstacle.Id == id) is { } obstacle && obstacle.Area == parts[1]),
                "fact" => world.Total("fact_" + parts[1]) > 0,
                "nofact" => world.Total("fact_" + parts[1]) == 0,
                "dayofseason" => world.DayOfSeason == int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture),
                "year" => world.Year >= int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture),
                "total" => world.Total(parts[1]) >= (parts.Length > 2 ? int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture) : 1),
                "tie" => context.State.Folk.Tie(parts[1], parts[2]) is { } tie && (parts[3] == "any" || tie.Kind.ToString().Equals(parts[3], StringComparison.OrdinalIgnoreCase)) && tie.Strength >= int.Parse(parts[4], System.Globalization.CultureInfo.InvariantCulture),
                _ => false,
            };
        }
    }
}
