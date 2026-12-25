namespace Markwardt.TownSim;

/// <summary>The ferries and caravans that carry players, and anyone waiting with them, between the stops of the valley.</summary>
internal interface ITravel
{
    /// <summary>Sets a post down at every stop that has somewhere to go, whose map exists and has none. A stop has somewhere to go once it is open and so is another of its kind. Also puts up the caravan master's stall in the dunes once she lives in the valley.</summary>
    /// <param name="context">The game.</param>
    void Lay(ISimContext context);

    /// <summary>Opens the stop a player is looking at, if there is a post on the tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="cell">The tile.</param>
    /// <returns>True when a post was there to be opened.</returns>
    bool Interact(ISimContext context, PlayerState player, Cell cell);

    /// <summary>Takes a player, with everyone waiting at the stop near enough, to another stop.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player who rides, standing at a stop.</param>
    /// <param name="destination">The identifier of the stop to go to.</param>
    void Ride(ISimContext context, PlayerState player, string destination);

    /// <summary>Has a player wait at the stop they are looking at to be taken along, or stop waiting.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="waiting">True to wait.</param>
    void Wait(ISimContext context, PlayerState player, bool waiting);

    /// <summary>Hands the keeper of the stop being looked at what they asked for, once, for a reward.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Deliver(ISimContext context, PlayerState player);

    /// <summary>Clears who waits, and sets out the day's beasts at the far stops.</summary>
    /// <param name="context">The game, on the morning of the new day.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Travel(IActions actions, ICombat combat) : ITravel
{
    private readonly float reach = 3;
    private readonly float party = 6;

    /// <inheritdoc />
    public void Lay(ISimContext context)
    {
        Stall(context);

        foreach (StopInfo stop in context.Catalog.Stops)
        {
            if (!context.State.Maps.TryGetValue(stop.Map, out MapState? map) || map.Places.ContainsKey(Mark(stop)) || !Routed(context, stop) || !Where(map, stop.Place, out Cell near))
            {
                continue;
            }

            if (Site(context, map, near) is not { } post)
            {
                continue;
            }

            map.Objects[map.Index(post)] = new MapObject { Kind = ObjectKind.Scenery, Item = stop.Kind == StopKind.Ferry ? "ferry_post" : "caravan_wagon", Health = 1, Text = stop.Id };
            map.Places[Mark(stop)] = post;
            context.Touch(map, post);
        }
    }

    /// <inheritdoc />
    public bool Interact(ISimContext context, PlayerState player, Cell cell)
    {
        if (!context.State.Maps.TryGetValue(player.Map, out MapState? map) || map.ObjectAt(cell) is not { Kind: ObjectKind.Scenery, Item: "ferry_post" or "caravan_wagon", Text: { Length: > 0 } id }
            || context.Catalog.Stops.FirstOrDefault(known => known.Id == id) is not { } stop || !Near(player, map, stop) || player.Activity != PlayerActivity.Idle || player.Conversation is not null)
        {
            return false;
        }

        context.Show(player, new SimEvent { Kind = SimEventKind.OpenStop, Player = player.Id, Map = player.Map, X = cell.X, Y = cell.Y, Text = stop.Id });
        return true;
    }

    /// <inheritdoc />
    public void Ride(ISimContext context, PlayerState player, string destination)
    {
        GameState state = context.State;

        if (Here(context, player) is not { } from || context.Catalog.Stops.FirstOrDefault(known => known.Id == destination) is not { } to || to.Kind != from.Kind || to.Id == from.Id
            || !state.Maps.TryGetValue(from.Map, out MapState? origin) || !Near(player, origin, from) || player.Activity != PlayerActivity.Idle || player.Conversation is not null || player.Flying)
        {
            return;
        }

        // Whoever is stranded where nobody walks home from can always take the skiff back, whatever the hour or the weather.
        bool skiff = from.Back == to.Id;

        if (!skiff && !state.ServiceOf(from).Running)
        {
            context.Refuse(player, state.ServiceOf(from).Words);
            return;
        }

        if (state.Barred(to) is { } barred)
        {
            context.Refuse(player, barred);
            return;
        }

        List<PlayerState> riders = [player, .. context.Active.Where(other => other != player && other.Boarding == from.Id && other.Map == player.Map && other.Activity == PlayerActivity.Idle
            && other.Conversation is null && !other.Flying && MathF.Max(MathF.Abs(other.X - player.X), MathF.Abs(other.Y - player.Y)) <= party)];

        // The rider's own pack must hold the token; a friend who lacks it is left waiting.
        riders.RemoveAll(rider => rider != player && !skiff && to.Tokens > 0 && rider.Inventory.CountOf(to.Token ?? "") < to.Tokens);

        if (!skiff && to.Tokens > 0 && player.Inventory.CountOf(to.Token ?? "") < to.Tokens)
        {
            context.Refuse(player, $"The fare asks for {to.Tokens} {context.Catalog.Items[to.Token ?? ""].Name.InSentence.Counted(to.Tokens)}.");
            return;
        }

        int fare = skiff ? 0 : state.FareTo(to, context.Catalog.FareOff(state.World)) * riders.Count;

        if (state.World.Money < fare)
        {
            context.Refuse(player, "Not enough gold.");
            return;
        }

        state.World.Money -= fare;
        bool fresh = !state.Maps.ContainsKey(to.Map);
        MapState target = actions.Map(context, to.Map);
        Lay(context);

        if (fresh)
        {
            Stock(context, target);
        }

        if (!target.Places.TryGetValue(Mark(to), out Cell post))
        {
            state.World.Money += fare;
            context.Refuse(player, "The stop is not ready.");
            return;
        }

        Cell landing = target.OpenNear(new Cell(post.X, post.Y + 1));

        foreach (PlayerState rider in riders)
        {
            if (!skiff && to.Tokens > 0)
            {
                rider.Inventory.Remove(to.Token ?? "", to.Tokens);
            }

            rider.Boarding = "";
            actions.Travel(context, rider, to.Map, landing);
            context.Toast(rider.Id, $"{(to.Kind == StopKind.Ferry ? "Landed" : "Arrived")} at {to.Name}.");
        }

        state.World.Count("rides", riders.Count);
        state.World.Count("stop_" + to.Id, riders.Count);
        context.Sound("door", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Wait(ISimContext context, PlayerState player, bool waiting)
    {
        if (Here(context, player) is not { } stop || !context.State.Maps.TryGetValue(stop.Map, out MapState? map) || !Near(player, map, stop))
        {
            return;
        }

        player.Boarding = waiting ? stop.Id : "";
    }

    /// <inheritdoc />
    public void Deliver(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (Here(context, player) is not { Errand: { } errand } stop || !context.State.Maps.TryGetValue(stop.Map, out MapState? map) || !Near(player, map, stop)
            || world.Total("errand_" + stop.Id) > 0 || player.Inventory.CountOf(errand.Item) < errand.Count)
        {
            return;
        }

        player.Inventory.Remove(errand.Item, errand.Count);
        world.Count("errand_" + stop.Id);
        world.Money += errand.Gold;
        context.Prize(player, stop.Keeper ?? "", errand.Gift);
        context.Sound("coin", player.Map, player.X, player.Y);
        context.Toast(null, $"{player.Name} brought {stop.Keeper} {errand.Count} {context.Catalog.Items[errand.Item].Name.InSentence.Counted(errand.Count)}: {errand.Gold}g.");
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (PlayerState player in context.State.Players.Values)
        {
            player.Boarding = "";
        }

        foreach (string map in (string[])["delta", "fjord"])
        {
            if (context.State.Maps.TryGetValue(map, out MapState? found))
            {
                Stock(context, found);
            }
        }
    }

    // The beasts of a far stop are set out afresh each morning, and when it is first reached.
    private void Stock(ISimContext context, MapState map)
    {
        context.State.Enemies.RemoveAll(enemy => enemy.Map == map.Id);

        foreach (string kind in map.Id == "delta" ? (string[])["toad", "toad", "reed_piper"] : ["frost_wolf", "icicle_stag", "icicle_stag"])
        {
            combat.Scatter(context, kind, map, 1);
        }
    }

    private void Stall(ISimContext context)
    {
        if (context.State.Villagers.GetValueOrDefault("samira")?.Arrived != true || context.State.MapOf("dunes") is not { } map
            || map.Buildings.Any(building => building.Id == "caravan") || !map.TryPlace("dunes", "stall", out Cell corner))
        {
            return;
        }

        BuildingState stall = new() { Id = "caravan", Sprite = "caravan", X = corner.X, Y = corner.Y, Width = 3, Height = 2 };
        map.Buildings.Add(stall);
        context.Touch(map);
    }

    private string Mark(StopInfo stop)
        => "stop_" + stop.Id;

    private bool Routed(ISimContext context, StopInfo stop)
        => context.State.IsOpen(stop) && context.Catalog.Stops.Any(other => other.Id != stop.Id && other.Kind == stop.Kind && context.State.IsOpen(other));

    private bool Where(MapState map, string place, out Cell cell)
        => map.Places.TryGetValue(place, out cell);

    private StopInfo? Here(ISimContext context, PlayerState player)
        => context.Catalog.Stops.FirstOrDefault(known => known.Id == player.Visiting);

    private bool Near(PlayerState player, MapState map, StopInfo stop)
        => map.Id == stop.Map && player.Map == map.Id && map.Places.TryGetValue(Mark(stop), out Cell post) && MathF.Abs(post.X + 0.5f - player.X) <= reach && MathF.Abs(post.Y + 0.5f - player.Y) <= reach;

    // The nearest open ground to the place with room below for whoever steps off, which is not a way through.
    private Cell? Site(ISimContext context, MapState map, Cell near)
    {
        for (int ring = 0; ring <= 12; ring++)
        {
            for (int dy = -ring; dy <= ring; dy++)
            {
                for (int dx = -ring; dx <= ring; dx++)
                {
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != ring)
                    {
                        continue;
                    }

                    Cell cell = new(near.X + dx, near.Y + dy);
                    Cell below = new(cell.X, cell.Y + 1);

                    if (map.Contains(cell) && map.Contains(below) && map.GroundAt(cell) is not (Ground.Water or Ground.Bridge or Ground.Void or Ground.Path) && !map.IsBlocked(cell) && !map.IsBlocked(below)
                        && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null && !context.State.IsWayThrough(map, cell) && !context.State.IsWayThrough(map, below))
                    {
                        return cell;
                    }
                }
            }
        }

        return null;
    }
}
