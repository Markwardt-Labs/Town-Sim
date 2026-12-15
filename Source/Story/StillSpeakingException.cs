namespace Markwardt.TownSim;

/// <summary>Thrown when a talk ran out of patience still waiting for the villager to finish another, which is no failing of the AI.</summary>
internal sealed class StillSpeakingException : Exception
{
    /// <summary>Creates the exception.</summary>
    public StillSpeakingException()
        : base("The villager was still answering someone else.")
    {
    }
}
