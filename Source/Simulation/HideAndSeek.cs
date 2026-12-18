namespace Markwardt.TownSim;

/// <summary>Hide and seek: playful neighbors ask for a game, hide behind something about the valley and are sought by the farmers until the part of the day is over.</summary>
internal interface IHideAndSeek
{
    /// <summary>Begins the day's game with a neighbor who is being talked to, when one can be had.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer asking.</param>
    /// <param name="villager">The villager.</param>
    void Ask(ISimContext context, PlayerState player, string villager);

    /// <summary>Finds whoever hides where a farmer looks.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="target">The tile they look at.</param>
    /// <returns>True when a neighbor was found there.</returns>
    bool Find(ISimContext context, PlayerState player, Cell target);

    /// <summary>Has a neighbor now and then ask for a game, runs the count, gives the hidden away little by little and lets go of anyone needed elsewhere.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Ends the game, as when the day moves on, with whoever is still hidden having won.</summary>
    /// <param name="context">The game.</param>
    void End(ISimContext context);

    /// <summary>Drops the game without a word, as when a saved game is taken up or everybody has left.</summary>
    /// <param name="context">The game.</param>
    void Abandon(ISimContext context);

    /// <summary>Lists everywhere a neighbor could hide as the valley stands: beside something open to the farmers' feet, with nothing in front to cover them wholly.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The places, with no villager named.</returns>
    IReadOnlyList<HiderState> Spots(ISimContext context);
}

/// <inheritdoc />
internal sealed class HideAndSeek(ISocial social) : IHideAndSeek
{
    private readonly string away = "hiding";
    private readonly string[] areas = ["settlement", "river"];
    private readonly float counting = 8;
    private readonly float lingering = 6;
    private readonly float reach = 2.4f;
    private readonly float near = 7;
    private readonly float quiet = 6;
    private readonly float eager = 2.5f;
    private readonly int companions = 2;
    private readonly int friendship = 40;
    // How long until each gives themselves away again, and by which tell.
    private readonly Dictionary<string, (float Left, int Turn)> tells = [];

    /// <inheritdoc />
    public void Ask(ISimContext context, PlayerState player, string villager)
    {
        GameState state = context.State;

        if (player.Conversation?.Villager != villager || context.Catalog.Hiders.FirstOrDefault(known => known.Villager == villager) is not { } info
            || !state.Villagers.TryGetValue(villager, out VillagerState? leader) || !leader.Arrived)
        {
            return;
        }

        player.Conversation = null;
        string name = Name(context, villager);

        if ((state.SeekRefusal ?? (state.FreeToHide(leader) && !Talking(context, villager) ? null : $"{name} is busy just now.")) is { } reason)
        {
            context.Toast(player.Id, reason);
            return;
        }

        List<HiderState> spots = [.. Spots(context)];

        if (Choose(context, villager, "settlement", spots, []) is not { } first)
        {
            context.Toast(player.Id, "There is nowhere good to hide just now.");
            return;
        }

        List<HiderState> hiding = [first];
        List<string> friends = [.. context.Catalog.Hiders.Select(other => other.Villager)
            .Where(other => other != villager && state.Villagers.TryGetValue(other, out VillagerState? friend) && state.FreeToHide(friend) && !Talking(context, other))];

        while (friends.Count > 0 && hiding.Count <= companions)
        {
            string friend = friends[context.Random.Next(friends.Count)];
            friends.Remove(friend);
            // One in three goes further afield, where there is a way to the river.
            string map = context.Random.Next(3) == 0 && spots.Any(spot => spot.Area == "river") ? "river" : "settlement";

            if (Choose(context, friend, map, spots, hiding) is { } hider)
            {
                hiding.Add(hider);
            }
        }

        SeekState seek = state.Seek;
        seek.Day = state.World.Day;
        seek.Phase = state.Phase;
        seek.Count = counting;
        seek.Total = hiding.Count;
        seek.Found = 0;
        seek.Inviter = null;
        seek.Hiders = hiding;
        tells.Clear();
        context.Toast(null, $"{name}: \"{info.Start}\"");
        context.Sound("bell", player.Map, player.X, player.Y);

        foreach (HiderState hider in hiding)
        {
            VillagerState gone = state.Villagers[hider.Villager];
            context.Effect("defeat", gone.Map, gone.X, gone.Y);
            Place(gone, away, hider.Spot);
            gone.Bubble = "";
            gone.BubbleSeconds = 0;
        }
    }

    /// <inheritdoc />
    public bool Find(ISimContext context, PlayerState player, Cell target)
    {
        SeekState seek = context.State.Seek;

        if (seek.Count > 0 || !context.State.Maps.TryGetValue(player.Map, out MapState? map))
        {
            return false;
        }

        Cell feet = map.Underfoot(player.X, player.Y);

        if (seek.Hiders.FirstOrDefault(hider => !hider.Found && hider.Map == map.Id && (target == hider.Spot || target == hider.Cover || feet == hider.Spot)
            && MathF.Abs(hider.Spot.X + 0.5f - player.X) <= reach && MathF.Abs(hider.Spot.Y + 0.6f - player.Y) <= reach) is not { } found)
        {
            return false;
        }

        HiderInfo info = context.Catalog.Hiders.First(known => known.Villager == found.Villager);
        VillagerState villager = context.State.Villagers[found.Villager];
        WorldFacts world = context.State.World;
        string name = Name(context, found.Villager);

        found.Found = true;
        found.Linger = lingering;
        seek.Found++;
        Place(villager, found.Map, found.Spot);
        villager.Facing = Direction.Down;
        villager.Bubble = info.Found;
        villager.BubbleSeconds = lingering;
        villager.Mood = "playful";
        social.Befriend(player, found.Villager, friendship);

        string present = info.Presents[context.Random.Next(info.Presents.Count)];
        context.Give(player, present);
        context.Toast(player.Id, $"{name} hands you {context.Catalog.Items[present].Name}.");
        world.Count("hiders_found");
        world.HidingPlaces.Add(found.Place);
        villager.Remember($"Day {world.Day}: {player.Name} found me behind {Hideout(found)} at hide and seek.");
        context.Effect("found", map.Id, villager.X, villager.Y - 1.5f);
        context.Effect("heart", map.Id, villager.X, villager.Y - 1.4f);
        context.Sound("found", map.Id, villager.X, villager.Y);
        context.Toast(null, $"{player.Name} found {name} behind {Hideout(found)}! ({seek.Found} of {seek.Total})");

        if (!seek.Running && seek.Found == seek.Total)
        {
            context.Toast(null, "Everyone is found. That was a good game!");
        }

        return true;
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        GameState state = context.State;
        SeekState seek = state.Seek;
        Invite(context);

        if (seek.Hiders.Count == 0)
        {
            return;
        }

        if (seek.Day != state.World.Day || seek.Phase != state.Phase || state.World.Festival.Length > 0)
        {
            End(context);
            return;
        }

        foreach (HiderState hider in seek.Hiders.ToList())
        {
            VillagerState villager = state.Villagers[hider.Villager];

            if (hider.Found)
            {
                if ((hider.Linger -= seconds) <= 0)
                {
                    seek.Hiders.Remove(hider);
                }
            }
            else if (villager.Map != away || !state.FreeToHide(villager) || Talking(context, hider.Villager))
            {
                Drop(context, hider, $"{Name(context, hider.Villager)} was wanted elsewhere and left the game.");
            }
            else if (!Stands(context, hider))
            {
                Drop(context, hider, $"{Name(context, hider.Villager)}'s hiding place is spoiled, and they give it up.");
            }
        }

        if (!seek.Running)
        {
            seek.Count = 0;
            return;
        }

        if (seek.Count > 0)
        {
            seek.Count = MathF.Max(0, seek.Count - seconds);

            if (seek.Count <= 0)
            {
                int river = seek.Hiders.Count(hider => hider.Area == "river");
                context.Toast(null, $"Ready or not! Find {(seek.Hiders.Count == 1 ? "one neighbor" : $"{seek.Hiders.Count} neighbors")} {(river == 0 ? "around the farm" : $"around the farm, {river} by the river")}.");

                foreach (PlayerState player in context.Active)
                {
                    context.Sound("bell", player.Map, player.X, player.Y);
                }
            }

            return;
        }

        foreach (HiderState hider in seek.Hiders.Where(hider => !hider.Found))
        {
            Tell(context, hider, seconds);
        }
    }

    /// <inheritdoc />
    public void End(ISimContext context)
    {
        SeekState seek = context.State.Seek;
        seek.Inviter = null;
        List<HiderState> unfound = [.. seek.Hiders.Where(hider => !hider.Found)];

        if (unfound.Count > 0)
        {
            context.Toast(null, $"Hide and seek is over: {string.Join(" and ", unfound.Select(hider => Name(context, hider.Villager)))} stayed hidden.");
        }

        Abandon(context);

        foreach (HiderState hider in unfound)
        {
            VillagerState villager = context.State.Villagers[hider.Villager];
            villager.Bubble = context.Catalog.Hiders.First(known => known.Villager == hider.Villager).Unfound;
            villager.BubbleSeconds = 6;
        }
    }

    /// <inheritdoc />
    public void Abandon(ISimContext context)
    {
        SeekState seek = context.State.Seek;

        foreach (HiderState hider in seek.Hiders.ToList())
        {
            Release(context, hider);
        }

        seek.Hiders = [];
        seek.Inviter = null;
        seek.Count = 0;
        tells.Clear();
    }

    /// <inheritdoc />
    public IReadOnlyList<HiderState> Spots(ISimContext context)
    {
        HashSet<(string Map, Cell Cell)> reached = Reach(context);
        List<HiderState> spots = [];

        foreach (string id in areas)
        {
            if (context.State.ZoneOf(id) is not { } zone)
            {
                continue;
            }

            MapState map = zone.Map;

            foreach ((int index, MapObject thing) in zone.Objects.OrderBy(pair => pair.Key))
            {
                if (Kind(thing) is not { } place)
                {
                    continue;
                }

                Cell cover = map.CellAt(index);

                if (place == "tree")
                {
                    Consider(context, spots, reached, zone, place, cover, new Cell(cover.X - 1, cover.Y), -1, null);
                    Consider(context, spots, reached, zone, place, cover, new Cell(cover.X + 1, cover.Y), 1, null);
                }
                else
                {
                    Consider(context, spots, reached, zone, place, cover, new Cell(cover.X, cover.Y - 1), 0, null);
                }
            }

            foreach (BuildingState building in map.Buildings.Where(IsCover).Where(building => zone.Holds(new Cell(building.X, building.Y))))
            {
                int foot = building.Y + building.Height - 1;
                Consider(context, spots, reached, zone, "building", new Cell(building.X, foot), new Cell(building.X - 1, foot), -1, building.Id);
                Consider(context, spots, reached, zone, "building", new Cell(building.X + building.Width - 1, foot), new Cell(building.X + building.Width, foot), 1, building.Id);
            }
        }

        return spots;
    }

    private bool IsCover(BuildingState building)
        => building.Id.StartsWith("house_", StringComparison.Ordinal) || building.Id is "home" or "tavern" or "coop" or "barn" or "hutch" or "stable" or "greenhouse";

    private string? Kind(MapObject thing)
        => thing.Kind switch
        {
            ObjectKind.Tree or ObjectKind.FruitTree => "tree",
            ObjectKind.Scenery when thing.Item.StartsWith("tree_", StringComparison.Ordinal) => "tree",
            ObjectKind.Bush => "bush",
            ObjectKind.Rock or ObjectKind.Ore => "rock",
            ObjectKind.Stump => "stump",
            _ => null,
        };

    private string Hideout(HiderState hider)
        => hider.Building is { } building && (building == "home" || building.StartsWith("house_", StringComparison.Ordinal)) ? "a house" : $"a {hider.Place}";

    private void Consider(ISimContext context, List<HiderState> spots, HashSet<(string Map, Cell Cell)> reached, Zone zone, string place, Cell cover, Cell spot, int side, string? building)
    {
        MapState map = zone.Map;
        (int x, int y) = zone.Local(cover);

        // Only the place as authored is played in; the wild country round it is too far off to seek in.
        if (context.Catalog.Region(zone.Id) is { } region && (x < 0 || y < 0 || x >= region.Width || y >= region.Height))
        {
            return;
        }

        if (reached.Contains((map.Id, spot)) && map.ObjectAt(spot) is null or { Kind: ObjectKind.Weed or ObjectKind.Forage }
            && map.SoilAt(spot) is not { Crop: not null } && !context.State.IsWayThrough(map, spot) && !Screened(map, cover, side, building))
        {
            spots.Add(new HiderState { Map = map.Id, Area = zone.Id, Cover = cover, Spot = spot, Side = side, Place = place, Building = building });
        }
    }

    // Whether something drawn in front would cover whoever peeks here: a crown, a bush or a building that stands lower on the screen.
    private bool Screened(MapState map, Cell cover, int side, string? building)
    {
        int column = cover.X + side;

        // What stands level with the cover is drawn over one peeking from behind it, but under one leaning out before it. The cover is looked at too, or somebody would seem to peek out of whatever hides it.
        for (int row = cover.Y + Math.Abs(side); row <= cover.Y + 4; row++)
        {
            for (int across = Math.Min(column, cover.X) - 1; across <= Math.Max(column, cover.X) + 1; across++)
            {
                Cell cell = new(across, row);

                if (cell != cover && map.ObjectAt(cell) is { } thing && (map.Tall(thing) || thing.Kind is ObjectKind.Bush or ObjectKind.GiantCrop))
                {
                    return true;
                }
            }
        }

        return map.Buildings.Any(other => other.Id != building && other.Y + other.Height - 1 > cover.Y && other.Y <= cover.Y + 8
            && other.X - 1 <= Math.Max(column, cover.X) + 1 && other.X + other.Width >= Math.Min(column, cover.X) - 1);
    }

    // Every tile of the areas played in that a farmer can walk to from the plaza.
    private HashSet<(string Map, Cell Cell)> Reach(ISimContext context)
    {
        HashSet<(string Map, Cell Cell)> reached = [];

        if (context.State.MapOf("settlement") is not { } farm)
        {
            return reached;
        }

        Queue<(string Map, Cell Cell)> open = new();
        Visit(farm.Id, farm.OpenNear(farm.PlaceOf("settlement", "plaza")));

        while (open.TryDequeue(out (string Map, Cell Cell) at))
        {
            MapState map = context.State.Maps[at.Map];

            Visit(at.Map, at.Cell with { X = at.Cell.X - 1 });
            Visit(at.Map, at.Cell with { X = at.Cell.X + 1 });
            Visit(at.Map, at.Cell with { Y = at.Cell.Y - 1 });
            Visit(at.Map, at.Cell with { Y = at.Cell.Y + 1 });
        }

        return reached;

        void Visit(string id, Cell cell)
        {
            MapState map = context.State.Maps[id];

            if (map.Contains(cell) && areas.Contains(map.AreaAt(cell)) && !map.IsBlocked(cell) && reached.Add((id, cell)))
            {
                open.Enqueue((id, cell));
            }
        }
    }

    // One kind of hiding place at a time is picked first, or nearly every hider would be behind a tree.
    private HiderState? Choose(ISimContext context, string villager, string area, List<HiderState> spots, List<HiderState> taken)
    {
        float Apart(HiderState spot, float x, float y) => MathF.Max(MathF.Abs(spot.Spot.X - x), MathF.Abs(spot.Spot.Y - y));
        bool Spread(HiderState spot, int hiders) => taken.All(other => other.Area != spot.Area || Apart(spot, other.Spot.X, other.Spot.Y) >= hiders);

        List<HiderState> open = [.. spots.Where(spot => spot.Area == area && Spread(spot, 8)
            && context.Active.All(player => player.Map != spot.Map || Apart(spot, player.X, player.Y) >= 9))];

        if (open.Count == 0)
        {
            open = [.. spots.Where(spot => spot.Area == area && Spread(spot, 2))];
        }

        if (open.Count == 0)
        {
            return null;
        }

        List<string> kinds = [.. open.Select(spot => spot.Place).Distinct()];
        string kind = kinds[context.Random.Next(kinds.Count)];
        List<HiderState> matching = [.. open.Where(spot => spot.Place == kind)];
        HiderState chosen = matching[context.Random.Next(matching.Count)];
        return new HiderState { Villager = villager, Map = chosen.Map, Area = chosen.Area, Cover = chosen.Cover, Spot = chosen.Spot, Side = chosen.Side, Place = chosen.Place, Building = chosen.Building };
    }

    private bool Stands(ISimContext context, HiderState hider)
        => context.State.Maps.TryGetValue(hider.Map, out MapState? map) && !map.IsBlocked(hider.Spot)
            && (hider.Building is { } building ? map.Buildings.Any(standing => standing.Id == building) : map.ObjectAt(hider.Cover) is { } thing && Kind(thing) == hider.Place);

    private void Tell(ISimContext context, HiderState hider, float seconds)
    {
        bool sought = context.Active.Any(player => player.Map == hider.Map && MathF.Abs(player.X - hider.Spot.X - 0.5f) <= near && MathF.Abs(player.Y - hider.Spot.Y - 0.6f) <= near);
        (float left, int turn) = tells.GetValueOrDefault(hider.Villager, (1, 0));
        left = MathF.Min(left - seconds, sought ? eager : quiet);

        if (left <= 0)
        {
            (string effect, string sound) = turn % 2 == 0 ? ("hide_rustle", "rustle") : ("hide_giggle", "giggle");
            context.Effect(effect, hider.Map, hider.Cover.X, hider.Cover.Y);
            context.Sound(sound, hider.Map, hider.Spot.X, hider.Spot.Y);
            (left, turn) = (sought ? eager : quiet, turn + 1);
        }

        tells[hider.Villager] = (left, turn);
    }

    private void Drop(ISimContext context, HiderState hider, string why)
    {
        Release(context, hider);
        context.State.Seek.Hiders.Remove(hider);
        context.Toast(null, why);
    }

    // Puts a neighbor still out of sight back into the world, at their spot on the farm or else at their door.
    private void Release(ISimContext context, HiderState hider)
    {
        if (!context.State.Villagers.TryGetValue(hider.Villager, out VillagerState? villager) || villager.Map != away)
        {
            return;
        }

        MapState farm = context.State.MapOf("settlement")!;
        Cell spot = hider.Area == "settlement" ? hider.Spot : farm.TryPlace("settlement", "door_" + hider.Villager, out Cell door) ? door : farm.PlaceOf("settlement", "plaza");
        Place(villager, farm.Id, spot);
    }

    private void Place(VillagerState villager, string map, Cell cell)
    {
        villager.Map = map;
        villager.X = cell.X + 0.5f;
        villager.Y = cell.Y + 0.6f;
        villager.Moving = false;
        villager.Path = [];
        villager.Goal = default;
    }

    // A neighbor asks now and then, settled once for each part of a day without drawing on the game's chance.
    private void Invite(ISimContext context)
    {
        GameState state = context.State;
        SeekState seek = state.Seek;
        WorldFacts world = state.World;
        int key = (world.Day * 3) + (int)state.Phase;

        if (seek.Rolled != key)
        {
            seek.Inviter = null;
            List<HiderInfo> keen = [.. context.Catalog.Hiders.Where(info => state.Villagers.TryGetValue(info.Villager, out VillagerState? villager)
                && state.AreaOf(villager) == "settlement" && state.FreeToHide(villager) && !Talking(context, info.Villager))];

            if (state.SeekRefusal is not null || keen.Count == 0 || context.Active.All(player => state.AreaOf(player) != "settlement"))
            {
                return;
            }

            seek.Rolled = key;
            uint roll = unchecked(((uint)world.Seed * 2246822519u) ^ ((uint)key * 2654435761u));
            roll = unchecked((roll ^ (roll >> 15)) * 2246822519u);
            roll ^= roll >> 13;

            if (roll % 4 == 0)
            {
                seek.Inviter = keen[(int)(roll / 4 % (uint)keen.Count)].Villager;
                context.Toast(null, $"{Name(context, seek.Inviter)} would like a game of hide and seek. Go and have a word.");
            }
        }

        if (seek.Inviter is not { } asking || !state.Villagers.TryGetValue(asking, out VillagerState? inviter))
        {
            return;
        }

        if (state.SeekRefusal is not null || !state.FreeToHide(inviter))
        {
            seek.Inviter = null;
        }
        else if (inviter.Bubble.Length == 0 && context.Active.Any(player => player.Map == inviter.Map && MathF.Abs(player.X - inviter.X) < 5 && MathF.Abs(player.Y - inviter.Y) < 5))
        {
            inviter.Bubble = context.Catalog.Hiders.First(known => known.Villager == asking).Invite;
            inviter.BubbleSeconds = 5;
        }
    }

    private bool Talking(ISimContext context, string villager)
        => context.Active.Any(player => player.Conversation?.Villager == villager);

    private string Name(ISimContext context, string villager)
        => context.Catalog.Villager(villager)!.Name;
}
