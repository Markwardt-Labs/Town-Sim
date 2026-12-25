namespace Markwardt.TownSim;

internal sealed partial class Combat
{
    private readonly float zoneTick = 0.6f;
    private readonly int adds = 2;

    // A great beast grows fiercer as it is worn down, calls help at each turn of its fight and, once nearly done, is enraged.
    private void Direct(ISimContext context, MapState map, EnemyState enemy, BossScript script, List<PlayerState> players, float seconds, Action<string, Cell> summon)
    {
        int percent = Math.Max(0, enemy.Health * 100 / Math.Max(1, enemy.Vigor));
        int stage = script.Phases.Count(threshold => percent <= threshold);

        if (stage > enemy.Stage)
        {
            enemy.Stage = stage;
            enemy.Rest = MathF.Max(enemy.Rest, 1f);
            enemy.Fierce += 10;
            moves.Break(enemy);
            context.Effect("phase", enemy.Map, enemy.X, enemy.Y - 1f);
            context.Sound("gong", enemy.Map, enemy.X, enemy.Y);

            if (script.Adds is { } kind)
            {
                for (int each = 0; each < adds; each++)
                {
                    summon(kind, map.OpenNear(new Cell((int)enemy.X + (each == 0 ? -2 : 2), (int)enemy.Y + 1)));
                }
            }
        }

        if (!enemy.Enraged && percent <= script.Enrage)
        {
            enemy.Enraged = true;
            enemy.Fierce += 20;
            context.Effect("enrage", enemy.Map, enemy.X, enemy.Y - 1f);
        }

        enemy.Beat -= seconds;

        if (enemy.Beat <= 0 && script.Hazard is { } hazard && players.FirstOrDefault(player => player.Map == enemy.Map && player.Activity != PlayerActivity.Downed && (enemy.Map == "arena" || Distance(enemy, player) < 7)) is { } near)
        {
            enemy.Beat = enemy.Enraged ? 5 : 8;
            context.State.Zones.Add(new ZoneState { Id = context.State.World.NextId++, Map = enemy.Map, X = near.X + context.Random.NextSingle() - 0.5f, Y = near.Y + context.Random.NextSingle() - 0.5f, Radius = 1.6f, Delay = 1f, Life = 7, Power = context.Catalog.Enemies[enemy.Kind].Damage / 5, Kind = hazard });
        }
    }

    // Marked ground breaks when its moment is up, and the foul kind then lingers, leaving its mark on whoever stands in it.
    private void Shatter(ISimContext context, float seconds)
    {
        foreach (ZoneState zone in context.State.Zones.ToList())
        {
            bool waiting = zone.Delay > 0;
            zone.Delay -= seconds;

            if (waiting && zone.Delay <= 0)
            {
                context.Effect("zone_" + zone.Kind, zone.Map, zone.X, zone.Y);
                context.Sound("blast", zone.Map, zone.X, zone.Y);

                // Rolling through the break is slipping a blow, and shows as one.
                foreach (PlayerState player in context.Active.Where(player => player.Map == zone.Map && player.Activity != PlayerActivity.Downed && player.Rolling > 0 && Covers(zone, player)).ToList())
                {
                    Evaded(context, player);
                }

                foreach (PlayerState player in Within(context, zone))
                {
                    if (player.Invulnerable <= 0)
                    {
                        Hurt(context, player, zone.Power, Learned(context), zone.Kind switch { "ember" or "geyser" => "heat", "frost" => "cold", "shadow" => "dark", _ => "" });
                        Foul(context, player, zone);
                    }
                }

                if (zone.Life <= 0)
                {
                    context.State.Zones.Remove(zone);
                }

                continue;
            }

            if (zone.Delay > 0)
            {
                continue;
            }

            zone.Life -= seconds;
            zone.Tick -= seconds;

            if (zone.Tick <= 0)
            {
                zone.Tick = zoneTick;

                foreach (PlayerState player in Within(context, zone))
                {
                    Foul(context, player, zone);
                }
            }

            if (zone.Life <= 0)
            {
                context.State.Zones.Remove(zone);
            }
        }
    }

    private IEnumerable<PlayerState> Within(ISimContext context, ZoneState zone)
        => context.Active.Where(player => player.Map == zone.Map && player.Activity != PlayerActivity.Downed && player.Rolling <= 0 && Covers(zone, player)).ToList();

    private bool Covers(ZoneState zone, PlayerState player)
        => MathF.Sqrt(((player.X - zone.X) * (player.X - zone.X)) + ((player.Y - zone.Y) * (player.Y - zone.Y))) <= zone.Radius;

    // What the ground of each kind leaves on a farmer standing in it.
    private void Foul(ISimContext context, PlayerState player, ZoneState zone)
    {
        string? status = zone.Kind switch
        {
            "thorns" => "bleed",
            "bog" => "poison",
            "shadow" => "weakened",
            "sand" or "frost" or "tide" => "chill",
            "shock" => "shock",
            "ember" or "geyser" => "burn",
            _ => null,
        };

        if (status is not null)
        {
            Afflict(context, player, status, 70);
        }
    }

    // A great beast that falls is a fact of the world, whose telling is left for the farmers who stood against it.
    private void Vanquished(ISimContext context, EnemyState enemy, string kind)
    {
        context.State.World.Count("fact_boss_" + kind, context.State.World.Total("fact_boss_" + kind) == 0 ? 1 : 0);

        if (context.Catalog.BossReactions.Any(reaction => reaction.Kind == kind))
        {
            foreach (PlayerState victor in context.Active.Where(other => other.Map == enemy.Map && !other.Arcs.ContainsKey("react_" + kind)))
            {
                victor.Arcs["react_" + kind] = 1;
            }
        }
    }
}
