namespace Markwardt.TownSim;

/// <summary>How the areas of the world connect, and which of them a player has to hold to travel without waiting.</summary>
internal interface IAreas
{
    /// <summary>Finds the areas that can be reached from an area in one step: across a border of the same map, through a way out, a door or a stair.</summary>
    /// <param name="state">The game.</param>
    /// <param name="area">The identifier of the area.</param>
    /// <returns>The areas that exist and are connected to it, in either direction.</returns>
    IReadOnlySet<string> Neighbors(GameState state, string area);

    /// <summary>Finds the areas that are loaded for players: those they stand in and those connected to them.</summary>
    /// <param name="state">The game.</param>
    /// <param name="occupied">The areas players stand in.</param>
    /// <returns>The identifiers of the areas that exist and are loaded.</returns>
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
    public IReadOnlySet<string> Neighbors(GameState state, string area)
    {
        HashSet<string> found = [];
        MapState? here = state.MapOf(area);

        if (here is not null)
        {
            found.UnionWith(here.BordersOf(area));
            found.UnionWith(here.Warps.Where(warp => here.AreaAt(warp.From) == area && state.Maps.ContainsKey(warp.Map)).Select(warp => state.Maps[warp.Map].AreaAt(warp.To)));
            found.UnionWith(here.Buildings.Where(building => here.AreaAt(new Cell(building.X, building.Y)) == area).SelectMany(Interiors));
        }

        foreach (MapState other in state.Maps.Values)
        {
            found.UnionWith(other.Warps.Where(warp => here is not null && warp.Map == here.Id && here.AreaAt(warp.To) == area).Select(warp => other.AreaAt(warp.From)));
            found.UnionWith(other.Buildings.Where(building => Interiors(building).Contains(area)).Select(building => other.AreaAt(new Cell(building.X, building.Y))));
        }

        string digits = new([.. area.Reverse().TakeWhile(char.IsDigit).Reverse()]);

        if (area.IsUnderground && int.TryParse(digits, out int floor))
        {
            string kind = area[..^digits.Length];
            found.Add($"{kind}{floor + 1}");
            found.Add($"{kind}{floor - 1}");
        }

        if (area == "skyholm")
        {
            found.Add("settlement");
        }
        else if (area == "settlement")
        {
            found.Add("skyholm");
        }

        found.Remove(area);
        found.RemoveWhere(id => state.MapOf(id) is null);

        return found;
    }

    /// <inheritdoc />
    public IReadOnlySet<string> Loaded(GameState state, IEnumerable<string> occupied)
    {
        HashSet<string> loaded = [];

        foreach (string area in occupied.Where(id => state.MapOf(id) is not null).Distinct())
        {
            loaded.Add(area);
            loaded.UnionWith(Neighbors(state, area).Where(near => state.MapOf(near) is not null));
        }

        return loaded;
    }

    private IEnumerable<string> Interiors(BuildingState building)
        => building.Id.StartsWith("house_", StringComparison.Ordinal) ? [building.Id] : doors.GetValueOrDefault(building.Id) ?? [];
}
