namespace Markwardt.TownSim;

/// <summary>A gold pan rocked in the shallows, water slopping over its rim, gone once it has been lifted out.</summary>
/// <param name="left">The pan tipped one way.</param>
/// <param name="right">The pan tipped the other.</param>
internal sealed partial class SwilledPan(Texture2D left, Texture2D right) : Node2D
{
    private readonly float swilling = 0.9f;
    private float age;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;

        if (age > swilling)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        bool tipped = (int)(age * 10) % 2 == 1;
        DrawTexture(tipped ? right : left, new Vector2(-8, -9));
        Color spray = new(0.9f, 0.97f, 1, 0.95f);
        float phase = age * 5 % 1;

        for (int side = -1; side <= 1; side += 2)
        {
            DrawRect(new Rect2(new Vector2((side * (6 + (phase * 5))) - 1, -MathF.Sin(phase * MathF.PI) * 6).Round(), new Vector2(1, 2)), spray with { A = 1 - phase });
        }

        // The last of the silt washes off and something shines.
        if (age > swilling * 0.6f)
        {
            Color shine = new("fff8b0");
            DrawRect(new Rect2(-1, -6, 1, 5), shine);
            DrawRect(new Rect2(-3, -4, 5, 1), shine);
        }
    }
}
