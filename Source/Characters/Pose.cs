namespace Markwardt.TownSim;

/// <summary>The posture of the body in one frame, described on the body itself so that one pose serves every view.</summary>
internal sealed record Pose
{
    /// <summary>Gets the layout of the body.</summary>
    public BodyMode Mode { get; init; }

    /// <summary>Gets where the right hand is, from the right shoulder.</summary>
    public Vec3 HandR { get; init; } = new(0f, -5f);

    /// <summary>Gets where the left hand is, from the left shoulder.</summary>
    public Vec3 HandL { get; init; } = new(0f, -5f);

    /// <summary>Gets where the right hand is in profile when that differs from <see cref="HandR" />, as a raised arm that is out to the side from the front must be forward from the side.</summary>
    public Vec3? ProfileR { get; init; }

    /// <summary>Gets where the left hand is in profile when that differs from <see cref="HandL" />.</summary>
    public Vec3? ProfileL { get; init; }

    /// <summary>Gets where the right foot is, from where it stands at rest: forward, how far lifted, outward.</summary>
    public Vec3 FootR { get; init; }

    /// <summary>Gets where the left foot is, from where it stands at rest.</summary>
    public Vec3 FootL { get; init; }

    /// <summary>Gets where the right foot is in profile when that differs from <see cref="FootR" />.</summary>
    public Vec3? ProfileFootR { get; init; }

    /// <summary>Gets where the left foot is in profile when that differs from <see cref="FootL" />.</summary>
    public Vec3? ProfileFootL { get; init; }

    /// <summary>Gets where the right knee is in profile, from the hip, or null for a straight leg.</summary>
    public Vec3? KneeR { get; init; }

    /// <summary>Gets where the left knee is in profile, from the hip, or null for a straight leg.</summary>
    public Vec3? KneeL { get; init; }

    /// <summary>Gets where the right arm is in a pumping swing, which in profile and from behind is drawn as that instead of reaching for <see cref="HandR" />.</summary>
    public ArmPump? PumpR { get; init; }

    /// <summary>Gets where the left arm is in a pumping swing.</summary>
    public ArmPump? PumpL { get; init; }

    /// <summary>Gets how far the shoulders are ahead of the hips in profile when that differs from <see cref="Lean" />.</summary>
    public float? ProfileLean { get; init; }

    /// <summary>Gets how far the hips and everything above them are lowered.</summary>
    public float Crouch { get; init; }

    /// <summary>Gets how many rows the hips are lowered in profile, or null for the same as the other views.</summary>
    public float? ProfileCrouch { get; init; }

    /// <summary>Gets how far the shoulders are ahead of the hips.</summary>
    public float Lean { get; init; }

    /// <summary>Gets how far forward the head is from the shoulders.</summary>
    public float HeadF { get; init; }

    /// <summary>Gets how far the head is raised from rest.</summary>
    public float HeadU { get; init; }

    /// <summary>Gets the eyes.</summary>
    public EyeState Eyes { get; init; }

    /// <summary>Gets the mouth.</summary>
    public MouthState Mouth { get; init; }

    /// <summary>Gets the direction the held tool's business end points.</summary>
    public Vec3 ToolDir { get; init; } = new(1f, 1f);

    /// <summary>Gets the direction the tool is shown pointing seen from the front when that differs from <see cref="ToolDir" />: one coming over toward the viewer is shown beside the head or already on its way down before the body, never rising across the face.</summary>
    public Vec3? FrontTool { get; init; }

    /// <summary>Gets how much of the tool shows from the front or behind, from 0 to 1, or null for what the foreshortening of its direction leaves.</summary>
    public float? Extend { get; init; }

    /// <summary>Gets a value indicating whether a held tool is shown.</summary>
    public bool ToolVisible { get; init; }

    /// <summary>Gets a value indicating whether the tool is drawn behind the body.</summary>
    public bool ToolBehind { get; init; }

    /// <summary>Gets a value indicating whether the tool is held out in front of the body, so that seen from behind the body hides it.</summary>
    public bool Ahead { get; init; }

    /// <summary>Gets a value indicating whether the right arm is tucked up at the waist with the elbow out, seen from the front or behind.</summary>
    public bool TuckR { get; init; }

    /// <summary>Gets a value indicating whether the left arm is tucked up at the waist with the elbow out, seen from the front or behind.</summary>
    public bool TuckL { get; init; }

    /// <summary>Gets a value indicating whether the arms are drawn over the head, as in a wave or a cheer, instead of behind it.</summary>
    public bool ArmOver { get; init; }

    /// <summary>Gets a value indicating whether raised arms pass behind the head in profile all the same, to leave the face clear in a gesture.</summary>
    public bool ArmBehindHead { get; init; }

    /// <summary>Gets a value indicating whether both arms are raised to carry something over the head, whatever the hands are otherwise given.</summary>
    public bool Carry { get; init; }

    /// <summary>Gets how far the bowstring is drawn back, in pixels.</summary>
    public float Draw { get; init; }

    /// <summary>Gets a value indicating whether an arrow lies on the bowstring.</summary>
    public bool Arrow { get; init; }

    /// <summary>Gets the object drawn as part of the pose.</summary>
    public Prop Prop { get; init; }

    /// <summary>Gets how far down to the water a fishing line hangs from the rod's tip, as a fraction where 1 puts the bobber on the water and 0 means there is no line.</summary>
    public float Line { get; init; }

    /// <summary>Gets how strongly water pours from a watering can's rose, 0 for none and 1 for a full stream.</summary>
    public float Pour { get; init; }

    /// <summary>Gets a value indicating whether the feet are stepping, so that seen from the front or behind a foot moving toward the viewer comes down and shows more of itself, and one moving away rises.</summary>
    public bool Steps { get; init; }

    /// <summary>Gets a value indicating whether this is a step of a walk, run or sprint, whose body never sinks toward its feet, since that would draw the legs up into the torso.</summary>
    public bool Gait { get; init; }

    /// <summary>Gets a value indicating whether the legs in profile are written a pixel in from each hip, toward the middle between them, so that the stride led by the near leg is as long as the one led by the far leg, whose hip stands two pixels ahead.</summary>
    public bool Evened { get; init; }

    /// <summary>Gets a value indicating whether hanging arms that swing do so gently, as in a walk, seen from the front or behind.</summary>
    public bool Stroll { get; init; }

    /// <summary>Gets how far loose hair swings back or forward, in pixels.</summary>
    public float Sway { get; init; }

    /// <summary>Gets a free number for modes that need one, such as the stroke of a swimmer.</summary>
    public float Phase { get; init; }

    /// <summary>Gets the pose drawn from behind instead of this one, or null when it serves there too.</summary>
    public Pose? FromBehind { get; init; }
}
