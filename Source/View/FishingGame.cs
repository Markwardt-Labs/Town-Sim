namespace Markwardt.TownSim;

/// <summary>The reeling contest: hold to lift the catch bar and keep the fish inside it until the line is in.</summary>
internal sealed class FishingGame(int difficulty, int seed)
{
    private readonly Random random = new(seed);
    private float target = 0.5f;
    private float velocity;
    private float restSeconds;

    /// <summary>Gets the fish's height, from 0 at the bottom to 1.</summary>
    public float Fish { get; private set; } = 0.3f;

    /// <summary>Gets the bottom of the catch bar.</summary>
    public float Bar { get; private set; }

    /// <summary>Gets the height of the catch bar.</summary>
    public float BarSize { get; } = 0.34f - (difficulty * 0.0012f);

    /// <summary>Gets how far the fish is in, from 0 to 1.</summary>
    public float Progress { get; private set; } = 0.35f;

    /// <summary>Gets the outcome: null while reeling, then whether it was landed.</summary>
    public bool? Landed { get; private set; }

    /// <summary>Advances the contest.</summary>
    /// <param name="seconds">The time passed.</param>
    /// <param name="holding">Whether the player is pulling.</param>
    public void Step(float seconds, bool holding)
    {
        if (Landed is not null)
        {
            return;
        }

        restSeconds -= seconds;

        if (restSeconds <= 0)
        {
            restSeconds = 0.25f + (random.NextSingle() * (1.6f - (difficulty * 0.012f)));
            target = Math.Clamp(Fish + ((random.NextSingle() - 0.5f) * (0.3f + (difficulty / 90f))), 0, 1);
        }

        float speed = 0.2f + (difficulty * 0.008f);
        Fish = Math.Clamp(Fish + Math.Clamp(target - Fish, -speed * seconds, speed * seconds), 0, 1);

        velocity += (holding ? 2.4f : -1.9f) * seconds;
        Bar += velocity * seconds;

        if (Bar < 0)
        {
            Bar = 0;
            velocity = -velocity * 0.35f;
        }
        else if (Bar > 1 - BarSize)
        {
            Bar = 1 - BarSize;
            velocity = 0;
        }

        bool inside = Fish >= Bar - 0.02f && Fish <= Bar + BarSize + 0.02f;
        Progress = Math.Clamp(Progress + (seconds * (inside ? 0.28f : -0.17f)), 0, 1);
        Landed = Progress >= 1 ? true : Progress <= 0 ? false : null;
    }
}
