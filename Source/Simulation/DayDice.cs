namespace Markwardt.TownSim;

/// <summary>Chance that is fixed by the world and the day, so that the same plan comes out wherever and whenever it is made, and nothing but the plan has to be saved or sent.</summary>
/// <param name="Seed">The seed of the world.</param>
/// <param name="Day">The day.</param>
internal readonly record struct DayDice(int Seed, int Day)
{
    /// <summary>Rolls a number that depends on the keys alone.</summary>
    /// <param name="keys">What the roll is for: the same keys always give the same number.</param>
    /// <returns>A number spread evenly over all that fit.</returns>
    public uint Roll(params object[] keys)
    {
        uint hash = 2166136261;
        hash = unchecked((hash ^ (uint)Seed) * 16777619);
        hash = unchecked((hash ^ (uint)Day) * 16777619);

        foreach (object key in keys)
        {
            foreach (char letter in key.ToString() ?? "")
            {
                hash = unchecked((hash ^ letter) * 16777619);
            }

            hash = unchecked((hash ^ 31) * 16777619);
        }

        hash ^= hash >> 16;
        hash = unchecked(hash * 2246822519);
        hash ^= hash >> 13;
        hash = unchecked(hash * 3266489917);
        return hash ^ (hash >> 16);
    }

    /// <summary>Rolls a whole number below a limit.</summary>
    /// <param name="count">The limit.</param>
    /// <param name="keys">What the roll is for.</param>
    /// <returns>From 0 up to the limit, not including it.</returns>
    public int Below(int count, params object[] keys)
        => count <= 1 ? 0 : (int)(Roll(keys) % (uint)count);

    /// <summary>Rolls whether something happens.</summary>
    /// <param name="percent">How likely it is, from 0 to 100.</param>
    /// <param name="keys">What the roll is for.</param>
    /// <returns>Whether it does.</returns>
    public bool Chance(double percent, params object[] keys)
        => Roll(keys) % 10000 < percent * 100;

    /// <summary>Picks one of several by their weights.</summary>
    /// <typeparam name="T">What is picked.</typeparam>
    /// <param name="options">The choices with their weights, of which only those above zero can be picked.</param>
    /// <param name="keys">What the roll is for.</param>
    /// <returns>The pick, or the default when nothing can be.</returns>
    public T? Pick<T>(IReadOnlyList<(T Option, double Weight)> options, params object[] keys)
    {
        double total = options.Sum(option => Math.Max(0, option.Weight));

        if (total <= 0)
        {
            return default;
        }

        double at = Roll(keys) % 1000000 / 1000000d * total;

        foreach ((T option, double weight) in options.Where(option => option.Weight > 0))
        {
            at -= weight;

            if (at < 0)
            {
                return option;
            }
        }

        return options.Last(option => option.Weight > 0).Option;
    }
}
