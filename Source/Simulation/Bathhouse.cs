namespace Markwardt.TownSim;

/// <summary>The steaming hollow's bathing pools and the bathhouse that keeps them: soaking puts a farmer right by degrees, and a long one leaves a glow that lasts a while.</summary>
internal interface IBathhouse
{
    /// <summary>Gets how many seconds a full soak takes.</summary>
    float SoakSeconds { get; }

    /// <summary>Has a player settle into a pool, when the rules allow it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asks.</param>
    /// <param name="target">The pool tile they asked for.</param>
    /// <returns>True when the tile was a pool, so that nothing else is done with the request.</returns>
    bool Soak(ISimContext context, PlayerState player, Cell target);

    /// <summary>Lets a soak go on for a moment: the water mends a little, and the end of a long soak leaves the glow.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The soaking player.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, PlayerState player, float seconds);

    /// <summary>Has a player climb out of the water, which also ends a soak early.</summary>
    /// <param name="player">The player.</param>
    void Rise(PlayerState player);

    /// <summary>Has a player knock at the bathhouse door, where its keeper sells what a soak is better for.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who knocks.</param>
    void Visit(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Bathhouse : IBathhouse
{
    private readonly Dictionary<string, float> carried = [];
    private readonly Dictionary<string, float> mending = [];
    private readonly Dictionary<string, float> steamed = [];
    private readonly float energyPerSecond = 2f;
    private readonly float healthPerSecond = 1.2f;
    private readonly float reach = 2.2f;
    private readonly float wary = 6f;

    /// <inheritdoc />
    public float SoakSeconds { get; } = 24;

    /// <inheritdoc />
    public bool Soak(ISimContext context, PlayerState player, Cell target)
    {
        if (!context.State.Maps.TryGetValue(player.Map, out MapState? map) || map.GroundAt(target) != Ground.Onsen)
        {
            return false;
        }

        if (MathF.Abs(target.X + 0.5f - player.X) > reach || MathF.Abs(target.Y + 0.5f - player.Y) > reach)
        {
            return true;
        }

        if (Lurking(context, player))
        {
            context.Toast(player.Id, "Something is lurking about. Nobody can relax like that.");
            return true;
        }

        if (map.ObjectAt(target) is not null || map.BuildingAt(target) is not null)
        {
            return true;
        }

        player.Mounted = false;
        player.Moving = false;
        player.X = target.X + 0.5f;
        player.Y = target.Y + 0.6f;
        player.Facing = Direction.Down;
        player.Activity = PlayerActivity.Soaking;
        player.ActivitySeconds = SoakSeconds;
        carried[player.Id] = 0;
        mending[player.Id] = 0;
        steamed[player.Id] = 0;
        context.Sound("splash", player.Map, player.X, player.Y);
        context.Effect("steam", player.Map, player.X, player.Y);
        context.Toast(player.Id, context.State.World.Season == Season.Winter ? "The snow lies all round, and the water is the warmest thing in the valley. Stay a while." : "The water is hot enough to make you sigh. Stay a while.");
        return true;
    }

    /// <inheritdoc />
    public void Update(ISimContext context, PlayerState player, float seconds)
    {
        if (!context.State.Maps.TryGetValue(player.Map, out MapState? map) || map.GroundAt(new Cell((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y - 0.1f))) != Ground.Onsen)
        {
            Rise(player);
            return;
        }

        if (Lurking(context, player))
        {
            context.Toast(player.Id, "Something is lurking about. You climb out.");
            Rise(player);
            return;
        }

        // Cold air over warm water is the sweetest soak, and mends a half as much again.
        float rate = context.State.World.Season == Season.Winter ? 1.5f : 1f;
        float energy = carried.GetValueOrDefault(player.Id) + (energyPerSecond * rate * seconds);
        int gained = (int)energy;
        carried[player.Id] = energy - gained;
        player.Energy = Math.Min(player.MaxEnergy, player.Energy + gained);
        float health = mending.GetValueOrDefault(player.Id) + (healthPerSecond * rate * seconds);
        int mended = (int)health;
        mending[player.Id] = health - mended;
        player.Health = Math.Min(player.MaxHealth, player.Health + mended);

        float puff = steamed.GetValueOrDefault(player.Id) + seconds;

        if (puff >= 1.5f)
        {
            puff -= 1.5f;
            context.Effect("steam", player.Map, player.X, player.Y);
        }

        steamed[player.Id] = puff;
        player.ActivitySeconds -= seconds;

        if (player.ActivitySeconds <= 0)
        {
            Finish(context, player);
        }
    }

    /// <inheritdoc />
    public void Rise(PlayerState player)
    {
        if (player.Activity == PlayerActivity.Soaking)
        {
            player.Activity = PlayerActivity.Idle;
            player.ActivitySeconds = 0;
        }

        carried.Remove(player.Id);
        mending.Remove(player.Id);
        steamed.Remove(player.Id);
    }

    /// <inheritdoc />
    public void Visit(ISimContext context, PlayerState player)
    {
        if (context.State.Villagers.TryGetValue("yarrow", out VillagerState? keeper) && keeper.Arrived)
        {
            context.Events.Add(new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "yarrow" });
            return;
        }

        context.Toast(player.Id, "A sign hangs on the bathhouse door: Closed until a keeper comes. The pools are free to anyone.");
    }

    private void Finish(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;
        Rise(player);
        context.Effect("heart", player.Map, player.X, player.Y - 1.4f);

        if (player.Soaked == world.Day)
        {
            context.Toast(player.Id, "You step out pink and spotless. One long soak a day is all the glow the water gives.");
            return;
        }

        player.Soaked = world.Day;
        player.MellowUntil = world.GlowEnds(context.State.Phase);
        world.Count("soaks");
        context.Toast(player.Id, "You step out glowing and loose in every joint. You walk lighter and tools feel lighter, for a good while.");
    }

    private bool Lurking(ISimContext context, PlayerState player)
        => context.State.Enemies.Any(enemy => enemy.Map == player.Map && MathF.Abs(enemy.X - player.X) < wary && MathF.Abs(enemy.Y - player.Y) < wary);
}
