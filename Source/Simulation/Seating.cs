namespace Markwardt.TownSim;

/// <summary>Sitting down on a bench, a chair or a blanket, and the little rest it gives.</summary>
internal interface ISeating
{
    /// <summary>Sits a farmer on the seat at a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map they are on.</param>
    /// <param name="target">The tile.</param>
    /// <returns>False when there is no seat there.</returns>
    bool Sit(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Lets time pass for whoever is sitting.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, PlayerState player, float seconds);

    /// <summary>Gets a farmer back on their feet.</summary>
    /// <param name="player">The farmer.</param>
    void Rise(PlayerState player);
}

/// <inheritdoc />
internal sealed class Seating(IDaydreams daydreams, IPicnics picnics) : ISeating
{
    private readonly int energy = 20;
    private readonly int health = 10;
    private readonly float settling = 5;

    /// <inheritdoc />
    public bool Sit(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map.ObjectAt(target) is not { Kind: ObjectKind.Placed } found || !found.Item.IsSeat)
        {
            return false;
        }

        if (context.Active.Any(other => other != player && other.Map == player.Map && other.Activity == PlayerActivity.Sitting && other.Seat == target))
        {
            context.Toast(player.Id, "Somebody is sitting there.");
            return true;
        }

        player.Mounted = false;
        player.Moving = false;
        player.Facing = Direction.Down;
        player.Activity = PlayerActivity.Sitting;
        player.ActivitySeconds = settling;
        // The farmer stays standing where they were as far as walls go, so that getting up never leaves them inside the chair.
        player.Seat = target;
        context.Sound("pick", player.Map, player.X, player.Y);
        return true;
    }

    /// <inheritdoc />
    public void Update(ISimContext context, PlayerState player, float seconds)
    {
        // The seat may have been taken up from under them, or a charm may have carried them off it.
        if (player.Seat is not { } seat || !context.State.Maps.TryGetValue(player.Map, out MapState? map) || map.ObjectAt(seat) is not { Kind: ObjectKind.Placed } found || !found.Item.IsSeat
            || MathF.Abs(seat.X + 0.5f - player.X) > 2.5f || MathF.Abs(seat.Y + 0.5f - player.Y) > 2.7f)
        {
            Rise(player);
            return;
        }

        bool settling = player.ActivitySeconds > 0;
        player.ActivitySeconds = MathF.Max(0, player.ActivitySeconds - seconds);

        if (player.ActivitySeconds > 0)
        {
            return;
        }

        if (settling)
        {
            picnics.Help(context, player, map, seat, found);
        }

        daydreams.Gaze(context, player, map);
        // One rest in each part of a day, and none is used up while there is nothing to mend.
        int part = (context.State.World.Day * 3) + (int)context.State.Phase + 1;

        if (player.Rested == part || (player.Energy >= player.MaxEnergy && player.Health >= player.MaxHealth))
        {
            return;
        }

        int before = player.Energy;
        player.Energy = Math.Min(player.MaxEnergy, player.Energy + energy);
        player.Health = Math.Min(player.MaxHealth, player.Health + health);
        player.Rested = part;

        if (player.Energy > before)
        {
            context.Effect("mend", player.Map, seat.X + 0.5f, seat.Y - 0.8f, player.Energy - before);
        }

        context.Toast(player.Id, found.Item == "hammock" ? "A good doze. You feel a little rested." : "A good sit. You feel a little rested.");
    }

    /// <inheritdoc />
    public void Rise(PlayerState player)
    {
        if (player.Activity == PlayerActivity.Sitting)
        {
            player.Activity = PlayerActivity.Idle;
            player.ActivitySeconds = 0;
            player.Seat = null;
        }
    }
}
