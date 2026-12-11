namespace Markwardt.TownSim;

/// <summary>How hard the wind blows on a day, which decides whether a kite will fly.</summary>
internal enum Wind
{
    /// <summary>Hardly a breath, as on most wet and snowy days.</summary>
    Calm,

    /// <summary>A steady breeze that lifts a kite.</summary>
    Breezy,

    /// <summary>A storm's wind, which tears a kite out of the hand.</summary>
    Gale,
}

/// <summary>What goes with the wind.</summary>
internal static class WindExtensions
{
    extension(Wind wind)
    {
        /// <summary>Gets what the weathervane says of it.</summary>
        public string Omen => wind switch
        {
            Wind.Breezy => "a good breeze for kites",
            Wind.Gale => "a gale that no kite would survive",
            _ => "hardly a breath of wind",
        };
    }
}
