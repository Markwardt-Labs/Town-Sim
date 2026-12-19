namespace Markwardt.TownSim;

/// <summary>What the open sea holds on any one day: a kraken, the rare Leviathan, a ghost ship, a rival fleet, a merchant ship, a whirlpool, wreckage or a pod of serpents, chosen each morning.</summary>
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

        context.State.Enemies.RemoveAll(enemy => enemy.Map == "sea" && enemy.Kind is "kraken" or "ghost_ship" or "leviathan");
        Sweep(sea, context.Catalog.SeaEvents);
        sea.Places.Remove("whirlpool");
        world.SeaToday.Clear();
        Cell port = sea.Places["spawn"];
        List<Cell> open = [.. Enumerable.Range(0, sea.Tiles.Length).Select(sea.CellAt).Where(cell => cell.X > 3 && cell.Y > 3 && cell.X < sea.Width - 4 && cell.Y < sea.Height - 4 && Math.Abs(cell.X - port.X) + Math.Abs(cell.Y - port.Y) > 24 && Clear(sea, cell))];
        List<SeaEventInfo> options = [.. context.Catalog.SeaEvents.Where(known => known.MinLevel <= world.Total("ship_level") && !Resting(context, known))];

        for (int turn = 0; turn < events && options.Count > 0 && open.Count > 0; turn++)
        {
            int roll = context.Random.Next(options.Sum(option => option.Weight));
            SeaEventInfo chosen = options.First(option => (roll -= option.Weight) < 0);
            options.Remove(chosen);
            Cell at = open[context.Random.Next(open.Count)];
            Place(context, sea, chosen, at);
            world.SeaToday.Add(chosen.Id);
        }

        context.Touch(sea);
    }

    // A boss of the sea stays away for a week after it falls.
    private bool Resting(ISimContext context, SeaEventInfo meeting)
    {
        int felled = context.State.World.Total("boss_day_" + meeting.Id);
        return felled > 0 && context.State.World.Day - felled < 7 && context.Catalog.Bosses.Any(boss => boss.Kind == meeting.Id);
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

    private void Place(ISimContext context, MapState sea, SeaEventInfo meeting, Cell at)
    {
        switch (meeting.Id)
        {
            case "kraken" or "ghost_ship" or "leviathan":
                combat.Spawn(context, meeting.Id, sea, at);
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
            default:
                Scene(context, sea, meeting, at);
                break;
        }
    }

    // Whatever yesterday's meetings left afloat and nobody gathered sinks, so it does not pile up while nobody sails.
    private void Sweep(MapState sea, IReadOnlyList<SeaEventInfo> meetings)
    {
        foreach (SeaEventInfo meeting in meetings.Where(known => known.Spawns.Count > 0))
        {
            if (!sea.Places.Remove(meeting.Id, out Cell old))
            {
                continue;
            }

            for (int row = -2; row <= 2; row++)
            {
                for (int column = -2; column <= 2; column++)
                {
                    Cell near = new(old.X + column, old.Y + row);

                    if (sea.Contains(near) && sea.ObjectAt(near) is { Kind: ObjectKind.Forage })
                    {
                        sea.Objects.Remove(sea.Index(near));
                    }
                }
            }
        }
    }

    // What a meeting leaves afloat or brings is spread over the water round its spot, each on a tile of its own.
    private void Scene(ISimContext context, MapState sea, SeaEventInfo meeting, Cell at)
    {
        if (meeting.Spawns.Count > 0)
        {
            sea.Places[meeting.Id] = at;
        }

        List<Cell> room = [.. Enumerable.Range(-2, 5).SelectMany(row => Enumerable.Range(-2, 5).Select(column => new Cell(at.X + column, at.Y + row))).OrderBy(_ => context.Random.Next())];

        foreach (HappeningSpawn spawn in meeting.Spawns)
        {
            for (int made = 0; made < spawn.Count && room.Count > 0; made++)
            {
                sea.Objects[sea.Index(room[^1])] = new MapObject { Kind = spawn.Kind, Item = spawn.Items[context.Random.Next(spawn.Items.Count)], Health = spawn.Health };
                room.RemoveAt(room.Count - 1);
            }
        }

        foreach (HappeningBeast beast in meeting.Beasts)
        {
            for (int made = 0; made < beast.Count && room.Count > 0; made++)
            {
                combat.Spawn(context, beast.Kind, sea, room[^1]);
                room.RemoveAt(room.Count - 1);

                if (beast.Champion)
                {
                    combat.Promote(context.State.Enemies[^1]);
                }
            }
        }
    }
}
