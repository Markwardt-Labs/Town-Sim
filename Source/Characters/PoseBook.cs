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
            ["sprint"] = Sprint,
            ["hoe"] = Hoe,
            ["water"] = Water,
            ["axe"] = Axe,
            ["pickaxe"] = Pickaxe,
            ["slash_a"] = SlashA,
            ["slash_b"] = SlashB,
            ["thrust"] = Thrust,
            ["hammer"] = Hammer,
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
            ["sleep"] = Sleep,
            ["swim"] = Swim,
            ["soak"] = Soak,
            ["ride"] = Ride,
            ["wave"] = Wave,
            ["cheer"] = Cheer,
            ["sit"] = Sit,
            ["dine"] = Dine,
            ["perform"] = Perform,
            ["roast"] = Roast,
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

    // Standing still, the body holds still: only the eyes blink.
    private Pose[] Idle()
        => [new Pose(), new Pose(), new Pose(), new Pose(), new Pose(), new Pose { Eyes = EyeState.Closed }];

    // A stride in four: standing, one foot forward with the other arm, standing, then the other way about. The body dips on each stride.
    private Pose[] Walk()
        => [Passing(), Stride(1f), Passing(), Stride(-1f)];

    private Pose Passing()
        => new() { FootR = V(0f, 0f), FootL = V(0f, 0f) };

    private Pose Stride(float lead)
        => new()
        {
            FootR = V(3f * lead, lead < 0f ? 1f : 0f),
            FootL = V(-3f * lead, lead > 0f ? 1f : 0f),
            HandR = V(-3f * lead, -5f),
            HandL = V(3f * lead, -5f),
            Crouch = 1f,
            Sway = -lead,
        };

    // A run in six: a landing on one foot, the drive over it and a spring with both feet off the ground, then the same on the other side. The body leans into it and the arms pump against the legs, one up and one down from the front. Profile has its own limbs, as a run only reads from the side by its bent knees, the heel kicked up behind and the elbows swinging past the body.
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
        };

    private Pose Running(Vec3 footR, Vec3 footL, float crouch, float sway)
        => new() { FootR = footR, FootL = footL, Crouch = crouch, Lean = 1f, ProfileLean = 2f, HeadF = 1f, Sway = sway };

    private Pose[] Hoe()
        =>
        [
            Swing(-1f, 0f, V(-0.5f, 4.5f), V(-0.3f, 1f), V(0.5f, 3.5f, 0.5f), true),
            Swing(0f, 0f, V(1.5f, 3.5f), V(0.6f, 1f), V(1.5f, 2.5f, 0.5f)),
            Swing(1.5f, 0f, V(3.2f, -0.5f), V(0.9f, -0.5f), V(3f, -1.2f, 0.5f)),
            Swing(2f, 1f, V(3.8f, -2f), V(0.7f, -1f), V(3.5f, -2.5f, 0.5f)) with { HeadU = -1f },
            Swing(1f, 0f, V(2.5f, -1f), V(0.6f, -1f), V(2.5f, -1.5f, 0.5f)),
        ];

    private Pose[] Axe()
        =>
        [
            Swing(-1f, 0f, V(-1f, 4.5f), V(-1f, 0.8f), V(0f, 3f, 0.5f), true),
            Swing(-1.5f, 0f, V(-2f, 3.5f), V(-0.7f, 0.9f), V(-0.5f, 2.5f, 0.5f), true),
            Swing(1f, 0f, V(2f, 3f), V(0.9f, 0.7f), V(2.5f, 2f, 0.5f)),
            Swing(2f, 1f, V(3.5f, -1f), V(0.8f, -1f), V(3.5f, -1.5f, 0.5f)) with { HeadU = -1f },
            Swing(1f, 0f, V(2f, -0.5f), V(0.7f, -1f), V(2f, -1.5f, 0.5f)),
        ];

    private Pose[] Pickaxe()
        =>
        [
            Swing(0f, 0f, V(0f, 4.5f), V(0.3f, 1f), V(0.5f, 3.5f, 0.5f)),
            Swing(-1f, 0f, V(-1f, 5.2f), V(-0.8f, 1f), V(-0.5f, 4.2f, 0.5f), true),
            Swing(1f, 0f, V(2f, 3.5f), V(1f, 0.6f), V(2.5f, 2.5f, 0.5f)),
            Swing(2f, 1f, V(3.5f, -1.5f), V(0.8f, -1f), V(3.5f, -2f, 0.5f)) with { HeadU = -1f },
            Swing(1f, 0f, V(2.5f, 0f), V(0.8f, -0.9f), V(2.5f, -1f, 0.5f)),
        ];

    private Pose[] Water()
        =>
        [
            Swing(0.5f, 0f, V(3f, -1f), V(1f, 0.2f)),
            Swing(1f, 0f, V(3.5f, -0.5f), V(1f, -0.6f)) with { Pour = 0.5f },
            Swing(1f, 0f, V(3.5f, 0f), V(0.8f, -1.4f)) with { Pour = 1f },
            Swing(0.5f, 0f, V(3f, -1f), V(1f, -0.5f)) with { Pour = 0.4f },
        ];

    private Pose[] SlashA()
        =>
        [
            Swing(-1f, 0f, V(-1f, 3.5f, 1f), V(-0.5f, 1f, 0.3f), behind: true),
            Swing(0f, 0f, V(2f, 2.5f, 1.5f), V(1f, 0.8f, 0.3f)),
            Swing(2f, 0f, V(4f, 0.5f, -1f), V(1f, 0f, -0.6f), footR: V(2f, 0f), footL: V(-2f, 0f)),
            Swing(1.5f, 0f, V(3.5f, -1f, -2.5f), V(0.8f, -0.5f, -1f), footR: V(2f, 0f), footL: V(-2f, 0f)),
            Swing(0.5f, 0f, V(2f, -2.5f, 0f), V(0.5f, -1f, 0f)),
        ];

    private Pose[] SlashB()
        =>
        [
            Swing(0.5f, 0f, V(2f, 0.5f, -2.5f), V(0.8f, 0.2f, -1f)),
            Swing(1f, 0f, V(3f, 1f, -1f), V(1f, 0.4f, -0.5f)),
            Swing(2f, 0f, V(4f, 0.5f, 1.5f), V(1f, 0.2f, 0.8f), footR: V(2f, 0f), footL: V(-2f, 0f)),
            Swing(1.5f, 0f, V(2.5f, 0.5f, 3.5f), V(0.3f, 0.5f, 1f), footR: V(2f, 0f), footL: V(-2f, 0f)),
            Swing(0.5f, 0f, V(1.5f, -2f, 1f), V(0.5f, -0.5f, 0.5f)),
        ];

    private Pose[] Thrust()
        =>
        [
            Lunge(-1f, -1.5f, -0.5f, V(1.5f, -0.5f, -1f), 1.5f, -2f),
            Lunge(1f, 2f, 2f, V(3f, -0.5f, -1f), 2f, -2f),
            Lunge(2.5f, 4.5f, 8f, V(4.5f, -0.5f, -1f), 2.5f, -2.5f),
            Lunge(1f, 2f, 2f, V(3f, -0.5f, -1f), 1.5f, -1.5f),
        ];

    // In profile the hands drive straight ahead. Toward the viewer or away they have to travel further, and the spear shows long, or the thrust hardly reads.
    private Pose Lunge(float lean, float profile, float facing, Vec3 other, float lead, float trail)
        => Swing(lean, 0f, V(facing, -0.5f, 2f), V(1f, 0.1f), other, footR: V(lead, 0f), footL: V(trail, 0f)) with { ProfileR = V(profile, -0.5f, 0.5f), Extend = 0.95f };

    private Pose[] Hammer()
        =>
        [
            Swing(-0.5f, 1f, V(-0.5f, 3.5f), V(-0.3f, 1f), V(0.5f, 3f, 0.5f), true),
            Swing(-1.5f, 0f, V(-0.5f, 5f), V(-0.2f, 1f), V(0f, 4.5f, 0.5f), true),
            Swing(1.5f, 0f, V(3f, 2f), V(1f, 0.5f), V(3f, 1f, 0.5f)),
            Swing(3f, 2f, V(4f, -2f), V(0.8f, -1f), V(4f, -2.5f, 0.5f), footR: V(1.5f, 0f), footL: V(-1.5f, 0f)) with { HeadU = -1f },
            Swing(2.5f, 1f, V(4f, -2f), V(0.7f, -1f), V(4f, -2.5f, 0.5f), footR: V(1.5f, 0f), footL: V(-1.5f, 0f)),
        ];

    private Pose[] Bow()
        =>
        [
            Archer(1f, true, 0f, V(5f, 0f, 2.2f), V(4.5f, 0f, 0.5f)),
            Archer(4f, true, 0.5f, V(5f, 0f, 2.2f), V(1.5f, 0.5f, 0.5f)),
            Archer(0f, false, -0.5f, V(5f, 0.3f, 2.2f), V(0.5f, 1f, 2f)),
            Archer(0f, false, 0f, V(3.5f, -0.5f, 1.5f), V(2f, -3f, 0.5f)),
        ];

    private Pose Archer(float draw, bool arrow, float lean, Vec3 bow, Vec3 cord)
        => new()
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

    private Pose[] Net()
        =>
        [
            Swing(-0.5f, 0f, V(-1f, 3f, 1.5f), V(-0.5f, 1f, 0.5f), behind: true),
            Swing(1f, 0f, V(3f, 1.5f, 0f), V(1f, 0.8f, 0f)),
            Swing(2f, 1f, V(4f, -2f, -1f), V(1f, -0.8f, -0.2f)),
            Swing(1f, 0f, V(2.5f, 0f, 0.5f), V(1f, 0.4f, 0.2f)),
        ];

    private Pose[] Cast()
        =>
        [
            Swing(-1f, 0f, V(-1.5f, 1.2f), V(-0.8f, 1f, 1.3f), V(-0.5f, 1f, 0.5f), true),
            Swing(0f, 0f, V(2.5f, 1.5f), V(0.9f, 0.8f, 1.2f), V(2f, 1f, 0.5f)) with { Line = 0.5f },
            Swing(1.5f, 0f, V(3f, 1.5f), V(1f, 0.7f, 0.9f), V(3f, 1f, 0.5f)) with { Line = 0.8f },
            Swing(1f, 0f, V(3f, 1f), V(1f, 0.8f, 0.9f), V(2.5f, -0.5f, 0.5f)) with { Line = 1f },
        ];

    private Pose[] Wait()
        =>
        [
            Swing(0.5f, 0f, V(3f, 0.5f), V(1f, 0.9f, 0.9f), V(2f, -1f, 0.5f)) with { Line = 1f },
            Swing(0.5f, 0f, V(3f, 1.4f), V(1f, 1.2f, 0.9f), V(2f, -1f, 0.5f), eyes: EyeState.Closed) with { Line = 1f },
        ];

    private Pose[] Reel()
    {
        Vec3[] crank = [V(2.5f, 0.5f), V(3.5f, -0.5f), V(2.5f, -1.5f), V(1.5f, -0.5f)];
        Vec3[] rod = [V(1f, 0.9f, 0.9f), V(1f, 0.7f, 0.9f), V(1f, 0.8f, 0.9f), V(1f, 1f, 0.9f)];
        float[] line = [0.9f, 0.8f, 0.7f, 0.8f];

        return [.. Enumerable.Range(0, 4).Select(i => Swing(1f, 0f, crank[i], rod[i], V(3.5f, 0.5f, 0.5f)) with { Line = line[i] })];
    }

    private Pose[] Catch()
        =>
        [
            Swing(0.5f, 0f, V(2f, 1.5f), V(0.15f, 1f), V(2f, 1f, 0.5f), mouth: MouthState.Open),
            Swing(0f, 0f, V(1f, 5f, 0.5f), V(0.15f, 1f), V(1f, 4.5f, 0.5f), eyes: EyeState.Happy, mouth: MouthState.Smile),
            Swing(0f, 0f, V(1.5f, 4.2f, 0.5f), V(0.15f, 1f), V(1.5f, 3.7f, 0.5f), eyes: EyeState.Happy, mouth: MouthState.Smile),
        ];

    private Pose[] Eat()
        =>
        [
            Swing(0f, 0f, V(1.5f, -5f, -0.5f), V(0.15f, 1f), V(1.5f, -4.5f, 0f), ahead: true),
            Swing(0f, 0f, V(1f, 3.8f, -3.5f), V(0.15f, 1f), V(0f, -4.5f, 0.5f), mouth: MouthState.Open, visible: false, over: true),
            Swing(0f, 0f, V(1f, 3.6f, -3.5f), V(0.15f, 1f), V(0f, -4.5f, 0.5f), eyes: EyeState.Happy, visible: false, over: true),
            Swing(0f, 0f, V(1.5f, -5f, -0.5f), V(0.15f, 1f), V(1.5f, -4.5f, 0f), eyes: EyeState.Happy, mouth: MouthState.Smile, ahead: true),
        ];

    private Pose[] Use()
        =>
        [
            Swing(0.5f, 0f, V(1.5f, -5.8f, 1f), V(0.15f, 1f), ahead: true),
            Swing(1f, 0f, V(2.5f, -5.6f, 1.5f), V(0.15f, 1f), ahead: true),
            Swing(0.5f, 0f, V(2f, -5.8f, 1f), V(0.15f, 1f), ahead: true),
        ];

    private Pose[] Pickup()
        =>
        [
            new Pose { Lean = 1.5f, Crouch = 1f, HandR = V(3f, -3.5f), HandL = V(2f, -3f, 0.5f), FootR = V(1.5f, 0f, 0.5f), FootL = V(-2f, 0.5f, 0.5f), HeadF = 0.5f },
            new Pose { Lean = 3f, Crouch = 3f, HandR = V(3.5f, -5f), HandL = V(1.5f, -3.5f, 0.5f), FootR = V(1f, 0f, 1f), FootL = V(-3.5f, 1.5f, 1f), HeadF = 0.5f, HeadU = -0.5f },
            new Pose { Lean = 1f, Crouch = 1f, HandR = V(2f, -2f), HandL = V(1f, -3f, 0.5f), FootR = V(1f, 0f), FootL = V(-1.5f, 0.5f) },
        ];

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
                HeadU = i % 2 == 0 ? 0f : -0.5f,
                Eyes = i % 2 == 0 ? EyeState.Open : EyeState.Happy,
                Mouth = MouthState.Smile,
                Crouch = i % 2 == 0 ? 0f : 0.5f,
                FootR = i == 1 ? V(1f, 1f) : V(1f, 0f),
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

    private Pose[] Ride()
        => [.. Enumerable.Range(0, 4).Select(i => new Pose
        {
            Mode = BodyMode.Sitting,
            Crouch = i % 2 == 0 ? 4f : 3f,
            FootR = V(4f, 0f, 3f),
            FootL = V(3.5f, 0f, 3f),
            HandR = V(2f, -2.5f, 0f),
            HandL = V(2f, -2.5f, 0f),
            Sway = i < 2 ? 1f : -1f,
            Lean = 0.5f,
        })];

    private Pose[] Sit()
        => [.. Enumerable.Range(0, 4).Select(i => new Pose
        {
            Mode = BodyMode.Sitting,
            Crouch = 4f,
            FootR = V(4.5f, 0f, 0.5f),
            FootL = V(4f, 0f, -0.5f),
            HandR = V(3f, -3.5f, 0.5f),
            HandL = V(2.5f, -3.5f, 0.5f),
            HeadU = i == 2 ? -0.5f : 0f,
            Eyes = i == 3 ? EyeState.Closed : EyeState.Open,
            Mouth = i == 2 ? MouthState.Smile : MouthState.Closed,
        })];

    // At table: the fork hand lifts a bite from in front of them to the mouth and comes back to chew, while the other rests.
    private Pose[] Dine()
    {
        Pose table = Sit()[0] with { ToolVisible = true, Ahead = true };
        Vec3 rest = V(3f, -3.5f, 0.5f);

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
        Vec3[] arm = [V(0.5f, 7f, 0.4f), V(0.5f, 6.5f, 1.4f), V(0.5f, 5.5f, 2.4f), V(0.5f, 6.5f, 1.4f)];
        Vec3[] profile = [V(6f, 5f), V(6.4f, 4f), V(6.8f, 3f), V(6.4f, 4f)];

        return [.. Enumerable.Range(0, 4).Select(i => new Pose { HandR = arm[i], ProfileR = profile[i], ArmOver = true, Eyes = EyeState.Open, Mouth = MouthState.Smile, HeadU = i % 2 == 0 ? 0f : -0.5f, Lean = i == 2 ? 0.5f : 0f })];
    }

    private Pose[] Cheer()
        =>
        [
            Cheering(V(0f, 6f, 2.5f), V(6f, 4f), 1f, MouthState.Open, V(0f, 0f, 0.5f), V(0f, 0f, 0.5f)),
            Cheering(V(0f, 7.5f, 2.5f), V(5.5f, 6f), 0f, MouthState.Open, V(0.5f, 2f, 0.5f), V(-0.5f, 2f, 0.5f)),
            Cheering(V(0f, 6f, 2.5f), V(6f, 4f), 1f, MouthState.Smile, V(0f, 0f, 0.5f), V(0f, 0f, 0.5f)),
            Cheering(V(0f, 7.5f, 2.5f), V(5.5f, 6f), 0f, MouthState.Open, V(-0.5f, 2f, 0.5f), V(0.5f, 2f, 0.5f)),
        ];

    private Pose Cheering(Vec3 hand, Vec3 profile, float crouch, MouthState mouth, Vec3 footR, Vec3 footL)
        => new() { HandR = hand, HandL = hand, ProfileR = profile, ProfileL = profile, ArmOver = true, Mouth = mouth, Eyes = EyeState.Happy, Crouch = crouch, FootR = footR, FootL = footL };
}
