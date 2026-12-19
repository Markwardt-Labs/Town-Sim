namespace Markwardt.TownSim;

/// <summary>What the open sea holds on any one day: a kraken, a ghost ship, a rival fleet, a merchant ship or a whirlpool, chosen each morning.</summary>
internal interface ISea
{
    /// <summary>Lays out the day's meetings on the sea, in place of yesterday's.</summary>
    /// <param name="context">The game.</param>
    /// <param name="sea">The sea's map.</param>
    void Roll(ISimContext context, MapState sea);
}

/// <inheritdoc />
internal sealed class Sea(ICombat combat) : ISea
{
    private readonly int events = 2;

    /// <inheritdoc />
    public void Roll(ISimContext context, MapState sea)
    {
        WorldFacts world = context.State.World;

        foreach (int index in sea.Objects.Where(pair => pair.Value is { Kind: ObjectKind.Scenery, Item: "merchant_ship" }).Select(pair => pair.Key).ToList())
        {
            sea.Objects.Remove(index);
        }

        context.State.Enemies.RemoveAll(enemy => enemy.Map == "sea" && enemy.Kind is "kraken" or "ghost_ship");
        sea.Places.Remove("whirlpool");
        world.SeaToday.Clear();
        Cell port = sea.Places["spawn"];
        List<Cell> open = [.. Enumerable.Range(0, sea.Tiles.Length).Select(sea.CellAt).Where(cell => cell.X > 3 && cell.Y > 3 && cell.X < sea.Width - 4 && cell.Y < sea.Height - 4 && Math.Abs(cell.X - port.X) + Math.Abs(cell.Y - port.Y) > 24 && Clear(sea, cell))];
        List<SeaEventInfo> options = [.. context.Catalog.SeaEvents.Where(known => known.MinLevel <= world.Total("ship_level"))];

        for (int turn = 0; turn < events && options.Count > 0 && open.Count > 0; turn++)
        {
            int roll = context.Random.Next(options.Sum(option => option.Weight));
            SeaEventInfo chosen = options.First(option => (roll -= option.Weight) < 0);
            options.Remove(chosen);
            Cell at = open[context.Random.Next(open.Count)];
            Place(context, sea, chosen.Id, at);
            world.SeaToday.Add(chosen.Id);
        }

        context.Touch(sea);
    }

    // A tile with water all round it, so that whatever is put there has room.
    private bool Clear(MapState sea, Cell cell)
    {
        for (int row = -2; row <= 2; row++)
        {
            for (int column = -2; column <= 2; column++)
            {
                Cell near = new(cell.X + column, cell.Y + row);

                if (!sea.Contains(near) || sea.GroundAt(near) != Ground.Water || sea.ObjectAt(near) is not null)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void Place(ISimContext context, MapState sea, string id, Cell at)
    {
        switch (id)
        {
            case "kraken":
                combat.Spawn(context, "kraken", sea, at);
                break;
            case "ghost_ship":
                combat.Spawn(context, "ghost_ship", sea, at);
                break;
            case "rivals":
                combat.Spawn(context, "raider", sea, at);
                combat.Promote(context.State.Enemies[^1]);

                foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-2, 0), (2, 0), (0, -2), (0, 2)])
                {
                    combat.Spawn(context, "raider", sea, new Cell(at.X + dx, at.Y + dy));
                }

                break;
            case "merchant":
                sea.Objects[sea.Index(at)] = new MapObject { Kind = ObjectKind.Scenery, Item = "merchant_ship", Health = 1 };
                break;
            case "whirlpool":
                sea.Places["whirlpool"] = at;
                sea.Objects[sea.Index(at)] = new MapObject { Kind = ObjectKind.Forage, Item = "ship_in_bottle", Health = 1 };
                break;
        }
    }
}
