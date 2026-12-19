namespace Markwardt.TownSim;

/// <summary>The heat, the cold and the dark of the far places, which wear a farmer down unless the right ring is worn.</summary>
internal interface IExposure
{
    /// <summary>Names what a map wears on those who stay in it.</summary>
    /// <param name="map">The map's identifier.</param>
    /// <returns>"heat", "cold" or "dark", or an empty string for a map with none of them.</returns>
    string HazardOf(string map);

    /// <summary>Tells which ring turns a hazard away.</summary>
    /// <param name="hazard">The hazard.</param>
    /// <returns>The ring's identifier.</returns>
    string WardOf(string hazard);

    /// <summary>Wears down whoever is out in a hazard without its ring, a little for every few seconds they stay.</summary>
    /// <param name="context">The game.</param>
    /// <param name="players">The players who are out and about.</param>
    /// <param name="seconds">How long the step is.</param>
    void Update(ISimContext context, IReadOnlyList<PlayerState> players, float seconds);
}

/// <inheritdoc />
internal sealed class Exposure(IMovement movement) : IExposure
{
    private readonly Dictionary<string, float> worn = [];
    private readonly Dictionary<string, string> told = [];
    private readonly Dictionary<string, float> spun = [];
    private readonly float every = 4f;

    /// <inheritdoc />
    public string HazardOf(string map)
        => map == "cinder" || (map.IsMine && map.FloorNumber is >= 20 and < 30) ? "heat"
            : map == "glacier" || (map.IsMine && map.FloorNumber is >= 30 and < 40) ? "cold"
            : map.IsMine && map.FloorNumber >= 40 ? "dark"
            : "";

    /// <inheritdoc />
    public string WardOf(string hazard)
        => hazard switch { "heat" => "ember_ring", "cold" => "frost_ring", _ => "abyss_ring" };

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

    /// <inheritdoc />
    public void Update(ISimContext context, IReadOnlyList<PlayerState> players, float seconds)
    {
        foreach (PlayerState player in players)
        {
            Churn(context, player, seconds);
            string hazard = player.Activity == PlayerActivity.Downed ? "" : HazardOf(player.Map);

            if (hazard.Length == 0)
            {
                worn.Remove(player.Id);
                told.Remove(player.Id);
                continue;
            }

            if (player.Ring == WardOf(hazard))
            {
                continue;
            }

            if (told.GetValueOrDefault(player.Id) != player.Map)
            {
                told[player.Id] = player.Map;
                context.Toast(player.Id, hazard switch { "heat" => "Scorching heat", "cold" => "Bitter cold", _ => "Smothering dark" });
            }

            float spent = worn.GetValueOrDefault(player.Id) + seconds;

            if (spent >= every)
            {
                spent -= every;

                if (player.Energy > 0)
                {
                    player.Energy = Math.Max(0, player.Energy - 3);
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
