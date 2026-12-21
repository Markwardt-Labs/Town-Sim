namespace Markwardt.TownSim;

/// <summary>The moves some monsters make besides walking up: charges, pounces, slams, what they spit and whom they call, each shown coming so that it can be stepped out of.</summary>
internal interface IEnemyMoves
{
    /// <summary>Carries an enemy through its own move, starting one when it is ready and a farmer is in range.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The enemy's map.</param>
    /// <param name="enemy">The enemy.</param>
    /// <param name="target">The nearest farmer it can go for, if any.</param>
    /// <param name="seconds">The time passed.</param>
    /// <param name="strike">Hurts a farmer by so much, with the element of the blow, which is empty for a plain one.</param>
    /// <param name="summon">Brings another enemy of a kind to a tile.</param>
    /// <returns>Whether it is taken up with a move, and so neither walks up nor hurts by its touch.</returns>
    bool Busy(ISimContext context, MapState map, EnemyState enemy, PlayerState? target, float seconds, Action<PlayerState, int, string> strike, Action<string, Cell> summon);

    /// <summary>Breaks off a move that is being gathered or run, as a blow or a lullaby does.</summary>
    /// <param name="enemy">The enemy.</param>
    void Break(EnemyState enemy);

    /// <summary>Flies on what has been spat.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    /// <param name="strike">Hurts a farmer by so much, with the element of the blow, which is empty for a plain one.</param>
    void Fly(ISimContext context, float seconds, Action<PlayerState, int, string> strike);
}

/// <inheritdoc />
internal sealed class EnemyMoves(IMovement movement) : IEnemyMoves
{
    // How near and far it starts from, how long it gathers itself and then runs, how many times its own speed it runs at and how long it waits before the next.
    private readonly Dictionary<EnemyMove, (float Near, float Far, float Windup, float Run, float Pace, float Wait)> gaits = new()
    {
        [EnemyMove.Charge] = (2.2f, 6, 0.7f, 0.75f, 3.2f, 3.5f),
        [EnemyMove.Pounce] = (1.3f, 3.2f, 0.45f, 0.3f, 3, 2.5f),
        [EnemyMove.Spit] = (2.5f, 6.5f, 0.75f, 0, 0, 3.5f),
        [EnemyMove.Slam] = (0, 2.4f, 0.9f, 0, 0, 4),
        [EnemyMove.Call] = (0, 9, 1, 0, 0, 8),
        [EnemyMove.Rain] = (0, 9, 1, 0, 0, 5),
        [EnemyMove.Ring] = (0, 8, 0.9f, 0, 0, 5),
        [EnemyMove.Surge] = (0, 10, 1.1f, 0, 0, 5),
        [EnemyMove.Ward] = (0, 12, 0.8f, 0, 0, 9),
    };

    // A slam reaches this far, a little short of where it is begun from, so that one step back clears it.
    private readonly float slamReach = 2.2f;
    private readonly float fan = 0.35f;

    // However long it lasts, it calls only so often and only while few of those it calls are about.
    private readonly int calls = 3;
    private readonly int company = 3;

    // The aim holds for this long before it goes, which is the time there is to step aside.
    private readonly float committed = 0.3f;
    private readonly float daze = 1.6f;
    private readonly float shotPace = 5.5f;
    private readonly float shotLife = 1.4f;

    /// <inheritdoc />
    public bool Busy(ISimContext context, MapState map, EnemyState enemy, PlayerState? target, float seconds, Action<PlayerState, int, string> strike, Action<string, Cell> summon)
    {
        EnemyInfo info = context.Catalog.Enemies[enemy.Kind];

        BossScript? script = context.Catalog.ScriptOf(enemy.Kind);

        if (info.Move == EnemyMove.None && script is null)
        {
            return false;
        }

        enemy.Rest = MathF.Max(0, enemy.Rest - seconds);

        switch (enemy.Act)
        {
            case EnemyAct.Winding:
                Wind(context, map, enemy, info, target, seconds, strike, summon);
                return true;
            case EnemyAct.Charging:
                Run(context, map, enemy, info, seconds, strike);
                return true;
            case EnemyAct.Dazed:
                enemy.ActSeconds -= seconds;

                if (enemy.ActSeconds <= 0)
                {
                    Finish(enemy, info);
                }

                return true;
            default:
                if (target is null || enemy.Rest > 0 || (script is not null && !Turn(context, map, enemy, info, script, target)) || (script is null && !Ready(context, map, enemy, info, target)))
                {
                    return false;
                }

                enemy.Act = EnemyAct.Winding;
                enemy.ActSeconds = gaits[Move(enemy, info)].Windup;
                Aim(enemy, target);
                context.Sound(Move(enemy, info) == EnemyMove.Spit ? "skip" : "huff", enemy.Map, enemy.X, enemy.Y);
                return true;
        }
    }

    /// <inheritdoc />
    public void Break(EnemyState enemy)
    {
        if (enemy.Act is EnemyAct.Winding or EnemyAct.Charging)
        {
            enemy.Act = EnemyAct.None;
            enemy.ActSeconds = 0;
            enemy.Rest = 1.5f;
        }
    }

    /// <inheritdoc />
    public void Fly(ISimContext context, float seconds, Action<PlayerState, int, string> strike)
    {
        foreach (ShotState shot in context.State.Shots.ToList())
        {
            if (!context.State.Maps.TryGetValue(shot.Map, out MapState? map) || !context.Active.Any(player => player.Map == shot.Map))
            {
                context.State.Shots.Remove(shot);
                continue;
            }

            // Short hops, so that none passes through anyone between two moments.
            int hops = Math.Max(1, (int)MathF.Ceiling(shotPace * seconds / 0.3f));
            float hop = seconds / hops;
            shot.Life -= seconds;

            for (int step = 0; step < hops && shot.Life > 0; step++)
            {
                shot.X += shot.DriftX * hop;
                shot.Y += shot.DriftY * hop;

                PlayerState? struck = context.Active.FirstOrDefault(player => player.Map == shot.Map && player.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)
                    && MathF.Abs(player.X - shot.X) < 0.5f && MathF.Abs(player.Y - 0.3f - shot.Y) < 0.55f);

                if (struck is not null)
                {
                    // One still reeling from a blow is not hurt again, though what hit them bursts all the same.
                    if (struck.Invulnerable <= 0)
                    {
                        strike(struck, shot.Power, "");
                    }

                    shot.Life = 0;
                }
                else if (map.Shields(new Cell((int)MathF.Floor(shot.X), (int)MathF.Floor(shot.Y + 0.3f))))
                {
                    shot.Life = 0;
                }
            }

            if (shot.Life <= 0)
            {
                context.Effect("splat_" + shot.Kind, shot.Map, shot.X, shot.Y);
                context.State.Shots.Remove(shot);
            }
        }
    }

    // It must have a clear run or a clear shot, or it walks up like any other.
    private bool Ready(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, PlayerState target)
    {
        float dx = target.X - enemy.X;
        float dy = target.Y - enemy.Y;
        float length = MathF.Sqrt((dx * dx) + (dy * dy));

        if (length < gaits[Move(enemy, info)].Near || length > gaits[Move(enemy, info)].Far)
        {
            return false;
        }

        if (Move(enemy, info) == EnemyMove.Call)
        {
            return enemy.Called < calls && context.State.Enemies.Count(other => other.Map == enemy.Map && other.Kind == Adds(context, enemy, info)) < company;
        }

        if (Move(enemy, info) == EnemyMove.Ward)
        {
            return !enemy.Ailments.ContainsKey("shielded");
        }

        return Move(enemy, info) is EnemyMove.Rain or EnemyMove.Ring or EnemyMove.Surge || Clear(map, enemy, target, Move(enemy, info) is EnemyMove.Spit or EnemyMove.Slam);
    }

    // Whether nothing stands between: what flies or shakes the ground passes water and drops, but what runs does not.
    private bool Clear(MapState map, EnemyState enemy, PlayerState target, bool over)
    {
        float dx = target.X - enemy.X;
        float dy = target.Y - enemy.Y;
        int looks = Math.Max(1, (int)MathF.Ceiling(MathF.Sqrt((dx * dx) + (dy * dy)) / 0.4f));

        return Enumerable.Range(1, looks - 1).All(look =>
        {
            Cell cell = new((int)MathF.Floor(enemy.X + (dx * look / looks)), (int)MathF.Floor(enemy.Y + (dy * look / looks)));
            return over ? !map.Shields(cell) : !map.IsBlocked(cell);
        });
    }

    private void Aim(EnemyState enemy, PlayerState target)
    {
        float dx = target.X - enemy.X;
        float dy = target.Y - enemy.Y;
        float length = MathF.Max(0.01f, MathF.Sqrt((dx * dx) + (dy * dy)));
        enemy.AimX = dx / length;
        enemy.AimY = dy / length;
    }

    private void Wind(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, PlayerState? target, float seconds, Action<PlayerState, int, string> strike, Action<string, Cell> summon)
    {
        enemy.ActSeconds -= seconds;

        if (enemy.ActSeconds > committed && target is not null)
        {
            Aim(enemy, target);
        }

        if (enemy.ActSeconds > 0)
        {
            return;
        }

        switch (Move(enemy, info))
        {
            case EnemyMove.Spit:
                Spit(context, enemy, info);
                break;
            case EnemyMove.Slam:
                Slam(context, map, enemy, info, strike);
                break;
            case EnemyMove.Call:
                Call(context, map, enemy, info, summon);
                break;
            case EnemyMove.Rain:
                Rain(context, enemy, info);
                break;
            case EnemyMove.Ring:
                Ring(context, enemy, info);
                break;
            case EnemyMove.Surge:
                Surge(context, enemy, info);
                break;
            case EnemyMove.Ward:
                Ward(context, enemy);
                break;
            default:
                enemy.Act = EnemyAct.Charging;
                enemy.ActSeconds = gaits[Move(enemy, info)].Run;
                return;
        }

        Finish(enemy, info);
    }

    // What is spat stings less than the spitter's touch, being far easier to meet.
    private void Spit(ISimContext context, EnemyState enemy, EnemyInfo info)
    {
        int volley = context.Catalog.ScriptOf(enemy.Kind) is null ? info.Volley : Math.Max(info.Volley, 1 + (2 * Math.Min(enemy.Stage, 2)));

        for (int shot = 0; shot < volley; shot++)
        {
            float turn = (shot - ((volley - 1) / 2f)) * fan;
            float across = (enemy.AimX * MathF.Cos(turn)) - (enemy.AimY * MathF.Sin(turn));
            float down = (enemy.AimX * MathF.Sin(turn)) + (enemy.AimY * MathF.Cos(turn));
            context.State.Shots.Add(new ShotState { Id = context.State.World.NextId++, Map = enemy.Map, Kind = Shot(context, enemy, info), X = enemy.X, Y = enemy.Y - 0.3f, DriftX = across * shotPace, DriftY = down * shotPace, Life = shotLife, Power = info.Damage * (100 + enemy.Fierce) * 7 / 1000 });
        }

        context.Sound("splash", enemy.Map, enemy.X, enemy.Y);
    }

    // A slam costs a standstill and is seen well ahead, so whoever stays for it is hurt more than by a touch.
    private void Slam(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, Action<PlayerState, int, string> strike)
    {
        foreach (PlayerState player in context.Active.Where(player => player.Map == enemy.Map && player.Invulnerable <= 0 && player.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)).ToList())
        {
            float dx = player.X - enemy.X;
            float dy = player.Y - enemy.Y;

            if (MathF.Sqrt((dx * dx) + (dy * dy)) <= slamReach && Clear(map, enemy, player, true))
            {
                strike(player, info.Damage * (100 + enemy.Fierce) * 3 / 200, info.Element ?? "");
            }
        }

        context.Sound("blast", enemy.Map, enemy.X, enemy.Y);

        for (int spoke = 0; spoke < 10; spoke++)
        {
            float angle = spoke * MathF.Tau / 10;
            context.Effect("grit", enemy.Map, enemy.X + (MathF.Cos(angle) * slamReach * 0.8f), enemy.Y + (MathF.Sin(angle) * slamReach * 0.8f) - 0.4f);
        }
    }

    // Those called come up on open ground beside it, never on top of anyone.
    private void Call(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, Action<string, Cell> summon)
    {
        Cell middle = new((int)MathF.Floor(enemy.X), (int)MathF.Floor(enemy.Y));
        List<Cell> beside = [.. from y in Enumerable.Range(middle.Y - 2, 5)
            from x in Enumerable.Range(middle.X - 2, 5)
            let cell = new Cell(x, y)
            where cell != middle && map.Contains(cell) && !map.IsBlocked(cell) && !context.Active.Any(player => player.Map == map.Id && player.Stands(cell))
            select cell];
        int come = Math.Min(2, beside.Count);

        for (int one = 0; one < come; one++)
        {
            Cell cell = beside[context.Random.Next(beside.Count)];
            beside.Remove(cell);
            summon(Adds(context, enemy, info)!, cell);
            context.Effect("defeat", enemy.Map, cell.X + 0.5f, cell.Y + 0.4f);
        }

        enemy.Called++;
        context.Sound("gong", enemy.Map, enemy.X, enemy.Y);
    }

    // The move it is making: for a boss, the one its pattern turned to.
    private EnemyMove Move(EnemyState enemy, EnemyInfo info)
        => enemy.Doing != EnemyMove.None ? enemy.Doing : info.Move;

    private string Shot(ISimContext context, EnemyState enemy, EnemyInfo info)
        => context.Catalog.ScriptOf(enemy.Kind)?.Shot ?? info.Shot ?? "ember";

    private string? Adds(ISimContext context, EnemyState enemy, EnemyInfo info)
        => context.Catalog.ScriptOf(enemy.Kind)?.Adds ?? info.Calls;

    // Turns to the next move of its phase's pattern that it can make now, so that a boss never stands idle for want of one.
    private bool Turn(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, BossScript script, PlayerState target)
    {
        IReadOnlyList<EnemyMove> pattern = script.Moves[Math.Min(enemy.Stage, script.Moves.Count - 1)];

        for (int offset = 0; offset < pattern.Count; offset++)
        {
            enemy.Doing = pattern[(enemy.Turn + offset) % pattern.Count];

            if (Ready(context, map, enemy, info, target))
            {
                enemy.Turn += offset + 1;
                return true;
            }
        }

        enemy.Doing = EnemyMove.None;
        return false;
    }

    private int Harm(EnemyState enemy, EnemyInfo info, int share)
        => info.Damage * (100 + enemy.Fierce) * share / 10000;

    // Ground is marked under and about the farmers, to break a moment later.
    private void Rain(ISimContext context, EnemyState enemy, EnemyInfo info)
    {
        string hazard = context.Catalog.ScriptOf(enemy.Kind)?.Hazard ?? "rocks";

        foreach (PlayerState player in context.Active.Where(player => player.Map == enemy.Map && player.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)).Take(4).ToList())
        {
            Mark(context, enemy, info, hazard, player.X, player.Y, 1.5f, 1.1f, enemy.Enraged ? 5 : 0);
            Mark(context, enemy, info, hazard, player.X + (context.Random.NextSingle() * 4) - 2, player.Y + (context.Random.NextSingle() * 4) - 2, 1.3f, 1.5f, 0);
        }

        context.Sound("gong", enemy.Map, enemy.X, enemy.Y);
    }

    // A line of ground along the way it faces breaks one after another.
    private void Surge(ISimContext context, EnemyState enemy, EnemyInfo info)
    {
        string hazard = context.Catalog.ScriptOf(enemy.Kind)?.Hazard ?? "rocks";

        for (int step = 1; step <= 7; step++)
        {
            Mark(context, enemy, info, hazard, enemy.X + (enemy.AimX * step * 1.2f), enemy.Y + (enemy.AimY * step * 1.2f), 1f, 0.5f + (step * 0.18f), 0);
        }

        context.Sound("blast", enemy.Map, enemy.X, enemy.Y);
    }

    private void Mark(ISimContext context, EnemyState enemy, EnemyInfo info, string kind, float x, float y, float radius, float delay, int linger)
        => context.State.Zones.Add(new ZoneState { Id = context.State.World.NextId++, Map = enemy.Map, X = x, Y = y, Radius = radius, Delay = delay, Life = linger, Power = Harm(enemy, info, 80), Kind = kind });

    // A ring of shots goes out all around.
    private void Ring(ISimContext context, EnemyState enemy, EnemyInfo info)
    {
        int spokes = enemy.Enraged ? 14 : 10;
        float offset = (enemy.Turn % 2) * MathF.PI / spokes;

        for (int spoke = 0; spoke < spokes; spoke++)
        {
            float angle = offset + (spoke * MathF.Tau / spokes);
            context.State.Shots.Add(new ShotState { Id = context.State.World.NextId++, Map = enemy.Map, Kind = Shot(context, enemy, info), X = enemy.X, Y = enemy.Y - 0.3f, DriftX = MathF.Cos(angle) * shotPace, DriftY = MathF.Sin(angle) * shotPace, Life = shotLife, Power = Harm(enemy, info, 70) });
        }

        context.Sound("splash", enemy.Map, enemy.X, enemy.Y);
    }

    // It wraps itself in a shield that has to be broken before it can be hurt.
    private void Ward(ISimContext context, EnemyState enemy)
    {
        enemy.Ailments["shielded"] = new AilmentState { Seconds = 14, Power = enemy.Vigor / 10 };
        context.Effect("status_shielded", enemy.Map, enemy.X, enemy.Y - 1f);
        context.Sound("gong", enemy.Map, enemy.X, enemy.Y);
    }

    private void Run(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, float seconds, Action<PlayerState, int, string> strike)
    {
        float stride = info.Speed * gaits[Move(enemy, info)].Pace * seconds * (enemy.Ailments.ContainsKey("chill") ? 0.65f : 1f);
        (float x, float y) = movement.Move(map, enemy.X, enemy.Y, enemy.AimX * stride, enemy.AimY * stride);
        float made = MathF.Sqrt(((x - enemy.X) * (x - enemy.X)) + ((y - enemy.Y) * (y - enemy.Y)));
        (enemy.X, enemy.Y) = (x, y);

        PlayerState? struck = context.Active.FirstOrDefault(player => player.Map == enemy.Map && player.Invulnerable <= 0 && player.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)
            && MathF.Sqrt(((player.X - x) * (player.X - x)) + ((player.Y - y) * (player.Y - y))) < 0.8f);

        if (struck is not null)
        {
            strike(struck, info.Damage * (100 + enemy.Fierce) / 100, info.Element ?? "");
            Finish(enemy, info);
            return;
        }

        if (made < stride * 0.4f)
        {
            if (Move(enemy, info) == EnemyMove.Charge)
            {
                enemy.Act = EnemyAct.Dazed;
                enemy.ActSeconds = daze;
                context.Sound("knock", enemy.Map, x, y);
                context.Effect("grit", enemy.Map, x + (enemy.AimX * 0.4f), y);
            }
            else
            {
                Finish(enemy, info);
            }

            return;
        }

        if (Move(enemy, info) == EnemyMove.Charge && (int)(enemy.ActSeconds / 0.15f) != (int)((enemy.ActSeconds - seconds) / 0.15f))
        {
            context.Effect("grit", enemy.Map, x, y - 0.3f);
        }

        enemy.ActSeconds -= seconds;

        if (enemy.ActSeconds <= 0)
        {
            Finish(enemy, info);
        }
    }

    private void Finish(EnemyState enemy, EnemyInfo info)
    {
        enemy.Act = EnemyAct.None;
        enemy.ActSeconds = 0;
        enemy.Rest = gaits[Move(enemy, info)].Wait * (enemy.Enraged ? 0.6f : 1f);
    }
}
