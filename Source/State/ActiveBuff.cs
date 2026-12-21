namespace Markwardt.TownSim;

/// <summary>An effect at work in a farmer until the day turns.</summary>
internal sealed record ActiveBuff
{
    /// <summary>Gets how strong it is, from 1 to 3.</summary>
    public required int Potency { get; init; }
}
