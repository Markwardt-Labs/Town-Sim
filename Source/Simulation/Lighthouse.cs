namespace Markwardt.TownSim;

/// <summary>The headland's lighthouse: the beacon lit each evening, and the glass that looks out from it.</summary>
internal interface ILighthouse
{
    /// <summary>Lights the beacon for tonight, using up fuel from the player's pack.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who is at the lighthouse door.</param>
    void Tend(ISimContext context, PlayerState player);

    /// <summary>Has a player look out through the glass, which tells tomorrow's weather and sky and which nights a ship passes.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who looks.</param>
    void Gaze(ISimContext context, PlayerState player);

    /// <summary>Tells whether a ship passes the coast in the night that ends a day. This is fixed by the world's seed, so the glass can foretell it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="day">The day whose night it is.</param>
    /// <returns>Whether one passes.</returns>
    bool ShipDue(ISimContext context, int day);

    /// <summary>Settles the night just gone: a ship that was guided in leaves something on the coast.</summary>
    /// <param name="context">The game, already on the new day.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Lighthouse(IBottles bottles) : ILighthouse
{
    private readonly int shipOdds = 3;
    private readonly float crateX = 22.5f;
    private readonly float crateY = 17.5f;

    /// <inheritdoc />
    public void Tend(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (world.BeaconLit)
        {
            context.Read(player, "Lighthouse", "The beacon is already burning for tonight.");
            return;
        }

        if (context.State.Phase != DayPhase.Evening)
        {
            context.Read(player, "Lighthouse", "The lamp is lit in the evening.");
            return;
        }

        if (Fuel(context, player) is not { } fuel)
        {
            context.Read(player, "Lighthouse", $"The lamp wants fuel: {string.Join(", or ", context.Catalog.Fuels.Select(fuel => $"{fuel.Value} {context.Catalog.Items[fuel.Key].Name.InSentence.Counted(fuel.Value)}"))}.");
            return;
        }

        player.Inventory.Remove(fuel.Item, fuel.Count);
        world.Kindle();
        context.Sound("beacon", player.Map, player.X, player.Y);
        context.Effect("heart", player.Map, player.X, player.Y - 1.2f);
        context.Announce($"{player.Name} lit the beacon on Gannet Head. Fishing will go well tomorrow, and a ship may come by in the night.");
    }

    /// <inheritdoc />
    public void Gaze(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;
        string weather = world.Forecast switch { Weather.Rain => "rain", Weather.Storm => "a storm", Weather.Snow => "snow", _ => "a clear sky" };
        string tonight = ShipDue(context, world.Day)
            ? world.BeaconLit ? "A sail is due tonight, and the beacon is lit to bring her in" : "A sail is due tonight: light the beacon, and she may leave something on the coast"
            : "No sail is expected tonight";
        string after = ShipDue(context, world.Day + 1) ? "one is expected the night after" : "none the night after";
        context.Read(player, "Looking Glass", $"Through the glass: tomorrow, {weather}, and {world.SkyTomorrow.Omen}. {tonight}; {after}.");
    }

    /// <inheritdoc />
    public bool ShipDue(ISimContext context, int day)
        => new Random(unchecked((context.State.World.Seed * 7919) + (day * 104729) + 3331)).Next(shipOdds) == 0;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        int night = world.Day - 1;

        if (world.BeaconDay != night || !ShipDue(context, night) || context.State.MapOf("coast") is not { } coast)
        {
            return;
        }

        // Nothing here fetches money, and one night in three is the most it can come to.
        Present gift = context.Catalog.ShipGifts[context.Random.Next(context.Catalog.ShipGifts.Count)];
        context.Drop(gift.Item, gift.Count * Math.Clamp((context.Active.Count() + 1) / 2, 1, 2), coast.Id, coast.Origin("coast").X + crateX, coast.Origin("coast").Y + crateY);
        bool bottle = bottles.Leave(context, coast.Id, coast.Origin("coast").X + crateX - 1, coast.Origin("coast").Y + crateY);
        world.Count("ships");
        context.Announce(bottle
            ? "A ship found her way in by the beacon and left a crate and a bottle on the coast."
            : "A ship found her way in by the beacon and left a crate on the coast.");
    }

    private (string Item, int Count)? Fuel(ISimContext context, PlayerState player)
    {
        if (player.Held is { } held && context.Catalog.Fuels.TryGetValue(held, out int needed) && player.Inventory.CountOf(held) >= needed)
        {
            return (held, needed);
        }

        foreach ((string item, int count) in context.Catalog.Fuels)
        {
            if (player.Inventory.CountOf(item) >= count)
            {
                return (item, count);
            }
        }

        return null;
    }
}
