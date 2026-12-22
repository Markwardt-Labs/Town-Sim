namespace Markwardt.TownSim;

/// <summary>Looks over the settlement for the places a villager can spend a stretch of the day at, so that new buildings and opened areas bring new things to do without anyone listing them.</summary>
internal interface IVenues
{
    /// <summary>Finds what the settlement has now.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The places and facts.</returns>
    VenueSet Open(ISimContext context);
}

/// <inheritdoc />
internal sealed class Venues(IPathfinder pathfinder) : IVenues
{
    private readonly int reach = 90;

    /// <inheritdoc />
    public VenueSet Open(ISimContext context)
    {
        VenueSet venues = new();
        MapState? map = context.State.MapOf("settlement");
        WorldFacts world = context.State.World;

        foreach (string project in world.Projects)
        {
            venues.Facts.Add("project:" + project);
        }

        foreach (string work in world.Works)
        {
            venues.Facts.Add("work:" + work);
        }

        venues.Facts.Add("area:settlement");

        foreach (string key in world.Totals.Keys)
        {
            if (key.StartsWith("fact_", StringComparison.Ordinal) && world.Totals[key] > 0)
            {
                venues.Facts.Add("fact:" + key["fact_".Length..]);
            }
            else if (key.StartsWith("tev_on_", StringComparison.Ordinal) && world.Totals[key] > 0)
            {
                venues.Facts.Add("event:" + key["tev_on_".Length..]);
            }
        }

        foreach (string cleared in world.Cleared)
        {
            if (context.Catalog.Obstacles.FirstOrDefault(obstacle => obstacle.Id == cleared) is { } obstacle && (obstacle.After is null || world.Cleared.Contains(obstacle.After)))
            {
                venues.Facts.Add("area:" + obstacle.Area);
            }
        }

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
        {
            venues.Facts.Add("villager:" + villager.Id);
        }

        if (map is null)
        {
            return venues;
        }

        string prefix = map.PlaceKey("settlement", "");
        HashSet<string> landmarks = [.. context.Catalog.Landmarks.GetValueOrDefault("settlement")?.Select(landmark => landmark.Name) ?? []];

        foreach (string key in map.Places.Keys.Order(StringComparer.Ordinal))
        {
            if (!key.StartsWith(prefix, StringComparison.Ordinal))
            {
                continue;
            }

            string name = key[prefix.Length..];
            int cut = name.LastIndexOf('_');

            if (cut > 0 && int.TryParse(name[(cut + 1)..], out _) && landmarks.Contains(name[..cut]))
            {
                if (Reachable(map, map.Places[key]))
                {
                    venues.Places.Add(name);
                    venues.Landmarks.Add(name);
                }
            }
            else if (name != "tavern" || world.Projects.Contains("tavern"))
            {
                venues.Places.Add(name);
            }

            venues.Spots[name] = map.Places[key];
        }

        foreach (BuildingState building in map.Buildings.Where(building => map.AreaAt(new Cell(building.X, building.Y)) == "settlement" && !building.Id.StartsWith("site_", StringComparison.Ordinal)))
        {
            venues.Places.Add("building:" + building.Id);
            venues.Facts.Add("building:" + building.Id);
            venues.Spots["building:" + building.Id] = building.Door;
        }

        return venues;
    }

    private bool Reachable(MapState map, Cell place)
    {
        if (!map.TryPlace("settlement", "plaza", out Cell plaza))
        {
            return true;
        }

        Cell goal = map.IsBlocked(place) ? map.OpenNear(place) : place;
        int steps = pathfinder.Find(map, plaza, goal).Count;
        return goal == plaza || (steps > 0 && steps <= reach);
    }
}
