namespace Markwardt.TownSim;

/// <summary>The raised stones that carry a farmer from one to another.</summary>
internal interface IWaystones
{
    /// <summary>Carries a player standing by a waystone to another.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map of the stone gone to.</param>
    /// <param name="stone">The tile of the stone gone to.</param>
    void Travel(ISimContext context, PlayerState player, string map, Cell stone);
}

/// <inheritdoc />
internal sealed class Waystones(IActions actions) : IWaystones
{
    /// <inheritdoc />
    public void Travel(ISimContext context, PlayerState player, string map, Cell stone)
    {
        // The destination must be another stone, and the player must have one under their hand.
        if (player.Activity != PlayerActivity.Idle || player.Conversation is not null || !context.State.Maps.TryGetValue(map, out MapState? target)
            || target.ObjectAt(stone) is not { Kind: ObjectKind.Placed, Item: "waystone" }
            || !context.State.Waystones().Any(near => near.Map == player.Map && (near.Map != map || near.Cell != stone)
                && MathF.Abs(near.Cell.X + 0.5f - player.X) <= 3 && MathF.Abs(near.Cell.Y + 0.5f - player.Y) <= 3))
        {
            return;
        }

        Cell[] beside = [new(stone.X, stone.Y + 1), new(stone.X - 1, stone.Y), new(stone.X + 1, stone.Y), new(stone.X, stone.Y - 1)];
        Cell? arrive = beside.Cast<Cell?>().FirstOrDefault(cell => !target.IsBlocked(cell!.Value));

        if (arrive is null)
        {
            context.Toast(player.Id, "Something is crowding that stone.");
            return;
        }

        context.Effect("leaf", player.Map, player.X, player.Y - 0.5f);
        actions.Travel(context, player, map, arrive);
        context.Effect("leaf", player.Map, player.X, player.Y - 0.5f);
    }
}
