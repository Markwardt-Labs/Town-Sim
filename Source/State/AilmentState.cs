namespace Markwardt.TownSim;

/// <summary>One status at work on an enemy or a farmer.</summary>
internal sealed class AilmentState
{
    /// <summary>Gets or sets the seconds left.</summary>
    public float Seconds { get; set; }

    /// <summary>Gets or sets how many stacks, or for a shield how much harm it still takes.</summary>
    public int Power { get; set; } = 1;

    /// <summary>Gets or sets who left it, whose blows the harm it does counts for, or empty.</summary>
    public string Owner { get; set; } = "";

    /// <summary>Gets or sets the part of a point of harm done so far, carried between ticks.</summary>
    public float Carry { get; set; }
}

/// <summary>Packs and unpacks a set of statuses for the wire.</summary>
internal static class AilmentStateExtensions
{
    extension(Dictionary<string, AilmentState> ailments)
    {
        /// <summary>Packs the statuses into one text, each as its id, stacks, seconds left, carried damage and owner, exactly as they stand.</summary>
        /// <returns>The text, empty when there are none.</returns>
        public string Pack()
            => string.Join(';', ailments.Select(pair => string.Join('|', pair.Key, pair.Value.Power, pair.Value.Seconds.ToString("R", System.Globalization.CultureInfo.InvariantCulture), pair.Value.Carry.ToString("R", System.Globalization.CultureInfo.InvariantCulture), pair.Value.Owner)));
    }

    extension(AilmentState)
    {
        /// <summary>Reads statuses packed by <see cref="Pack" />, ignoring anything malformed.</summary>
        /// <param name="packed">The text.</param>
        /// <returns>The statuses.</returns>
        public static Dictionary<string, AilmentState> Unpack(string packed)
        {
            Dictionary<string, AilmentState> found = [];

            foreach (string[] part in packed.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(entry => entry.Split('|')).Where(part => part.Length == 5))
            {
                if (int.TryParse(part[1], out int power) && float.TryParse(part[2], System.Globalization.CultureInfo.InvariantCulture, out float seconds) && float.TryParse(part[3], System.Globalization.CultureInfo.InvariantCulture, out float carry))
                {
                    found[part[0]] = new AilmentState { Power = power, Seconds = seconds, Carry = carry, Owner = part[4] };
                }
            }

            return found;
        }
    }
}
