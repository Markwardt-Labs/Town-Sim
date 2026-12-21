namespace Markwardt.TownSim;

/// <summary>The reeling contest: hold to lift the catch bar and keep the fish inside it until the line is in.</summary>
/// <param name="difficulty">How hard the fish fights.</param>
/// <param name="seed">What the fish's moves are drawn from.</param>
/// <param name="snagged">Whether a sunken chest comes up with the bite.</param>
/// <param name="behavior">How the fish moves.</param>
/// <param name="barBonus">How much larger the rod and tackle make the catch bar, as a fraction.</param>
/// <param name="lift">How quickly the rod answers, 1 for an even rod.</param>
internal sealed class FishingGame(int difficulty, int seed, bool snagged = false, FishBehavior behavior = FishBehavior.Steady, float barBonus = 0, float lift = 1)
{
    private readonly Random random = new(seed);
    private float target = 0.5f;
    private float velocity;
    private float restSeconds;
    private float seconds;
    private float pace = 1;
    private float middle = 0.5f;
    private float burstSeconds;
    private int kicks;
    private float? chestAt;

    /// <summary>Gets how the fish moves.</summary>
    public FishBehavior Behavior { get; } = behavior;

    /// <summary>Gets the fish's height, from 0 at the bottom to 1.</summary>
    public float Fish { get; private set; } = 0.3f;

    /// <summary>Gets the bottom of the catch bar.</summary>
    public float Bar { get; private set; }

    /// <summary>Gets the height of the catch bar.</summary>
    public float BarSize { get; } = Math.Min(0.8f, (0.34f - (difficulty * 0.0012f)) * (1 + barBonus));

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
        burstSeconds -= passed;

        if (Behavior == FishBehavior.Swaying)
        {
            Sway(passed);
        }
        else if (restSeconds <= 0)
        {
            Choose();
        }

        float speed = (0.2f + (difficulty * 0.008f)) * (burstSeconds > 0 ? 3.2f : pace);
        Fish = Math.Clamp(Fish + Math.Clamp(target - Fish, -speed * passed, speed * passed), 0, 1);

        velocity += (holding ? 2.4f : -1.9f) * lift * passed;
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

    private void Choose()
    {
        float wander = 0.3f + (difficulty / 90f);
        float calm = 1.6f - (difficulty * 0.012f);

        switch (Behavior)
        {
            case FishBehavior.Darting:
                restSeconds = 0.1f + (random.NextSingle() * 0.4f);
                target = Math.Clamp(Fish + (Side() * (0.2f + (random.NextSingle() * 0.3f))), 0, 1);
                pace = 2f;
                break;
            case FishBehavior.Sinking:
                restSeconds = 0.3f + (random.NextSingle() * 0.7f);
                kicks++;
                target = kicks % 4 == 0 ? Math.Min(1, Fish + 0.3f + (random.NextSingle() * 0.2f)) : Math.Max(0, Fish - 0.08f - (random.NextSingle() * 0.18f));
                pace = kicks % 4 == 0 ? 2f : 0.9f;
                break;
            case FishBehavior.Running:
                restSeconds = 1.1f + (random.NextSingle() * 1.5f);
                target = Fish > 0.5f ? 0.04f + (random.NextSingle() * 0.2f) : 0.76f + (random.NextSingle() * 0.2f);
                pace = 1.25f;
                break;
            case FishBehavior.Bursting:
                restSeconds = 1.2f + (random.NextSingle() * 1.6f);
                kicks++;

                if (kicks % 2 == 0)
                {
                    burstSeconds = 0.5f;
                    target = Fish > 0.5f ? random.NextSingle() * 0.3f : 0.7f + (random.NextSingle() * 0.3f);
                }
                else
                {
                    target = Math.Clamp(Fish + (Side() * 0.05f), 0, 1);
                }

                pace = 0.6f;
                break;
            case FishBehavior.Erratic:
                restSeconds = 0.08f + (random.NextSingle() * 0.25f);
                target = Math.Clamp(Fish + ((random.NextSingle() - 0.5f) * 0.5f), 0, 1);
                pace = 1.3f;
                break;
            case FishBehavior.Rising:
                restSeconds = 0.4f + (random.NextSingle() * 0.9f);
                kicks++;
                target = kicks % 5 == 0 ? Math.Max(0, Fish - 0.4f) : Math.Min(1, Fish + 0.06f + (random.NextSingle() * 0.16f));
                pace = kicks % 5 == 0 ? 2.2f : 0.9f;
                break;
            default:
                restSeconds = 0.25f + (random.NextSingle() * calm);
                target = Math.Clamp(Fish + ((random.NextSingle() - 0.5f) * wander), 0, 1);
                pace = 1;
                break;
        }
    }

    private float Side()
        => random.NextSingle() < 0.5f ? -1 : 1;

    private void Sway(float passed)
    {
        middle = Math.Clamp(middle + ((random.NextSingle() - 0.5f) * passed * 0.5f), 0.3f, 0.7f);
        target = Math.Clamp(middle + ((0.2f + (difficulty / 400f)) * MathF.Sin(seconds * (1.6f + (difficulty / 60f)))), 0, 1);
        pace = 1.6f;
    }

    private bool Held(float height)
        => height >= Bar - 0.02f && height <= Bar + BarSize + 0.02f;
}
