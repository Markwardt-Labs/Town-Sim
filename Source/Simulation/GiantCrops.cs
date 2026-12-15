namespace Markwardt.TownSim;

/// <summary>Crops that grow into one another, and are felled with an axe.</summary>
internal interface IGiantCrops
{
    /// <summary>Gives each ripe square of nine on a map its chance to grow enormous overnight.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The farm.</param>
    void Sprout(ISimContext context, MapState map);

    /// <summary>Takes a swing at a giant crop.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who swings.</param>
    /// <param name="map">The map.</param>
    /// <param name="part">The tile struck.</param>
    /// <param name="power">How much the swing takes off it.</param>
    void Chop(ISimContext context, PlayerState player, MapState map, MapObject part, int power);
}

/// <inheritdoc />
internal sealed class GiantCrops(ISkills skills) : IGiantCrops
{
    private readonly HashSet<string> able = ["cauliflower", "melon", "pumpkin"];

    /// <inheritdoc />
    public void Sprout(ISimContext context, MapState map)
    {
        foreach (int index in map.Soil.Keys.Order().ToList())
        {
            Cell corner = map.CellAt(index);
            List<Cell> square = [.. from y in Enumerable.Range(corner.Y, 3) from x in Enumerable.Range(corner.X, 3) select new Cell(x, y)];

            if (corner.X + 2 >= map.Width || map.SoilAt(corner) is not { Crop: { } crop } || !able.Contains(crop)
                || !square.All(cell => map.SoilAt(cell) is { Harvested: false } soil && soil.Crop == crop && soil.Days >= context.Catalog.Crops[crop].Days && map.ObjectAt(cell) is null && !context.Occupied(map, cell) && !context.State.IsDoorway(map, cell)))
            {
                continue;
            }

            // A well fed patch is the likelier to run to size.
            int odds = square.All(cell => map.SoilAt(cell)!.Fertilized) ? 4 : 10;

            if (context.Random.Next(odds) != 0)
            {
                continue;
            }

            int anchor = map.Index(new Cell(corner.X + 1, corner.Y + 2));

            foreach (Cell cell in square)
            {
                int part = map.Index(cell);
                map.Soil.Remove(part);
                map.Objects[part] = new MapObject { Kind = ObjectKind.GiantCrop, Item = crop, Health = part == anchor ? 8 : 0, Yield = anchor };
            }

            context.Touch(map);
            context.Announce($"A giant {context.Catalog.Items[crop].Name.ToLowerInvariant()} has grown {(map.Id == "greenhouse" ? "in the greenhouse" : "on the farm")}! Fell it with an axe.");
        }
    }

    /// <inheritdoc />
    public void Chop(ISimContext context, PlayerState player, MapState map, MapObject part, int power)
    {
        if (!map.Objects.TryGetValue(part.Yield, out MapObject? heart) || heart.Kind != ObjectKind.GiantCrop)
        {
            return;
        }

        Cell anchor = map.CellAt(part.Yield);
        context.Sound("chop", map.Id, anchor.X, anchor.Y);
        context.Effect("leaf", map.Id, anchor.X + 0.5f, anchor.Y - 0.5f);
        heart.Health -= power;
        context.Touch(map, anchor);

        if (heart.Health > 0)
        {
            return;
        }

        foreach (int index in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.GiantCrop && pair.Value.Yield == part.Yield).Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(index);
        }

        context.Touch(map);
        int count = context.Random.Next(15, 22);

        // The pile is split so that a pack with little room can still take some of it.
        for (int dropped = 0; dropped < count; dropped += 3)
        {
            context.Drop(part.Item, Math.Min(3, count - dropped), map.Id, anchor.X + (dropped % 9 / 3) - 0.5f, anchor.Y - 1 + (dropped / 9) + 0.5f);
        }

        context.State.World.Count("harvest", count);
        context.State.World.Count("giant");
        skills.Practice(context, player, SkillKind.Farming, 40);
    }
}
