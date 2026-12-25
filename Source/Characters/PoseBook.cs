namespace Markwardt.TownSim;

/// <summary>The postures of every frame of every animation, written once on the body so each view is derived from them: hands are given from the shoulder as forward, up and outward, and a tool by the direction its business end points.</summary>
internal sealed class PoseBook
{
    private readonly Dictionary<string, Func<IReadOnlyList<Pose>>> books;

    /// <summary>Prepares the book.</summary>
    public PoseBook()
        => books = new()
        {
            ["idle"] = Idle,
            ["walk"] = Walk,
            ["run"] = Run,
            ["sprint"] = Sprint,
            ["carry_idle"] = () => Carried(Idle()),
            ["carry_walk"] = () => Carried(Walk()),
            ["carry_run"] = () => Carried(Run()),
            ["carry_sprint"] = () => Carried(Sprint()),
            ["hoe"] = Hoe,
            ["water"] = Water,
            ["axe"] = Axe,
            ["pickaxe"] = Pickaxe,
            ["slash"] = Chop,
            ["thrust"] = Thrust,
            ["hammer"] = Chop,
            ["bow"] = Bow,
            ["staff"] = Staff,
            ["crossbow"] = Crossbow,
            ["bash"] = Bash,
            ["dodge"] = Dodge,
            ["guard"] = () => [Guarding()],
            ["guard_walk"] = () => Walking(Guarding()),
            ["charge"] = () => [WoundUp()],
            ["charge_walk"] = () => Walking(WoundUp()),
            ["charge_thrust"] = () => [DrawnBack()],
            ["charge_thrust_walk"] = () => Walking(DrawnBack()),
            ["charge_bow"] = () => [FullDraw()],
            ["charge_bow_walk"] = () => Walking(FullDraw()),
            ["charge_staff"] = () => [Channelling()],
            ["charge_staff_walk"] = () => Walking(Channelling()),
            ["charge_crossbow"] = () => [Levelled(0f, 0f)],
            ["charge_crossbow_walk"] = () => Walking(Levelled(0f, 0f)),
            ["net"] = Net,
            ["cast"] = Cast,
            ["wait"] = Wait,
            ["reel"] = Reel,
            ["catch"] = Catch,
            ["eat"] = Eat,
            ["use"] = Use,
            ["pickup"] = Pickup,
            ["play"] = Play,
            ["gift"] = Gift,
            ["hurt"] = Hurt,
            ["down"] = Down,
            ["fall"] = Fall,
            ["pan"] = Pan,
            ["drink"] = Drink,
            ["laugh"] = Laugh,
            ["sleep"] = Sleep,
            ["swim"] = Swim,
            ["soak"] = Soak,
            ["ride"] = Ride,
            ["wave"] = Wave,
            ["cheer"] = Cheer,
            ["angel"] = Angel,
            ["alarm"] = Alarm,
            ["sit"] = Sit,
            ["dine"] = Dine,
            ["perform"] = Perform,
            ["roast"] = Roast,
            ["paint"] = Paint,
        };

    /// <summary>Gets the postures of an animation.</summary>
    /// <param name="name">The animation's name.</param>
    /// <returns>One pose per frame, or null when the animation has not been drawn.</returns>
    public IReadOnlyList<Pose>? Frames(string name)
        => books.TryGetValue(name, out Func<IReadOnlyList<Pose>>? make) ? make() : null;

    private static Vec3 V(float f, float u, float s = 0f)
        => new(f, u, s);

    private static Pose Swing(float lean, float crouch, Vec3 hand, Vec3 tool, Vec3? other = null, bool behind = false, Vec3? footR = null, Vec3? footL = null, EyeState eyes = EyeState.Open, MouthState mouth = MouthState.Closed, bool ahead = false, bool visible = true, bool over = false)
        => new()
        {
            Lean = lean,
            Crouch = crouch,
            HandR = hand,
            HandL = other ?? V(0f, -4.5f, 0.5f),
            ToolDir = tool,
            ToolVisible = visible,
            ToolBehind = behind,
            Ahead = ahead,
            ArmOver = over,
            FootR = footR ?? V(1f, 0f),
            FootL = footL ?? V(-1f, 0f),
            Eyes = eyes,
            Mouth = mouth,
            HeadF = lean * 0.3f,
        };

    // The same legs and body, with the arms up.
    private Pose[] Carried(Pose[] poses)
        => [.. poses.Select(pose => pose with { Carry = true, FromBehind = pose.FromBehind is { } behind ? behind with { Carry = true } : null })];

    // Standing still, the body holds still: only the eyes blink. In profile the legs stand straight on compact feet, as the sprint's land, rather than on heels that spread behind them.
    private Pose[] Idle()
        => [Standing(), Standing(), Standing(), Standing(), Standing(), Standing() with { Eyes = EyeState.Closed }];

    private Pose Standing()
        => new() { KneeR = V(0f, -4.5f), KneeL = V(0f, -4.5f) };

    // A stride in four: passing, one foot forward with the other arm, passing, then the other way about. The body dips on each stride. In profile the legs bend at the knee as the sprint's do: the leading heel comes down on a near straight leg while the trailing foot pushes off from its toe, and in passing the swinging foot comes through a little off the ground under a forward knee.
    private Pose[] Walk()
        => [Pass(Passing(), false), Contact(Stride(1f) with { Stroll = true }, true), Pass(Passing(), true), Contact(Stride(-1f) with { Stroll = true }, false)];

    private Pose Passing()
        => new() { FootR = V(0f, 0f), FootL = V(0f, 0f) };

    // Seen from the front and behind the feet step forward and back, and each arm swings whole from the shoulder against its leg. The body rises a row on each stride, as far as the foot that comes up, so that no leg is drawn up into the torso.
    private Pose Stride(float lead)
        => new()
        {
            FootR = V(3f * lead, 0f),
            FootL = V(-3f * lead, 0f),
            Steps = true,
            Gait = true,
            HandR = V(-3f * lead, -5f),
            HandL = V(3f * lead, -5f),
            Crouch = -1f,
            Sway = -lead,
        };

    // The walk's footfall in profile: the leading heel down ahead on a near straight leg, the trailing foot behind with its heel up.
    private Pose Contact(Pose pose, bool right)
        => Legs(pose, right, V(3f, 0f), V(1.5f, -4.5f), V(-3f, 2f), V(-1f, -4.5f), 0f);

    // The walk's passing in profile: the foot that bears the weight under the hip, the other swinging through under a knee carried forward.
    private Pose Pass(Pose pose, bool right)
        => Legs(pose, right, V(0f, 0f), V(0f, -4.5f), V(-1f, 1.5f), V(0.5f, -4.5f), -1f);

    // Gives a pose its legs in profile, written for one side and mirrored onto the other, with the arms pumping against them when given; the views from the front and behind keep the pose's own. The far hip stands two pixels ahead of the near one, so each leg is moved half of that back toward the middle, and the feet land in the same places on either stride.
    private Pose Legs(Pose pose, bool right, Vec3 foot, Vec3 knee, Vec3 otherFoot, Vec3 otherKnee, float crouch, ArmPump? pump = null, ArmPump? otherPump = null)
        => pose with
        {
            ProfileFootR = Centered(right ? foot : otherFoot, 1f),
            ProfileFootL = Centered(right ? otherFoot : foot, -1f),
            KneeR = Centered(right ? knee : otherKnee, 1f),
            KneeL = Centered(right ? otherKnee : knee, -1f),
            PumpR = right ? pump : otherPump,
            PumpL = right ? otherPump : pump,
            ProfileCrouch = crouch,
            Evened = true,
            FromBehind = pose.FromBehind ?? pose,
        };

    private Vec3 Centered(Vec3 point, float shift)
        => point with { F = point.F + shift };

    // The everyday run, timed as Stardew Valley's. From the front and behind each leg has a stride, a long spring and the stride again. In profile it runs as the sprint does, a little less hard: the swinging leg comes through, the other drives off its toes, both are off the ground with the knees bent, and the front foot reaches down and lands.
    private Pose[] Run()
        => [RunPass(Passing(), false), .. Half(1f), RunPass(Passing(), true), .. Half(-1f)];

    private Pose[] Half(float lead)
    {
        bool right = lead > 0f;
        (Pose stride, Pose spring) = (Stride(lead), Spring(lead));

        return [Drive(stride, !right), Flight(spring, right), Reach(spring, right), Land(stride, right)];
    }

    // Over the planted foot, the other folded up and coming through.
    private Pose RunPass(Pose pose, bool right)
        => Legs(pose, right, V(0.5f, 0f), V(1.5f, -4.5f), V(-3f, 3.5f), V(2f, -3f), 0f, ArmPump.Passing, ArmPump.Passing);

    // The planted foot drives off its toes behind the body while the other knee rises in front.
    private Pose Drive(Pose pose, bool right)
        => Legs(pose, right, V(-3f, 1f), V(-1f, -4.5f), V(2.5f, 2f), V(3f, -3f), 0f, ArmPump.Forward, ArmPump.Back);

    // Both feet off the ground, the leading one out in front and the trailing heel up behind.
    private Pose Flight(Pose pose, bool right)
        => Legs(pose, right, V(3f, 1.5f), V(2.5f, -3.5f), V(-4.5f, 2.5f), V(-2f, -4f), -1f, ArmPump.Back, ArmPump.Forward);

    // The leading foot reaches down for the ground.
    private Pose Reach(Pose pose, bool right)
        => Legs(pose, right, V(3f, 0.5f), V(2.5f, -4f), V(-4f, 3.5f), V(-2f, -4.5f), 0f, ArmPump.Back, ArmPump.Forward);

    // The runner's foot lands on the ground ahead on a bent knee, the trailing heel kicked up behind.
    private Pose Land(Pose pose, bool right)
        => Legs(pose, right, V(3f, 0f), V(2f, -4.5f), V(-4f, 3f), V(-2f, -4.5f), 1f, ArmPump.Back, ArmPump.Forward);

    // Seen from the front, both feet off the ground with the near arm tucked up.
    private Pose Spring(float lead)
    {
        bool right = lead > 0f;

        Pose spring = Stride(lead) with
        {
            Crouch = -1f,
            // The arm nearer the viewer is the one tucked up with its fist at the hip: the forward one from the front.
            TuckR = !right,
            TuckL = right,
        };

        // Seen from behind the spring is off the ground, with the body a pixel higher than from the front, and the arms swing at the sides, never in over the back.
        return spring with { FromBehind = spring with { Crouch = -1f, FootR = Airborne(spring.FootR), FootL = Airborne(spring.FootL), TuckR = false, TuckL = false } };
    }

    // The foot that was bearing the weight comes a little off the ground, and the other is tucked higher.
    private Vec3 Airborne(Vec3 foot)
        => foot with { U = foot.U == 0f ? 1f : 2f };

    // A sprint in six: a landing on one foot, the drive over it and a spring with both feet off the ground, then the same on the other side. The arms pump against the legs, one up and one down from the front, and in profile the body stays upright, since a lean across so narrow a torso reads as a hunched back. Profile has its own limbs, as a run only reads from the side by its bent knees, the heel kicked up behind and the elbows swinging past the body.
    private Pose[] Sprint()
    {
        Pose[] lead =
        [
            Running(V(4f, 0f), V(-3.5f, 2.5f), 1f, -1f) with
            {
                HandR = V(-3f, -5f), HandL = V(2.5f, -2.5f),
                ProfileFootR = V(4f, 0f), KneeR = V(2.5f, -4f), ProfileFootL = V(-5f, 4.5f), KneeL = V(-2.5f, -4f),
                PumpR = ArmPump.Back, PumpL = ArmPump.Forward,
            },
            Running(V(1f, 0f), V(-2f, 4f), 0f, -2f) with
            {
                HandR = V(-1f, -5f), HandL = V(1.5f, -3f),
                ProfileFootR = V(0f, 0f), KneeR = V(1.5f, -4f), ProfileFootL = V(-2.5f, 3f), KneeL = V(2.5f, -3f),
                PumpR = ArmPump.Passing, PumpL = ArmPump.Passing,
            },
            Running(V(-3f, 1.5f), V(2.5f, 2.5f), -1f, -1f) with
            {
                HandR = V(1f, -4f), HandL = V(-1f, -5f),
                ProfileFootR = V(-5f, 2f), KneeR = V(-2.5f, -4f), ProfileFootL = V(4f, 2f), KneeL = V(3.5f, -3f),
                PumpR = ArmPump.Forward, PumpL = ArmPump.Back,
            },
        ];

        // Hair that streams back in profile cannot do so from behind, where back is toward the viewer: there it swings from side to side with the legs, as it does at a walk and a run.
        return [.. lead.Select((pose, at) => Swung(Even(pose), at - 1f)), .. lead.Select((pose, at) => Swung(Even(Opposite(pose)), 1f - at))];
    }

    // As in a walk and a run, the far hip stands two pixels ahead of the near one in profile, so each leg is moved half of that back toward the middle. Without it the stride led by the far leg is four pixels longer than the other.
    private Pose Even(Pose pose)
        => pose with
        {
            ProfileFootR = pose.ProfileFootR is { } footR ? Centered(footR, 1f) : null,
            ProfileFootL = pose.ProfileFootL is { } footL ? Centered(footL, -1f) : null,
            KneeR = pose.KneeR is { } kneeR ? Centered(kneeR, 1f) : null,
            KneeL = pose.KneeL is { } kneeL ? Centered(kneeL, -1f) : null,
            Evened = true,
        };

    private Pose Swung(Pose pose, float sway)
        => pose with { FromBehind = (pose.FromBehind ?? pose) with { Sway = sway } };

    private Pose Opposite(Pose pose)
        => pose with
        {
            FootR = pose.FootL,
            FootL = pose.FootR,
            HandR = pose.HandL,
            HandL = pose.HandR,
            ProfileFootR = pose.ProfileFootL,
            ProfileFootL = pose.ProfileFootR,
            KneeR = pose.KneeL,
            KneeL = pose.KneeR,
            PumpR = pose.PumpL,
            PumpL = pose.PumpR,
            TuckR = pose.TuckL,
            TuckL = pose.TuckR,
        };

    private Pose Running(Vec3 footR, Vec3 footL, float crouch, float sway)
        => new() { FootR = footR, FootL = footL, Crouch = crouch, Gait = true, Lean = 1f, ProfileLean = 0f, Sway = sway };

    // A foot planted to take a blow, set out to the side of where it stands.
    private static Vec3 Planted(float forward, float spread)
        => V(forward, 0f, spread);

    // Every heavy tool goes the same way: up over the right shoulder with the other hand across the chest, then both hands together on the haft down before the body, which drops into the blow on bent knees with the feet set wide and stays down. A tool differs only in how far the body leans in profile, and in which way its head points and whether it is behind the body. Seen from the front the tool never crosses the face: at the top of the swing the arm is straight up beside the head, and on the way down the head of the tool points at the viewer from before the chest. Seen from behind the blow lands beyond the body, so the arms come down out of sight before it and the head of the tool stands up past the shoulder, on the ground ahead.
    private Pose[] Heavy(params (float Lean, Vec3 Tool, bool Behind)[] swing)
    {
        Vec3[] right = [V(-0.5f, 5f, 2f), V(0.5f, 9.5f, 1f), V(2f, -3.5f, -4f), V(2f, -6f, -4f), V(2f, -5.5f, -4f)];
        Vec3[] left = [V(0.5f, -2.5f, -4.5f), V(1f, -2f, -4f), V(2f, -4.5f, -5.5f), V(2f, -6.5f, -5f), V(2f, -6f, -5f)];
        float[] crouch = [1f, -1f, 0f, 2f, 1f];
        float[] spread = [0f, 0f, 0.5f, 2f, 2f];
        float[] side = [0f, -1f, 0f, 2f, 1f];
        Vec3[] reach = [V(-4.5f, 4.5f), V(-1f, 6.5f), V(5f, 0f), V(5f, -4f), V(5f, -3.5f)];
        (Vec3 Front, Vec3 FrontKnee, Vec3 Back, Vec3 BackKnee)[] steps =
        [
            (V(2.5f, 0f), V(1.5f, -4f), V(-2f, 0f), V(-0.5f, -4f)),
            (V(1.5f, 0f), V(1f, -4.5f), V(-2.5f, 0f), V(-1f, -4.5f)),
            (V(2.5f, 0.5f), V(2f, -4f), V(-3f, 0f), V(-1f, -4f)),
            (V(4f, 0f), V(2.5f, -3.5f), V(-3.5f, 0.5f), V(-1.75f, -3f)),
            (V(4f, 0f), V(2.5f, -3.5f), V(-3.5f, 0.5f), V(-1.75f, -3.5f)),
        ];
        Vec3[] rightBehind = [V(0f, 4.5f, 1f), V(0f, 9.5f, 0.5f), V(3f, 3f, -2f), V(2f, -2f, -1.5f), V(2f, -1.5f, -1.5f)];
        Vec3[] leftBehind = [V(2f, 0f, -3f), V(0f, 6f, 0.5f), V(3f, 3f, -2f), V(2f, -5.5f, -3.5f), V(2f, -5f, -3.5f)];
        Vec3?[] away = [null, null, V(1f, 1f, 0.2f), Landed(), Landed()];

        return
        [
            .. swing.Select((tool, i) =>
            {
                Pose swung = Swing(0f, crouch[i], right[i], tool.Tool, left[i], tool.Behind, Planted(1f, spread[i]), Planted(-1f, spread[i]), over: i == 1) with
                {
                    ProfileR = reach[i],
                    // Through the wind-up the far hand is still out in front of the chest.
                    ProfileL = i < 2 ? V(4.5f, 1f) : reach[i] with { F = reach[i].F - 0.5f },
                    ProfileCrouch = side[i],
                    ProfileLean = tool.Lean,
                    HeadF = tool.Lean * 0.3f,
                    ArmBehindHead = i == 1,
                    FrontTool = i == 2 && tool.Tool.U > 0f ? V(1f, 0f) : null,
                };
                Pose facing = Braced(swung, steps[i].Front, steps[i].FrontKnee, steps[i].Back, steps[i].BackKnee);

                return facing with
                {
                    FromBehind = facing with
                    {
                        HandR = rightBehind[i],
                        HandL = leftBehind[i],
                        ToolDir = away[i] ?? facing.ToolDir,
                        ToolBehind = i >= 2,
                        Extend = i >= 3 ? 0.9f : null,
                        ArmOver = false,
                    },
                };
            }),
        ];
    }

    // The legs of a stroke seen from the side: the left foot, the far one, set out in front and the right one behind, each with its knee.
    private Pose Braced(Pose pose, Vec3 front, Vec3 frontKnee, Vec3 back, Vec3 backKnee)
        => pose with { ProfileFootL = front, KneeL = frontKnee, ProfileFootR = back, KneeR = backKnee };

    // Seen from behind a blow lands beyond the body, which on the screen is above the hands: what is held stands up from before the chest, past the shoulder.
    private static Vec3 Landed()
        => V(1f, 0.6f, 0.3f);

    private Pose[] Hoe()
        => Heavy((-1f, V(-0.3f, 1f), true), (0f, V(0.6f, 1f), false), (1.5f, V(0.9f, -0.5f), false), (2f, V(0.7f, -1f), false), (1f, V(0.6f, -1f), false));

    private Pose[] Axe()
        => Heavy((-1f, V(-1f, 0.8f), true), (-1.5f, V(-0.7f, 0.9f), true), (1f, V(0.9f, 0.7f), false), (2f, V(0.8f, -1f), false), (1f, V(0.7f, -1f), false));

    private Pose[] Pickaxe()
        => Heavy((0f, V(0.3f, 1f), true), (-1f, V(-0.8f, 1f), true), (1f, V(1f, 0.6f), false), (2f, V(0.8f, -1f), false), (1f, V(0.8f, -0.9f), false));

    // Crouched with the can, lifting it, and then a long pour, cut in two so that the water moves. As in Stardew Valley, both hands are on the can from the front, where it is held low before the belly, so that neither elbow sticks out and the chest stays clear.
    private Pose[] Water()
    {
        Pose Pouring(Pose profile, float height, float crouch, float headUp = 0f)
        {
            Pose facing = Facing(profile, V(2f, height, -3f), V(2f, height - 0.5f, -3f)) with { Crouch = crouch, ProfileCrouch = profile.Crouch, Lean = 0f, ProfileLean = profile.Lean, HeadU = headUp };

            // The can is held out past the hip from behind, where the body would otherwise hide all of it.
            return facing with { FromBehind = facing with { HandR = V(2f, -4f, 1f), HandL = V(2f, -5f, -2f), ToolDir = V(0.8f, -1f, 1.5f) } };
        }

        return
        [
            Pouring(Swing(0.5f, 2f, V(4.5f, -3.5f), V(1f, 0.2f), V(4f, -3.5f, -1f)), -5f, 4f),
            Pouring(Swing(1f, 1f, V(5f, -2f), V(1f, -0.6f), V(4.5f, -2f, -1f)) with { Pour = 0.5f }, -4f, 3f),
            Pouring(Swing(1f, 0f, V(5.5f, 1f), V(0.8f, -1.4f), V(5f, 1f, -1f)) with { Pour = 1f }, -3f, 0f, 1f),
            Pouring(Swing(1f, 0f, V(5.5f, 1f), V(0.8f, -1.4f), V(5f, 1f, -1f)) with { Pour = 0.7f }, -3f, 0f, 1f),
        ];
    }

    // The two handed cut of a sword or a club: wound up over the right shoulder, the other hand across the chest, then both hands bring it down and across the body into a wide crouch that is held. Toward the viewer the blade sweeps round the right side and ends low across the legs on the left, so that its whole length shows and it never crosses the face; in profile the arms come over from behind the head into a lunge. From behind the cut lands beyond the body, so the arms come down out of sight before it and the blade goes out to the right and ends past the left side.
    private Pose[] Chop()
    {
        Vec3[] right = [V(-0.5f, 5f, 2f), V(0.5f, 9.5f, 1f), V(1f, 2f, 2.5f), V(2f, -2f, -1f), V(2f, -4.5f, -4f), V(2f, -5f, -5f)];
        Vec3[] left = [V(0.5f, -2.5f, -4.5f), V(1f, -2f, -4f), V(1.5f, 0f, -3f), V(2f, -2.5f, -3.5f), V(2f, -5f, -4.5f), V(2f, -5.5f, -4f)];
        Vec3?[] sweep = [null, null, V(0.3f, 0.3f, 1f), V(0.6f, -0.8f, 0.6f), V(0.5f, -0.7f, -0.6f), V(0.3f, -0.5f, -1f)];
        Vec3[] profile = [V(-3.5f, 8f), V(-0.5f, 8f), V(6.5f, 0.5f), V(5.5f, 0.5f), V(5f, -1f), V(4.5f, -2.5f)];
        Vec3[] blade = [V(-0.7f, 1f), V(0f, 1f), V(0.9f, 0.6f), V(1f, 0.2f), V(1f, -0.3f), V(1f, -0.5f)];
        float[] lean = [-0.5f, -0.5f, 1f, 1.5f, 2f, 2f];
        float[] crouch = [1f, -1f, 0f, 1f, 2f, 2f];
        float[] side = [0f, -1f, 0f, 0f, 1f, 2f];
        float[] spread = [0f, 0f, 0.5f, 1f, 2f, 2f];
        (Vec3 Front, Vec3 FrontKnee, Vec3 Back, Vec3 BackKnee)[] steps =
        [
            (V(2.5f, 0f), V(1.5f, -4f), V(-2f, 0f), V(-0.5f, -4f)),
            (V(1.5f, 0f), V(1f, -4.5f), V(-2.5f, 0f), V(-1f, -4.5f)),
            (V(2.5f, 0.5f), V(2f, -4f), V(-3f, 0f), V(-1f, -4f)),
            (V(3f, 0.5f), V(2.5f, -4f), V(-3f, 0f), V(-1f, -4f)),
            (V(4f, 0f), V(2.5f, -3.5f), V(-3.5f, 0.5f), V(-1.75f, -3.5f)),
            (V(4f, 0f), V(2.5f, -3.5f), V(-3.5f, 0.5f), V(-1.75f, -3f)),
        ];
        Vec3[] rightBehind = [V(0f, 4.5f, 1.5f), V(0f, 9.5f, 0.5f), V(1f, 2f, 2.5f), V(3f, -1f, 2f), V(3f, -2f, -4f), V(3f, -4f, -6f)];
        Vec3[] leftBehind = [V(2f, 0f, -3f), V(0f, 6f, 0.5f), V(2f, -1f, -3f), V(3f, -2f, -3f), V(3f, -3f, -2f), V(3f, -4.5f, -2f)];
        Vec3[] away = [V(0f, 1f, 0.4f), V(0f, 1f), V(0.3f, 0.6f, 1f), V(0.8f, -0.2f, 1f), V(0.6f, 0.4f, -1f), V(0.5f, -0.6f, -1f)];

        return
        [
            .. Enumerable.Range(0, 6).Select(i =>
            {
                Pose swung = Swing(0f, crouch[i], right[i], blade[i], left[i], i == 0, Planted(1f, spread[i]), Planted(-1f, spread[i]), mouth: i >= 4 ? MouthState.Open : MouthState.Closed, over: i == 1) with
                {
                    FrontTool = sweep[i],
                    // With the arms right over the head they pass behind it in profile, which leaves the face clear.
                    ArmBehindHead = i == 1,
                    ProfileR = profile[i],
                    ProfileL = profile[i] with { F = profile[i].F - 0.5f },
                    // Through the wind-up the far hand is not on the hilt yet, but out in front of the chest.
                    PumpL = i < 2 ? ArmPump.JogForward : null,
                    ProfileCrouch = side[i],
                    ProfileLean = lean[i],
                    HeadF = lean[i] * 0.3f,
                };
                Pose facing = Braced(swung, steps[i].Front, steps[i].FrontKnee, steps[i].Back, steps[i].BackKnee);

                return facing with { FromBehind = facing with { HandR = rightBehind[i], HandL = leftBehind[i], ToolDir = away[i], ToolBehind = i >= 3, Extend = i >= 4 ? 1f : null, ArmOver = false } };
            }),
        ];
    }

    // A point is drawn back to the hip with the weight on the back foot, driven out on a long step, and held at full reach, low over a bent knee.
    private Pose[] Thrust()
        =>
        [
            Lunge(-1f, -2.5f, -1.5f, V(2f, -1f, -1f), 1f, 0f, (V(1.5f, 0f), V(1f, -4f), V(-2.5f, 0f), V(-1.5f, -3.5f))),
            Lunge(1.5f, 2f, 2f, V(4f, -1f, -1f), 0f, 0f, (V(3f, 0.5f), V(2.5f, -4f), V(-3f, 0f), V(-1f, -4f))),
            Lunge(3f, 5.5f, 8f, V(5f, -1.5f, -1f), 1f, 2f, (V(4.5f, 0f), V(3f, -3.5f), V(-3.5f, 0.5f), V(-1.75f, -3f))) with { Mouth = MouthState.Open },
            Lunge(2.5f, 5f, 7f, V(4.5f, -1.5f, -1f), 1f, 1f, (V(4.5f, 0f), V(3f, -3.5f), V(-3.5f, 0.5f), V(-1.75f, -3.5f))),
        ];

    // In profile the hands drive straight ahead. Toward the viewer or away they have to travel further, and the spear shows long, or the thrust hardly reads. Coming at the viewer it is held before the middle of the body, not down beside a leg.
    private Pose Lunge(float lean, float profile, float facing, Vec3 other, float crouch, float side, (Vec3 Front, Vec3 FrontKnee, Vec3 Back, Vec3 BackKnee) step)
    {
        Pose lunge = Swing(lean, crouch, V(facing, -4f, -2f), V(1f, 0.1f), other with { U = -3.5f }, footR: V(1.5f + (crouch * 0.5f), 0f, crouch), footL: V(-2f, 0f, crouch)) with
        {
            ProfileR = V(profile, -1f, 0.5f),
            ProfileL = other,
            ProfileCrouch = side,
            Extend = 0.95f,
        };
        Pose braced = Braced(lunge, step.Front, step.FrontKnee, step.Back, step.BackKnee);

        return braced with { FromBehind = braced with { HandR = V(facing, -0.5f, 2f), HandL = other } };
    }

    // An arrow is set to the string, drawn back to the cheek, let fly with the string hand flung out behind it, and the bow lowered.
    private Pose[] Bow()
        =>
        [
            Archer(1f, true, 0f, V(6f, 0f), V(4.5f, 0f, 0.5f), V(2f, -1.5f, -4.5f), V(3f, 0f, -1f)),
            Archer(4f, true, -0.5f, V(6f, 0f), V(1.5f, 0.5f, 0.5f), V(2f, 0.5f, -4.5f), V(1f, 1f, 2.5f)),
            Archer(0f, false, 0.5f, V(6f, 0.3f), V(0.5f, 1f, 2f), V(1f, 1f, 1.5f), V(0f, 1.5f, 3f)),
            Archer(0f, false, 0f, V(4f, -1.5f), V(2f, -3f, 0.5f), V(1f, -4.5f, 0.5f), V(2f, -3f, 0.5f), true),
        ];

    // In profile the bow stands upright in the right hand held out ahead, and the left draws the string back to the cheek. Aimed at the viewer it lies low before the belly with both hands at its middle, so that no forearm crosses the chest. Aimed away it stands past the right shoulder, and the drawing elbow shows out to the left.
    private Pose Archer(float draw, bool arrow, float lean, Vec3 bow, Vec3 cord, Vec3 facing, Vec3 away, bool lowered = false)
    {
        Pose pose = Braced(
            new()
            {
                ProfileLean = lean,
                HandR = lowered ? V(3f, -5f, -3f) : V(4f, -3.5f, -3.5f),
                HandL = facing,
                ProfileR = bow,
                ProfileL = cord,
                Prop = Prop.Bow,
                Draw = draw,
                Arrow = arrow,
                FootR = V(1f, 0f, 0.5f),
                FootL = V(-1f, 0f, 0.5f),
                HeadF = lean * 0.3f,
            },
            V(2.5f, 0f),
            V(1.5f, -4f),
            V(-2f, 0f),
            V(-0.5f, -4f));

        return pose with { FromBehind = pose with { HandR = lowered ? V(4f, -2.5f, 2f) : V(5f, 0f, 2.5f), HandL = away } };
    }

    // The staff is raised upright, drawn back over the shoulder, thrust out to loose the bolt and settled again. Seen from the front it stays upright beside the head, since one pointed at the viewer would read as pointed at the ground.
    private Pose[] Staff()
        =>
        [
            Casting(V(2f, -1f, 2f), V(2f, -2f, 0f), V(0.15f, 1f), 0f, 0f) with { ProfileR = V(6f, -2f) },
            Casting(V(0f, 3f, 3f), V(3f, -1f, -1f), V(0.2f, 1f), -1f, 0f) with { ProfileR = V(6f, 1.5f), FrontTool = V(-0.3f, 1f, 0.3f), Eyes = EyeState.Closed },
            Casting(V(6f, -0.5f, 0.5f), V(5f, -2f, -1f), V(1f, 0.45f), 2f, 1f) with { Mouth = MouthState.Open, FrontTool = V(0f, 1f) },
            Casting(V(3.5f, -2f, 1.5f), V(2f, -4f, 0f), V(0.5f, 1f), 0.5f, 0f) with { ProfileR = V(6f, -3f) },
        ];

    private Pose Casting(Vec3 hand, Vec3 other, Vec3 staff, float lean, float crouch)
        => Swing(lean, crouch, hand, staff, other, footR: V(-1f, 0f, 0.5f), footL: V(1.5f, 0f, 0.5f), ahead: true);

    private Pose Channelling()
        => Casting(V(3f, -1f, 2f), V(3f, -2.5f, -2f), V(0.25f, 1f), 0.5f, 1f) with { ProfileR = V(6f, -2f), ProfileL = V(5f, -2.5f), Eyes = EyeState.Closed };

    // Levelled at the shoulder in both hands, the string let go with a jolt and the bow lowered. No arm is drawn back along a string.
    private Pose[] Crossbow()
        => [Levelled(0f, 0f), Levelled(0.5f, 0f), Levelled(-1f, 0.3f) with { Mouth = MouthState.Open }, Levelled(0f, -0.35f) with { HandR = V(2.5f, -3.5f, -1f), HandL = V(4f, -3.5f, -1.5f), ProfileR = null, ProfileL = null }];

    private Pose Levelled(float lean, float tip)
    {
        Pose pose = Swing(lean, 0f, V(2f, -1.5f, -2f), V(1f, tip), V(3f, -2f, -2.5f), footR: V(-1f, 0f, 0.5f), footL: V(1.5f, 0f, 0.5f), ahead: true) with { ProfileR = V(4f + lean, -3f), ProfileL = V(6f + lean, -3f) };

        return pose with { FromBehind = pose with { HandR = V(2f, 0f, -1f), HandL = V(3f, -0.5f, -2f) } };
    }

    // The shield comes in close, is shoved out behind the whole body and is brought back.
    private Pose[] Bash()
        =>
        [
            Shielded(-1f, 1f, V(2f, -4.5f, -1f), 1f, -1f),
            Shielded(0.5f, 0f, V(5f, -4.5f, -2.5f), 2f, -2f),
            Shielded(2f, 2f, V(8f, -4f, -3f), 3f, -3f) with { Mouth = MouthState.Open },
            Shielded(1f, 1f, V(6f, -4.5f, -2.5f), 2f, -2f),
        ];

    private Pose Guarding()
        => Shielded(1f, 1f, V(5f, -4.5f, -3f), 2f, -2f);

    // The shield is held before the body, the far foot ahead. From behind it shows past the right side, or the body would hide it whole.
    private Pose Shielded(float lean, float crouch, Vec3 hand, float ahead, float behind)
    {
        Pose pose = Swing(lean, crouch, hand, V(0f, 1f), V(3f, -3.5f, -2f), footR: V(behind, 0f, 0.5f), footL: V(ahead, 0f, 0.5f), ahead: true) with { ProfileL = V(hand.F - 1f, -3.5f) };

        return pose with { FromBehind = pose with { HandR = V(hand.F * 0.5f, -3f, 1.5f), HandL = V(1f, -4f, -1f) } };
    }

    // Held up and back over the right shoulder, ready to come down, the other hand across the chest.
    private Pose WoundUp()
    {
        Pose pose = Swing(-0.5f, 1f, V(-0.5f, 2f, 3f), V(-0.8f, 1f), V(3f, -2f, -2f), footR: V(-1.5f, 0f, 1f), footL: V(1.5f, 0f, 1f)) with { ProfileR = V(-4f, 3f), ProfileL = V(3f, -2f), ArmBehindHead = true };

        return pose with { FromBehind = pose with { HandR = V(0f, 2f, 2.5f), HandL = V(2f, -3f, -2f), ToolDir = V(0f, 1f, 0.5f) } };
    }

    // A point drawn back to the hip, ready to be driven in.
    private Pose DrawnBack()
        => Lunge(-1f, -2.5f, -1.5f, V(2f, -1f, -1f), 1f, 0f, (V(1.5f, 0f), V(1f, -4f), V(-2.5f, 0f), V(-1.5f, -3.5f)));

    private Pose FullDraw()
        => Archer(4f, true, 0f, V(6f, 0f), V(1.5f, 0.5f, 0.5f), V(2f, 0.5f, -4.5f), V(1f, 1f, 2.5f));

    // A stance that can be walked in: the walk's legs under the arms and whatever they hold.
    private Pose[] Walking(Pose stance)
    {
        Pose Held(Pose step, Pose arms)
            => step with
            {
                HandR = arms.HandR,
                HandL = arms.HandL,
                ProfileR = arms.ProfileR,
                ProfileL = arms.ProfileL,
                ToolDir = arms.ToolDir,
                FrontTool = arms.FrontTool,
                Extend = arms.Extend,
                ToolVisible = arms.ToolVisible,
                ToolBehind = arms.ToolBehind,
                Ahead = arms.Ahead,
                ArmBehindHead = arms.ArmBehindHead,
                Prop = arms.Prop,
                Draw = arms.Draw,
                Arrow = arms.Arrow,
                Eyes = arms.Eyes,
                Stroll = false,
            };

        return [.. Walk().Select(step => Held(step, stance) with { FromBehind = Held(step.FromBehind ?? step, stance.FromBehind ?? stance) })];
    }

    // A dive the way they are going: down and forward, tucked up off the ground, and caught on bent knees. Nothing is in hand, as on a run.
    private Pose[] Dodge()
    {
        Pose[] dive =
        [
            Tumbling(2f, 2f, V(-3f, -3.5f, 1.5f), V(2f, 0f), V(-3f, 1.5f), EyeState.Open),
            Tumbling(3f, 3f, V(3f, -3.5f, 1f), V(2f, 2f), V(-3f, 2f), EyeState.Closed) with { HeadU = -1f },
            Tumbling(1f, 3f, V(1f, -4.5f, 3f), V(2.5f, 0f, 1.5f), V(-2.5f, 0f, 1.5f), EyeState.Open),
        ];

        // The hair is thrown forward, which from behind is away from the viewer and to neither side.
        return [.. dive.Select(pose => Swung(pose, 0f))];
    }

    private Pose Tumbling(float lean, float crouch, Vec3 hands, Vec3 footR, Vec3 footL, EyeState eyes)
        => new()
        {
            Lean = lean,
            Crouch = crouch,
            HandR = hands,
            HandL = hands,
            FootR = footR,
            FootL = footL,
            KneeR = V((footR.F * 0.5f) + 1.5f, (footR.U * 0.5f) - 3f),
            KneeL = V((footL.F * 0.5f) + 1.5f, (footL.U * 0.5f) - 3f),
            Sway = 1f,
            HeadF = lean * 0.5f,
            Eyes = eyes,
        };

    private Pose[] Net()
        =>
        [
            Swing(-0.5f, 0f, V(-1f, 3f, 1.5f), V(-0.5f, 1f, 0.5f), behind: true),
            // Coming over toward the viewer the hoop is up beside the head, not before the face.
            Swing(1f, 0f, V(3f, 1.5f, 0f), V(1f, 0.8f, 0f)) with { FrontTool = V(0.3f, 1f, 0.8f) },
            // Swung down ahead, the net would be wholly behind the body to someone looking from behind, so there it sweeps out to the side.
            Swing(2f, 1f, V(4f, -2f, -1f), V(1f, -0.8f, -0.2f)) with { FromBehind = Swing(2f, 1f, V(2f, -1f, 2f), V(0.3f, -0.4f, 1f)) },
            Swing(1f, 0f, V(2.5f, 0f, 0.5f), V(1f, 0.4f, 0.2f)),
        ];

    // Other hands for the view from the front and behind, with the pose's own kept for the view from the side.
    private Pose Facing(Pose profile, Vec3 right, Vec3 left)
        => profile with { HandR = right, HandL = left, ProfileR = profile.HandR, ProfileL = profile.HandL };

    // The rod is wound up back over the right shoulder, comes over the head and is flicked out ahead, the body stepping into the throw and settling on a bent knee. Facing the viewer or away the rod would point straight at them and all but vanish, so there it is held out past the right side at a slant, at most of its length: down toward the water in front of them from the front, and up toward the water beyond them from behind.
    private Pose[] Cast()
    {
        Vec3[] right = [V(-0.5f, 5f, 2f), V(0.5f, 7f, 1.5f), V(2f, -1f, -0.5f), V(2f, -4.5f, -1f)];
        Vec3[] left = [V(0.5f, -2.5f, -4.5f), V(1f, -2f, -4f), V(2f, -2.5f, -2.5f), V(2f, -5f, -2.5f)];
        Vec3?[] shown = [null, V(0.4f, 1f, 0.9f), V(1f, 0.5f, 1.2f), Offered()];
        Vec3[] rightBehind = [V(0f, 4.5f, 1.5f), V(0f, 7f, 1f), V(2f, 0f, 1.5f), V(2f, -3f, 1f)];
        Vec3[] leftBehind = [V(2f, 0f, -3f), V(2f, -1f, -3f), V(2f, -3f, -1f), V(2f, -4f, -1f)];
        float[] crouch = [0f, -1f, 0f, 1f];
        (Vec3 Front, Vec3 FrontKnee, Vec3 Back, Vec3 BackKnee)[] steps =
        [
            (V(2.5f, 0f), V(1.5f, -4f), V(-2f, 0f), V(-0.5f, -4f)),
            (V(1.5f, 0f), V(1f, -4.5f), V(-2.5f, 0f), V(-1f, -4.5f)),
            (V(2.5f, 0.5f), V(2f, -4f), V(-3f, 0f), V(-1f, -4f)),
            (V(3.5f, 0f), V(2.5f, -3.5f), V(-3f, 0.5f), V(-1.5f, -3.5f)),
        ];
        Pose[] thrown =
        [
            Swing(-1f, 0f, V(-4.5f, 4.5f), V(-0.8f, 1f, 1.3f), V(4.5f, 1f, 0.5f), true),
            Swing(0f, 0f, V(-0.5f, 6f), V(0.9f, 0.8f, 1.2f), V(4.5f, 1f, 0.5f)) with { Line = 0.5f },
            Swing(1.5f, 0f, V(5f, 3.5f), V(1f, 0.7f, 0.9f), V(4.5f, 3.5f, 0.5f)) with { Line = 0.8f },
            Swing(1f, 0f, V(6f, -1.5f), V(1f, 0.8f, 0.9f), V(5.5f, -1.5f, 0.5f)) with { Line = 1f },
        ];

        return
        [
            .. thrown.Select((profile, i) =>
            {
                Pose facing = Braced(Facing(profile, right[i], left[i]), steps[i].Front, steps[i].FrontKnee, steps[i].Back, steps[i].BackKnee) with
                {
                    Crouch = crouch[i],
                    ProfileCrouch = crouch[i],
                    Lean = 0f,
                    ProfileLean = profile.Lean,
                    FrontTool = shown[i],
                    Extend = i >= 2 ? 0.8f : null,
                    ArmOver = i == 1,
                    ArmBehindHead = i == 1,
                };

                return facing with { FromBehind = facing with { HandR = rightBehind[i], HandL = leftBehind[i], ArmOver = false } };
            }),
        ];
    }

    // Where a rod held out over water points seen from the front: out past the right side and down toward the viewer.
    private static Vec3 Offered()
        => V(1f, 0f, 1.2f);

    // A rod in the hands from the front and from behind: held before the belly to one side from the front, and out past the right hip from behind, where the body would hide hands before the belly and all but the end of the rod.
    private Pose Angling(Pose profile, float lift = 0f, float across = 0f)
    {
        Pose facing = Facing(profile, V(2f, -4.5f + lift, -1f + across), V(2f, -5f, -2.5f)) with { FrontTool = Offered() with { U = lift * 0.4f }, Extend = 0.8f };

        return facing with { FromBehind = facing with { HandR = V(2f, -3f + lift, 1f + across), HandL = V(2f, -4f, -1f) } };
    }

    private Pose[] Wait()
        =>
        [
            Angling(Swing(0.5f, 0f, V(5.5f, -1f), V(1f, 0.9f, 0.9f), V(5f, -1.5f, 0.5f)) with { Line = 1f }),
            Angling(Swing(0.5f, 0f, V(5.5f, 0f), V(1f, 1.2f, 0.9f), V(5f, -0.5f, 0.5f), eyes: EyeState.Closed) with { Line = 1f }, 1f),
        ];

    private Pose[] Reel()
    {
        Vec3[] crank = [V(4.5f, -0.5f), V(5.5f, -1.5f), V(4.5f, -2.5f), V(3.5f, -1.5f)];
        Vec3[] rod = [V(1f, 0.9f, 0.9f), V(1f, 0.7f, 0.9f), V(1f, 0.8f, 0.9f), V(1f, 1f, 0.9f)];
        float[] line = [0.9f, 0.8f, 0.7f, 0.8f];
        (float Lift, float Across)[] winding = [(0.5f, 0f), (0f, 0.5f), (-0.5f, 0f), (0f, -0.5f)];

        return [.. Enumerable.Range(0, 4).Select(i => Angling(Swing(1f, 0f, crank[i], rod[i], V(3.5f, 0.5f, 0.5f)) with { Line = line[i] }, winding[i].Lift, winding[i].Across))];
    }

    private Pose[] Catch()
        =>
        [
            // Yanked up before the chest, the rod leans out past the shoulder rather than standing across the face.
            Facing(Swing(0.5f, 0f, V(2f, 1.5f), V(0.15f, 1f), V(2f, 1f, 0.5f), mouth: MouthState.Open), V(2f, -2f, -2f), V(2f, -2f, -2f)) with { FrontTool = V(0.15f, 1f, 0.9f) },
            // In profile the rod is held out ahead of the chin, or it would stand across the face.
            Swing(0f, 0f, V(1f, 5f, 3.5f), V(0.15f, 1f), V(1f, 5f, 3.5f), eyes: EyeState.Happy, mouth: MouthState.Smile) with { ProfileR = V(8f, 2f) },
            Swing(0f, 0f, V(1.5f, 4.5f, 3.5f), V(0.15f, 1f), V(1.5f, 4.5f, 3.5f), eyes: EyeState.Happy, mouth: MouthState.Smile) with { ProfileR = V(8f, 1.5f) },
        ];

    // The food is shown beside the chest, brought to the mouth for a bite, chewed and bitten again, and once it is gone the belly is rubbed with eyes shut, as in Stardew Valley. At the mouth it is drawn behind the head, so that the cheek hides the end bitten into and nothing lies over the face.
    private Pose[] Eat()
    {
        Vec3 side = V(0f, -5f, 0.5f);
        Vec3 upright = V(0.15f, 1f);
        Pose shown = Swing(0f, 0f, V(1.5f, -0.5f, 2.5f), upright, side, mouth: MouthState.Smile);
        Pose bite = Swing(0f, 0f, V(1f, 2.5f, -0.5f), upright, side, behind: true, mouth: MouthState.Open);
        Pose chew = Swing(0f, 0f, V(1.5f, 0.5f, 0.5f), upright, side, behind: true, eyes: EyeState.Happy);
        // The chin comes up, contented.
        Pose Rub(float up, float across, MouthState mouth) => Swing(0f, 0f, V(2f, up, across), upright, side, eyes: EyeState.Happy, mouth: mouth, visible: false) with { HeadU = 1f };

        return [shown, bite, chew, bite, Rub(-2.5f, -3f, MouthState.Closed) with { HeadU = 0f }, Rub(-2f, -3.5f, MouthState.Closed), Rub(-3f, -2.5f, MouthState.Smile)];
    }

    // Taken at the hip, then put out and down ahead as the body bows after it. The hand stays low throughout: what it holds is drawn at the hand, and any higher it would lie over the face.
    private Pose[] Use()
        =>
        [
            Swing(0f, 0f, V(1f, -4.8f, 1f), V(0.15f, 1f), ahead: true) with { ProfileR = V(0.5f, -4.5f) },
            Reached(1.5f, V(4.5f, -3.5f, 1f), V(5.5f, -3.5f)),
            Reached(1f, V(3.5f, -4.5f, 1f), V(4.5f, -4.5f)),
        ];

    // Seen from behind the hand that reaches out is before the body, which hides it.
    private Pose Reached(float lean, Vec3 hand, Vec3 profile)
    {
        Pose pose = Swing(lean, 1f, hand, V(0.15f, 1f), footR: V(2f, 0f), ahead: true) with { ProfileR = profile };

        return pose with { FromBehind = pose with { HandR = hand with { S = -1.5f } } };
    }

    // As in Stardew Valley: down to take it, up to the chest, a hop as it goes overhead and there it is held.
    private Pose[] Pickup()
        =>
        [
            Lift(V(2f, -4.5f, -2.5f), 4f, EyeState.Open, MouthState.Closed) with { Lean = 1f, ProfileCrouch = 2f },
            Lift(V(2.5f, -1.5f, -3f), 3f, EyeState.Happy, MouthState.Smile) with { ProfileCrouch = 1f, ProfileR = V(4f, -1.5f), ProfileL = V(4f, -1.5f) },
            // Held up as anything carried is, which in profile keeps the arm behind the face.
            Lift(V(0.5f, 10f, 3f), 0f, EyeState.Open, MouthState.Smile) with { Carry = true, FootR = V(0f, 1.5f), FootL = V(0f, 1.5f), HeadU = 1f },
            Lift(V(0.5f, 10f, 3f), 0f, EyeState.Open, MouthState.Smile) with { Carry = true, HeadU = 1f },
        ];

    private Pose Lift(Vec3 hands, float crouch, EyeState eyes, MouthState mouth)
        => Swing(0f, crouch, hands, V(0.15f, 1f), hands, footR: V(0f, 0f), footL: V(0f, 0f), eyes: eyes, mouth: mouth, visible: false);

    private Pose[] Play()
    {
        Vec3[] strum = [V(1f, -3.5f, -2f), V(1f, -2f, -2f), V(1f, -3.5f, -2f), V(1f, -2.5f, -2f)];

        return
        [
            .. Enumerable.Range(0, 4).Select(i => new Pose
            {
                Prop = Prop.Lute,
                HandR = strum[i],
                HandL = V(2f, 0.5f, 2.5f),
                Eyes = EyeState.Closed,
                Mouth = MouthState.Smile,
                Crouch = i == 1 ? 1f : 0f,
                FootR = i == 3 ? V(1f, 1.5f) : V(1f, 0f),
            }),
        ];
    }

    private Pose[] Perform()
    {
        Vec3 up = V(3f, -2.5f, 0.5f);
        Vec3 down = V(3f, -4f, 0.5f);

        return
        [
            .. Enumerable.Range(0, 4).Select(i => new Pose
            {
                HandR = i % 2 == 0 ? down : up,
                HandL = i % 2 == 0 ? up : down,
                Ahead = true,
                HeadU = i % 2 == 0 ? 0f : -0.5f,
                Eyes = i == 3 ? EyeState.Happy : EyeState.Open,
                Mouth = i is 1 or 2 ? MouthState.Open : MouthState.Smile,
                Crouch = i % 2 == 0 ? 0.5f : 0f,
            }),
        ];
    }

    private Pose[] Roast()
    {
        Vec3[] hand = [V(2.5f, -2f, -0.5f), V(2.5f, -1.5f, -0.5f), V(2.5f, -2f, -0.5f), V(2.8f, -2.2f, -0.5f)];

        // Crouched by the fire with the stick held low and a little out to the side, turning it now and then.
        return
        [
            .. Enumerable.Range(0, 4).Select(i => Swing(1f, 2f, hand[i], V(1f, -0.35f, 0.8f), V(2f, -3f, 0.5f), footR: V(1.5f, 0f, 0.5f), footL: V(-2f, 0.5f, 0.5f),
                eyes: i == 3 ? EyeState.Happy : EyeState.Open, mouth: i == 3 ? MouthState.Smile : MouthState.Closed)),
        ];
    }

    private Pose[] Paint()
    {
        Vec3[] brush = [V(3.5f, -1f, 2.5f), V(3.5f, 0.5f, 3f), V(3.5f, -0.5f, 2f), V(2f, -2.5f, 2.5f)];

        // Dabbing here and there at the canvas with the palette held low, then easing back to judge it.
        return
        [
            .. Enumerable.Range(0, 4).Select(i => new Pose
            {
                Prop = Prop.Palette,
                Phase = i,
                HandR = brush[i],
                HandL = V(1.5f, -4f, 1.5f),
                Ahead = true,
                Lean = i == 3 ? -0.5f : 0.5f,
                HeadF = i == 3 ? -0.5f : 0f,
                FootR = V(1f, 0f),
                FootL = V(-1f, 0f),
                Eyes = i == 3 ? EyeState.Happy : EyeState.Open,
                Mouth = i == 3 ? MouthState.Smile : MouthState.Closed,
            }),
        ];
    }

    private Pose[] Gift()
        =>
        [
            Swing(0f, 0f, V(1.5f, -5.8f, -1.5f), V(0.15f, 1f), V(1.5f, -5.8f, -1.5f), mouth: MouthState.Smile, ahead: true) with { ProfileR = V(2.5f, -4.2f), ProfileL = V(2f, -4.2f) },
            Swing(1f, 0f, V(2.8f, -5.2f, -1.2f), V(0.15f, 1f), V(2.8f, -5.2f, -1.2f), mouth: MouthState.Smile, ahead: true) with { HeadF = 0.8f, ProfileR = V(4.5f, -3.8f), ProfileL = V(4f, -3.8f) },
            Swing(1.5f, 1f, V(3.2f, -4.9f, -1.2f), V(0.15f, 1f), V(3.2f, -4.9f, -1.2f), eyes: EyeState.Happy, mouth: MouthState.Smile, ahead: true) with { HeadF = 1.2f, ProfileR = V(5.5f, -3f), ProfileL = V(5f, -3f) },
        ];

    // Knocked back with the head thrown back and the arms flung wide. In profile they are thrown out ahead of the body, where both show, rather than back behind it.
    private Pose[] Hurt()
        =>
        [
            new Pose { Lean = -2f, Crouch = 1f, HeadF = -1.5f, HeadU = -1f, HandR = V(-0.5f, -3.5f, 2.5f), HandL = V(-0.5f, -3.5f, 2.5f), ProfileR = V(3f, -1.5f), ProfileL = V(3.5f, -2.5f), FootR = V(-1.5f, 1f), FootL = V(1f, 0f), Eyes = EyeState.Closed, Mouth = MouthState.Open },
            new Pose { Lean = -1f, HeadF = -0.5f, HandR = V(0f, -4f, 1.5f), HandL = V(0f, -4f, 1.5f), ProfileR = V(2f, -3.5f), ProfileL = V(2.5f, -4f), FootR = V(-1f, 0f), FootL = V(0.5f, 0f), Eyes = EyeState.Closed, Mouth = MouthState.Open },
        ];

    // Laid out flat, which the game turns on its side: the arms lie straight and a little away from the body, with no elbow sticking out.
    private Pose[] Down()
        =>
        [
            new Pose { Crouch = 1f, HeadU = -1f, Eyes = EyeState.Dazed, Mouth = MouthState.Open, HandR = V(0f, -5.2f, 2.5f), HandL = V(0f, -5.2f, 2.5f), FootR = V(0f, 0f, 0.5f), FootL = V(0f, 0f, 0.5f) },
            new Pose { Crouch = 1f, HeadU = -2f, Eyes = EyeState.Dazed, Mouth = MouthState.Closed, HandR = V(0f, -5f, 3f), HandL = V(0f, -5f, 3f), FootR = V(0f, 0f, 0.5f), FootL = V(0f, 0f, 0.5f) },
        ];

    // As the farmer passes out in Stardew Valley: the head drops, the knees give with the hands on them, and they slump.
    private Pose[] Fall()
    {
        Vec3 hang = V(0f, -5f);
        Vec3 knee = V(1f, -5f, 1f);

        return
        [
            new Pose { HandR = hang, HandL = hang, HeadU = -1f, Eyes = EyeState.Closed },
            new Pose { Crouch = 3f, HandR = knee, HandL = knee, HeadU = -1f, Eyes = EyeState.Closed, FootR = V(0f, 0f, 1.5f), FootL = V(0f, 0f, 1.5f) },
            new Pose { Crouch = 4f, HandR = knee, HandL = knee, HeadU = -1.5f, Eyes = EyeState.Dazed, Mouth = MouthState.Open, FootR = V(0f, 0f, 2f), FootL = V(0f, 0f, 2f) },
        ];
    }

    // Both hands on the pan at the waist, which goes round as the body bobs over it.
    private Pose[] Pan()
    {
        Vec3 hand = V(2f, -4.8f, 1.9f);

        return
        [
            .. Enumerable.Range(0, 4).Select(i =>
            {
                Pose pose = new()
                {
                    Prop = Prop.Pan,
                    Phase = i,
                    HandR = hand,
                    HandL = hand,
                    ProfileR = V(2.5f, -4.5f),
                    ProfileL = V(2f, -4.5f),
                    Crouch = i % 2 == 0 ? 1f : 0f,
                    HeadU = -0.5f,
                    Lean = 1f,
                };

                // From behind the hands come in to the near rim of the pan, which is out past the right hip.
                return pose with { FromBehind = pose with { HandR = V(2f, -4.5f, -0.5f), HandL = V(2f, -4.5f, -2.5f) } };
            }),
        ];
    }

    // The tankard comes up in the right hand from the waist to the chest, is tipped back at the mouth and drained in three pulls, the head going back with each, and comes down again. Tipped up it covers the mouth and chin and leaves the eyes, which close over it.
    private Pose[] Drink()
    {
        Pose low = new() { Prop = Prop.Mug, HandR = V(2f, -3.5f, -2.5f), HandL = V(0f, -5f, 0.5f), ProfileR = V(3f, -3.5f) };
        Pose chest = low with { HandR = V(2f, -0.5f, -2.5f), ProfileR = V(3.5f, -0.5f), Mouth = MouthState.Smile };
        Pose tip = low with { HandR = V(1f, 2.5f, -4f), ProfileR = V(3.5f, 2f), Eyes = EyeState.Closed, Phase = 1f };
        Pose drain = tip with { HandR = V(1f, 3.5f, -4f), ProfileR = V(3.5f, 3f), HeadU = 1f, Phase = 2f };

        return [low, chest, tip, drain, tip, drain, tip, drain, chest, low];
    }

    // A belly laugh: one arm across the middle, the other elbow out, and the whole figure shaking with it.
    private Pose[] Laugh()
        =>
        [
            .. Enumerable.Range(0, 2).Select(i => new Pose
            {
                HandR = V(1.5f, -4f, -2.5f),
                HandL = V(0f, -4f, 1.8f),
                ProfileR = V(2.5f, -3.5f),
                ProfileL = V(1.5f, -4f),
                Crouch = i == 0 ? 1f : 0f,
                HeadU = i == 0 ? 0f : 0.5f,
                Eyes = EyeState.Happy,
                Mouth = MouthState.Open,
            }),
        ];

    private Pose[] Sleep()
        =>
        [
            new Pose { Crouch = 1f, HeadU = -1f, Eyes = EyeState.Closed, Mouth = MouthState.Closed, HandR = V(0f, -5f, 0.8f), HandL = V(0f, -5f, 0.8f), FootR = V(0f, 0f, 0.5f), FootL = V(0f, 0f, 0.5f) },
            new Pose { Crouch = 1f, HeadU = -1.5f, Eyes = EyeState.Closed, Mouth = MouthState.Smile, HandR = V(0f, -5f, 1.1f), HandL = V(0f, -5f, 1.1f), FootR = V(0f, 0f, 0.5f), FootL = V(0f, 0f, 0.5f) },
        ];

    private Pose[] Swim()
    {
        Vec3[] stroke = [V(5.5f, 3.5f, 2.5f), V(4f, 1f, 3.5f), V(1f, -2f, 3f), V(2f, 4.5f, 1.5f)];

        return [.. Enumerable.Range(0, 4).Select(i => new Pose { Mode = BodyMode.Swimming, Crouch = i % 2, FootR = V(i % 2 == 0 ? 2.5f : -1f, i % 2 == 0 ? 1f : 2.5f, 0.3f), FootL = V(i % 2 == 0 ? -2.5f : 1f, i % 2 == 0 ? 3f : 0.5f, 0.3f), HandR = stroke[i], HandL = stroke[(i + 2) % 4], ArmOver = i % 3 == 0, Lean = 1f, HeadU = i % 2 == 0 ? 0f : -0.5f, Mouth = i == 1 ? MouthState.Open : MouthState.Closed, Phase = i })];
    }

    private Pose[] Soak()
        =>
        [
            new Pose { Mode = BodyMode.Soaking, Crouch = 5f, HandR = V(0.5f, -1f, 3f), HandL = V(0.5f, -1f, 3f), Eyes = EyeState.Closed, Mouth = MouthState.Smile },
            new Pose { Mode = BodyMode.Soaking, Crouch = 6f, HandR = V(0.5f, -1.5f, 3.5f), HandL = V(0.5f, -1.5f, 3.5f), Eyes = EyeState.Closed, Mouth = MouthState.Smile },
        ];

    // As in Stardew Valley, a seated figure sits as tall as a standing one, and the game draws it lower so that the hips come to the seat and the shins hang in front of it. Behind the body the legs run away from the viewer, so that the feet show higher from there than from the front.
    private Pose Seated(float crouch, float spread, Vec3 hands, Vec3 reach)
    {
        Pose facing = new()
        {
            Mode = BodyMode.Sitting,
            Crouch = crouch,
            FootR = V(4.5f, 2f, spread),
            FootL = V(4f, 2f, spread),
            ProfileFootR = V(4.5f, 0f),
            ProfileFootL = V(4f, 0f),
            HandR = hands,
            HandL = hands,
            ProfileR = reach,
            ProfileL = reach with { F = reach.F - 0.5f },
        };

        // From behind the arms hang straight beside the body: hands set out from it would bend the elbows out past the hips.
        return facing with { FromBehind = facing with { FootR = facing.FootR with { U = 4f }, FootL = facing.FootL with { U = 4f }, HandR = V(0f, -5f, 0.5f), HandL = V(0f, -5f, 0.5f) } };
    }

    private Pose[] Ride()
        => [.. Enumerable.Range(0, 4).Select(i =>
        {
            Pose seated = Seated(i % 2 == 0 ? 0f : -1f, 3f, V(0f, -7f, -1.5f), V(5.5f, -3.5f));
            float sway = i < 2 ? 1f : -1f;

            return seated with { Sway = sway, FromBehind = seated.FromBehind! with { Sway = sway } };
        })];

    private Pose[] Sit()
        => [.. Enumerable.Range(0, 4).Select(i =>
        {
            Pose seated = Seated(0f, 2f, V(0f, -10f, -0.8f), V(2f, -6f, 0.5f));
            (float head, EyeState eyes, MouthState mouth) = (i == 2 ? -0.5f : 0f, i == 3 ? EyeState.Closed : EyeState.Open, i == 2 ? MouthState.Smile : MouthState.Closed);

            return seated with { HeadU = head, Eyes = eyes, Mouth = mouth, FromBehind = seated.FromBehind! with { HeadU = head } };
        })];

    // At table: the fork hand lifts a bite from in front of them to the mouth and comes back to chew, while the other rests.
    private Pose[] Dine()
    {
        Vec3 rest = V(3f, -3.5f, 0.5f);
        // Both hands are up at the table rather than in the lap, from every side.
        Pose table = Sit()[0] with { HandL = V(2.5f, -3.5f, 0.5f), ProfileR = null, ProfileL = null, FromBehind = null, ToolVisible = true, Ahead = true };

        Pose[] facing =
        [
            table with { HandR = rest },
            table with { HandR = V(2.2f, 0f, -1.5f), Mouth = MouthState.Open },
            table with { HandR = V(1f, 2.5f, -3.5f), Mouth = MouthState.Open, ToolVisible = false, ArmOver = true },
            table with { HandR = V(2.5f, -2f, -0.5f), Eyes = EyeState.Happy },
            table with { HandR = rest, Eyes = EyeState.Happy, Mouth = MouthState.Smile, HeadU = -0.5f },
            table with { HandR = rest },
        ];

        // Seen from behind the forearms lie on the table before the body, which hides them: only the upper arms show, down to the elbows, rather than hands held out to either side.
        return [.. facing.Select(pose => pose with { FromBehind = pose with { HandR = pose.HandR with { S = MathF.Min(pose.HandR.S, -2f) }, HandL = pose.HandL with { S = -2f }, ArmOver = false } })];
    }

    // A big friendly wave: the whole arm swings from out beside the head to up over it and back, the head tipping after it, and the eyes crease as the hand comes over.
    private Pose[] Wave()
    {
        Vec3[] arm = [V(0.5f, 5.5f, 5.5f), V(0.5f, 7.5f, 3.5f), V(0.5f, 8.5f, 2f), V(0.5f, 7.5f, 3.5f)];
        // In profile the hand is waved out ahead of the chin: raised beside the head it reads as part of the face, and behind it, as nothing at all.
        Vec3[] profile = [V(9f, 3f), V(9f, 5f), V(8f, 7f), V(9f, 5f)];

        return [.. Enumerable.Range(0, 4).Select(i => new Pose { HandR = arm[i], ProfileR = profile[i], ArmOver = true, Eyes = i == 2 ? EyeState.Happy : EyeState.Open, Mouth = i == 0 ? MouthState.Open : MouthState.Smile, HeadU = i == 2 ? 0.6f : 0f, Lean = i == 2 ? 0.5f : 0f })];
    }

    // Fists drawn in beside the shoulders on bent knees, then a hop with both arms thrown up wide, twice over. In profile the arms go up behind the head, which leaves the face clear.
    private Pose[] Cheer()
        =>
        [
            Cheering(V(0.5f, 3.5f, 4.5f), V(3.5f, 3f), 1f, MouthState.Smile, V(0f, 0f, 0.5f), V(0f, 0f, 0.5f)),
            Cheering(V(0f, 8f, 4.5f), V(0.5f, 10f), 0f, MouthState.Open, V(0.5f, 2f, 0.5f), V(-0.5f, 2f, 0.5f)),
            Cheering(V(0.5f, 3.5f, 4.5f), V(3.5f, 3f), 1f, MouthState.Smile, V(0f, 0f, 0.5f), V(0f, 0f, 0.5f)),
            Cheering(V(0f, 8f, 4.5f), V(0.5f, 10f), 0f, MouthState.Open, V(-0.5f, 2f, 0.5f), V(0.5f, 2f, 0.5f)),
        ];

    // Lying on their back, which seen from above is a figure facing the viewer: the arms sweep from their sides to over the head and back while the legs open and close.
    private Pose[] Angel()
    {
        Vec3[] arm = [V(0f, -5.2f, 3f), V(0f, 0f, 5.5f), V(0f, 5f, 4.5f), V(0f, 0f, 5.5f)];
        float[] spread = [0f, 1.5f, 3f, 1.5f];

        return [.. Enumerable.Range(0, 4).Select(i => new Pose
        {
            HandR = arm[i],
            HandL = arm[i],
            FootR = V(0f, 0f, spread[i]),
            FootL = V(0f, 0f, spread[i]),
            ArmOver = true,
            ArmBehindHead = true,
            Eyes = EyeState.Happy,
            Mouth = i == 2 ? MouthState.Open : MouthState.Smile,
        })];
    }

    // A warning shouted to the others: both arms flung up and waved over the head by turns, eyes wide and mouth open. In profile they flail up and down ahead of the chest instead, the near one never above the chin, where it would lie over the mouth.
    private Pose[] Alarm()
    {
        Vec3 high = V(0.5f, 11f, 1.5f);
        Vec3 low = V(0.5f, 9f, 4.5f);

        return [.. Enumerable.Range(0, 4).Select(i => new Pose
        {
            HandR = i % 2 == 0 ? high : low,
            HandL = i % 2 == 0 ? low : high,
            ProfileR = i % 2 == 0 ? V(9.5f, 4f) : V(9.5f, 1f),
            ProfileL = i % 2 == 0 ? V(9.5f, 1.5f) : V(8f, 7f),
            ArmOver = true,
            Eyes = EyeState.Open,
            Mouth = MouthState.Open,
            HeadU = i % 2 == 0 ? 0f : 0.5f,
        })];
    }

    private Pose Cheering(Vec3 hand, Vec3 profile, float crouch, MouthState mouth, Vec3 footR, Vec3 footL)
        => new() { HandR = hand, HandL = hand, ProfileR = profile, ProfileL = profile, ArmOver = true, ArmBehindHead = profile.U > 8f, Mouth = mouth, Eyes = EyeState.Happy, Crouch = crouch, FootR = footR, FootL = footL };
}
