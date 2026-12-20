namespace Markwardt.TownSim;

/// <summary>The heat, the cold and the dark of the far places, which wear a farmer down unless the right ring or meal holds them off.</summary>
internal interface IExposure
{
    /// <summary>Wears down whoever is out in a hazard, a little for every few seconds they stay, less with a meal's ward and not at all with its ring.</summary>
    /// <param name="context">The game.</param>
    /// <param name="players">The players who are out and about.</param>
    /// <param name="seconds">How long the step is.</param>
    void Update(ISimContext context, IReadOnlyList<PlayerState> players, float seconds);
}

/// <inheritdoc />
internal sealed class Exposure(IMovement movement, IWards wards, IEating eating) : IExposure
{
    private readonly Dictionary<string, float> worn = [];
    private readonly Dictionary<string, string> told = [];
    private readonly Dictionary<string, float> spun = [];
    private readonly Dictionary<string, string> entered = [];
    private readonly Dictionary<string, float> steady = [];
    private readonly Dictionary<string, float> walking = [];
    private readonly int walkTens = 18;
    private readonly float every = 4f;
    private readonly int drain = 40;

    // A ship near a whirlpool is drawn in, and the bigger the ship the better it stands against the pull.
    private void Churn(ISimContext context, PlayerState player, float seconds)
    {
        if (!player.Afloat || player.Map != "sea" || player.Activity == PlayerActivity.Downed || !context.State.Maps["sea"].Places.TryGetValue("whirlpool", out Cell eye))
        {
            return;
        }

        MapState sea = context.State.Maps["sea"];
        float dx = eye.X + 0.5f - player.X;
        float dy = eye.Y + 0.5f - player.Y;
        float distance = MathF.Sqrt((dx * dx) + (dy * dy));

        if (distance > 6 || distance < 0.4f)
        {
            return;
        }

        float pull = MathF.Max(0.4f, 2.4f - (0.3f * context.State.World.Total("ship_level"))) * seconds;
        (player.X, player.Y) = movement.Move(sea, player.X, player.Y, dx / distance * pull, dy / distance * pull, true);
        float turning = spun.GetValueOrDefault(player.Id) + seconds;

        if (turning >= 1f)
        {
            turning = 0;
            context.Effect("splash", "sea", eye.X + 0.5f + (context.Random.NextSingle() * 3) - 1.5f, eye.Y + 0.5f + (context.Random.NextSingle() * 3) - 1.5f);

            if (distance < 2.5f)
            {
                player.Health = Math.Max(10, player.Health - 3);
            }
        }

        spun[player.Id] = turning;
    }

    // Every three minutes spent in a hazard under one strength of ward is tallied; the first three minutes under a strength in each of the three hazards count that strength as walked. A ring stands for the third.
    private void Walk(ISimContext context, PlayerState player, string hazard, float seconds)
    {
        int strength = player.Ring == wards.RingOf(hazard) ? 3 : player.Potency(wards.BuffOf(hazard), context.State.Minutes);

        if (strength == 0)
        {
            return;
        }

        string key = $"{player.Id}:{hazard}:{strength}";
        float held = walking.GetValueOrDefault(key) + seconds;
        int tens = (int)(held / 10);
        walking[key] = held - (tens * 10);

        for (int step = 0; step < tens; step++)
        {
            string total = $"walk_{hazard}_{strength}";
            context.State.World.Count(total);

            if (context.State.World.Total(total) == walkTens)
            {
                context.State.World.Count($"walker_{strength}");
            }
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context, IReadOnlyList<PlayerState> players, float seconds)
    {
        foreach (PlayerState player in players)
        {
            Churn(context, player, seconds);
            eating.Pack(context, player);
            string hazard = player.Activity == PlayerActivity.Downed ? "" : wards.HazardOf(player.Map);

            if (hazard.Length == 0)
            {
                worn.Remove(player.Id);
                told.Remove(player.Id);
                entered.Remove(player.Id);
                continue;
            }

            if (entered.GetValueOrDefault(player.Id) != player.Map)
            {
                entered[player.Id] = player.Map;
                context.State.World.Count("entered_" + hazard);
            }

            if (player.Ring != wards.RingOf(hazard) && player.Potency(wards.BuffOf(hazard), context.State.Minutes) == 3)
            {
                float held = steady.GetValueOrDefault(player.Id) + seconds;
                int tens = (int)(held / 10);
                steady[player.Id] = held - (tens * 10);

                if (tens > 0)
                {
                    context.State.World.Count("warded_" + hazard, tens);
                }
            }

            Walk(context, player, hazard, seconds);
            float strain = wards.Strain(player, player.Map, context.State.Minutes);

            if (strain <= 0)
            {
                continue;
            }

            if (told.GetValueOrDefault(player.Id) != player.Map)
            {
                told[player.Id] = player.Map;
                context.Toast(player.Id, hazard switch { "heat" => "Scorching heat", "cold" => "Bitter cold", _ => "Smothering dark" });
            }

            float spent = worn.GetValueOrDefault(player.Id) + (seconds * (player.Fullness > 0 ? strain : wards.Wear(player, player.Map, context.State.Minutes)));

            if (spent >= every)
            {
                spent -= every;

                if (player.Fullness > 0)
                {
                    player.Burn(drain, context.State.Minutes);
                }
                else
                {
                    player.Health = Math.Max(10, player.Health - 2);
                }
            }

            worn[player.Id] = spent;
        }
    }
}
