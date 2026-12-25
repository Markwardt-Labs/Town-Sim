namespace Markwardt.TownSim;

/// <summary>Finds the tile each villager stands on at a place, so that everyone has a spot of their own and those who are together stand together.</summary>
internal interface ISpots
{
    /// <summary>Finds the tile for a villager's stretch of the day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="outside">The map of the settlement.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="entry">The stretch.</param>
    /// <returns>The tile; a map without the named place gives the plaza, or the middle of the settlement when it has no plaza either.</returns>
    Cell Find(ISimContext context, MapState outside, VillagerState villager, ScheduleEntry entry);

    /// <summary>Finds the tile in front of a door, or a fallback for a place the map does not have.</summary>
    /// <param name="outside">The map of the settlement.</param>
    /// <param name="place">The named place.</param>
    /// <returns>The tile.</returns>
    Cell Anchor(MapState outside, string place);
}

/// <inheritdoc />
internal sealed class Spots(IVillagerChores chores) : ISpots
{
    private readonly int shore = 8;

    /// <inheritdoc />
    public Cell Find(ISimContext context, MapState outside, VillagerState villager, ScheduleEntry entry)
    {
        string place = entry.Place == "tavern" && !context.State.World.Projects.Contains("tavern") ? "plaza" : entry.Place;

        // Whoever is to fish stands where a line can be cast.
        if (Angles(entry) && !Exact(place) && Waterside(context, outside, villager.Id, place) is { } bank)
        {
            return bank;
        }

        if (entry.Companions.Count > 0)
        {
            return Huddle(context, outside, villager, entry, place);
        }

        return Own(context, outside, villager.Id, place);
    }

    /// <inheritdoc />
    public Cell Anchor(MapState outside, string place)
        => place.StartsWith("building:", StringComparison.Ordinal) ? Doorstep(outside, place["building:".Length..])
            : outside.TryPlace("settlement", place, out Cell known) ? known
            : outside.TryPlace("settlement", "plaza", out Cell plaza) ? plaza : Middle(outside);

    private Cell Doorstep(MapState outside, string building)
        => outside.Buildings.FirstOrDefault(known => known.Id == building && outside.AreaAt(new Cell(known.X, known.Y)) == "settlement") is { } found
            ? new Cell(found.Door.X, found.Door.Y + 1)
            : Anchor(outside, "plaza");

    private Cell Middle(MapState outside)
    {
        List<Cell> cells = [.. outside.CellsOf("settlement")];
        return cells.Count == 0 ? new Cell(outside.Width / 2, outside.Height / 2) : new Cell((int)cells.Average(cell => cell.X), (int)cells.Average(cell => cell.Y));
    }

    private bool Exact(string place)
        => place == "work" || place.StartsWith("door_", StringComparison.Ordinal);

    private Cell Own(ISimContext context, MapState outside, string villager, string place)
    {
        if (place == "work")
        {
            // Something may have grown, or been set down, where they usually stand.
            Cell work = Anchor(outside, "work_" + villager);
            return outside.IsBlocked(work) ? outside.OpenNear(work) : work;
        }

        Cell spot = Anchor(outside, place);

        if (Exact(place))
        {
            return outside.IsBlocked(spot) ? outside.OpenNear(spot) : spot;
        }

        int index = Order(context, villager);

        // Everyone keeps a place of their own around a shared spot, with elbow room on the open plaza.
        Cell Offset(int order)
            => place == "plaza"
                ? new Cell(spot.X + ((order % 5) * 2) - 4, spot.Y + ((order / 5) * 2) - 1)
                : new Cell(spot.X + (order % 4) - 1, spot.Y + (order / 4));

        Cell offset = Offset(index);
        return Unfit(outside, offset) ? Spare(outside, spot, [.. Enumerable.Range(0, context.Catalog.Villagers.Count).Select(Offset)], Enumerable.Range(0, index).Count(order => Unfit(outside, Offset(order)))) : offset;
    }

    // The first of those who are together keeps their own tile, and the rest stand on the nearest open ones round it, clear of the tiles of everybody else who is at the place alone.
    private Cell Huddle(ISimContext context, MapState outside, VillagerState villager, ScheduleEntry entry, string place)
    {
        List<string> members = [villager.Id, .. entry.Companions];
        members.Sort((one, other) => Order(context, one).CompareTo(Order(context, other)));
        Cell centre = Own(context, outside, members[0], place);
        int rank = members.IndexOf(villager.Id);

        if (rank == 0)
        {
            return centre;
        }

        HashSet<Cell> alone = [.. context.State.Villagers.Values.Where(other => other.Arrived && !members.Contains(other.Id) && other.Doing(entry.Start) is { } doing && Resolved(context, doing.Place) == place)
            .Select(other => Own(context, outside, other.Id, place))];
        int reach = 4;

        return (from y in Enumerable.Range(centre.Y - reach, (reach * 2) + 1)
                from x in Enumerable.Range(centre.X - reach, (reach * 2) + 1)
                let cell = new Cell(x, y)
                where cell != centre && !Unfit(outside, cell) && !alone.Contains(cell)
                orderby Math.Abs(x - centre.X) + Math.Abs(y - centre.Y), Math.Abs(y - centre.Y), x
                select cell).Skip(rank - 1).DefaultIfEmpty(centre).First();
    }

    private bool Angles(ScheduleEntry entry)
        => chores.Find(entry.Activity) is { Activity: PlayerActivity.Casting };

    // The nearest tile on the bank that nobody has, with a tile to spare between two lines where there is room for that.
    private Cell? Waterside(ISimContext context, MapState outside, string villager, string place)
    {
        Cell spot = Anchor(outside, place);
        HashSet<Cell> taken = [.. context.State.Villagers.Values.Where(other => other.Id != villager && other.Arrived && other.Aimed is not null).Select(other => other.Spot)];
        List<Cell> banks = [.. from y in Enumerable.Range(spot.Y - shore, (shore * 2) + 1)
                               from x in Enumerable.Range(spot.X - shore, (shore * 2) + 1)
                               let cell = new Cell(x, y)
                               where !Unfit(outside, cell) && !taken.Contains(cell) && Wet(outside, cell)
                               orderby Math.Abs(x - spot.X) + Math.Abs(y - spot.Y), y, x
                               select cell];

        return banks.Count == 0 ? null : banks.OrderBy(cell => taken.Any(other => Math.Max(Math.Abs(other.X - cell.X), Math.Abs(other.Y - cell.Y)) <= 1)).First();
    }

    private bool Wet(MapState outside, Cell cell)
        => ((Cell[])[new(cell.X, cell.Y + 1), new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1)]).Any(next => outside.GroundAt(next) == Ground.Water && outside.BuildingAt(next) is null);

    private string Resolved(ISimContext context, string place)
        => place == "tavern" && !context.State.World.Projects.Contains("tavern") ? "plaza" : place;

    private int Order(ISimContext context, string villager)
        => Math.Max(0, context.Catalog.Villagers.Select((info, order) => (info, order)).FirstOrDefault(pair => pair.info.Id == villager).order);

    // Nobody waits on the way out to another map, which may lie beyond something not yet cleared.
    private bool Unfit(MapState outside, Cell cell)
        => outside.IsBlocked(cell) || outside.Warps.Any(warp => warp.From == cell);

    // Whoever's own tile is built on, under water or a way out takes an open one near the shared spot that is nobody else's.
    private Cell Spare(MapState outside, Cell spot, IReadOnlyList<Cell> taken, int turn)
    {
        int reach = 5;

        return (from y in Enumerable.Range(spot.Y - reach, (reach * 2) + 1)
                from x in Enumerable.Range(spot.X - reach, (reach * 2) + 1)
                let cell = new Cell(x, y)
                where !Unfit(outside, cell) && !taken.Contains(cell)
                orderby Math.Abs(x - spot.X) + Math.Abs(y - spot.Y), y, x
                select cell).Skip(turn).DefaultIfEmpty(spot).First();
    }
}
