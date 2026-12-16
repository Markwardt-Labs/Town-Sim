namespace Markwardt.TownSim;

/// <summary>Passing sights that turn up out of doors: the foot of a rainbow to go looking for, and rings of toadstools to dance in.</summary>
internal interface IWonders
{
    /// <summary>Takes away every passing sight, as a day ends.</summary>
    /// <param name="context">The game.</param>
    void Clear(ISimContext context);

    /// <summary>Lets a fairy ring spring up on some mornings after rain, and says where.</summary>
    /// <param name="context">The game, already on the new day and its weather.</param>
    /// <param name="before">The weather of the day that ended.</param>
    void NewDay(ISimContext context, Weather before);

    /// <summary>Tells a farmer who has just arrived of whatever passing sight is still about.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The arrival.</param>
    void Greet(ISimContext context, PlayerState player);

    /// <summary>Brings the rainbow down on a spot the farmers can walk to, with what it holds there settled and in view, and says where, unless it is down already.</summary>
    /// <param name="context">The game.</param>
    void Arch(ISimContext context);

    /// <summary>Takes the foot of the rainbow away with the rainbow.</summary>
    /// <param name="context">The game.</param>
    void Fade(ISimContext context);

    /// <summary>Gives what waits at the foot of the rainbow to whoever reaches it, once.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The finder.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile the rainbow comes down on.</param>
    void Claim(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Has a dancing farmer blessed, where they dance inside a fairy ring: once a day each, and once more for dancing with another.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The dancer.</param>
    void Dance(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Wonders(IPathfinder pathfinder) : IWonders
{
    private readonly int ringChance = 3;
    private readonly int ringEnergy = 30;
    private readonly float ringBeat = 4;
    private readonly int leastGold = 150;
    private readonly int mostGold = 350;
    private readonly int leastPot = 300;
    private readonly int mostPot = 500;
    private readonly int potChance = 3;
    private readonly int attempts = 80;
    private readonly int margin = 3;

    /// <inheritdoc />
    public void Clear(ISimContext context)
    {
        Remove(context, ObjectKind.RainbowEnd);
        Remove(context, ObjectKind.FairyRing);
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context, Weather before)
    {
        WorldFacts world = context.State.World;

        if (world.Season == Season.Winter || before is not (Weather.Rain or Weather.Storm) || context.Random.Next(ringChance) != 0)
        {
            return;
        }

        if (Spot(context, (map, cell) => Meadow(context, map, cell)) is not (MapState found, Cell at))
        {
            return;
        }

        Put(context, found, at, ObjectKind.FairyRing);
        context.Announce($"A fairy ring has sprung up {found.Whereabouts(found.AreaAt(at))}.");
    }

    /// <inheritdoc />
    public void Greet(ISimContext context, PlayerState player)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject sight) in map.Objects)
            {
                if (sight.Kind == ObjectKind.RainbowEnd)
                {
                    context.Toast(player.Id, $"A rainbow has come down {map.Whereabouts(map.AreaAt(map.CellAt(index)))}. Something still shimmers at its foot.");
                }
                else if (sight.Kind == ObjectKind.FairyRing)
                {
                    context.Toast(player.Id, $"A fairy ring is up {map.Whereabouts(map.AreaAt(map.CellAt(index)))}.");
                }
            }
        }
    }

    /// <inheritdoc />
    public void Arch(ISimContext context)
    {
        if (context.State.Maps.Values.Any(map => map.Objects.Values.Any(found => found.Kind == ObjectKind.RainbowEnd))
            || Spot(context, (map, cell) => Bare(context, map, cell) && InView(map, cell)) is not (MapState found, Cell at))
        {
            return;
        }

        // Nothing but a pot of gold, or a lesser share of coins with something to keep: settled now, so that the picture shows it.
        string hoard = context.Random.Next(potChance) == 0 ? "" : context.Catalog.RainbowFinds[context.Random.Next(context.Catalog.RainbowFinds.Count)];
        Put(context, found, at, ObjectKind.RainbowEnd, hoard);
        context.Effect("rainbow", found.Id, at.X + 0.5f, at.Y);
        context.Sound("rainbow", found.Id, at.X, at.Y);
        context.Announce($"The rainbow comes down {found.Whereabouts(found.AreaAt(at))}. Something shimmers at its foot.");
    }

    /// <inheritdoc />
    public void Fade(ISimContext context)
        => Remove(context, ObjectKind.RainbowEnd);

    /// <inheritdoc />
    public void Claim(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map.ObjectAt(target) is not { Kind: ObjectKind.RainbowEnd } foot)
        {
            return;
        }

        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        string find = foot.Item;
        int gold = find.Length == 0 ? Coins(context, leastPot, mostPot) : Coins(context, leastGold, mostGold);
        context.State.World.Money += gold;
        context.State.World.Count("rainbows");
        string kept = "";

        if (find.Length > 0)
        {
            context.Give(player, find);
            kept = $", and {context.Catalog.Items[find].Name.ToLowerInvariant().WithArticle} to keep";
        }

        player.Do(PlayerAct.Gathering, 0.5f, find.Length > 0 ? find : null);
        context.Effect("rainbow", map.Id, target.X + 0.5f, target.Y);
        context.Sound("rainbow", map.Id, target.X, target.Y);
        context.Toast(null, $"{player.Name} reached the end of the rainbow: {gold}g for the shared purse{kept}.");
    }

    /// <inheritdoc />
    public void Dance(ISimContext context, PlayerState player)
    {
        if (player.Activity != PlayerActivity.Idle || player.Mounted || player.Afloat)
        {
            return;
        }

        MapState map = context.State.Maps[player.Map];

        if (Ring(map, player) is not { } ring)
        {
            return;
        }

        int day = context.State.World.Day;
        player.Jigging = ringBeat;

        if (player.RingDay != day)
        {
            player.RingDay = day;
            player.Energy = Math.Min(player.MaxEnergy, player.Energy + ringEnergy);
            context.State.World.Count("rings");
            context.Toast(player.Id, $"The ring hums along with your dance. You feel light, and find {Favor(context, player)} at your feet.");
            Delight(context, player);
        }

        foreach (PlayerState partner in context.Active.Where(other => other != player && other.Map == player.Map && other.Jigging > 0 && Ring(map, other) == ring).ToList())
        {
            foreach ((PlayerState dancer, PlayerState other) in (ReadOnlySpan<(PlayerState, PlayerState)>)[(player, partner), (partner, player)])
            {
                if (dancer.RingShared != day)
                {
                    dancer.RingShared = day;
                    context.Toast(dancer.Id, $"Dancing with {other.Name} pleases the ring: {Favor(context, dancer)} more for you.");
                    Delight(context, dancer);
                }
            }
        }
    }

    // The middle of the ring a farmer stands in, if any.
    private Cell? Ring(MapState map, PlayerState player)
    {
        Cell feet = map.Underfoot(player.X, player.Y);

        foreach (Cell cell in Block(feet))
        {
            if (map.ObjectAt(cell) is { Kind: ObjectKind.FairyRing })
            {
                return cell;
            }
        }

        return null;
    }

    private int Coins(ISimContext context, int least, int most)
        => 10 * context.Random.Next(least / 10, (most / 10) + 1);

    private string Favor(ISimContext context, PlayerState player)
    {
        IReadOnlyList<string> favors = context.Catalog.RingFavors[context.State.World.Season];
        string favor = favors[context.Random.Next(favors.Count)];
        context.Give(player, favor);
        return context.Catalog.Items[favor].Name.ToLowerInvariant();
    }

    private void Delight(ISimContext context, PlayerState player)
    {
        context.Effect("fairy", player.Map, player.X, player.Y - 1);
        context.Sound("fairy", player.Map, player.X, player.Y);
    }

    private IEnumerable<Cell> Block(Cell middle)
        => from y in Enumerable.Range(middle.Y - 1, 3) from x in Enumerable.Range(middle.X - 1, 3) select new Cell(x, y);

    private void Put(ISimContext context, MapState map, Cell cell, ObjectKind kind, string item = "")
    {
        map.Objects[map.Index(cell)] = new MapObject { Kind = kind, Item = item, Health = 1 };
        context.Touch(map, cell);
    }

    private void Remove(ISimContext context, ObjectKind kind)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach (int index in map.Objects.Where(pair => pair.Value.Kind == kind).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
                context.Touch(map, map.CellAt(index));
            }
        }
    }

    // A tile that suits, out of doors in a place the farmers have opened up, that can be walked to from the way in.
    private (MapState Map, Cell Cell)? Spot(ISimContext context, Func<MapState, Cell, bool> suits)
    {
        List<string> open = [.. context.State.World.Cleared
            .Select(id => context.Catalog.Obstacles.FirstOrDefault(obstacle => obstacle.Id == id)?.Area ?? "")
            .Append("settlement")
            .Where(area => context.State.MapOf(area) is { IsIndoors: false })
            .Distinct()
            .Order(StringComparer.Ordinal)];

        while (open.Count > 0)
        {
            int pick = context.Random.Next(open.Count);
            Zone zone = context.State.ZoneOf(open[pick])!;
            MapState map = zone.Map;
            open.RemoveAt(pick);

            if (zone.Cells.Count == 0)
            {
                continue;
            }

            Cell start = map.TryPlace(zone.Id, "spawn", out Cell spawn) ? spawn : map.PlaceOf(zone.Id, "plaza");

            for (int attempt = 0; attempt < attempts; attempt++)
            {
                if (zone.Pick(context.Random, margin) is not { } cell)
                {
                    break;
                }

                if (suits(map, cell) && pathfinder.Find(map, start, cell).Count > 0)
                {
                    return (map, cell);
                }
            }
        }

        return null;
    }

    private bool Bare(ISimContext context, MapState map, Cell cell)
        => !map.IsBlocked(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Dirt or Ground.Sand or Ground.Snow or Ground.Alpine or Ground.Heath
            && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && !context.State.IsWayThrough(map, cell);

    // A ring wants a little lawn to itself.
    private bool Meadow(ISimContext context, MapState map, Cell cell)
        => Block(cell).All(part => map.GroundAt(part) == Ground.Grass && Bare(context, map, part)) && InView(map, cell);

    // No tree or roof just below, which would be drawn over the sight and hide it.
    private bool InView(MapState map, Cell cell)
        => !(from dy in Enumerable.Range(0, 4) from dx in Enumerable.Range(-1, 3) select new Cell(cell.X + dx, cell.Y + dy))
            .Any(near => map.BuildingAt(near) is not null || (map.ObjectAt(near) is { } found && map.Tall(found)));
}
