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

    /// <summary>The elbow is back and the hand brought across in front of the belly, as the far arm is through a chop's wind-up.</summary>
    JogForward,
}
