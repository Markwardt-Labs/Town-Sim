namespace Markwardt.TownSim;

/// <summary>The moves some monsters make besides walking up: charges, pounces and what they spit, each shown coming so that it can be stepped out of.</summary>
internal interface IEnemyMoves
{
    /// <summary>Carries an enemy through its own move, starting one when it is ready and a farmer is in range.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The enemy's map.</param>
    /// <param name="enemy">The enemy.</param>
    /// <param name="target">The nearest farmer it can go for, if any.</param>
    /// <param name="seconds">The time passed.</param>
    /// <param name="strike">Hurts a farmer by so much.</param>
    /// <returns>Whether it is taken up with a move, and so neither walks up nor hurts by its touch.</returns>
    bool Busy(ISimContext context, MapState map, EnemyState enemy, PlayerState? target, float seconds, Action<PlayerState, int> strike);

    /// <summary>Breaks off a move that is being gathered or run, as a blow or a lullaby does.</summary>
    /// <param name="enemy">The enemy.</param>
    void Break(EnemyState enemy);

    /// <summary>Flies on what has been spat.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    /// <param name="strike">Hurts a farmer by so much.</param>
    void Fly(ISimContext context, float seconds, Action<PlayerState, int> strike);
}

/// <inheritdoc />
internal sealed class EnemyMoves(IMovement movement) : IEnemyMoves
{
    // How near and far it starts from, how long it gathers itself and then runs, how many times its own speed it runs at
    // and how long it waits before the next.
    private readonly Dictionary<EnemyMove, (float Near, float Far, float Windup, float Run, float Pace, float Wait)> gaits = new()
    {
        [EnemyMove.Charge] = (2.2f, 6, 0.7f, 0.75f, 3.2f, 3.5f),
        [EnemyMove.Pounce] = (1.3f, 3.2f, 0.45f, 0.3f, 3, 2.5f),
        [EnemyMove.Spit] = (2.5f, 6.5f, 0.75f, 0, 0, 3.5f),
    };

    // The aim holds for this long before it goes, which is the time there is to step aside.
    private readonly float committed = 0.3f;
    private readonly float daze = 1.6f;
    private readonly float shotPace = 5.5f;
    private readonly float shotLife = 1.4f;

    /// <inheritdoc />
    public bool Busy(ISimContext context, MapState map, EnemyState enemy, PlayerState? target, float seconds, Action<PlayerState, int> strike)
    {
        EnemyInfo info = context.Catalog.Enemies[enemy.Kind];

        if (info.Move == EnemyMove.None)
        {
            return false;
        }

        enemy.Rest = MathF.Max(0, enemy.Rest - seconds);

        switch (enemy.Act)
        {
            case EnemyAct.Winding:
                Wind(context, enemy, info, target, seconds);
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
                if (target is null || enemy.Rest > 0 || !Ready(map, enemy, info, target))
                {
                    return false;
                }

                enemy.Act = EnemyAct.Winding;
                enemy.ActSeconds = gaits[info.Move].Windup;
                Aim(enemy, target);
                context.Sound(info.Move == EnemyMove.Spit ? "skip" : "huff", enemy.Map, enemy.X, enemy.Y);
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
    public void Fly(ISimContext context, float seconds, Action<PlayerState, int> strike)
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
                        strike(struck, shot.Power);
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
    private bool Ready(MapState map, EnemyState enemy, EnemyInfo info, PlayerState target)
    {
        float dx = target.X - enemy.X;
        float dy = target.Y - enemy.Y;
        float length = MathF.Sqrt((dx * dx) + (dy * dy));

        if (length < gaits[info.Move].Near || length > gaits[info.Move].Far)
        {
            return false;
        }

        int looks = (int)MathF.Ceiling(length / 0.4f);

        return Enumerable.Range(1, looks - 1).All(look =>
        {
            Cell cell = new((int)MathF.Floor(enemy.X + (dx * look / looks)), (int)MathF.Floor(enemy.Y + (dy * look / looks)));
            return info.Move == EnemyMove.Spit ? !map.Shields(cell) : !map.IsBlocked(cell);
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

    private void Wind(ISimContext context, EnemyState enemy, EnemyInfo info, PlayerState? target, float seconds)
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

        if (info.Move != EnemyMove.Spit)
        {
            enemy.Act = EnemyAct.Charging;
            enemy.ActSeconds = gaits[info.Move].Run;
            return;
        }

        // What is spat stings less than the spitter's touch, being far easier to meet.
        context.State.Shots.Add(new ShotState { Id = context.State.World.NextId++, Map = enemy.Map, Kind = info.Shot!, X = enemy.X, Y = enemy.Y - 0.3f, DriftX = enemy.AimX * shotPace, DriftY = enemy.AimY * shotPace, Life = shotLife, Power = info.Damage * (100 + enemy.Fierce) * 7 / 1000 });
        context.Sound("splash", enemy.Map, enemy.X, enemy.Y);
        Finish(enemy, info);
    }

    private void Run(ISimContext context, MapState map, EnemyState enemy, EnemyInfo info, float seconds, Action<PlayerState, int> strike)
    {
        float stride = info.Speed * gaits[info.Move].Pace * seconds;
        (float x, float y) = movement.Move(map, enemy.X, enemy.Y, enemy.AimX * stride, enemy.AimY * stride);
        float made = MathF.Sqrt(((x - enemy.X) * (x - enemy.X)) + ((y - enemy.Y) * (y - enemy.Y)));
        (enemy.X, enemy.Y) = (x, y);

        PlayerState? struck = context.Active.FirstOrDefault(player => player.Map == enemy.Map && player.Invulnerable <= 0 && player.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)
            && MathF.Sqrt(((player.X - x) * (player.X - x)) + ((player.Y - y) * (player.Y - y))) < 0.8f);

        if (struck is not null)
        {
            strike(struck, info.Damage * (100 + enemy.Fierce) / 100);
            Finish(enemy, info);
            return;
        }

        if (made < stride * 0.4f)
        {
            if (info.Move == EnemyMove.Charge)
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

        if (info.Move == EnemyMove.Charge && (int)(enemy.ActSeconds / 0.15f) != (int)((enemy.ActSeconds - seconds) / 0.15f))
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
        enemy.Rest = gaits[info.Move].Wait;
    }
}
