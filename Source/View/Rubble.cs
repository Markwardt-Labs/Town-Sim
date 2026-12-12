namespace Markwardt.TownSim;

/// <summary>The pieces something breaks into: little squares of its own picture, thrown up, bouncing once and fading.</summary>
internal sealed partial class Rubble : Node2D
{
    private readonly float life = 0.75f;
    private readonly float weight = 260;
    private readonly float side = 3;
    private readonly List<(Vector2 From, Vector2 At, Vector2 Speed, float Floor, bool Bounced)> pieces = [];
    private readonly Texture2D sheet;
    private float age;

    /// <summary>Makes the pieces of a picture.</summary>
    /// <param name="sheet">The picture they are cut from.</param>
    /// <param name="cuts">The top left corner of each piece on it.</param>
    /// <param name="random">What scatters them.</param>
    public Rubble(Texture2D sheet, IReadOnlyList<Vector2> cuts, Random random)
    {
        this.sheet = sheet;

        foreach (Vector2 cut in cuts)
        {
            Vector2 at = new(random.Next(-5, 6), random.Next(-10, -2));
            pieces.Add((cut, at, new Vector2((at.X * 6) + random.Next(-14, 15), random.Next(-85, -35)), random.Next(-2, 5), false));
        }
    }

    /// <summary>Gets how many pieces there are.</summary>
    public int Count => pieces.Count;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float step = (float)delta;
        age += step;

        for (int index = 0; index < pieces.Count; index++)
        {
            (Vector2 from, Vector2 at, Vector2 speed, float floor, bool bounced) = pieces[index];
            speed.Y += weight * step;
            at += speed * step;

            if (at.Y > floor && speed.Y > 0)
            {
                at.Y = floor;
                speed = bounced ? Vector2.Zero : new Vector2(speed.X * 0.5f, -speed.Y * 0.4f);
                bounced = true;
            }

            pieces[index] = (from, at, speed, floor, bounced);
        }

        Modulate = Modulate with { A = Math.Min(1, (life - age) / (life * 0.35f)) };
        QueueRedraw();

        if (age >= life)
        {
            QueueFree();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        foreach ((Vector2 from, Vector2 at, _, _, _) in pieces)
        {
            DrawTextureRectRegion(sheet, new Rect2(at.Round() - new Vector2(1, 1), new Vector2(side, side)), new Rect2(from, new Vector2(side, side)));
        }
    }
}
