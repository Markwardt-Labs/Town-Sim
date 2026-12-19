namespace Markwardt.TownSim;

/// <summary>Finds room for what turns up out of doors, such as forage, ore and dig spots, away from anything that would be in the way.</summary>
internal interface ILanding
{
    /// <summary>Puts things down on open ground of an area.</summary>
    /// <param name="context">The game.</param>
    /// <param name="zone">The area.</param>
    /// <param name="count">How many to put down at most.</param>
    /// <param name="make">Makes each one.</param>
    /// <param name="clustered">Whether they lie close together rather than all over the area.</param>
    /// <returns>How many were put down.</returns>
    int Place(ISimContext context, Zone zone, int count, Func<MapObject> make, bool clustered = false);
}

/// <inheritdoc />
internal sealed class Landing : ILanding
{
    private readonly int spread = 3;

    /// <inheritdoc />
    public int Place(ISimContext context, Zone zone, int count, Func<MapObject> make, bool clustered = false)
    {
        MapState map = zone.Map;
        int placed = 0;
        Cell? anchor = null;
        // The summit's own chest comes back to its spot, which nothing else may take.
        Cell? summit = map.TryPlace(zone.Id, "summit", out Cell top) ? top : null;

        for (int attempt = 0; attempt < count * 40 && placed < count; attempt++)
        {
            Cell? picked = anchor is { } center
                ? new Cell(center.X + context.Random.Next(-spread, spread + 1), center.Y + context.Random.Next(-spread, spread + 1))
                : zone.Pick(context.Random, 2);

            if (picked is not { } cell)
            {
                break;
            }

            if (anchor is not null && (!map.Contains(cell) || map.AreaAt(cell) != zone.Id))
            {
                continue;
            }

            Ground ground = map.GroundAt(cell);
            // A beach is where things wash up on the coast, Gull Isle and Corsair Cove; elsewhere sand is a bank or a path, left clear. The sea cave floor is wet rock.
            bool open = ground is Ground.Grass or Ground.Alpine or Ground.Cave or Ground.Mud or Ground.Dune or Ground.Sandstone or Ground.Plating or Ground.Snow or Ground.Seabed or Ground.Ash or Ground.Heath or Ground.Shingle or Ground.Tuff
                || (ground == Ground.Sand && zone.Id is "coast" or "isle" or "corsair")
                || (ground == Ground.Brine && zone.Id == "seacave");

            if (open && !map.BesidePool(cell) && !map.BesideVent(cell) && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && map.BuildingAt(cell) is null
                && cell != summit && !map.IsReserved(cell) && !context.State.IsWayThrough(map, cell)
                // Nothing lands on anyone, even across the lava.
                && !context.Occupied(map, cell))
            {
                map.Objects[map.Index(cell)] = make();
                context.Touch(map, cell);
                placed++;

                if (clustered)
                {
                    anchor ??= cell;
                }
            }
        }

        return placed;
    }
}
