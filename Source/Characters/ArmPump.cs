namespace Markwardt.TownSim;

/// <summary>Where an arm is in its pumping swing, as a runner's is seen in profile.</summary>
internal enum ArmPump
{
    /// <summary>The fist is driven back, past the hip.</summary>
    Back,

    /// <summary>The elbow is by the side, on the way through.</summary>
    Passing,

    /// <summary>The fist is thrown forward, out past the chest.</summary>
    Forward,

    /// <summary>The easier swing of a walk or an everyday run, with the arm stretched back behind the body.</summary>
    JogBack,

    /// <summary>The easier swing of a walk or an everyday run, with the elbow back and the hand brought across in front of the belly.</summary>
    JogForward,
}
