namespace Markwardt.TownSim;

/// <summary>What a fight shows beyond the beasts and farmers themselves: marked ground and the shape of what a great beast is gathering, statuses over heads, what is left of a hurt champion or great beast, and a bar for a charge or a guard held. It is only drawn, from what the host sends.</summary>
internal sealed partial class FightLayer(IArt art, ICatalog catalog) : Node2D
{
    private readonly Dictionary<string, Color> colors = new()
    {
        ["thorns"] = new Color(0.45f, 0.7f, 0.25f),
        ["shadow"] = new Color(0.45f, 0.3f, 0.65f),
        ["rocks"] = new Color(0.65f, 0.55f, 0.4f),
        ["tide"] = new Color(0.3f, 0.6f, 0.85f),
        ["shock"] = new Color(0.95f, 0.9f, 0.3f),
        ["bog"] = new Color(0.45f, 0.55f, 0.2f),
        ["sand"] = new Color(0.85f, 0.75f, 0.45f),
        ["geyser"] = new Color(0.9f, 0.9f, 0.95f),
        ["ember"] = new Color(0.95f, 0.45f, 0.2f),
        ["frost"] = new Color(0.65f, 0.85f, 0.95f),
    };

    private GameState? state;
    private string map = "";
    private string self = "";
    private float clock;

    /// <summary>Gets how many marked patches of ground are drawn at the moment.</summary>
    public int Marked { get; private set; }

    /// <summary>Gets how many status icons are drawn at the moment.</summary>
    public int Icons { get; private set; }

    /// <summary>Gets how many health bars are drawn at the moment.</summary>
    public int Bars { get; private set; }

    /// <summary>Shows what a fight has on a map, to be drawn on the next frame.</summary>
    /// <param name="shown">The game.</param>
    /// <param name="shownMap">The map on view.</param>
    /// <param name="player">The farmer whose screen it is.</param>
    /// <param name="time">The seconds the view has run.</param>
    public void Show(GameState shown, string shownMap, string player, float time)
    {
        (state, map, self, clock) = (shown, shownMap, player, time);
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        Marked = 0;
        Icons = 0;
        Bars = 0;

        if (state is null)
        {
            return;
        }

        foreach (ZoneState zone in state.Zones.Where(zone => zone.Map == map))
        {
            Mark(zone);
        }

        foreach (EnemyState enemy in state.Enemies.Where(enemy => enemy.Map == map))
        {
            if (enemy.Act == EnemyAct.Winding)
            {
                Telegraph(state.Maps.GetValueOrDefault(map), enemy);
            }

            Left(enemy);

            if (enemy.Ailments.Count > 0)
            {
                float height = art.Has("enemy_" + enemy.Kind) ? art.Region("enemy_" + enemy.Kind).Size.Y : 16;
                Row(enemy.Ailments, new Vector2(enemy.X * 16, (enemy.Y * 16) - height - 8));
            }
        }

        foreach (PlayerState player in state.Players.Values.Where(player => player.Connected && player.Map == map))
        {
            if (player.Ailments.Count > 0)
            {
                Row(player.Ailments, new Vector2(player.X * 16, (player.Y * 16) - 38));
            }

            Held(player);
        }
    }

    private void Mark(ZoneState zone)
    {
        Marked++;
        Color color = colors.GetValueOrDefault(zone.Kind, Colors.Red);
        Vector2 centre = new(zone.X * 16, zone.Y * 16);
        float radius = zone.Radius * 16;

        if (zone.Delay > 0)
        {
            float pulse = 0.5f + (0.5f * Flicker(16));
            DrawArc(centre, radius, 0, MathF.Tau, 40, new Color(1, 0.25f, 0.2f, 0.9f), 2);
            DrawArc(centre, radius * MathF.Max(0.15f, MathF.Min(1, 1 - zone.Delay)), 0, MathF.Tau, 24, new Color(color, 0.8f), 1);
            DrawCircle(centre, radius, new Color(1, 0.3f, 0.2f, 0.12f + (0.12f * pulse)));

            for (int spoke = 0; spoke < 8; spoke++)
            {
                float angle = spoke * MathF.Tau / 8;
                DrawLine(centre + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * (radius - 5)), centre + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius), new Color(1, 0.25f, 0.2f), 2);
            }

            return;
        }

        DrawCircle(centre, radius, new Color(color, 0.28f));
        DrawArc(centre, radius, 0, MathF.Tau, 40, new Color(color, 0.9f), 1);

        if (art.Has("fx_zone_" + zone.Kind))
        {
            Rect2 source = art.Region("fx_zone_" + zone.Kind);

            foreach (Vector2 spot in (Vector2[])[new Vector2(-0.45f, -0.3f), new Vector2(0.4f, -0.2f), new Vector2(-0.1f, 0.45f), Vector2.Zero])
            {
                DrawTextureRectRegion(art.Sheet, new Rect2(centre + (spot * radius) - (source.Size / 2), source.Size), source);
            }
        }
    }

    // Marked ground flashes, and holds a steady middle shade where less is to move.
    private float Flicker(float rate)
        => art.Access.ReducedMotion ? 0 : MathF.Sin(clock * rate);

    // A beast gathering a move shows its reach as a shape that cannot be mistaken for the ground, flashing as it goes. Each shape has the measures the rules use.
    private void Telegraph(MapState? ground, EnemyState enemy)
    {
        EnemyInfo info = catalog.Enemies[enemy.Kind];
        IEnemyShapes shapes = catalog.Shapes;
        EnemyMove move = enemy.Doing != EnemyMove.None ? enemy.Doing : info.Move;
        Vector2 at = new(enemy.X * 16, enemy.Y * 16);
        // One standing on its quarry has no aim, along which the shapes below would be walked forever.
        Vector2 aim = new(enemy.AimX, enemy.AimY);
        aim = aim == Vector2.Zero ? Vector2.Down : aim;
        Color edge = new(1, 0.3f, 0.2f);
        Color flash = new(edge, 0.35f + (0.25f * Flicker(20)));

        switch (move)
        {
            case EnemyMove.Slam:
                DrawCircle(at, shapes.SlamReach * 16, flash);
                DrawArc(at, shapes.SlamReach * 16, 0, MathF.Tau, 32, edge, 2);
                break;
            case EnemyMove.Ring:
                DrawArc(at, 28, 0, MathF.Tau, 32, edge, 2);
                int spokes = shapes.Spokes(enemy.Enraged);

                for (int spoke = 0; spoke < spokes; spoke++)
                {
                    float angle = ((enemy.Turn % 2) * MathF.PI / spokes) + (spoke * MathF.Tau / spokes);
                    Vector2 way = Vector2.FromAngle(angle);
                    Vector2 end = Flight(ground, at, way, shapes.ShotPace * shapes.ShotLife * 16);

                    if (at.DistanceTo(end) > 30)
                    {
                        DrawLine(at + (way * 30), end, flash with { A = flash.A * 0.6f }, 1);
                        DrawLine(at + (way * 30), at + (way * MathF.Min(50, at.DistanceTo(end))), flash with { A = 0.9f }, 2);
                    }
                }

                break;
            case EnemyMove.Surge:
                for (int step = 1; step <= shapes.SurgeSteps; step++)
                {
                    Vector2 spot = at + (aim * step * shapes.SurgeStride * 16);
                    DrawCircle(spot, shapes.SurgeRadius * 16, flash with { A = flash.A * 0.4f });
                    DrawArc(spot, shapes.SurgeRadius * 16, 0, MathF.Tau, 24, flash with { A = 0.9f }, 1);
                }

                break;
            case EnemyMove.Rain:
                DrawArc(at, 40, 0, MathF.Tau, 24, edge, 1);

                for (int drop = 0; drop < 5; drop++)
                {
                    float angle = (drop * MathF.Tau / 5) + (clock * 2);
                    DrawCircle(at + (Vector2.FromAngle(angle) * 40), 3, edge);
                }

                break;
            case EnemyMove.Ward:
                DrawArc(at - new Vector2(0, 8), 18, 0, MathF.Tau, 24, new Color(0.5f, 0.8f, 1), 2);
                break;
            case EnemyMove.Spit:
                int volley = shapes.Volley(info, catalog.ScriptOf(enemy.Kind) is not null, enemy.Stage);

                for (int shot = 0; shot < volley; shot++)
                {
                    Vector2 way = aim.Rotated((shot - ((volley - 1) / 2f)) * shapes.Fan);
                    DrawLine(at, Flight(ground, at, way, shapes.ShotPace * shapes.ShotLife * 16), flash, 3);
                }

                break;
            case EnemyMove.Charge or EnemyMove.Pounce:
                EnemyGait gait = shapes.Gaits[move];
                float length = info.Speed * gait.Pace * gait.Run * 16 * (enemy.Ailments.ContainsKey("chill") ? 0.65f : 1);
                Vector2 stop = at;

                while (at.DistanceTo(stop) < length && ground?.IsBlocked(Tile(stop + (aim * 4))) != true)
                {
                    stop += aim * 4;
                }

                DrawLine(at, stop, flash with { A = flash.A * 0.7f }, shapes.RunReach * 32);
                DrawCircle(stop, shapes.RunReach * 16, flash with { A = flash.A * 0.7f });
                DrawLine(at, stop, flash with { A = 0.9f }, 2);
                break;
        }
    }

    // Where a shot would end: at the end of its flight, or at the first thing that stops it.
    private Vector2 Flight(MapState? ground, Vector2 from, Vector2 way, float length)
    {
        Vector2 end = from;

        while (from.DistanceTo(end) < length && ground?.Shields(Tile(end + (way * 4))) != true)
        {
            end += way * 4;
        }

        return end;
    }

    private Cell Tile(Vector2 at)
        => new((int)MathF.Floor(at.X / 16), (int)MathF.Floor(at.Y / 16));

    // Under the feet, clear of the crown, the alarm and the statuses over the head. The common run of monsters fall too fast to need one.
    private void Left(EnemyState enemy)
    {
        bool great = catalog.ScriptOf(enemy.Kind) is not null || (art.Has("enemy_" + enemy.Kind) && art.Region("enemy_" + enemy.Kind).Size.Y >= 32);

        if ((!great && !enemy.Champion) || enemy.Disguised || enemy.Health <= 0 || enemy.Health >= enemy.Vigor)
        {
            return;
        }

        float width = great ? 28 : 18;
        Vector2 corner = new Vector2((enemy.X * 16) - (width / 2), (enemy.Y * 16) + 5).Round();
        DrawRect(new Rect2(corner, new Vector2(width, 4)), new Color(0.12f, 0.06f, 0.08f));
        DrawRect(new Rect2(corner + Vector2.One, new Vector2(MathF.Max(1, MathF.Round((width - 2) * enemy.Health / enemy.Vigor)), 2)), new Color(0.9f, 0.3f, 0.26f));
        Bars++;
    }

    private void Row(Dictionary<string, AilmentState> ailments, Vector2 at)
    {
        List<string> shown = [.. ailments.Where(pair => pair.Value.Seconds > 0 && art.Has("ui_status_" + pair.Key)).Select(pair => pair.Key).Order()];

        for (int index = 0; index < shown.Count; index++)
        {
            Rect2 source = art.Region("ui_status_" + shown[index]);
            Vector2 corner = at + new Vector2(((index - ((shown.Count - 1) / 2f)) * (source.Size.X + 1)) - (source.Size.X / 2), -source.Size.Y);
            DrawTextureRectRegion(art.Sheet, new Rect2(corner.Round(), source.Size), source);
            Icons++;
        }
    }

    // A charge fills a bar over the head, and a raised guard shows a curved plate before the farmer.
    private void Held(PlayerState player)
    {
        Vector2 at = new(player.X * 16, (player.Y * 16) - 34);

        if (player.Charge > 0 && catalog.WeaponOf(player.Held) is { } weapon)
        {
            WeaponClassInfo kind = catalog.ClassOf(weapon);
            // A practiced hand fills it sooner, as the rules have it.
            int level = player.MasteryOf(kind.Id);
            int sooner = catalog.MasteryPerks.Where(perk => perk.Class == kind.Id && perk.Effect == "charge" && perk.Level <= level).Sum(perk => perk.Amount);
            float filled = Math.Clamp(player.Charge / (kind.Charge * (100 - sooner) / 100), 0, 1);
            DrawRect(new Rect2(at - new Vector2(10, 0), new Vector2(20, 4)), Colors.Black);
            DrawRect(new Rect2(at - new Vector2(9, -1), new Vector2(18 * filled, 2)), filled >= 1 ? new Color(1, 0.9f, 0.3f) : new Color(0.8f, 0.8f, 0.9f));

            if (filled >= 1)
            {
                DrawRect(new Rect2(at - new Vector2(10, 0), new Vector2(20, 4)), new Color(1, 0.9f, 0.3f), false, 1);
            }
        }

        if (player.Guarding)
        {
            float angle = player.Facing switch { Direction.Left => MathF.PI, Direction.Up => -MathF.PI / 2, Direction.Down => MathF.PI / 2, _ => 0 };
            // A guard turns blows from every side; the plate shows which way it is held.
            DrawArc(new Vector2(player.X * 16, (player.Y * 16) - 8), 12, 0, MathF.Tau, 24, new Color(0.7f, 0.85f, 1, 0.3f), 1);
            DrawArc(new Vector2(player.X * 16, (player.Y * 16) - 8), 12, angle - 0.9f, angle + 0.9f, 10, new Color(0.7f, 0.85f, 1), 3);
        }
    }
}
