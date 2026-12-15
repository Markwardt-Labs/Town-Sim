namespace Markwardt.TownSim;

/// <summary>Getting on and off the horse and the steam vehicles, and the coal and work of those that are driven.</summary>
internal interface IMotors
{
    /// <summary>Gets a farmer onto what they ride, or off it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who.</param>
    /// <returns>The sound of getting on, or null when nothing was boarded.</returns>
    string? Mount(ISimContext context, PlayerState player);

    /// <summary>Chooses what a farmer gets on, changing over at once when they are already aboard something.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who.</param>
    /// <param name="ride">"horse", a vehicle, or empty for the one after the present choice.</param>
    void Pick(ISimContext context, PlayerState player, string ride);

    /// <summary>Keeps the boiler of what a farmer drives fed, does its work and sets down whoever has stopped flying.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who.</param>
    /// <param name="seconds">The time that has passed.</param>
    /// <param name="heading">The way they are steering, zero when they are not.</param>
    void Update(ISimContext context, PlayerState player, float seconds, (float X, float Y) heading);
}

/// <inheritdoc />
internal sealed class Motors(IMovement movement, IActions actions, ICombat combat) : IMotors
{
    private readonly float blow = 0.35f;
    private readonly int bite = 18;
    private readonly HashSet<string> aloft = [];
    private readonly HashSet<string> dry = [];
    private readonly Dictionary<string, float> timers = [];

    /// <inheritdoc />
    public string? Mount(ISimContext context, PlayerState player)
    {
        if (player.Mounted)
        {
            Dismount(context, player);
            return null;
        }

        List<string> rides = Owned(context);

        if (rides.Count == 0)
        {
            context.Toast(player.Id, "You have no horse. The carpenter can build a stable.");
            return null;
        }

        string ride = rides.Contains(player.Ride) ? player.Ride : rides[0];
        VehicleInfo? vehicle = context.Catalog.Vehicle(ride);
        MapState map = context.State.Maps[player.Map];

        if (player.Map == "reef")
        {
            context.Toast(player.Id, vehicle is null ? "A horse is no diver." : "Nothing will run down here.");
            return null;
        }

        if (map.IsIndoors && !(ride == "strider" && player.Map.IsUnderground))
        {
            context.Toast(player.Id, vehicle is null ? "The horse will not come in here." : $"There is no room for {vehicle.Mention} in here.");
            return null;
        }

        if (player.Activity != PlayerActivity.Idle || player.Conversation is not null || player.Afloat)
        {
            return null;
        }

        // Nothing lifts on a cold boiler.
        if (ride == "gyrocopter" && !Fuelled(player))
        {
            context.Toast(player.Id, "The gyrocopter wants coal before it will lift.");
            return null;
        }

        player.Ride = ride;
        player.Mounted = true;
        dry.Remove(player.Id);
        timers[player.Id] = 0;
        return ride switch { "horse" => "horse", "gyrocopter" => "gust", _ => "huff" };
    }

    /// <inheritdoc />
    public void Pick(ISimContext context, PlayerState player, string ride)
    {
        List<string> rides = Owned(context);

        if (rides.Count == 0 || (ride.Length > 0 && !rides.Contains(ride)))
        {
            return;
        }

        string chosen = ride.Length > 0 ? ride : rides[(rides.IndexOf(player.Ride) + 1) % rides.Count];

        if (chosen == player.Ride && player.Mounted)
        {
            return;
        }

        bool aboard = player.Mounted;

        if (aboard && !Dismount(context, player))
        {
            return;
        }

        player.Ride = chosen;

        if (aboard && Mount(context, player) is { } sound)
        {
            context.Sound(sound, player.Map, player.X, player.Y);
            return;
        }

        context.Toast(player.Id, $"You will take {context.Catalog.Vehicle(chosen)?.Mention ?? "the horse"} next.");
    }

    /// <inheritdoc />
    public void Update(ISimContext context, PlayerState player, float seconds, (float X, float Y) heading)
    {
        if (!context.State.Maps.TryGetValue(player.Map, out MapState? map))
        {
            return;
        }

        if (player.Flying)
        {
            aloft.Add(player.Id);
        }
        else if (aloft.Remove(player.Id) && !player.Afloat && player.Activity != PlayerActivity.Sitting)
        {
            // Whatever put an end to the flight, nobody is left standing in a tree.
            (player.X, player.Y) = movement.Move(map, player.X, player.Y, 0, 0, close: true);
        }

        if (player.Driving is not { } id || context.Catalog.Vehicle(id) is not { Fuel: > 0 } vehicle
            || player.Activity != PlayerActivity.Idle || player.Conversation is not null || player.InMenu)
        {
            return;
        }

        bool steering = heading.X != 0 || heading.Y != 0;

        switch (id)
        {
            case "gyrocopter":
                Fly(context, player, map, vehicle, seconds);
                break;
            case "tractor" when steering:
                Plough(context, player, map, vehicle);
                break;
            case "strider" when steering:
                Stride(context, player, map, vehicle, seconds);
                break;
        }
    }

    private List<string> Owned(ISimContext context)
        => [.. context.State.World.Projects.Contains("stable") ? ["horse"] : (string[])[], .. context.Catalog.Vehicles.Select(vehicle => vehicle.Id).Where(context.State.World.Vehicles.Contains)];

    private bool Dismount(ISimContext context, PlayerState player)
    {
        if (player.Flying && !movement.Fits(context.State.Maps[player.Map], player.X, player.Y, close: true))
        {
            context.Toast(player.Id, "Set down over open ground.");
            return false;
        }

        player.Mounted = false;
        return true;
    }

    private bool Fuelled(PlayerState player)
        => player.Steam > 0 || player.Inventory.CountOf("coal") > 0;

    // One piece of work, or one second aloft, comes out of the boiler, which takes another lump when it is empty.
    private void Burn(PlayerState player, VehicleInfo vehicle)
    {
        if (player.Steam <= 0 && player.Inventory.Remove("coal"))
        {
            player.Steam = vehicle.Fuel;
        }

        player.Steam = Math.Max(0, player.Steam - 1);
    }

    // Told once, not at every turn of the wheels.
    private void Starve(ISimContext context, PlayerState player, string text)
    {
        if (dry.Add(player.Id))
        {
            context.Toast(player.Id, text);
        }
    }

    private void Fly(ISimContext context, PlayerState player, MapState map, VehicleInfo vehicle, float seconds)
    {
        if (!Fuelled(player))
        {
            Starve(context, player, "Out of coal. You glide on until there is ground to set down on.");

            if (movement.Fits(map, player.X, player.Y, close: true))
            {
                player.Mounted = false;
            }

            return;
        }

        dry.Remove(player.Id);
        float aired = timers.GetValueOrDefault(player.Id) + seconds;

        if (aired >= 1)
        {
            aired -= 1;
            Burn(player, vehicle);
        }

        timers[player.Id] = aired;
    }

    // Three abreast, under the wheels and just ahead of them.
    private void Plough(ISimContext context, PlayerState player, MapState map, VehicleInfo vehicle)
    {
        (int faceX, int faceY) = player.Facing switch { Direction.Left => (-1, 0), Direction.Right => (1, 0), Direction.Up => (0, -1), _ => (0, 1) };
        Cell under = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));

        for (int ahead = 0; ahead <= 1; ahead++)
        {
            for (int side = -1; side <= 1; side++)
            {
                Cell cell = new(under.X + (faceX * ahead) + (side * faceY), under.Y + (faceY * ahead) + (side * faceX));

                if (!Fuelled(player))
                {
                    Starve(context, player, "The tractor is out of coal. It will roll, but not work.");
                    return;
                }

                if (actions.Farm(context, player, map, cell))
                {
                    dry.Remove(player.Id);
                    Burn(player, vehicle);
                }
            }
        }
    }

    // A blow of the brass fists at whatever is in the way, a few times a second.
    private void Stride(ISimContext context, PlayerState player, MapState map, VehicleInfo vehicle, float seconds)
    {
        float wait = timers.GetValueOrDefault(player.Id) - seconds;

        if (wait > 0)
        {
            timers[player.Id] = wait;
            return;
        }

        timers[player.Id] = blow;

        if (!Fuelled(player))
        {
            Starve(context, player, "The strider is out of coal. It will walk, but not work.");
            return;
        }

        float reach = 0.4f;
        Cell[] ahead = player.Facing switch
        {
            Direction.Left => Column(player.X - 0.3f - reach, player.Y),
            Direction.Right => Column(player.X + 0.3f + reach, player.Y),
            Direction.Up => Row(player.X, player.Y - 0.3f - reach),
            _ => Row(player.X, player.Y + 0.15f + reach),
        };
        bool worked = false;

        foreach (Cell cell in ahead.Distinct())
        {
            worked |= actions.Clear(context, player, map, cell);
        }

        if (context.State.Enemies.Any(enemy => enemy.Map == player.Map && MathF.Abs(enemy.X - player.X) < 1.6f && MathF.Abs(enemy.Y - player.Y) < 1.6f))
        {
            combat.Strike(context, player, bite + player.Level(SkillKind.Combat));
            worked = true;
        }

        if (worked)
        {
            dry.Remove(player.Id);
            Burn(player, vehicle);
        }
    }

    private Cell[] Column(float x, float y)
        => [new((int)MathF.Floor(x), (int)MathF.Floor(y - 0.3f)), new((int)MathF.Floor(x), (int)MathF.Floor(y + 0.15f))];

    private Cell[] Row(float x, float y)
        => [new((int)MathF.Floor(x - 0.3f), (int)MathF.Floor(y)), new((int)MathF.Floor(x + 0.3f), (int)MathF.Floor(y))];
}
