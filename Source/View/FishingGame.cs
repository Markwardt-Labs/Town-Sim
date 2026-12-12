namespace Markwardt.TownSim;

/// <summary>The reeling contest: hold to lift the catch bar and keep the fish inside it until the line is in.</summary>
internal sealed class FishingGame(int difficulty, int seed, bool snagged = false)
{
    private readonly Random random = new(seed);
    private float target = 0.5f;
    private float velocity;
    private float restSeconds;
    private float seconds;
    private float? chestAt;

    /// <summary>Gets the fish's height, from 0 at the bottom to 1.</summary>
    public float Fish { get; private set; } = 0.3f;

    /// <summary>Gets the bottom of the catch bar.</summary>
    public float Bar { get; private set; }

    /// <summary>Gets the height of the catch bar.</summary>
    public float BarSize { get; } = 0.34f - (difficulty * 0.0012f);

    /// <summary>Gets how far the fish is in, from 0 to 1.</summary>
    public float Progress { get; private set; } = 0.35f;

    /// <summary>Gets the height of a sunken chest waiting to be hooked, or null when there is none to see.</summary>
    public float? Chest => Looted ? null : chestAt;

    /// <summary>Gets how far the chest is hooked, from 0 to 1.</summary>
    public float ChestProgress { get; private set; }

    /// <summary>Gets a value indicating whether the chest has been hooked.</summary>
    public bool Looted => ChestProgress >= 1;

    /// <summary>Gets the outcome: null while reeling, then whether it was landed.</summary>
    public bool? Landed { get; private set; }

    /// <summary>Advances the contest.</summary>
    /// <param name="passed">The time passed.</param>
    /// <param name="holding">Whether the player is pulling.</param>
    public void Step(float passed, bool holding)
    {
        if (Landed is not null)
        {
            return;
        }

        restSeconds -= passed;

        if (restSeconds <= 0)
        {
            restSeconds = 0.25f + (random.NextSingle() * (1.6f - (difficulty * 0.012f)));
            target = Math.Clamp(Fish + ((random.NextSingle() - 0.5f) * (0.3f + (difficulty / 90f))), 0, 1);
        }

        float speed = 0.2f + (difficulty * 0.008f);
        Fish = Math.Clamp(Fish + Math.Clamp(target - Fish, -speed * passed, speed * passed), 0, 1);

        velocity += (holding ? 2.4f : -1.9f) * passed;
        Bar += velocity * passed;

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

        bool inside = Held(Fish);
        seconds += passed;

        // The chest turns up a moment into the fight, and hooking it means leaving the fish for a while.
        if (snagged && chestAt is null && seconds >= 1)
        {
            chestAt = 0.1f + (random.NextSingle() * 0.8f);
        }

        if (Chest is { } chest)
        {
            ChestProgress = Math.Clamp(ChestProgress + (passed * (Held(chest) ? 0.65f : -0.3f)), 0, 1);
        }

        Progress = Math.Clamp(Progress + (passed * (inside ? 0.28f : -0.17f)), 0, 1);
        Landed = Progress >= 1 ? true : Progress <= 0 ? false : null;
    }

    private bool Held(float height)
        => height >= Bar - 0.02f && height <= Bar + BarSize + 0.02f;
}
