namespace Markwardt.TownSim;

/// <summary>The weather balloons that drift over the valley once there is a gyrocopter to catch them with.</summary>
internal interface IBalloons
{
    /// <summary>Lets the night's balloons go by and sends up new ones.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Carries the balloons along on the wind and hands their parcels to whoever flies into them.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time that has passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed class Balloons : IBalloons
{
    private readonly int aloft = 3;
    private readonly int goldChance = 12;
    private readonly float drift = 0.35f;
    private readonly float margin = 2;
    private readonly string[] skies = ["settlement", "forest", "river", "coast", "marsh", "ruins"];
    private readonly (string Item, int Count)[] supplies = [("coal", 5), ("brass_bar", 2), ("brass_cog", 3), ("coil_spring", 2), ("iron_bar", 3), ("wood", 30)];
    private readonly (string Item, int Count)[] curiosities = [("skystone", 3), ("drift_down", 2), ("cloth", 2), ("pressure_valve", 2), ("piston_rod", 2), ("aether_cell", 1)];
    private readonly string[] keepsakes = ["windsock", "balloon_bunch"];

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        GameState state = context.State;
        state.Balloons.Clear();

        if (!state.World.Vehicles.Contains("gyrocopter"))
        {
            return;
        }

        List<string> over = [];

        // Only over places the farmers can get to, or there would be no flying into one.
        HashSet<string> open = [.. state.World.Cleared.Select(cleared => context.Catalog.Obstacles.FirstOrDefault(obstacle => obstacle.Id == cleared)?.Area ?? ""), "settlement"];

        foreach (string id in skies.Where(id => open.Contains(id) && state.MapOf(id) is not null).OrderBy(_ => context.Random.Next()).Take(aloft))
        {
            MapState map = state.MapOf(id)!;
            RegionInfo? region = context.Catalog.Region(id);
            (int left, int top, int width, int height) = region is null ? (0, 0, map.Width, map.Height) : (region.AreaX, region.AreaY, region.AreaWidth, region.AreaHeight);
            int roll = context.Random.Next(100);
            state.Balloons.Add(new BalloonState
            {
                Id = state.World.NextId++,
                Map = map.Id,
                X = left + margin + (context.Random.NextSingle() * (width - (margin * 2))),
                Y = top + margin + (context.Random.NextSingle() * (height - (margin * 2))),
                Colour = roll < goldChance ? "gold" : roll % 2 == 0 ? "red" : "blue",
            });
            over.Add(id == "settlement" ? "the settlement" : $"the {id}");
        }

        context.Announce($"Weather balloons are aloft over {string.Join(", ", over)}.");
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        GameState state = context.State;

        foreach (BalloonState balloon in state.Balloons.ToList())
        {
            if (!state.Maps.TryGetValue(balloon.Map, out MapState? map))
            {
                continue;
            }

            balloon.X += drift * (state.World.Wind == Wind.Gale ? 2 : 1) * seconds;

            // One that leaves by the east of the country it floats over comes over again from the west.
            string over = state.AreaOf(balloon);
            RegionInfo? region = context.Catalog.Region(over);

            if (balloon.X > (region is null ? map.Width : region.AreaX + region.AreaWidth) - margin)
            {
                balloon.X = (region?.AreaX ?? 0) + margin;
            }

            if (context.Active.FirstOrDefault(player => player.Flying && !player.InMenu && player.Conversation is null && player.Map == balloon.Map && player.Activity == PlayerActivity.Idle
                && MathF.Abs(player.X - balloon.X) < 1.1f && MathF.Abs(player.Y - balloon.Y) < 1.3f) is { } flyer)
            {
                state.Balloons.Remove(balloon);
                Open(context, flyer, balloon);
            }
        }
    }

    private void Open(ISimContext context, PlayerState player, BalloonState balloon)
    {
        WorldFacts world = context.State.World;
        world.Count("balloons");
        context.Sound("catch", player.Map, player.X, player.Y);
        context.Effect("sparkle", player.Map, balloon.X, balloon.Y - 1.5f);

        if (balloon.Colour == "gold")
        {
            int money = context.Random.Next(400, 801);
            // Each of the keepsakes comes once before either comes again.
            int found = world.Total("balloon_keepsakes");
            string keepsake = found < keepsakes.Length ? keepsakes[found] : keepsakes[context.Random.Next(keepsakes.Length)];
            world.Count("balloon_keepsakes");
            world.Money += money;
            context.Give(player, keepsake);
            context.Announce($"{player.Name} caught a golden balloon: {money}g and {context.Catalog.Items[keepsake].Name}!");
            return;
        }

        (string item, int count) = balloon.Colour == "red" ? supplies[context.Random.Next(supplies.Length)] : curiosities[context.Random.Next(curiosities.Length)];
        context.Give(player, item, count);
        context.Toast(player.Id, $"The {balloon.Colour} balloon carried {context.Catalog.Items[item].Name}{(count > 1 ? $" x{count}" : "")}.");
    }
}
