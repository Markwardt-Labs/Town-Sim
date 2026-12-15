namespace Markwardt.TownSim;

/// <summary>Flowers that bloom side by side and bring up something rarer beside them.</summary>
internal interface ICrossBreeding
{
    /// <summary>Gives the blooming pairs on each farmed map their chance to bring up a new flower overnight.</summary>
    /// <param name="context">The game, on the morning of the new day.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class CrossBreeding : ICrossBreeding
{
    private readonly int odds = 5;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        List<CropInfo> hybrids = [.. context.Catalog.Crops.Values.Where(crop => crop.IsHybrid)];

        foreach (MapState map in context.State.Maps.Values.Where(map => map.Soil.Count > 0).ToList())
        {
            List<(Cell Cell, CropInfo Flower)> nurseries = Nurseries(context, map, hybrids);

            // One new flower a night is the most a map brings up, however many pairs are planted.
            if (nurseries.Count > 0 && context.Random.Next(odds) == 0)
            {
                (Cell cell, CropInfo flower) = nurseries[context.Random.Next(nurseries.Count)];
                Raise(context, map, cell, flower);
            }
        }
    }

    // Every bare tilled tile beside a blooming pair, with what that pair would bring up there.
    private List<(Cell Cell, CropInfo Flower)> Nurseries(ISimContext context, MapState map, IReadOnlyList<CropInfo> hybrids)
    {
        List<(Cell Cell, CropInfo Flower)> found = [];

        foreach (int index in map.Soil.Keys.Order())
        {
            Cell first = map.CellAt(index);

            if (Bloom(context, map, first) is not { } one)
            {
                continue;
            }

            // Looking only right and down meets each pair once.
            foreach (Cell second in (Cell[])[new(first.X + 1, first.Y), new(first.X, first.Y + 1)])
            {
                if (Bloom(context, map, second) is not { } other
                    || hybrids.FirstOrDefault(hybrid => one != other && hybrid.Parents.Contains(one) && hybrid.Parents.Contains(other)
                        // Out of doors a cross comes up only in its own season, as its parents did.
                        && (map.Id == "greenhouse" || context.State.World.Heated || hybrid.Seasons.Contains(context.State.World.Season))) is not { } child)
                {
                    continue;
                }

                found.AddRange(Beside(first).Concat(Beside(second))
                    .Where(cell => map.SoilAt(cell) is { Crop: null } && map.ObjectAt(cell) is null)
                    .Select(cell => (cell, child)));
            }
        }

        return found;
    }

    private IEnumerable<Cell> Beside(Cell cell)
        => [new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)];

    private string? Bloom(ISimContext context, MapState map, Cell cell)
        => map.SoilAt(cell) is { Crop: { } crop } soil && soil.Ripe(context.Catalog.Crops[crop]) ? crop : null;

    private void Raise(ISimContext context, MapState map, Cell cell, CropInfo flower)
    {
        SoilState soil = map.SoilAt(cell)!;
        soil.Crop = flower.Id;
        soil.Days = flower.Days;
        soil.Harvested = false;
        soil.Fed = false;
        context.Touch(map, cell);
        string place = map.Id == "greenhouse" ? "in the greenhouse" : "on the farm";

        if (context.State.World.Hybrids.Add(flower.Id))
        {
            context.State.World.Count("hybrids");
            context.Announce($"A flower nobody has seen before has come up {place}: {flower.Name}!");
        }
        else
        {
            context.Toast(null, $"{flower.Name.OpeningWithArticle} has come up {place}.");
        }
    }
}
