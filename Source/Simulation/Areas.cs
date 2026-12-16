namespace Markwardt.TownSim;

/// <summary>How the maps of the world connect, and which of them a player has to hold to travel without waiting.</summary>
internal interface IAreas
{
    /// <summary>Finds the maps that can be reached from a map in one step: through a way out, a door or a stair.</summary>
    /// <param name="state">The game.</param>
    /// <param name="map">The map.</param>
    /// <returns>The maps that exist and are connected to it, in either direction.</returns>
    IReadOnlySet<string> Neighbors(GameState state, string map);

    /// <summary>Finds the maps that are loaded for players: those they stand on and those connected to them.</summary>
    /// <param name="state">The game.</param>
    /// <param name="occupied">The maps players stand on.</param>
    /// <returns>The identifiers of the maps that exist and are loaded.</returns>
    IReadOnlySet<string> Loaded(GameState state, IEnumerable<string> occupied);
}

/// <inheritdoc />
internal sealed class Areas : IAreas
{
    private readonly Dictionary<string, string[]> doors = new()
    {
        ["home"] = ["home"],
        ["greenhouse"] = ["greenhouse"],
        ["coop"] = ["coop"],
        ["barn"] = ["barn"],
        ["tavern"] = ["tavern_room"],
        ["dive_raft"] = ["reef"],
        ["barrow"] = ["barrow1", "barrow5"],
        ["vault_gate"] = ["vault1", "vault4", "vault7"],
        ["arena_gate"] = ["arena"],
    };

    /// <inheritdoc />
    public IReadOnlySet<string> Neighbors(GameState state, string map)
    {
        HashSet<string> found = [];

        if (state.Maps.TryGetValue(map, out MapState? here))
        {
            found.UnionWith(here.Warps.Select(warp => warp.Map));
            found.UnionWith(here.Buildings.SelectMany(Interiors));
        }

        foreach (MapState other in state.Maps.Values)
        {
            if (other.Warps.Any(warp => warp.Map == map) || other.Buildings.SelectMany(Interiors).Contains(map))
            {
                found.Add(other.Id);
            }
        }

        string digits = new([.. map.Reverse().TakeWhile(char.IsDigit).Reverse()]);

        if (map.IsUnderground && int.TryParse(digits, out int floor))
        {
            string kind = map[..^digits.Length];
            found.Add($"{kind}{floor + 1}");
            found.Add($"{kind}{floor - 1}");
        }

        if (map == "skyholm")
        {
            found.Add("settlement");
        }
        else if (map == "settlement")
        {
            found.Add("skyholm");
        }

        found.Remove(map);
        found.IntersectWith(state.Maps.Keys);

        return found;
    }

    /// <inheritdoc />
    public IReadOnlySet<string> Loaded(GameState state, IEnumerable<string> occupied)
    {
        HashSet<string> loaded = [];

        foreach (string map in occupied.Where(state.Maps.ContainsKey).Distinct())
        {
            loaded.Add(map);
            loaded.UnionWith(Neighbors(state, map));
        }

        return loaded;
    }

    private IEnumerable<string> Interiors(BuildingState building)
        => building.Id.StartsWith("house_", StringComparison.Ordinal) ? [building.Id] : doors.GetValueOrDefault(building.Id) ?? [];
}
