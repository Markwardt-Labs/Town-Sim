namespace Markwardt.TownSim;

/// <summary>Everything in a game, which the host owns, saves and mirrors to the other players.</summary>
internal sealed class GameState
{
    /// <summary>Gets or sets the shared facts.</summary>
    public WorldFacts World { get; set; } = new();

    /// <summary>Gets or sets the minute of the day, from 360 (6 am) to 1560 (2 am).</summary>
    public float Minutes { get; set; } = 360;

    /// <summary>Gets or sets every player character by identifier.</summary>
    public Dictionary<string, PlayerState> Players { get; set; } = [];

    /// <summary>Gets or sets every villager by identifier.</summary>
    public Dictionary<string, VillagerState> Villagers { get; set; } = [];

    /// <summary>Gets or sets every area by identifier.</summary>
    public Dictionary<string, MapState> Maps { get; set; } = [];

    /// <summary>Gets or sets the living enemies.</summary>
    public List<EnemyState> Enemies { get; set; } = [];

    /// <summary>Gets or sets the items on the ground.</summary>
    public List<DropState> Drops { get; set; } = [];

    /// <summary>Gets or sets the farm animals.</summary>
    public List<AnimalState> Animals { get; set; } = [];

    /// <summary>Gets or sets the pets that have been taken in.</summary>
    public List<PetState> Pets { get; set; } = [];

    /// <summary>Gets or sets the lit bombs.</summary>
    public List<BombState> Bombs { get; set; } = [];

    /// <summary>Gets or sets the insects abroad.</summary>
    public List<CritterState> Critters { get; set; } = [];

    /// <summary>Gets or sets how many insects have been netted today, by place; the mine counts as one.</summary>
    public Dictionary<string, int> Netted { get; set; } = [];

    /// <summary>Gets or sets the arrows in flight.</summary>
    public List<ArrowState> Arrows { get; set; } = [];
}

/// <summary>Questions asked of the whole game.</summary>
internal static class GameStateExtensions
{
    extension(GameState state)
    {
        /// <summary>Tells whether a tile is a way in or out, or lies before a door, where nothing may come up of itself.</summary>
        /// <param name="map">The map.</param>
        /// <param name="cell">The tile.</param>
        /// <returns>Whether it is to be left clear.</returns>
        public bool IsWayThrough(MapState map, Cell cell)
            => map.BuildingAt(new Cell(cell.X, cell.Y - 1)) is not null
                || map.Warps.Any(warp => warp.From == cell)
                || state.Maps.Values.Any(from => from.Warps.Any(warp => warp.Map == map.Id && warp.To == cell));

        /// <summary>Ranks everyone in the latest Anglers' Cup, a player ahead of a neighbor with as many points.</summary>
        /// <returns>Who stands where, best first; a neighbor's points mount through the day until the judging.</returns>
        public IReadOnlyList<(string Id, bool Villager, int Points)> CupStandings()
        {
            WorldFacts world = state.World;
            float through = world.CupJudged || world.Day != world.CupDay ? 1 : Math.Clamp((state.Minutes - 360) / 720, 0, 1);
            return [.. world.CupScores.Select(score => (score.Key, false, score.Value))
                .Concat(world.CupRivals.Select(rival => (rival.Key, true, (int)(rival.Value * through))))
                .OrderByDescending(entry => entry.Item3)
                .ThenBy(entry => entry.Item2)
                .ThenBy(entry => entry.Item1, StringComparer.Ordinal)];
        }

        /// <summary>Finds every waystone that has been raised.</summary>
        /// <returns>Where each stands, in a steady order.</returns>
        public IEnumerable<(string Map, Cell Cell)> Waystones()
            => state.Maps.Values
                .OrderBy(map => map.Id, StringComparer.Ordinal)
                .SelectMany(map => map.Objects
                    .Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "waystone" })
                    .OrderBy(pair => pair.Key)
                    .Select(pair => (map.Id, map.CellAt(pair.Key))));
    }
}
