namespace Markwardt.TownSim;

/// <summary>The crescent a blow leaves along the very edge of the ground it covers, fading as it goes.</summary>
internal sealed partial class SwingArc(SweepArea area) : Node2D
{
    private readonly float life = 0.22f;
    private float age;

    /// <summary>Gets the ground the blow covered.</summary>
    public SweepArea Area => area;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;
        QueueRedraw();

        if (age >= life)
        {
            QueueFree();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float fade = Math.Clamp(1 - (age / life), 0, 1);
        float radius = area.Reach * 16;
        float half = area.HalfAngle;
        float toward = area.Facing switch { Direction.Left => MathF.PI, Direction.Up => -MathF.PI / 2, Direction.Down => MathF.PI / 2, _ => 0 };
        int points = 8 + (int)(half * 12);
        DrawArc(Vector2.Zero, radius - 1, toward - half, toward + half, points, new Color(1, 0.98f, 0.9f, 0.75f * fade), 2);
        DrawArc(Vector2.Zero, radius - 4, toward - (half * 0.8f), toward + (half * 0.8f), points, new Color(1, 0.98f, 0.9f, 0.3f * fade), 3);

        // A point or a lash also shows the line it ran out along.
        if (area.Spread >= 0.7f)
        {
            Vector2 way = Vector2.FromAngle(toward);
            DrawLine(way * 10, way * (radius - 2), new Color(1, 0.98f, 0.9f, 0.6f * fade), 1);
        }
    }
}
