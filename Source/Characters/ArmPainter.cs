namespace Markwardt.TownSim;

/// <summary>Paints an arm with its hand. An arm that hangs, at rest or swinging in a stride, has a fixed shape: straight down beside the torso from the front or behind, and over its back half in profile. An arm doing something else is two bones from the shoulder to wherever the pose puts the hand.</summary>
internal sealed class ArmPainter(TopPainter tops)
{
    // Profile arms pumping in a run, from the shoulder: digits are how far along the arm a pixel is, which the sleeve goes
    // by, the letters from a the same on its shaded side, h the fist and j its shade. Columns count from the column given,
    // relative to the back of the torso.
    private readonly Dictionary<ArmPump, (int Column, string[] Rows)> pumps = new()
    {
        [ArmPump.Back] = (-4, ["....00", "...11.", ".c22..", ".d3...", ".hh...", ".jj..."]),
        [ArmPump.Passing] = (0, ["00...", "11...", ".c2..", ".d3..", "..4hh", "...jj"]),
        [ArmPump.Forward] = (0, ["00.....", "11.....", ".c2....", "..d3.hh", "...44jj"]),
    };

    // Profile arms that hang or swing, keyed by the swing and written like the pumping ones, with the hand in the last two
    // rows.
    private readonly Dictionary<int, (int Column, string[] Rows)> hung = new()
    {
        [-1] = (-3, ["...00", "...11", "..a2.", "..b3.", ".c4..", ".d5..", "jh...", "jj..."]),
        [0] = (-2, ["..00", "..11", ".a2.", ".b3.", ".c4.", ".d5.", ".jhh", ".jj."]),
        [1] = (-2, ["..00....", "..11....", "...a2...", "....b3..", "....c4..", ".....d5.", "......jh", "......jj"]),
    };

    // The far arm, when both hang still, shows only as this much of it past the chest.
    private readonly string[] sliver = ["5", "6", "h", "j"];

    // From behind, columns count from two outside the torso's edge inward, so that the elbow juts out past the body. The
    // fist thrown forward is out of sight beyond it, and the one driven back comes in to the hip.
    private readonly Dictionary<ArmPump, string[]> behind = new()
    {
        [ArmPump.Back] = [".0a", "1b.", "1b.", "2c.", "3d.", ".hh", ".jj"],
        [ArmPump.Passing] = [".0a", "1b.", "2c.", "3d.", "hh.", "jj."],
        [ArmPump.Forward] = [".0a", "1b.", "2c.", "d.."],
    };

    /// <summary>Gets where the hand ends up on the canvas, which is also where a held tool is anchored.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <returns>The shoulder, and the hand clamped to the arm's reach.</returns>
    public ((float X, float Y) Shoulder, (float X, float Y) Hand) Points(Scene s, bool right)
    {
        Vec3 target = Target(s, right);
        // In profile the shoulder is well below the neck, so that a raised arm does not grow out of the chin.
        float sy = s.TorsoTop + (s.View == Facing.Side ? 3f : 1.5f);
        float sx;
        float sign = Sign(s.View, right);

        if (s.View == Facing.Side)
        {
            sx = Column(s) + 1f + (right ? 0f : -0.5f);
        }
        else
        {
            (int x, int w) = s.TorsoSpan(1);
            sx = sign < 0 ? Math.Max(2f, x - 1f) : Math.Min(14f, x + w + 1f);
        }

        // A hanging hand rests against the hips, which may be wider or narrower than the shoulders.
        float around = s.View == Facing.Side ? 0f : sign * Spread(s, s.Rig.TorsoRows - 1);

        if (Pump(s, right) is { } pump)
        {
            (int left, int top, string[] rows) = Pumping(s, right, pump);
            int fist = Array.FindIndex(rows, line => line.Contains('h'));
            int row = fist < 0 ? rows.Length - 1 : fist;
            int column = fist < 0 ? rows[row].Length - rows[row].TrimStart('.').Length : rows[row].IndexOf('h');

            return ((sx, sy), (left + column + 1f, top + row + 1f));
        }

        if (Hangs(target))
        {
            int hand = s.Rig.TorsoRows - 2;
            int swing = Swing(target);

            if (s.View == Facing.Side)
            {
                (int left, int top, string[] rows) = Hung(s, right, swing);
                int row = Array.FindIndex(rows, line => line.Contains('h'));

                return ((sx, sy), (left + rows[row].IndexOf('h'), top + row + 1f));
            }

            float inward = swing > 0 ? -sign : 0f;

            return ((sx, sy), (sx + inward + around, s.TorsoTop + hand + (swing < 0 ? 0 : 1)));
        }

        (float dx, float dy) = Project(s.View, target, sign);
        // An arm thrown up over the head stretches a little, so that the hand clears the hair.
        float reach = s.Rig.ArmLength + (s.Pose.ArmOver && target.U > 0f && target.S >= 0f ? 2f : 0f);
        float len = MathF.Sqrt((dx * dx) + (dy * dy));

        if (len > reach)
        {
            dx *= reach / len;
            dy *= reach / len;
        }

        return ((sx, sy), (sx + dx, sy + dy));
    }

    /// <summary>Tells whether an arm is out doing something, rather than hanging at the side or pumping in a run.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <returns>True for an arm reaching somewhere.</returns>
    public bool Reaches(Scene s, bool right)
        => Pump(s, right) is null && !Hangs(Target(s, right));

    /// <summary>Gets which way is outward on the screen for an arm: left for the right arm seen from the front, right for it seen from behind.</summary>
    /// <param name="view">The view.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <returns>-1 for the screen's left and 1 for its right.</returns>
    public float Sign(Facing view, bool right)
        => view == Facing.Back ? (right ? 1f : -1f) : (right ? -1f : 1f);

    /// <summary>Projects a body direction onto the screen.</summary>
    /// <param name="view">The view.</param>
    /// <param name="v">The direction on the body.</param>
    /// <param name="sign">The outward sign of the limb's side.</param>
    /// <returns>The offset in pixels, right and down.</returns>
    public (float X, float Y) Project(Facing view, Vec3 v, float sign)
        => view switch
        {
            Facing.Side => (v.F, -v.U),
            Facing.Front => (sign * v.S, -v.U + (0.5f * v.F)),
            _ => (sign * v.S, -v.U - (0.5f * v.F)),
        };

    /// <summary>Paints one arm.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <param name="far">Whether it is the far arm in profile, which is drawn darker.</param>
    /// <returns>The arm layer.</returns>
    public Layer Arm(Scene s, bool right, bool far)
    {
        Ramp cloth = tops.SleeveRamp(s);
        Ramp skinRamp = far ? s.Palette.Skin.Dimmed() : s.Palette.Skin;
        Layer l = new(16, 32);
        int skin = l.Register(skinRamp);
        int sleeve = l.Register(far ? cloth.Dimmed() : cloth);
        int cuff = l.Register(Ramp.Flat(far ? cloth.Line : cloth.Dark) with { Line = cloth.Line });
        float length = tops.SleeveLength(s.Appearance);

        // A sleeve only a couple of pixels long is all cuff, which would leave none of its own colour to see.
        int Cover(float along)
            => along >= length ? skin : along >= length - 1f && length > 2.5f ? cuff : sleeve;

        if (Pump(s, right) is { } pump)
        {
            (int left, int top, string[] rows) = Pumping(s, right, pump);
            l.Stamp(rows, left, top, letter => Drawn(letter, skin, Cover));
        }
        else if (Hangs(Target(s, right)))
        {
            Hanging(l, s, right, skin, Cover);
        }
        else
        {
            Reaching(l, s, right, skin, Cover);
        }

        return l;
    }

    private static Vec3 Target(Scene s, bool right)
        => (s.View == Facing.Side ? (right ? s.Pose.ProfileR : s.Pose.ProfileL) : null) ?? (right ? s.Pose.HandR : s.Pose.HandL);

    private static ArmPump? Pump(Scene s, bool right)
        => s.View == Facing.Front ? null : right ? s.Pose.PumpR : s.Pose.PumpL;

    private static bool Hangs(Vec3 target)
        => target.U <= -4.4f && MathF.Abs(target.S) <= 0.6f && MathF.Abs(target.F) <= 4f;

    // How many columns a torso row stands out past the shoulders on each side, or in from them when negative.
    private static int Spread(Scene s, int row)
        => (s.TorsoSpan(row).Width - s.TorsoSpan(1).Width) / 2;

    private static int Swing(Vec3 target)
        => target.F >= 2f ? 1 : target.F <= -2f ? -1 : 0;

    // With the near arm busy elsewhere, a far one showing past the chest would look like a loose bar.
    private static bool Peeks(Scene s)
        => Still(s, true) && Still(s, false);

    private static bool Still(Scene s, bool right)
        => Pump(s, right) is null && Hangs(Target(s, right)) && Swing(Target(s, right)) == 0;

    private static int Column(Scene s)
    {
        (int x, int w) = s.TorsoSpan(1);

        return x + (w / 2) - 1;
    }

    // Where the drawing of a hanging or swinging arm goes in profile. The body is seen turned a little toward the viewer: the
    // near arm hangs over the back half of the torso, and the far one, a column further forward, is mostly behind it.
    private (int Left, int Top, string[] Rows) Hung(Scene s, bool right, int swing)
    {
        (int x, int w) = s.TorsoSpan(1);

        if (!right && Peeks(s))
        {
            return (x + w, s.TorsoTop + s.Rig.TorsoRows - sliver.Length, sliver);
        }

        (int column, string[] rows) = hung[swing];

        return (x + column + (right ? 0 : swing == 0 ? 2 : 1), s.TorsoTop + 2, Fit(rows, s.Rig.TorsoRows - 2));
    }

    // A shorter torso takes rows out of the length of the arm, keeping the shoulder and the hand.
    private string[] Fit(string[] rows, int count)
        => count >= rows.Length ? rows : [.. Enumerable.Range(0, count - 2).Select(i => rows[(int)MathF.Round(i * (rows.Length - 3f) / Math.Max(1, count - 3))]), .. rows[^2..]];

    private static (int Material, Tone Tone) Drawn(char letter, int skin, Func<float, int> cover)
        => letter switch
        {
            'h' => (skin, Tone.Mid),
            'j' => (skin, Tone.Dark),
            >= 'a' => (cover(letter - 'a'), Tone.Dark),
            _ => (cover(letter - '0'), Tone.Mid),
        };

    // Rows count down from the neck; the hand starts two rows above the pelvis, so that it shows beside the hips.
    private void Hanging(Layer l, Scene s, bool right, int skin, Func<float, int> cover)
    {
        int swing = Swing(Target(s, right));

        if (s.View == Facing.Side)
        {
            (int left, int at, string[] rows) = Hung(s, right, swing);
            l.Stamp(rows, left, at, letter => Drawn(letter, skin, cover));

            return;
        }

        int top = s.TorsoTop;
        int hand = s.Rig.TorsoRows - 2;
        int elbow = s.Rig.Child ? 2 : 4;
        float sign = Sign(s.View, right);
        (int x, int w) = s.TorsoSpan(1);

        // Columns count from two outside the torso's edge and run inward, following the side of the body where that widens or
        // narrows below the shoulders.
        void Put(int row, int column, int material, Tone tone = Tone.Mid)
        {
            int around = Spread(s, row);
            l.Set(sign < 0 ? Math.Max(1, x - 2 + column - around) : Math.Min(14, x + w + 1 - column + around), top + row, material, tone);
        }

        int sleeveRows = swing == 0 ? hand - 1 : hand - 2;

        for (int row = 1; row <= sleeveRows; row++)
        {
            if (row >= elbow)
            {
                Put(row, 0, cover(row - 1));
                Put(row, 1, cover(row - 1), Tone.Dark);
            }
            else
            {
                Put(row, 1, cover(row - 1));
            }

            if (row == 1)
            {
                Put(row, 2, cover(0));
            }
        }

        if (swing > 0)
        {
            Put(hand - 1, 1, cover(hand - 2));
            Put(hand - 1, 2, cover(hand - 2));
            Put(hand, 1, skin);
            Put(hand, 2, skin);
            Put(hand + 1, 2, skin, Tone.Dark);
        }
        else if (swing < 0)
        {
            Put(hand - 1, 0, skin);
            Put(hand - 1, 1, skin);
            Put(hand, 1, skin, Tone.Dark);
        }
        else
        {
            Put(hand, -1, skin);
            Put(hand, 0, skin);
            Put(hand + 1, -1, skin, Tone.Dark);
            Put(hand + 1, 0, skin, Tone.Dark);
        }
    }

    // A pumping arm is drawn out by hand like a hanging one, as two bones this short bunch up into a bar across the chest
    // or poke out from behind the back in scraps. In profile the far arm swings a pixel wider, so that its fist shows past
    // the body.
    private (int Left, int Top, string[] Rows) Pumping(Scene s, bool right, ArmPump pump)
    {
        (int x, int w) = s.TorsoSpan(1);

        if (s.View == Facing.Side)
        {
            (int column, string[] rows) = pumps[pump];
            int wider = right || pump == ArmPump.Passing ? 0 : pump == ArmPump.Forward ? 1 : -1;

            return (x + column + wider, s.TorsoTop + (s.Rig.Child ? 1 : 2), rows);
        }

        string[] drawn = behind[pump];

        return Sign(s.View, right) < 0
            ? (x - 2, s.TorsoTop + 1, drawn)
            : (x + w - 1, s.TorsoTop + 1, [.. drawn.Select(line => new string([.. line.Reverse()]))]);
    }

    private void Reaching(Layer l, Scene s, bool right, int skin, Func<float, int> cover)
    {
        ((float sx, float sy), (float hx, float hy)) = Points(s, right);
        float dist = MathF.Sqrt(((hx - sx) * (hx - sx)) + ((hy - sy) * (hy - sy)));
        float half = s.Rig.ArmLength / 2f;
        (float ex, float ey) = ((sx + hx) / 2f, (sy + hy) / 2f);

        if (dist < (half * 2f) - 0.6f && dist > 0.1f)
        {
            float h = MathF.Sqrt(MathF.Max(0f, (half * half) - (dist * dist / 4f)));
            float nx = -(hy - sy) / dist;
            float ny = (hx - sx) / dist;

            if (s.View == Facing.Side)
            {
                if (ny < 0f || (ny == 0f && nx > 0f))
                {
                    nx = -nx;
                    ny = -ny;
                }
            }
            else
            {
                if (nx * Sign(s.View, right) < 0f || (nx == 0f && ny < 0f))
                {
                    nx = -nx;
                    ny = -ny;
                }

                h = MathF.Min(h, 1.2f);
            }

            (ex, ey) = (ex + (nx * h), ey + (ny * h));
        }

        float first = MathF.Sqrt(((ex - sx) * (ex - sx)) + ((ey - sy) * (ey - sy)));
        l.Stroke(sx, sy, ex, ey, s.Rig.ArmW, (d, e) => cover(d));
        l.Stroke(ex, ey, hx, hy, s.Rig.ArmW, (d, e) => cover(first + d));

        // The hand: a rounded mitten a pixel broader than the arm, with the thumb toward the body.
        int fx = (int)MathF.Floor(hx - 0.5f);
        int fy = (int)MathF.Floor(hy - 0.5f);
        l.Rect(fx, fy, 2, 2, skin);
        l.Set(Sign(s.View, right) < 0 ? fx + 2 : fx - 1, fy, skin);
    }
}
