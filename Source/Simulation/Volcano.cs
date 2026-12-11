namespace Markwardt.TownSim;

/// <summary>The volcano off Gull Isle: quenching its lava, and what a night brings to it.</summary>
internal interface IVolcano
{
    /// <summary>Turns the lava in a row of tiles into basalt, for as long as the farmer has the energy for it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who holds the watering can.</param>
    /// <param name="map">The map they are on.</param>
    /// <param name="row">The tiles the can reaches, nearest first.</param>
    void Quench(ISimContext context, PlayerState player, MapState map, IReadOnlyList<Cell> row);

    /// <summary>Lets the lava flow back, and brings the volcano's creatures and finds anew.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Puts the volcano's creatures about.</summary>
    /// <param name="context">The game.</param>
    void Populate(ISimContext context);
}

/// <inheritdoc />
internal sealed class Volcano(ICombat combat) : IVolcano
{
    private readonly int effort = 4;

    /// <inheritdoc />
    public void Quench(ISimContext context, PlayerState player, MapState map, IReadOnlyList<Cell> row)
    {
        int cost = player.Ring == "fire_opal_ring" ? 0 : player.ActiveBrew(context.State.Minutes) == BrewKind.Coldfire ? 1 : effort;
        int cooled = 0;

        foreach (Cell cell in row.Where(cell => map.GroundAt(cell) == Ground.Lava))
        {
            if (player.Energy < cost)
            {
                context.Toast(player.Id, "You are too tired to quench any more lava. Eat something.");
                break;
            }

            player.Energy -= cost;
            map.SetGround(cell, Ground.Basalt);
            context.Touch(map, cell);
            context.Effect("steam", map.Id, cell.X + 0.5f, cell.Y + 0.5f);
            context.Sound("sizzle", map.Id, cell.X, cell.Y);
            cooled++;
        }

        if (cooled > 0)
        {
            context.State.World.Count("quenched", cooled);
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        if (!context.State.Maps.TryGetValue("volcano", out MapState? volcano))
        {
            return;
        }

        Reflow(context, volcano);
        Sprout(context, volcano, 5, ObjectKind.Rock, "rock", 2, 40, _ => true);
        Sprout(context, volcano, 3, ObjectKind.Ore, "ore_obsidian", 6, 12, cell => cell.X > 16);
        Sprout(context, volcano, 1, ObjectKind.Ore, "ore_gold", 5, 4, cell => cell.X < 12);
        Sprout(context, volcano, 3, ObjectKind.Forage, "sulfur", 1, 10, _ => true);
        Sprout(context, volcano, 1, ObjectKind.DigSpot, "dig_spot", 1, 3, _ => true);

        // A fire opal only works its way up now and then, and mostly near the crater.
        if (context.Random.Next(2) == 0)
        {
            Sprout(context, volcano, 1, ObjectKind.Ore, "ore_opal", 8, 3, cell => cell.X > 27);
        }

        // The mountain gives up another chest on the summit once a week.
        Cell chest = volcano.Places["summit"];

        if (context.State.World.Day % 7 == 1 && volcano.ObjectAt(chest) is null)
        {
            volcano.Objects[volcano.Index(chest)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1 };
            context.Touch(volcano, chest);
        }

        Populate(context);
    }

    /// <inheritdoc />
    public void Populate(ISimContext context)
    {
        if (context.State.Maps.TryGetValue("volcano", out MapState? volcano))
        {
            Rouse(context, volcano, "magma_slime", 6, _ => true);
            Rouse(context, volcano, "cinder_bat", 4, _ => true);
            Rouse(context, volcano, "salamander", 3, cell => cell.X > 16);
        }
    }

    // Everything the day's quenching made turns molten again, and nothing is left standing or lying in it.
    private void Reflow(ISimContext context, MapState volcano)
    {
        foreach (int index in Enumerable.Range(0, volcano.Tiles.Length).Where(index => (Ground)volcano.Tiles[index] == Ground.Basalt))
        {
            volcano.Tiles[index] = (byte)Ground.Lava;
            volcano.Objects.Remove(index);
        }

        context.Touch(volcano);
        Cell entrance = volcano.Places["spawn"];

        foreach (DropState drop in context.State.Drops.Where(drop => drop.Map == volcano.Id && volcano.IsBlocked(new Cell((int)MathF.Floor(drop.X), (int)MathF.Floor(drop.Y)))))
        {
            (drop.X, drop.Y) = (entrance.X + 0.5f, entrance.Y + 0.5f);
        }

        // The day's end has already carried everyone home; this is for anyone it has not, who must never wake in lava.
        foreach (PlayerState player in context.State.Players.Values.Where(player => player.Map == volcano.Id && volcano.IsBlocked(new Cell((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y - 0.1f)))))
        {
            (player.X, player.Y) = (entrance.X + 0.5f, entrance.Y + 0.6f);
        }
    }

    private void Sprout(ISimContext context, MapState map, int count, ObjectKind kind, string item, int health, int limit, Func<Cell, bool> allowed)
    {
        count = Math.Min(count, limit - map.Objects.Values.Count(found => found.Item == item));
        Cell entrance = map.Places["spawn"];

        for (int attempt = 0; attempt < 200 && count > 0; attempt++)
        {
            Cell cell = new(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2));

            if (map.GroundAt(cell) == Ground.Ash && allowed(cell) && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null
                && Math.Abs(cell.X - entrance.X) + Math.Abs(cell.Y - entrance.Y) > 4
                // The chest on the summit comes back to its own spot, which nothing else may take.
                && cell != map.Places["summit"] && !context.State.IsWayThrough(map, cell))
            {
                map.Objects[map.Index(cell)] = new MapObject { Kind = kind, Item = item, Health = health };
                context.Touch(map, cell);
                count--;
            }
        }
    }

    // Nothing is set down close to the way in, so that arriving is never an ambush.
    private void Rouse(ISimContext context, MapState map, string kind, int count, Func<Cell, bool> allowed)
    {
        Cell entrance = map.Places["spawn"];

        for (int attempt = 0; attempt < count * 40 && count > 0; attempt++)
        {
            Cell cell = new(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2));

            if (!map.IsBlocked(cell) && allowed(cell) && Math.Abs(cell.X - entrance.X) + Math.Abs(cell.Y - entrance.Y) >= 9
                && !context.Active.Any(player => player.Map == map.Id && MathF.Abs(player.X - cell.X) + MathF.Abs(player.Y - cell.Y) < 9))
            {
                combat.Spawn(context, kind, map, cell);
                count--;
            }
        }
    }
}
