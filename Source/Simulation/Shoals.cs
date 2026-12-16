namespace Markwardt.TownSim;

/// <summary>The spots of water worth a visit: bubbling patches where a line is taken far sooner, and glints where a pan turns up ore.</summary>
internal interface IShoals
{
    /// <summary>Stirs the waters anew when the part of the day has changed.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Tells whether a line cast at a tile is in the stirring water.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="water">The tile the line is in.</param>
    /// <returns>True when it is in or beside the patch.</returns>
    bool Stirring(ISimContext context, string map, Cell water);

    /// <summary>Takes a fish out of the patch a line is in, which settles once enough have gone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="water">The tile the line is in.</param>
    void Take(ISimContext context, string map, Cell water);

    /// <summary>Swills a pan through the water, which turns something up where there is a glint.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who pans.</param>
    /// <param name="map">Their map.</param>
    /// <param name="water">The tile the pan goes into.</param>
    void Pan(ISimContext context, PlayerState player, MapState map, Cell water);
}

/// <inheritdoc />
internal sealed class Shoals(ISkills skills) : IShoals
{
    private readonly int spans = 3;
    private readonly int fish = 3;
    private readonly int chance = 60;
    private readonly int washes = 2;
    private readonly int gleam = 45;
    private readonly int effort = 2;

    // What the gravel holds, each as often as its share says.
    private readonly (string Item, int Share, int Count)[] silt =
    [
        ("stone", 22, 3), ("copper_ore", 20, 2), ("coal", 14, 2), ("iron_ore", 14, 2), ("clay", 8, 2),
        ("gold_ore", 8, 1), ("amethyst", 4, 1), ("topaz", 4, 1), ("geode", 3, 1), ("emerald", 1, 1), ("ruby", 1, 1), ("diamond", 1, 1),
    ];

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        GameState state = context.State;
        int span = (state.World.Day * spans) + (int)state.Phase;

        if (span == state.World.ShoalSpan)
        {
            return;
        }

        state.World.ShoalSpan = span;
        state.Shoals.Clear();
        state.Glints.Clear();

        // In a fixed order, so that the same dice stir the same waters.
        foreach (Zone zone in state.Zones().Where(zone => !zone.Map.Id.IsUnderground).OrderBy(zone => zone.Id, StringComparer.Ordinal))
        {
            MapState map = zone.Map;
            List<Cell> shore = Seen(map, Shore(zone));

            if (shore.Count > 0 && context.Random.Next(100) < chance)
            {
                Cell at = shore[context.Random.Next(shore.Count)];
                state.Shoals[zone.Id] = new ShoalState { X = at.X, Y = at.Y, Left = fish };
            }

            // A roofed pool holds no river gravel.
            if (shore.Count > 0 && !map.IsIndoors && context.Random.Next(100) < gleam)
            {
                Cell at = shore[context.Random.Next(shore.Count)];
                state.Glints[zone.Id] = new ShoalState { X = at.X, Y = at.Y, Left = washes };
            }
        }
    }

    /// <inheritdoc />
    public void Pan(ISimContext context, PlayerState player, MapState map, Cell water)
    {
        if (map.GroundAt(water) != Ground.Water || !context.State.Glints.TryGetValue(map.AreaAt(water), out ShoalState? glint) || Math.Abs(glint.X - water.X) > 1 || Math.Abs(glint.Y - water.Y) > 1)
        {
            context.Toast(player.Id, "Nothing glints there. Look for a sparkle in the shallows.");
            return;
        }

        if (player.Energy < effort)
        {
            context.Toast(player.Id, "You are too tired. Eat something or get some sleep.");
            return;
        }

        int roll = context.Random.Next(silt.Sum(found => found.Share));
        (string item, int _, int most) = silt[0];

        foreach ((string Item, int Share, int Count) found in silt)
        {
            if ((roll -= found.Share) < 0)
            {
                (item, most) = (found.Item, found.Count);
                break;
            }
        }

        // What a full pack cannot take falls at their feet: turning it away would let a farmer pick what they wash up.
        int count = 1 + context.Random.Next(most);
        player.Energy -= effort;
        player.Do(PlayerAct.Using, 0.9f, "gold_pan");
        context.Give(player, item, count);
        context.State.World.Count("panned");
        skills.Practice(context, player, SkillKind.Mining, 5);
        context.Sound("splash", map.Id, water.X, water.Y);
        context.Effect("pan", map.Id, water.X + 0.5f, water.Y + 0.5f);
        context.Toast(player.Id, $"In the pan: {context.Catalog.Items[item].Name.ToLowerInvariant()} x{count}.");

        if (--glint.Left <= 0)
        {
            context.State.Glints.Remove(map.AreaAt(water));
        }
    }

    /// <inheritdoc />
    public bool Stirring(ISimContext context, string map, Cell water)
        => context.State.Shoals.TryGetValue(Area(context, map, water), out ShoalState? shoal) && Math.Abs(shoal.X - water.X) <= 1 && Math.Abs(shoal.Y - water.Y) <= 1;

    /// <inheritdoc />
    public void Take(ISimContext context, string map, Cell water)
    {
        if (Stirring(context, map, water) && --context.State.Shoals[Area(context, map, water)].Left <= 0)
        {
            context.State.Shoals.Remove(Area(context, map, water));
        }
    }

    private string Area(ISimContext context, string map, Cell water)
        => context.State.Maps.TryGetValue(map, out MapState? found) ? found.AreaAt(water) : map;

    // Water with ground to stand on beside it, so that a patch can always be reached with a cast.
    private List<Cell> Shore(Zone zone)
    {
        MapState map = zone.Map;
        return [.. zone.Cells
            .Where(cell => map.GroundAt(cell) == Ground.Water && ((Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)])
                .Any(beside => beside.X >= 0 && beside.Y >= 0 && beside.X < map.Width && beside.Y < map.Height && !map.IsBlocked(beside)))];
    }

    // A crown hangs over the water north of its trunk, where a ripple or a sparkle would go unseen.
    private List<Cell> Seen(MapState map, List<Cell> shore)
    {
        List<Cell> clear = [.. shore.Where(cell => !Enumerable.Range(1, 4).Any(below => Enumerable.Range(-1, 3)
            .Select(aside => new Cell(cell.X + aside, cell.Y + below))
            .Any(trunk => map.Contains(trunk) && map.ObjectAt(trunk) is { Kind: ObjectKind.Tree })))];
        return clear.Count > 0 ? clear : shore;
    }
}
