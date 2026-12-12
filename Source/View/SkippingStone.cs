namespace Markwardt.TownSim;

/// <summary>A flat stone hopping across water, leaving a ring wherever it touches, and gone once the last ring has faded.</summary>
/// <param name="touches">Where it touches the water, in pixels, nearest first.</param>
/// <param name="hand">Where it leaves the hand, in pixels.</param>
/// <param name="struck">Called each time it touches the water.</param>
internal sealed partial class SkippingStone(IReadOnlyList<Vector2> touches, Vector2 hand, Action struck) : Node2D
{
    private readonly float hop = 0.2f;
    private readonly float spreading = 0.7f;
    private float age;
    private int landed;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;

        while (landed < touches.Count && age >= (landed + 1) * hop)
        {
            landed++;
            struck();
        }

        if (age > (touches.Count * hop) + spreading)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        DrawSetTransform(Vector2.Zero, 0, new Vector2(1, 0.5f));

        for (int index = 0; index < landed; index++)
        {
            float since = (age - ((index + 1) * hop)) / spreading;

            if (since < 1)
            {
                Vector2 centre = new(touches[index].X, touches[index].Y * 2);
                Color ring = new(0.9f, 0.97f, 1, (1 - since) * 0.95f);
                DrawArc(centre, 2 + (since * 7), 0, MathF.Tau, 20, ring, 1);
                DrawArc(centre, 1 + (since * 3.5f), 0, MathF.Tau, 14, ring with { A = ring.A * 0.6f }, 1);
            }
        }

        DrawSetTransform(Vector2.Zero);

        if (landed >= touches.Count)
        {
            return;
        }

        // Each hop is lower than the one before, as the stone tires.
        Vector2 from = landed == 0 ? hand : touches[landed - 1];
        float along = Math.Clamp((age - (landed * hop)) / hop, 0, 1);
        float height = landed == 0 ? 6 : 3 + (9 * MathF.Pow(0.78f, landed - 1));
        Vector2 at = (from.Lerp(touches[landed], along) - new Vector2(0, MathF.Sin(along * MathF.PI) * height)).Round();
        DrawRect(new Rect2(at - new Vector2(2, 2), new Vector2(5, 4)), new Color("2b1a2c"));
        DrawRect(new Rect2(at - new Vector2(3, 1), new Vector2(7, 2)), new Color("2b1a2c"));
        DrawRect(new Rect2(at - new Vector2(2, 1), new Vector2(5, 2)), new Color("8a8698"));
        DrawRect(new Rect2(at - new Vector2(1, 1), new Vector2(3, 1)), new Color("dcdae6"));
    }
}
