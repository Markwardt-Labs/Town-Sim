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

        return [.. lead, .. lead.Select(Opposite)];
    }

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

    // As in Stardew Valley, every heavy tool goes the same way: up over the right shoulder with the other hand across the chest, then both hands together down to the waist with a hop. A tool differs only in how far the body leans into the blow in profile, and in which way its head points and whether it is behind the body.
    private Pose[] Heavy(bool flung, params (float Lean, Vec3 Tool, bool Behind)[] swing)
    {
        Vec3[] right = [V(-0.5f, 5f, 2f), V(1f, 1f, -2f), V(2f, -2f, -2f), V(2f, -10f, -1.5f), V(2f, -6f, -1.5f)];
        Vec3[] left = [V(0.5f, 0f, -3.5f), V(1f, 0f, -2f), V(2f, -2f, -2f), V(2f, -10f, -1.5f), V(2f, -6f, -1.5f)];
        float[] crouch = [1f, 0f, -1f, -2f, 0f];
        float[] spread = [0f, 0f, 1f, 2f, 1f];
        float[] hop = [0f, 0f, 1f, 2f, 0f];
        float[] side = [0f, -1f, -1f, -2f, -1f];
        Vec3[] reach = [V(-4.5f, 4.5f), V(-0.5f, 6f), V(5f, 3.5f), V(6f, 1f), V(6f, -1.5f)];
        (float Front, float FrontUp, float Back, float BackUp)[] steps = [(2.5f, 0f, -2f, 0f), (1f, 0f, -3f, 0f), (1.5f, 1f, -3f, 1.5f), (1f, 3.5f, -3f, 4f), (3f, 1f, -3f, 1.5f)];
        // From behind one foot is drawn up through the wind-up, both leave the ground, and they land in a wide squat.
        (Vec3 drawn, Vec3 planted, Vec3 squat) = (V(0f, 2f, -1f), V(0f, 0f, 1f), V(0f, 0f, 2f));
        float[] raised = [3f, 3f, 1f, -3f, -3f];
        float[] behind = [0f, 0f, -1f, 0f, 1f];
        Vec3[] rightBehind = [drawn, drawn, V(0f, 3f, -1f), squat, squat];
        Vec3[] leftBehind = [planted, planted, V(0f, 2f, 1f), squat, squat];

        return
        [
            .. swing.Select((tool, i) =>
            {
                Pose swung = Swing(0f, crouch[i], right[i], tool.Tool, left[i], tool.Behind, V(1f, hop[i], spread[i]), V(-1f, hop[i], spread[i])) with
                {
                    ProfileR = reach[i],
                    // Through the wind-up the far hand is still out in front of the chest.
                    ProfileL = i < 2 ? V(4.5f, 1f) : reach[i] with { F = reach[i].F - 0.5f },
                    ProfileCrouch = side[i],
                    ProfileLean = tool.Lean,
                    HeadF = tool.Lean * 0.3f,
                };
                Pose facing = Stepped(swung, steps[i].Front, steps[i].FrontUp, steps[i].Back, steps[i].BackUp);

                return facing with { FromBehind = Overhead(facing, raised[i], behind[i], rightBehind[i], leftBehind[i], i < 3 || !flung ? null : Away(i == 3)) };
            }),
        ];
    }

    // The footwork of a swing seen from the side: the left foot, the far one, out in front and the right one behind.
    private Pose Stepped(Pose pose, float front, float frontUp, float back, float backUp)
        => pose with
        {
            ProfileFootL = V(front, frontUp),
            KneeL = V((front * 0.5f) + 0.5f, -3.5f),
            ProfileFootR = V(back, backUp),
            KneeR = V(-0.5f, -3.5f),
        };

    // Seen from behind a blow lands away from the viewer, so what is held reaches up and out past the right shoulder rather than down beside the hip.
    private static Vec3 Away(bool striking)
        => striking ? V(1f, 0.5f, 0.8f) : V(1f, 0.1f, 0.8f);

    // A swing seen from behind has the arms up beside the shoulders, whatever the hands are doing in front.
    private Pose Overhead(Pose pose, float hands, float crouch, Vec3 right, Vec3 left, Vec3? tool = null)
        => pose with
        {
            ToolDir = tool ?? pose.ToolDir,
            HandR = V(1f, hands, 0f),
            HandL = V(1f, hands, 0f),
            Crouch = crouch,
            FootR = right,
            FootL = left,
        };

    private Pose[] Hoe()
        => Heavy(false, (-1f, V(-0.3f, 1f), true), (0f, V(0.6f, 1f), false), (1.5f, V(0.9f, -0.5f), false), (2f, V(0.7f, -1f), false), (1f, V(0.6f, -1f), false));

    private Pose[] Axe()
        => Heavy(true, (-1f, V(-1f, 0.8f), true), (-1.5f, V(-0.7f, 0.9f), true), (1f, V(0.9f, 0.7f), false), (2f, V(0.8f, -1f), false), (1f, V(0.7f, -1f), false));

    private Pose[] Pickaxe()
        => Heavy(false, (0f, V(0.3f, 1f), false), (-1f, V(-0.8f, 1f), true), (1f, V(1f, 0.6f), false), (2f, V(0.8f, -1f), false), (1f, V(0.8f, -0.9f), false));

    // Crouched with the can, lifting it, and then a long pour, cut in two so that the water moves. As in Stardew Valley, both hands are on the can from the front.
    private Pose[] Water()
    {
        Pose Pouring(Pose profile, float height, float crouch, float headUp = 0f)
        {
            Pose facing = Facing(profile, V(2f, height, -2f), V(2f, height, -2f)) with { Crouch = crouch, ProfileCrouch = profile.Crouch, Lean = 0f, ProfileLean = profile.Lean, HeadU = headUp };

            // The can is held out past the hip from behind, where the body would otherwise hide all of it.
            return facing with { FromBehind = facing with { HandR = V(2f, -4f, 1f), HandL = V(2f, -5f, -2f), ToolDir = V(0.8f, -1f, 1.5f) } };
        }

        return
        [
            Pouring(Swing(0.5f, 2f, V(4.5f, -3.5f), V(1f, 0.2f), V(4f, -3.5f, -1f)), -5f, 4f),
            Pouring(Swing(1f, 1f, V(5f, -2f), V(1f, -0.6f), V(4.5f, -2f, -1f)) with { Pour = 0.5f }, -1f, 3f),
            Pouring(Swing(1f, 0f, V(5.5f, 1f), V(0.8f, -1.4f), V(5f, 1f, -1f)) with { Pour = 1f }, 0.5f, 0f, 1f),
            Pouring(Swing(1f, 0f, V(5.5f, 1f), V(0.8f, -1.4f), V(5f, 1f, -1f)) with { Pour = 0.7f }, 0.5f, 0f, 1f),
        ];
    }

    // The two handed chop of a Stardew Valley sword or club: up to the brow, down past the chest and into a wide crouch. From the front both hands are together before the body; in profile the arms come over from behind the head.
    private Pose[] Chop()
    {
        Vec3[] front = [V(1f, 4f, -2f), V(1.5f, 1.5f, -2f), V(2f, -1f, -2f), V(2f, -4f, -2f), V(2f, -3f, -2f), V(2f, -3f, -2f)];
        Vec3[] profile = [V(-3.5f, 8f), V(-0.5f, 8f), V(3.5f, 4f), V(4.5f, 0f), V(4.5f, -2f), V(3.5f, -3.5f)];
        Vec3[] blade = [V(-0.7f, 1f), V(0f, 1f), V(0.9f, 0.6f), V(1f, 0f), V(1f, -0.6f), V(0.8f, -1f)];
        float[] crouch = [0f, 0f, 1f, 1f, 3f, 3f];
        float[] side = [0f, 0f, 0f, 1f, 0f, 0f];
        float[] spread = [0f, 0f, 0f, 1f, 2f, 2f];
        // From behind one foot stays drawn up, and the other joins it off the ground at the top of the blow.
        float[] raised = [3f, 3f, 1f, -2f, -3f, -3f];
        float[] behind = [0f, 0f, -1f, -1f, 0f, 0f];

        return
        [
            .. Enumerable.Range(0, 6).Select(i =>
            {
                Pose swung = Swing(i < 2 ? -0.5f : 1f, crouch[i], front[i], blade[i], front[i], i == 0, Planted(1f, spread[i]), Planted(-1f, spread[i]), over: i < 3) with
                {
                    ProfileR = profile[i],
                    ProfileL = profile[i] with { F = profile[i].F - 0.5f },
                    // Through the wind-up the far hand is not on the hilt yet, but out in front of the chest.
                    PumpL = i < 3 ? ArmPump.JogForward : null,
                    ProfileCrouch = side[i],
                    Eyes = i is > 0 and < 5 ? EyeState.Closed : EyeState.Open,
                };

                // The first and last frames stand; between them the blow is a lunge.
                Pose pose = i is 0 or 5 ? swung : Stepped(swung, 1f, 0f, -3f, 1.5f);

                bool airborne = i is 2 or 3;

                return pose with { FromBehind = Overhead(pose, raised[i], behind[i], V(0f, airborne ? 3f : 2f, -1f), V(0f, airborne ? 2f : 0f, 1f), i < 3 ? null : Away(i == 3)) };
            }),
        ];
    }

    private Pose[] Thrust()
        =>
        [
            Lunge(-1f, -1.5f, -0.5f, V(1.5f, -0.5f, -1f), 1.5f, -2f),
            Lunge(1f, 2f, 2f, V(3f, -0.5f, -1f), 2f, -2f),
            Lunge(2.5f, 4.5f, 8f, V(4.5f, -0.5f, -1f), 2.5f, -2.5f),
            Lunge(1f, 2f, 2f, V(3f, -0.5f, -1f), 1.5f, -1.5f),
        ];

    // In profile the hands drive straight ahead. Toward the viewer or away they have to travel further, and the spear shows long, or the thrust hardly reads. Coming at the viewer it is held before the middle of the body, not down beside a leg.
    private Pose Lunge(float lean, float profile, float facing, Vec3 other, float lead, float trail)
    {
        Pose lunge = Swing(lean, 0f, V(facing, -4f, -2f), V(1f, 0.1f), other with { U = -3.5f }, footR: V(lead, 0f), footL: V(trail, 0f)) with { ProfileR = V(profile, -0.5f, 0.5f), ProfileL = other, Extend = 0.95f };

        return lunge with { FromBehind = lunge with { HandR = V(facing, -0.5f, 2f), HandL = other } };
    }

    private Pose[] Bow()
        =>
        [
            Archer(1f, true, 0f, V(5f, 0f, 2.2f), V(4.5f, 0f, 0.5f)),
            Archer(4f, true, 0.5f, V(5f, 0f, 2.2f), V(1.5f, 0.5f, 0.5f)),
            Archer(0f, false, -0.5f, V(5f, 0.3f, 2.2f), V(0.5f, 1f, 2f)),
            Archer(0f, false, 0f, V(3.5f, -0.5f, 1.5f), V(2f, -3f, 0.5f)),
        ];

    // From behind the arms reach out ahead of the body and are hidden by it, so that the bow's limbs show past either side.
    private Pose Archer(float draw, bool arrow, float lean, Vec3 bow, Vec3 cord)
    {
        Pose pose = new()
        {
            Lean = lean,
            HandR = bow,
            HandL = cord,
            Prop = Prop.Bow,
            Draw = draw,
            Arrow = arrow,
            FootR = V(1f, 0f),
            FootL = V(-1f, 0f),
            HeadF = lean * 0.3f,
            Eyes = draw > 2f ? EyeState.Closed : EyeState.Open,
        };

        return pose with { FromBehind = pose with { HandR = bow with { S = -0.5f }, HandL = cord with { S = -1f } } };
    }

    private Pose[] Net()
        =>
        [
            Swing(-0.5f, 0f, V(-1f, 3f, 1.5f), V(-0.5f, 1f, 0.5f), behind: true),
            Swing(1f, 0f, V(3f, 1.5f, 0f), V(1f, 0.8f, 0f)),
            // Swung down ahead, the net would be wholly behind the body to someone looking from behind, so there it sweeps out to the side.
            Swing(2f, 1f, V(4f, -2f, -1f), V(1f, -0.8f, -0.2f)) with { FromBehind = Swing(2f, 1f, V(2f, -1f, 2f), V(0.3f, -0.4f, 1f)) },
            Swing(1f, 0f, V(2.5f, 0f, 0.5f), V(1f, 0.4f, 0.2f)),
        ];

    // Other hands for the view from the front and behind, with the pose's own kept for the view from the side.
    private Pose Facing(Pose profile, Vec3 right, Vec3 left)
        => profile with { HandR = right, HandL = left, ProfileR = profile.HandR, ProfileL = profile.HandL };

    // The rod goes the way a heavy tool does in Stardew Valley: over the shoulder and down, the arms coming from over the head in profile and staying up beside the shoulders from behind until the body drops at the end.
    private Pose[] Cast()
    {
        Pose Thrown(Pose profile, (float Front, float FrontUp, float Back, float BackUp) step, Vec3 right, Vec3 left, float hands, float crouch, Vec3 drawn, Vec3 planted)
        {
            Pose facing = Stepped(Facing(profile, right, left), step.Front, step.FrontUp, step.Back, step.BackUp);

            return facing with { FromBehind = Overhead(facing, hands, crouch, drawn, planted) };
        }

        (Vec3 up, Vec3 down, Vec3 squat) = (V(0f, 2f, -1f), V(0f, 0f, 1f), V(0f, 0f, 2f));

        return
        [
            Thrown(Swing(-1f, 0f, V(-4.5f, 4.5f), V(-0.8f, 1f, 1.3f), V(4.5f, 1f, 0.5f), true), (2.5f, 0f, -2f, 0f), V(-0.5f, 5f, 2f), V(0.5f, 0f, -3.5f), 3f, 0f, up, down),
            Thrown(Swing(0f, 0f, V(-0.5f, 6f), V(0.9f, 0.8f, 1.2f), V(4.5f, 1f, 0.5f)) with { Line = 0.5f }, (1f, 0f, -3f, 0f), V(1f, 1f, -2f), V(1f, 0f, -2f), 3f, 0f, up, down),
            Thrown(Swing(1.5f, 0f, V(5f, 3.5f), V(1f, 0.7f, 0.9f), V(4.5f, 3.5f, 0.5f)) with { Line = 0.8f }, (1.5f, 1f, -3f, 1.5f), V(2f, -2f, -2f), V(2f, -2f, -2f), 1f, -1f, V(0f, 3f, -1f), V(0f, 2f, 1f)),
            Thrown(Swing(1f, 0f, V(6f, -1.5f), V(1f, 0.8f, 0.9f), V(5.5f, -1.5f, 0.5f)) with { Line = 1f }, (3f, 1f, -3f, 1.5f), V(2f, -4f, -2f), V(2f, -4f, -2f), -3f, 3f, squat, squat),
        ];
    }

    private Pose[] Wait()
        =>
        [
            Facing(Swing(0.5f, 0f, V(5.5f, -1f), V(1f, 0.9f, 0.9f), V(5f, -1.5f, 0.5f)) with { Line = 1f }, V(1f, -5.5f, -1.8f), V(1f, -5.5f, -1.8f)),
            Facing(Swing(0.5f, 0f, V(5.5f, 0f), V(1f, 1.2f, 0.9f), V(5f, -0.5f, 0.5f), eyes: EyeState.Closed) with { Line = 1f }, V(1f, -4.5f, -1.8f), V(1f, -4.5f, -1.8f)),
        ];

    private Pose[] Reel()
    {
        Vec3[] crank = [V(4.5f, -0.5f), V(5.5f, -1.5f), V(4.5f, -2.5f), V(3.5f, -1.5f)];
        Vec3[] rod = [V(1f, 0.9f, 0.9f), V(1f, 0.7f, 0.9f), V(1f, 0.8f, 0.9f), V(1f, 1f, 0.9f)];
        float[] line = [0.9f, 0.8f, 0.7f, 0.8f];

        Vec3[] winding = [V(1f, -4.5f, -1.8f), V(1f, -5f, -1.4f), V(1f, -5.5f, -1.8f), V(1f, -5f, -2.2f)];

        return [.. Enumerable.Range(0, 4).Select(i => Facing(Swing(1f, 0f, crank[i], rod[i], V(3.5f, 0.5f, 0.5f)) with { Line = line[i] }, winding[i], V(1f, -5f, -1.8f)))];
    }

    private Pose[] Catch()
        =>
        [
            Facing(Swing(0.5f, 0f, V(2f, 1.5f), V(0.15f, 1f), V(2f, 1f, 0.5f), mouth: MouthState.Open), V(2f, -2f, -2f), V(2f, -2f, -2f)),
            Swing(0f, 0f, V(1f, 5f, 3.5f), V(0.15f, 1f), V(1f, 5f, 3.5f), eyes: EyeState.Happy, mouth: MouthState.Smile),
            Swing(0f, 0f, V(1.5f, 4.5f, 3.5f), V(0.15f, 1f), V(1.5f, 4.5f, 3.5f), eyes: EyeState.Happy, mouth: MouthState.Smile),
        ];

    // As in Stardew Valley: the food is held up beside the head, and once it is gone the belly is rubbed with eyes shut.
    private Pose[] Eat()
    {
        Vec3 side = V(0f, -5f, 0.5f);
        Pose Held(float height) => Swing(0f, 0f, V(0.5f, height, 2.5f), V(0.15f, 1f), side);
        // The chin comes up, contented.
        Pose Rub(float up, float across, MouthState mouth) => Swing(0f, 0f, V(2f, up, across), V(0.15f, 1f), side, eyes: EyeState.Happy, mouth: mouth, visible: false) with { HeadU = 1f };
        Pose first = Rub(-2f, -3.5f, MouthState.Closed);
        Pose second = Rub(-3f, -2.5f, MouthState.Smile);

        return [Held(4.5f), Held(5.5f), Rub(-2.5f, -3f, MouthState.Open), first, second, first, second];
    }

    private Pose[] Use()
        =>
        [
            Swing(0.5f, 0f, V(1.5f, -5.8f, 1f), V(0.15f, 1f), ahead: true),
            Swing(1f, 0f, V(2.5f, -5.6f, 1.5f), V(0.15f, 1f), ahead: true),
            Swing(0.5f, 0f, V(2f, -5.8f, 1f), V(0.15f, 1f), ahead: true),
        ];

    // As in Stardew Valley: down to take it, up to the chest, a hop as it goes overhead and there it is held.
    private Pose[] Pickup()
        =>
        [
            Lift(V(2f, -4.5f, -2.5f), 4f, EyeState.Open, MouthState.Closed) with { Lean = 1f, ProfileCrouch = 2f },
            Lift(V(2.5f, -1.5f, -3f), 3f, EyeState.Happy, MouthState.Smile) with { ProfileCrouch = 1f, ProfileR = V(4f, -1.5f), ProfileL = V(4f, -1.5f) },
            Lift(V(0.5f, 10f, 3f), 0f, EyeState.Open, MouthState.Smile) with { ArmOver = true, FootR = V(0f, 1.5f), FootL = V(0f, 1.5f), HeadU = 1f, ProfileR = V(-1f, 10f), ProfileL = V(4.5f, 9f) },
            Lift(V(0.5f, 10f, 3f), 0f, EyeState.Open, MouthState.Smile) with { ArmOver = true, HeadU = 1f, ProfileR = V(-1f, 10f), ProfileL = V(4.5f, 9f) },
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
            Swing(0f, 0f, V(1.5f, -5.8f, -1.5f), V(0.15f, 1f), V(1.5f, -5.8f, -1.5f), mouth: MouthState.Smile, ahead: true),
            Swing(1f, 0f, V(2.8f, -5.2f, -1.2f), V(0.15f, 1f), V(2.8f, -5.2f, -1.2f), mouth: MouthState.Smile, ahead: true) with { HeadF = 0.8f },
            Swing(1.5f, 1f, V(3.2f, -4.9f, -1.2f), V(0.15f, 1f), V(3.2f, -4.9f, -1.2f), eyes: EyeState.Happy, mouth: MouthState.Smile, ahead: true) with { HeadF = 1.2f },
        ];

    private Pose[] Hurt()
        =>
        [
            new Pose { Lean = -2f, Crouch = 1f, HeadF = -1.5f, HeadU = -1f, HandR = V(-0.5f, -3.5f, 2.5f), HandL = V(-0.5f, -3.5f, 2.5f), FootR = V(-1.5f, 1f), FootL = V(1f, 0f), Eyes = EyeState.Closed, Mouth = MouthState.Open },
            new Pose { Lean = -1f, HeadF = -0.5f, HandR = V(0f, -4f, 1.5f), HandL = V(0f, -4f, 1.5f), FootR = V(-1f, 0f), FootL = V(0.5f, 0f), Eyes = EyeState.Closed, Mouth = MouthState.Open },
        ];

    private Pose[] Down()
        =>
        [
            new Pose { Crouch = 1f, HeadU = -1f, Eyes = EyeState.Dazed, Mouth = MouthState.Open, HandR = V(-0.5f, -5f, 1f), HandL = V(-0.5f, -5f, 1f), FootR = V(0f, 0f, 0.5f), FootL = V(0f, 0f, 0.5f) },
            new Pose { Crouch = 1f, HeadU = -2f, Eyes = EyeState.Dazed, Mouth = MouthState.Closed, HandR = V(-0.5f, -5f, 1.4f), HandL = V(-0.5f, -5f, 1.4f), FootR = V(0f, 0f, 0.5f), FootL = V(0f, 0f, 0.5f) },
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
            .. Enumerable.Range(0, 4).Select(i => new Pose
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
            }),
        ];
    }

    // As in Stardew Valley: the mug comes up from the waist to the chest, is tipped back and sipped from three times over, and comes down again.
    private Pose[] Drink()
    {
        Pose low = new() { Prop = Prop.Mug, HandR = V(1.5f, -5f, 1.6f), HandL = V(1.5f, -5f, 1.6f), Crouch = 1f, HeadU = -0.5f };
        Pose chest = low with { HandR = V(1.5f, -1.5f, 1.8f), HandL = V(1.5f, -1.5f, 1.8f), Crouch = 0f, HeadU = 0f };
        Pose tip = chest with { HandR = V(1f, 7f, 0.8f), HandL = V(1f, 7f, 0.8f), ArmOver = true, Eyes = EyeState.Closed, Phase = 1f };
        Pose drain = tip with { HandR = V(1f, 8f, 0.8f), HandL = V(1f, 8f, 0.8f), HeadU = 0.5f, Phase = 2f };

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

        return facing with { FromBehind = facing with { FootR = facing.FootR with { U = 4f }, FootL = facing.FootL with { U = 4f }, HandR = V(0f, -5f, 1f), HandL = V(0f, -5f, 1f) } };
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

        return
        [
            table with { HandR = rest },
            table with { HandR = V(2.2f, 0f, -1.5f), Mouth = MouthState.Open },
            table with { HandR = V(1f, 3.8f, -3.5f), Mouth = MouthState.Open, ToolVisible = false, ArmOver = true },
            table with { HandR = V(2.5f, -2f, -0.5f), Eyes = EyeState.Happy },
            table with { HandR = rest, Eyes = EyeState.Happy, Mouth = MouthState.Smile, HeadU = -0.5f },
            table with { HandR = rest },
        ];
    }

    private Pose[] Wave()
    {
        Vec3[] arm = [V(0.5f, 10f, 0.5f), V(0.5f, 9.5f, 2f), V(0.5f, 9f, 3.5f), V(0.5f, 9.5f, 2f)];
        // In profile the hand is waved out ahead of the chin: raised beside the head it reads as part of the face, and behind it, as nothing at all.
        Vec3[] profile = [V(9f, 3f), V(9f, 5f), V(8f, 7f), V(9f, 5f)];

        return [.. Enumerable.Range(0, 4).Select(i => new Pose { HandR = arm[i], ProfileR = profile[i], ArmOver = true, Eyes = EyeState.Open, Mouth = MouthState.Smile, HeadU = i % 2 == 0 ? 0f : -0.5f, Lean = i == 2 ? 0.5f : 0f })];
    }

    private Pose[] Cheer()
        =>
        [
            Cheering(V(0f, 6f, 2.5f), V(9f, 4f), 1f, MouthState.Open, V(0f, 0f, 0.5f), V(0f, 0f, 0.5f)),
            Cheering(V(0f, 7.5f, 2.5f), V(8f, 7f), 0f, MouthState.Open, V(0.5f, 2f, 0.5f), V(-0.5f, 2f, 0.5f)),
            Cheering(V(0f, 6f, 2.5f), V(9f, 4f), 1f, MouthState.Smile, V(0f, 0f, 0.5f), V(0f, 0f, 0.5f)),
            Cheering(V(0f, 7.5f, 2.5f), V(8f, 7f), 0f, MouthState.Open, V(-0.5f, 2f, 0.5f), V(0.5f, 2f, 0.5f)),
        ];

    // Lying on their back, which seen from above is a figure facing the viewer: the arms sweep from their sides to over the head and back while the legs open and close.
    private Pose[] Angel()
    {
        Vec3[] arm = [V(0f, -3.5f, 3f), V(0f, 0f, 5.5f), V(0f, 5f, 4.5f), V(0f, 0f, 5.5f)];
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

    // A warning shouted to the others: both arms flung up and waved over the head by turns, eyes wide and mouth open.
    private Pose[] Alarm()
    {
        Vec3 high = V(0.5f, 11f, 1.5f);
        Vec3 low = V(0.5f, 9f, 4.5f);

        return [.. Enumerable.Range(0, 4).Select(i => new Pose
        {
            HandR = i % 2 == 0 ? high : low,
            HandL = i % 2 == 0 ? low : high,
            ProfileR = i % 2 == 0 ? V(8f, 7f) : V(9f, 3f),
            ProfileL = i % 2 == 0 ? V(9f, 3f) : V(8f, 7f),
            ArmOver = true,
            Eyes = EyeState.Open,
            Mouth = MouthState.Open,
            HeadU = i % 2 == 0 ? 0f : 0.5f,
        })];
    }

    private Pose Cheering(Vec3 hand, Vec3 profile, float crouch, MouthState mouth, Vec3 footR, Vec3 footL)
        => new() { HandR = hand, HandL = hand, ProfileR = profile, ProfileL = profile, ArmOver = true, Mouth = mouth, Eyes = EyeState.Happy, Crouch = crouch, FootR = footR, FootL = footL };
}
