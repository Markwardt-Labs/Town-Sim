namespace Markwardt.TownSim;

/// <summary>Chance that falls as listed, to force each of several rolls in turn.</summary>
internal sealed class SequenceRandom : Random
{
    private readonly Queue<int> rolls;

    /// <summary>Lists the rolls; once they run out every roll is the lowest.</summary>
    /// <param name="rolls">Each roll above the lowest, held inside whatever range is asked for.</param>
    public SequenceRandom(params int[] rolls)
        => this.rolls = new Queue<int>(rolls);

    /// <inheritdoc />
    public override int Next(int maxValue)
        => Math.Clamp(Take(), 0, Math.Max(0, maxValue - 1));

    /// <inheritdoc />
    public override int Next(int minValue, int maxValue)
        => Math.Clamp(minValue + Take(), minValue, Math.Max(minValue, maxValue - 1));

    private int Take()
        => rolls.TryDequeue(out int roll) ? roll : 0;
}
