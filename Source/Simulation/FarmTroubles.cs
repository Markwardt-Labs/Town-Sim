namespace Markwardt.TownSim;

/// <summary>What goes wrong in the fields overnight now and then, and the scarecrows, birds and sprinklers that turn it away.</summary>
internal interface IFarmTroubles
{
    /// <summary>Lets a trouble visit the farm on a morning that suits it, once the weather is settled and the beds are watered.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Tells whether anything the farm keeps about would turn a trouble away from a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="farm">The farm.</param>
    /// <param name="trouble">The trouble.</param>
    /// <param name="at">The tile.</param>
    /// <returns>True when a ward stands within reach.</returns>
    bool Warded(ISimContext context, MapState farm, FarmTroubleInfo trouble, Cell at);
}

/// <inheritdoc />
internal sealed class FarmTroubles : IFarmTroubles
{
    private readonly int firstDay = 6;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Day < firstDay || context.State.MapOf("settlement") is not { } farm)
        {
            return;
        }

        List<(int Index, SoilState Soil)> plants = [.. farm.Soil.Where(pair => pair.Value.Crop is { } crop && (world.Heated || context.Catalog.Crops[crop].Seasons.Contains(world.Season))).Select(pair => (pair.Key, pair.Value))];

        if (plants.Count == 0)
        {
            return;
        }

        foreach (FarmTroubleInfo trouble in context.Catalog.FarmTroubles.Where(found => found.Seasons.Contains(world.Season) && (found.Weathers.Count == 0 || found.Weathers.Contains(world.Weather))))
        {
            if (context.Random.Next(100) >= trouble.Chance)
            {
                continue;
            }

            int harmed = 0;
            int turned = 0;

            foreach ((int index, SoilState soil) in plants)
            {
                if (context.Random.Next(100) >= (context.Active.Any(keeper => keeper.Perks.Contains("wardkeeper")) ? trouble.Share * 2 / 3 : trouble.Share))
                {
                    continue;
                }

                if (Warded(context, farm, trouble, farm.CellAt(index)))
                {
                    turned++;
                    continue;
                }

                harmed++;
                Hurt(trouble, soil);
            }

            if (harmed > 0)
            {
                world.Count("trouble_days");
                world.Count("trouble_hits", harmed);
                world.Count(trouble.Total, harmed);
                context.Touch(farm);
                context.Announce(trouble.Harm);
            }
            else if (turned > 0)
            {
                world.Count("troubles_turned");
                context.Announce(trouble.Turned);
            }

            return;
        }
    }

    /// <inheritdoc />
    public bool Warded(ISimContext context, MapState farm, FarmTroubleInfo trouble, Cell at)
        => trouble.Wards.Any(ward => ward.StartsWith("pet:", StringComparison.Ordinal)
            ? context.State.Pets.Any(pet => pet.Kind == ward["pet:".Length..])
            : Stands(farm, ward, at, trouble.Reach));

    // Looked for on the tiles about, since every plant asks and a settlement holds thousands of things.
    private bool Stands(MapState farm, string ward, Cell at, int reach)
    {
        for (int y = Math.Max(0, at.Y - reach); y <= Math.Min(farm.Height - 1, at.Y + reach); y++)
        {
            for (int x = Math.Max(0, at.X - reach); x <= Math.Min(farm.Width - 1, at.X + reach); x++)
            {
                if (farm.Objects.TryGetValue(farm.Index(new Cell(x, y)), out MapObject? found) && found.Item == ward)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void Hurt(FarmTroubleInfo trouble, SoilState soil)
    {
        switch (trouble.Effect)
        {
            case TroubleEffect.Eat:
                (soil.Crop, soil.Days, soil.Harvested, soil.Fed) = (null, 0, false, false);
                break;
            case TroubleEffect.Stunt:
                soil.Days = Math.Max(0, soil.Days - trouble.Setback);
                break;
            default:
                soil.Watered = false;
                break;
        }
    }
}
