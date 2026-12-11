namespace Markwardt.TownSim;

/// <summary>Chance that always falls the same way, to force either outcome of a roll.</summary>
internal sealed class RiggedRandom : Random
{
    private readonly int roll;

    /// <summary>Rigs every roll.</summary>
    /// <param name="roll">The roll above the lowest, held inside whatever range is asked for.</param>
    public RiggedRandom(int roll)
        => this.roll = roll;

    /// <inheritdoc />
    public override int Next(int maxValue)
        => Math.Clamp(roll, 0, Math.Max(0, maxValue - 1));

    /// <inheritdoc />
    public override int Next(int minValue, int maxValue)
        => (int)Math.Clamp((long)minValue + roll, minValue, Math.Max(minValue, maxValue - 1));

    /// <inheritdoc />
    public override float NextSingle()
        => roll == 0 ? 0 : 0.999f;
}
