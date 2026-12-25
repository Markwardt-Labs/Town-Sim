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

    /// <summary>Eases apart those that have walked onto one another and would hide each other.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    /// <param name="step">Moves an enemy by so much across and down, as far as its own kind of ground lets it.</param>
    void Part(ISimContext context, float seconds, Action<MapState, EnemyState, float, float> step);

    /// <summary>Flies on what has been spat.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    /// <param name="strike">Hurts a farmer by so much, with the element of the blow, which is empty for a plain one.</param>
    void Fly(ISimContext context, float seconds, Action<PlayerState, int, string> strike);
}

/// <inheritdoc />
internal sealed class EnemyMoves(IMovement movement) : IEnemyMoves
{
    // However long it lasts, it calls only so often and only while few of those it calls are about.
    private readonly int calls = 3;
    private readonly int company = 3;

    // The aim holds for this long before it goes, which is the time there is to step aside.
    private readonly float committed = 0.3f;
    private readonly float daze = 1.6f;

    // Closer than this, in tiles, two beasts hide one another; each then gives way at this many tiles a second.
    private readonly float elbow = 0.34f;
    private readonly float shove = 0.6f;
    private readonly List<EnemyState> crowd = [];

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
                    Finish(context, enemy, info);
                }

                return true;
            default:
                if (target is null || enemy.Rest > 0 || (script is not null && !Turn(context, map, enemy, info, script, target)) || (script is null && !Ready(context, map, enemy, info, target)))
                {
                    return false;
                }

                enemy.Act = EnemyAct.Winding;
                enemy.ActSeconds = context.Catalog.Shapes.Gaits[Move(enemy, info)].Windup;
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
    public void Part(ISimContext context, float seconds, Action<MapState, EnemyState, float, float> step)
    {
        crowd.Clear();

        // One asleep, lying in wait or taken up with a move stays where it is.
        foreach (EnemyState enemy in context.State.Enemies)
        {
            if (enemy.Act == EnemyAct.None && enemy.Dozing == 0 && context.IsLive(enemy) && context.State.Maps.ContainsKey(enemy.Map))
            {
                crowd.Add(enemy);
            }
        }

        // In order across each map, so that each is held only against those near it.
        crowd.Sort((one, other) => string.CompareOrdinal(one.Map, other.Map) is int order and not 0 ? order : one.X.CompareTo(other.X));

        for (int first = 0; first < crowd.Count; first++)
        {
            EnemyState one = crowd[first];

            for (int second = first + 1; second < crowd.Count && crowd[second].Map == one.Map && crowd[second].X - one.X < elbow; second++)
            {
                EnemyState other = crowd[second];
                float dx = other.X - one.X;
                float dy = other.Y - one.Y;
                float distance = MathF.Sqrt((dx * dx) + (dy * dy));

                if (distance >= elbow)
                {
                    continue;
                }

                // Two on the very same spot part sideways.
                (float across, float down) = distance < 0.01f ? (1f, 0f) : (dx / distance, dy / distance);
                float by = shove * seconds;
                MapState map = context.State.Maps[one.Map];

                if (!context.Catalog.Enemies[one.Kind].IsHeavy)
                {
                    step(map, one, -across * by, -down * by);
                }

                if (!context.Catalog.Enemies[other.Kind].IsHeavy)
                {
                    step(map, other, across * by, down * by);
                }
            }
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
            int hops = Math.Max(1, (int)MathF.Ceiling(context.Catalog.Shapes.ShotPace * seconds / 0.3f));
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

        EnemyGait gait = context.Catalog.Shapes.Gaits[Move(enemy, info)];

        if (length < gait.Near || length > gait.Far)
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
                enemy.ActSeconds = context.Catalog.Shapes.Gaits[Move(enemy, info)].Run;
                return;
        }

        Finish(context, enemy, info);
    }

    // What is spat stings less than the spitter's touch, being far easier to meet.
    private void Spit(ISimContext context, EnemyState enemy, EnemyInfo info)
    {
        IEnemyShapes shapes = context.Catalog.Shapes;
        int volley = shapes.Volley(info, context.Catalog.ScriptOf(enemy.Kind) is not null, enemy.Stage);

        for (int shot = 0; shot < volley; shot++)
        {
            float turn = (shot - ((volley - 1) / 2f)) * shapes.Fan;
            float across = (enemy.AimX * MathF.Cos(turn)) - (enemy.AimY * MathF.Sin(turn));
            float down = (enemy.AimX * MathF.Sin(turn)) + (enemy.AimY * MathF.Cos(turn));
            context.State.Shots.Add(new ShotState { Id = context.State.World.NextId++, Map = enemy.Map, Kind = Shot(context, enemy, info), X = enemy.X, Y = enemy.Y - 0.3f, DriftX = across * shapes.ShotPace, DriftY = down * shapes.ShotPace, Life = shapes.ShotLife, Power = info.Damage * (100 + enemy.Fierce) * 7 / 1000 });
        }

        context.Sound("splash", enemy.Map, enemy.X, enemy.Y);
    }

    // A slam costs a standstill and is seen well ahead, so whoever stays for it is hurt more than by a touch.
    private void Slam(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, Action<PlayerState, int, string> strike)
    {
        float slamReach = context.Catalog.Shapes.SlamReach;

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

        IEnemyShapes shapes = context.Catalog.Shapes;

        for (int step = 1; step <= shapes.SurgeSteps; step++)
        {
            Mark(context, enemy, info, hazard, enemy.X + (enemy.AimX * step * shapes.SurgeStride), enemy.Y + (enemy.AimY * step * shapes.SurgeStride), shapes.SurgeRadius, 0.5f + (step * 0.18f), 0);
        }

        context.Sound("blast", enemy.Map, enemy.X, enemy.Y);
    }

    private void Mark(ISimContext context, EnemyState enemy, EnemyInfo info, string kind, float x, float y, float radius, float delay, int linger)
        => context.State.Zones.Add(new ZoneState { Id = context.State.World.NextId++, Map = enemy.Map, X = x, Y = y, Radius = radius, Delay = delay, Life = linger, Power = Harm(enemy, info, 80), Kind = kind });

    // A ring of shots goes out all around.
    private void Ring(ISimContext context, EnemyState enemy, EnemyInfo info)
    {
        IEnemyShapes shapes = context.Catalog.Shapes;
        int spokes = shapes.Spokes(enemy.Enraged);
        float offset = (enemy.Turn % 2) * MathF.PI / spokes;

        for (int spoke = 0; spoke < spokes; spoke++)
        {
            float angle = offset + (spoke * MathF.Tau / spokes);
            context.State.Shots.Add(new ShotState { Id = context.State.World.NextId++, Map = enemy.Map, Kind = Shot(context, enemy, info), X = enemy.X, Y = enemy.Y - 0.3f, DriftX = MathF.Cos(angle) * shapes.ShotPace, DriftY = MathF.Sin(angle) * shapes.ShotPace, Life = shapes.ShotLife, Power = Harm(enemy, info, 70) });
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
        float stride = info.Speed * context.Catalog.Shapes.Gaits[Move(enemy, info)].Pace * seconds * (enemy.Ailments.ContainsKey("chill") ? 0.65f : 1f);
        (float x, float y) = movement.Move(map, enemy.X, enemy.Y, enemy.AimX * stride, enemy.AimY * stride);
        float made = MathF.Sqrt(((x - enemy.X) * (x - enemy.X)) + ((y - enemy.Y) * (y - enemy.Y)));
        (enemy.X, enemy.Y) = (x, y);

        PlayerState? struck = context.Active.FirstOrDefault(player => player.Map == enemy.Map && player.Invulnerable <= 0 && player.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)
            && MathF.Sqrt(((player.X - x) * (player.X - x)) + ((player.Y - y) * (player.Y - y))) < context.Catalog.Shapes.RunReach);

        if (struck is not null)
        {
            strike(struck, info.Damage * (100 + enemy.Fierce) / 100, info.Element ?? "");
            Finish(context, enemy, info);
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
                Finish(context, enemy, info);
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
            Finish(context, enemy, info);
        }
    }

    private void Finish(ISimContext context, EnemyState enemy, EnemyInfo info)
    {
        enemy.Act = EnemyAct.None;
        enemy.ActSeconds = 0;
        enemy.Rest = context.Catalog.Shapes.Gaits[Move(enemy, info)].Wait * (enemy.Enraged ? 0.6f : 1f);
    }
}
