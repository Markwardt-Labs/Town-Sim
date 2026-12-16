namespace Markwardt.TownSim;

/// <summary>Lantern Night and its pleasures: paper lanterns on the water, fireworks and the show the evening's rockets bring, and kites on breezy days.</summary>
internal interface ILanternNight
{
    /// <summary>Uses a lantern, a firework or a kite held in the hand.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The tile aimed at.</param>
    /// <param name="item">The paper lantern, firework or kite.</param>
    /// <param name="near">Whether the tile is within reach.</param>
    void Use(ISimContext context, PlayerState player, MapState map, Cell target, string item, bool near);

    /// <summary>Sends a lantern up into the sky together with a neighbor, as the festival asks.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, who holds a paper lantern.</param>
    /// <param name="villager">The neighbor.</param>
    void Release(ISimContext context, PlayerState player, string villager);

    /// <summary>Ends the evening: everyone who took part is warmed by it.</summary>
    /// <param name="context">The game.</param>
    void Conclude(ISimContext context);

    /// <summary>Forgets the day's launches.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class LanternNight(ISocial social) : ILanternNight
{
    private readonly string festival = "Lantern Night";
    private readonly int needed = 4;
    private readonly int mostKept = 24;
    private readonly int wishPoints = 60;
    private readonly int releasePoints = 120;
    private readonly int showPoints = 50;
    private readonly int partingPoints = 30;
    private readonly int kitePoints = 50;
    private readonly int clearRadius = 2;
    private readonly string[] colours = ["gold", "red", "blue", "green", "pink"];

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, MapState map, Cell target, string item, bool near)
    {
        if (map.IsIndoors || map.AreaAt(target) == "volcano")
        {
            context.Toast(player.Id, item == "kite" ? "A kite wants open sky." : item == "firework" ? "Not indoors, nor underground." : "Lanterns are floated outdoors, on still water.");
            return;
        }

        switch (item)
        {
            case "paper_lantern":
                Float(context, player, map, target, near);
                break;
            case "firework":
                Launch(context, player, map, target, near);
                break;
            case "kite":
                Fly(context, player, map);
                break;
        }
    }

    /// <inheritdoc />
    public void Release(ISimContext context, PlayerState player, string villager)
    {
        if (!player.Inventory.Remove("paper_lantern"))
        {
            return;
        }

        VillagerState state = context.State.Villagers[villager];
        social.Befriend(player, villager, releasePoints);
        state.Bubble = context.Catalog.LanternLines[context.Random.Next(context.Catalog.LanternLines.Count)];
        context.State.World.Count("lanterns");
        context.Effect("sky_lantern", player.Map, (player.X + state.X) / 2, ((player.Y + state.Y) / 2) - 0.5f);
        context.Sound("bell", player.Map, player.X, player.Y);
        context.Announce($"{player.Name} and {context.Catalog.Villager(villager)!.Name} sent a lantern up into the night.");
    }

    /// <inheritdoc />
    public void Conclude(ISimContext context)
    {
        WorldFacts world = context.State.World;
        List<PlayerState> guests = [.. context.State.Players.Values.Where(player => world.Attended.Contains(player.Id) || world.Derby.ContainsKey(player.Id))];

        foreach (PlayerState player in guests)
        {
            foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
            {
                social.Befriend(player, villager.Id, partingPoints);
            }
        }

        world.Count("festivals", guests.Count(player => !world.Attended.Contains(player.Id)));
        context.Announce(guests.Count == 0
            ? "Lantern Night ends quietly, with the lanterns still in their boxes."
            : world.FestivalOpened ? "The last sparks fade and the last lanterns drift away. What a Lantern Night!" : "The last lanterns drift away. The sky stayed dark, but the night was warm.");
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
        => context.State.World.Launches.Clear();

    private void Float(ISimContext context, PlayerState player, MapState map, Cell target, bool near)
    {
        if (!near || map.GroundAt(target) != Ground.Water)
        {
            context.Toast(player.Id, "Float it on still water, a tile or so ahead: a river or a pond.");
            return;
        }

        if (!player.Inventory.Remove("paper_lantern"))
        {
            return;
        }

        WorldFacts world = context.State.World;
        world.Count("lanterns");
        context.Effect("water_lantern", map.Id, target.X + 0.5f, target.Y + 0.5f);
        context.Sound("bell", map.Id, target.X, target.Y);

        if (player.Floated == world.Day)
        {
            context.Toast(player.Id, "It drifts away with the others.");
            return;
        }

        player.Floated = world.Day;
        List<VillagerState> neighbors = [.. context.State.Villagers.Values.Where(villager => villager.Arrived)];

        if (neighbors.Count == 0)
        {
            context.Toast(player.Id, "You make a wish, quietly.");
            return;
        }

        VillagerState wished = neighbors[context.Random.Next(neighbors.Count)];
        social.Befriend(player, wished.Id, wishPoints);
        context.Effect("heart", map.Id, player.X, player.Y - 1.4f);
        context.Toast(player.Id, $"You wish {context.Catalog.Villager(wished.Id)!.Name} a good year. The water carries it.");
    }

    private void Launch(ISimContext context, PlayerState player, MapState map, Cell target, bool near)
    {
        WorldFacts world = context.State.World;
        bool evening = world.Festival.Length > 0 && context.State.Phase == DayPhase.Evening;

        if (!near || map.IsBlocked(target) || context.State.IsDoorway(map, target))
        {
            context.Toast(player.Id, "Set it on open ground within reach.");
            return;
        }

        if (!evening && !IsOpen(map, target))
        {
            context.Toast(player.Id, "Too close to buildings and growing things. Find an open spot, or wait for a festival evening.");
            return;
        }

        if (!player.Inventory.Remove("firework"))
        {
            return;
        }

        context.Effect($"firework_{colours[context.Random.Next(colours.Length)]}", map.Id, target.X + 0.5f, target.Y + 0.5f);
        context.Sound("rocket", map.Id, target.X, target.Y);

        if (world.Holiday != festival || world.FestivalOpened || map.AreaAt(target) != "settlement" || context.State.Phase != DayPhase.Evening)
        {
            return;
        }

        world.Derby[player.Id] = world.Derby.GetValueOrDefault(player.Id) + 1;
        world.Launches.Add(context.State.Phase.Minute);

        if (world.Launches.Count > mostKept)
        {
            world.Launches.RemoveAt(0);
        }

        int count = world.Launches.Count;
        context.Toast(player.Id, count >= needed ? "The sky is ready!" : $"Fireworks this evening: {count} of {needed} for the show.");

        if (count >= needed)
        {
            Show(context);
        }
    }

    private void Fly(ISimContext context, PlayerState player, MapState map)
    {
        WorldFacts world = context.State.World;

        if (world.Wind != Wind.Breezy)
        {
            context.Toast(player.Id, world.Wind == Wind.Gale ? "The gale would tear it out of your hands." : "Not a breath of wind. The weathervane tells which days are breezy.");
            return;
        }

        if (player.Flown == world.Day)
        {
            context.Toast(player.Id, "Your kite has had its day in the sky.");
            return;
        }

        player.Flown = world.Day;
        player.StrideUntil = MathF.Max(player.StrideUntil, context.State.Phase.BoostEnds);
        world.Count("kites");
        context.Effect("kite", map.Id, player.X, player.Y - 3.4f);
        context.Sound("gust", map.Id, player.X, player.Y);
        VillagerState? joined = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == map.Id && villager.Following is null && MathF.Abs(villager.X - player.X) + MathF.Abs(villager.Y - player.Y) <= 8)
            .OrderBy(villager => MathF.Abs(villager.X - player.X) + MathF.Abs(villager.Y - player.Y))
            .FirstOrDefault();

        if (joined is null)
        {
            context.Toast(player.Id, "The kite climbs and tugs. The wind is at your back for a while.");
            return;
        }

        social.Befriend(player, joined.Id, kitePoints);
        joined.Bubble = "Higher! Let me hold the string a moment!";
        joined.BubbleSeconds = 6;
        context.Effect("heart", map.Id, joined.X, joined.Y - 1.4f);
        context.Toast(player.Id, $"{context.Catalog.Villager(joined.Id)!.Name} runs over to watch it climb. The wind is at your back for a while.");
    }

    private void Show(ISimContext context)
    {
        WorldFacts world = context.State.World;
        MapState farm = context.State.MapOf("settlement")!;
        Cell plaza = farm.PlaceOf("settlement", "plaza");
        world.FestivalOpened = true;
        world.Count("firework_shows");

        for (int burst = 0; burst < 12; burst++)
        {
            context.Events.Add(new SimEvent
            {
                Kind = SimEventKind.Effect,
                Text = $"firework_{colours[burst % colours.Length]}",
                Map = farm.Id,
                X = plaza.X + 0.5f + ((burst - 5.5f) * 1.5f),
                Y = plaza.Y + 1.5f + (burst % 3),
                Value = burst * 3,
            });
        }

        // Whoever has left since lighting one is owed as much as those still watching.
        List<PlayerState> launchers = [.. context.State.Players.Values.Where(player => world.Derby.ContainsKey(player.Id))];

        foreach (PlayerState player in context.Active)
        {
            foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
            {
                social.Befriend(player, villager.Id, showPoints);
            }
        }

        foreach (PlayerState player in launchers)
        {
            context.Prize(player, "The Lantern Night committee", "star_lantern");

            if (player.Hat != "lantern_hat" && player.Inventory.CountOf("lantern_hat") == 0)
            {
                context.Prize(player, "The Lantern Night committee", "lantern_hat");
            }
        }

        context.Announce("The sky over the plaza blooms with color: Lantern Night's grand show! Everyone who lit a rocket takes home a star lantern.");
    }

    private bool IsOpen(MapState map, Cell target)
    {
        for (int row = target.Y - clearRadius; row <= target.Y + clearRadius; row++)
        {
            for (int column = target.X - clearRadius; column <= target.X + clearRadius; column++)
            {
                Cell cell = new(column, row);

                if (!map.Contains(cell))
                {
                    return false;
                }

                if (map.BuildingAt(cell) is not null || map.SoilAt(cell) is not null || (map.ObjectAt(cell) is { Kind: not (ObjectKind.Weed or ObjectKind.Forage or ObjectKind.DigSpot) } found && !found.Item.IsFlooring))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
