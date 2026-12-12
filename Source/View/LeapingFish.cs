namespace Markwardt.TownSim;

/// <summary>A fish that springs out of the water, turns over in the air and drops back, leaving rings, and is gone once they fade.</summary>
/// <param name="picture">The fish, nose to the left.</param>
/// <param name="water">Where it leaves the water, in pixels.</param>
/// <param name="rightward">Whether it jumps to the right.</param>
internal sealed partial class LeapingFish(Texture2D picture, Vector2 water, bool rightward) : Node2D
{
    private readonly float flight = 0.7f;
    private readonly float spreading = 0.8f;
    private float age;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;

        if (age > flight + spreading)
        {
            QueueFree();
            return;
        }

        Position = water;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float side = rightward ? 1 : -1;
        Ring(0, age / spreading);
        Ring(side * 22, (age - flight) / spreading);

        if (age >= flight)
        {
            return;
        }

        float along = age / flight;
        Vector2 at = new(side * 22 * along, -MathF.Sin(along * MathF.PI) * 17);
        // Nose up on the way out and down on the way back.
        DrawSetTransform(at.Round(), side * (along - 0.5f) * 1.9f, new Vector2(-side, 1));
        DrawTexture(picture, -picture.GetSize() / 2);
        DrawSetTransform(Vector2.Zero);
    }

    private void Ring(float x, float since)
    {
        if (since is < 0 or >= 1)
        {
            return;
        }

        DrawSetTransform(new Vector2(x, 0), 0, new Vector2(1, 0.5f));
        Color ring = new(0.9f, 0.97f, 1, (1 - since) * 0.9f);
        DrawArc(Vector2.Zero, 2 + (since * 8), 0, MathF.Tau, 20, ring, 1);

        for (int drop = -1; drop <= 1 && since < 0.4f; drop++)
        {
            DrawRect(new Rect2(new Vector2((drop * (3 + (since * 10))) - 1, -(MathF.Sin(since * 2.5f * MathF.PI) * 9)), new Vector2(1, 2)), ring);
        }

        DrawSetTransform(Vector2.Zero);
    }
}
