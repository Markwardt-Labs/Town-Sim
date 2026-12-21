namespace Markwardt.TownSim;

/// <summary>Lit bombs, which break rocks and growth and hurt whatever is near.</summary>
internal interface IBombs
{
    /// <summary>Sets a bomb from the player's pack on a tile, if the tile can take one.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map they are on.</param>
    /// <param name="target">The tile.</param>
    /// <param name="item">The bomb being thrown.</param>
    void Light(ISimContext context, PlayerState player, MapState map, Cell target, string item = "bomb");

    /// <summary>Burns the fuses down and sets off those that are out.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The seconds passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed class Bombs(IQuarry quarry, ICombat combat, IPastimes pastimes) : IBombs
{
    private readonly float radius = 2.3f;

    /// <inheritdoc />
    public void Light(ISimContext context, PlayerState player, MapState map, Cell target, string item = "bomb")
    {
        if (map.Id == "reef")
        {
            context.Toast(player.Id, "A fuse will not burn under the sea.");
            return;
        }

        // Never indoors, where there is nothing to break but each other. A cave of ore is another matter.
        if (map.IsIndoors && !map.Id.IsUnderground && map.Id != "seacave")
        {
            context.Toast(player.Id, "There is nothing in here that needs blowing up.");
            return;
        }

        if (map.IsBlocked(target))
        {
            context.Toast(player.Id, "Set it down on open ground beside what you want to break.");
            return;
        }

        if (context.State.Bombs.Any(bomb => bomb.Map == map.Id && bomb.X == target.X && bomb.Y == target.Y) || !player.Inventory.Remove(item))
        {
            return;
        }

        context.State.Bombs.Add(new BombState { Id = context.State.World.NextId++, Map = map.Id, X = target.X, Y = target.Y, Fuse = 2, Owner = player.Id, Kind = item });
        context.Sound("fuse", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        foreach (BombState bomb in context.State.Bombs.ToList())
        {
            bomb.Fuse -= seconds;

            if (bomb.Fuse <= 0)
            {
                context.State.Bombs.Remove(bomb);
                Explode(context, bomb);
            }
        }
    }

    private void Explode(ISimContext context, BombState bomb)
    {
        if (!context.State.Maps.TryGetValue(bomb.Map, out MapState? map))
        {
            return;
        }

        PlayerState? owner = context.State.Players.GetValueOrDefault(bomb.Owner);
        float x = bomb.X + 0.5f;
        float y = bomb.Y + 0.5f;
        context.Effect("blast", map.Id, x, y);
        context.Sound("blast", map.Id, x, y);

        // A demolitionist packs a charge that reaches a tile further.
        float reach = radius + (owner?.Perks.Contains("demolitionist") == true ? 1 : 0) + context.Bonus(owner, GearEffect.BombReach);

        for (int row = bomb.Y - (int)reach; row <= bomb.Y + (int)reach; row++)
        {
            for (int column = bomb.X - (int)reach; column <= bomb.X + (int)reach; column++)
            {
                Cell cell = new(column, row);

                if (MathF.Sqrt(((column - bomb.X) * (column - bomb.X)) + ((row - bomb.Y) * (row - bomb.Y))) > reach || map.ObjectAt(cell) is not { } found)
                {
                    continue;
                }

                // Only rock, wild growth and urns give way: nothing the players built or planted is touched.
                switch (found.Kind)
                {
                    case ObjectKind.Rock or ObjectKind.Ore:
                        quarry.Break(context, owner, map, cell, found);
                        break;
                    case ObjectKind.Figure:
                        pastimes.Topple(context, map, cell);
                        break;
                    case ObjectKind.Urn:
                        combat.Smash(context, owner, map, cell);
                        break;
                    case ObjectKind.Weed or ObjectKind.Bush:
                        map.Objects.Remove(map.Index(cell));
                        context.Touch(map, cell);
                        (string item, int count) = found switch { { Item: "tall_grass" } => ("hay", 1), { Item: "kelp" } => ("kelp", 1), { Kind: ObjectKind.Bush } => ("fiber", 3), _ => ("fiber", 1) };
                        context.Drop(item, count, map.Id, column + 0.5f, row + 0.7f);

                        if (item == "hay")
                        {
                            context.State.World.Count("mown");
                        }

                        break;
                }
            }
        }

        if (context.Catalog.Coatings.FirstOrDefault(coating => coating.IsBomb && coating.Item == bomb.Kind) is { } sphere)
        {
            combat.Blast(context, owner, map.Id, x, y, reach, sphere.Status);
            return;
        }

        combat.Blast(context, owner, map.Id, x, y, reach);
    }
}
