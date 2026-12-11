namespace Markwardt.TownSim;

/// <summary>Which of the three drawn views a figure is painted in; facing left is the right-facing side view turned around.</summary>
internal enum Facing
{
    /// <summary>Toward the camera.</summary>
    Front,

    /// <summary>In profile, looking right.</summary>
    Side,

    /// <summary>Away from the camera.</summary>
    Back,
}
