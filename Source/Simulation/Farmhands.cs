namespace Markwardt.TownSim;

/// <summary>The harvest golems, which gather what is ripe around them each morning.</summary>
internal interface IFarmhands
{
    /// <summary>Gathers the ripe crops within reach of every golem into its basket.</summary>
    /// <param name="context">The game, on the morning of the new day.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Farmhands : IFarmhands
{
    private readonly int reach = 2;
    private readonly int basket = 12;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject golem) in map.Objects.Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "harvest_golem" }).OrderBy(pair => pair.Key).ToList())
            {
                Cell at = map.CellAt(index);
                golem.Contents ??= [.. Enumerable.Repeat<ItemStack?>(null, basket)];

                for (int y = at.Y - reach; y <= at.Y + reach; y++)
                {
                    for (int x = at.X - reach; x <= at.X + reach; x++)
                    {
                        Gather(context, map, new Cell(x, y), golem.Contents);
                    }
                }

                context.Touch(map, at);
            }
        }
    }

    // A crop that does not fit in the basket is left standing for a farmer.
    private void Gather(ISimContext context, MapState map, Cell cell, List<ItemStack?> contents)
    {
        if (!map.Contains(cell) || map.SoilAt(cell) is not { Crop: { } crop } soil)
        {
            return;
        }

        CropInfo info = context.Catalog.Crops[crop];

        if (soil.Days < (soil.Harvested ? info.Regrow : info.Days) || !contents.Add(context.Catalog.Items[crop]))
        {
            return;
        }

        context.State.World.Count("harvest");
        soil.Days = 0;

        if (info.Regrow > 0)
        {
            soil.Harvested = true;
        }
        else
        {
            soil.Crop = null;
            soil.Fertilized = false;
            soil.Mulched = false;
            soil.Fed = false;
        }

        context.Touch(map, cell);
    }
}
