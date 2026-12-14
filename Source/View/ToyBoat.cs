namespace Markwardt.TownSim;

/// <summary>A bark boat that sails out over the water trailing a wake, rocks where it fetches up and is drawn back in on its string.</summary>
/// <param name="picture">The boat, its bow to the right.</param>
/// <param name="from">Where it is set down, in pixels.</param>
/// <param name="to">The farthest it gets, in pixels.</param>
/// <param name="hand">Where the end of its string is held, in pixels.</param>
internal sealed partial class ToyBoat(Texture2D picture, Vector2 from, Vector2 to, Vector2 hand) : Node2D
{
    private readonly float speed = 26;
    private readonly float resting = 1.4f;
    private float age;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;

        if (age > (Out * 1.5f) + resting)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float along = age < Out ? age / Out : age < Out + resting ? 1 : 1 - ((age - Out - resting) / (Out * 0.5f));

        // It gathers way as the wind fills the sail and loses it at the end.
        Vector2 at = from.Lerp(to, Mathf.SmoothStep(0, 1, Math.Clamp(along, 0, 1)));
        bool returning = age >= Out + resting;

        if (returning)
        {
            DrawLine(hand, at - new Vector2(0, 1), new Color(0.93f, 0.9f, 0.8f, 0.8f), 1);
        }
        else if (age < Out && from != to)
        {
            Vector2 back = (from - to).Normalized();
            Vector2 side = back.Orthogonal();

            for (int ripple = 1; ripple <= 3; ripple++)
            {
                Vector2 wake = at + (back * (ripple * 5)) + new Vector2(0, 3);
                Color white = new(0.9f, 0.97f, 1, 0.7f - (ripple * 0.18f));
                DrawRect(new Rect2((wake + (side * ripple * 2)).Round(), new Vector2(2, 1)), white);
                DrawRect(new Rect2((wake - (side * ripple * 2)).Round(), new Vector2(2, 1)), white);
            }
        }

        float bob = MathF.Round(MathF.Sin(age * 5) * 0.8f);
        bool leftward = returning ? from.X > to.X : to.X < from.X;
        DrawSetTransform((at + new Vector2(0, bob)).Round(), MathF.Sin(age * 3.3f) * 0.07f, new Vector2(leftward ? -1 : 1, 1));
        DrawTexture(picture, new Vector2(-picture.GetWidth() / 2, -picture.GetHeight() + 5));
        DrawSetTransform(Vector2.Zero);
    }

    private float Out => Math.Max(0.6f, from.DistanceTo(to) / speed);
}
