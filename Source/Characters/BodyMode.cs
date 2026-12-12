namespace Markwardt.TownSim;

/// <summary>The overall way a figure is laid out.</summary>
internal enum BodyMode
{
    /// <summary>Upright, on its feet.</summary>
    Standing,

    /// <summary>Sunk in water with only the head, shoulders and arms showing.</summary>
    Soaking,

    /// <summary>Swimming in water.</summary>
    Swimming,

    /// <summary>Seated, with the thighs level and the knees bent over the edge of the seat.</summary>
    Sitting,
}
