namespace Markwardt.TownSim;

/// <summary>A meal's effect at work in a farmer.</summary>
internal sealed record ActiveBuff
{
    /// <summary>Gets how strong it is, from 1 to 3.</summary>
    public required int Potency { get; init; }

    /// <summary>Gets the minute of the day it ends.</summary>
    public required float Until { get; init; }
}
