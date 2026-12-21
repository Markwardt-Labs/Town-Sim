namespace Markwardt.TownSim;

/// <summary>Which of the warm and cold attires suits a place, which the host decides for players and every machine decides alike for villagers.</summary>
internal static class AttireClimate
{
    extension(GameState state)
    {
        /// <summary>Tells whether it is cold where something is: in winter and wherever snow falls, always on Frostpeak and the glacier and on the cold floors of the mine, and never in the warm south. A building is as cold as the place it stands in, and a cave as the country outside it.</summary>
        /// <param name="map">The identifier of the map.</param>
        /// <param name="area">The identifier of the area.</param>
        /// <returns>True when the cold attire is worn there.</returns>
        public bool IsCold(string map, string area)
        {
            if (map.IsMine)
            {
                return map.FloorNumber is >= 30 and < 40;
            }

            if (map.IsBarrow || map.IsVault || map == "reef")
            {
                return false;
            }

            string outside = map switch
            {
                "home" or "tavern_room" or "greenhouse" or "coop" or "barn" => "settlement",
                "arena" => "forest",
                "seacave" => "headland",
                _ when map.StartsWith("house_", StringComparison.Ordinal) => "settlement",
                _ => area,
            };

            if (outside is "dunes" or "isle" or "volcano" or "corsair" or "mangrove" or "cinder" or "skyholm")
            {
                return false;
            }

            return outside is "frostpeak" or "glacier" || state.World.Season == Season.Winter || state.World.Weather == Weather.Snow;
        }

        /// <summary>Gets the attire a villager wears: the combat one in the arena, near an awake enemy and while following someone who is fighting, otherwise warm or cold by where they are.</summary>
        /// <param name="villager">The villager.</param>
        /// <returns>The attire.</returns>
        public AttireKind Attire(VillagerState villager)
        {
            bool fighting = state.Players.TryGetValue(villager.Following ?? "", out PlayerState? leader) && leader.Fighting;
            bool threatened = villager.Map == "arena" || state.Enemies.Any(enemy => enemy.Map == villager.Map && enemy.Health > 0 && enemy.Dozing <= 0 && MathF.Abs(enemy.X - villager.X) < 7f && MathF.Abs(enemy.Y - villager.Y) < 7f);

            return fighting || threatened ? AttireKind.Combat : state.Climate(villager);
        }

        /// <summary>Gets the attire worn in a place when nothing calls for the combat one.</summary>
        /// <param name="placed">The farmer or villager.</param>
        /// <returns>The cold attire where it is cold, otherwise the warm.</returns>
        public AttireKind Climate(IPlaced placed)
            => state.IsCold(placed.Map, state.AreaOf(placed)) ? AttireKind.Cold : AttireKind.Warm;
    }
}
