namespace Markwardt.TownSim;

/// <summary>A thrown ball arcing to where it lands and bouncing once, and then gone, leaving whatever lies there to be drawn.</summary>
/// <param name="picture">The ball.</param>
/// <param name="hand">Where it leaves the hand, at the thrower's feet, in pixels.</param>
/// <param name="landing">Where it comes to rest, in pixels.</param>
internal sealed partial class TossedBall(Texture2D picture, Vector2 hand, Vector2 landing) : Node2D
{
    private readonly float flight = 0.55f;
    private readonly float bounce = 0.15f;
    private float age;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;

        if (age > flight + bounce)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float along = Math.Clamp(age / flight, 0, 1);
        float height = age < flight ? (MathF.Sin(along * MathF.PI) * 18) + ((1 - along) * 12) : MathF.Sin((age - flight) / bounce * MathF.PI) * 4;
        Vector2 ground = hand.Lerp(landing, along);
        DrawCircle(ground + new Vector2(0, 3), 2.5f, new Color(0.1f, 0.07f, 0.12f, 0.3f));
        DrawTexture(picture, (ground - new Vector2(0, height) - (picture.GetSize() / 2)).Round());
    }
}
