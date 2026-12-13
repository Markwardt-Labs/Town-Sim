namespace Markwardt.TownSim;

/// <summary>Paints an arm with its hand. An arm that hangs, at rest or swinging in a stride, has a fixed shape that bows out from the shoulder past the torso and ends in a mitten of a hand beside the hip; an arm doing something else is two bones from the shoulder to wherever the pose puts the hand.</summary>
internal sealed class ArmPainter(TopPainter tops)
{
    // From the row under the neck down: digits are how far along the arm a pixel is, which the sleeve goes by, and 'h' is the fist.
    private readonly Dictionary<ArmPump, (int Column, string[] Rows)> pumps = new()
    {
        [ArmPump.Back] = (-5, [".....00", "....11.", "..222..", "hh3....", "hh....."]),
        [ArmPump.Passing] = (0, ["00..", "11..", ".22.", ".33.", "..hh", "..hh"]),
        [ArmPump.Forward] = (0, ["00....", "11..hh", "22.4hh", ".33..."]),
    };

    // From behind, the torso hides all but what stands clear of it, and columns count from two outside its edge inward.
    // The fist thrown forward is out of sight past the body, and the one driven back hangs by the hip.
    private readonly Dictionary<ArmPump, string[]> behind = new()
    {
        [ArmPump.Back] = [".0", "11", "22", "33", "hh", "hh"],
        [ArmPump.Passing] = [".0", "11", "22", "33", "hh"],
        [ArmPump.Forward] = [".0", "11", "22", "3."],
    };

    /// <summary>Gets where the hand ends up on the canvas, which is also where a held tool is anchored.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <returns>The shoulder, and the hand clamped to the arm's reach.</returns>
    public ((float X, float Y) Shoulder, (float X, float Y) Hand) Points(Scene s, bool right)
    {
        Vec3 target = Target(s, right);
        float sy = s.TorsoTop + 1.5f;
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

        if (Pump(s, right) is { } pump)
        {
            (int left, string[] rows) = Shape(s, right, pump);
            int fist = Array.FindIndex(rows, line => line.Contains('h'));
            int row = fist < 0 ? rows.Length - 1 : fist;
            int column = fist < 0 ? rows[row].Length - rows[row].TrimStart('.').Length : rows[row].IndexOf('h');

            return ((sx, sy), (left + column + 1f, s.TorsoTop + 2f + row));
        }

        if (Hangs(target))
        {
            int hand = s.Rig.TorsoRows - 2;
            int swing = Swing(target);

            if (s.View == Facing.Side)
            {
                int offset = swing > 0 ? 4 : swing < 0 ? -3 : 1;

                return ((sx, sy), (Column(s) + offset, s.TorsoTop + hand + (swing == 0 ? 2 : 0)));
            }

            float inward = swing > 0 ? -sign : 0f;

            return ((sx, sy), (sx + inward, s.TorsoTop + hand + (swing < 0 ? 0 : 1)));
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

        int Cover(float along)
            => along >= length ? skin : along >= length - 1f ? cuff : sleeve;

        if (Pump(s, right) is { } pump)
        {
            (int left, string[] rows) = Shape(s, right, pump);
            l.Stamp(rows, left, s.TorsoTop + 1, letter => letter == 'h' ? (skin, Tone.Mid) : (Cover(letter - '0'), Tone.Mid));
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

    private static int Swing(Vec3 target)
        => target.F >= 2f ? 1 : target.F <= -2f ? -1 : 0;

    private static int Column(Scene s)
    {
        (int x, int w) = s.TorsoSpan(1);

        return x + (w / 2) - 1;
    }

    // Rows count down from the neck; the hand starts two rows above the pelvis, so that it shows beside the hips.
    private void Hanging(Layer l, Scene s, bool right, int skin, Func<float, int> cover)
    {
        int top = s.TorsoTop;
        int hand = s.Rig.TorsoRows - 2;
        int swing = Swing(Target(s, right));
        bool side = s.View == Facing.Side;
        float sign = Sign(s.View, right);
        (int x, int w) = s.TorsoSpan(1);

        // Columns count from two outside the torso's edge and run inward.
        void Put(int row, int column, int material, Tone tone = Tone.Mid)
        {
            // A lithe arm does without the outermost of the columns.
            if (side || column > 0 || !s.Rig.Lithe)
            {
                l.Set(side ? column : sign < 0 ? Math.Max(1, x - 2 + column) : Math.Min(14, x + w + 1 - column), top + row, material, tone);
            }
        }

        if (side)
        {
            int c = Column(s);
            // At rest the arm hangs a row lower than from the front, so that the hand shows below the hem.
            int last = swing == 0 ? hand : hand - 2;

            for (int row = 1; row <= last; row++)
            {
                int offset = swing > 0 ? (row - 1) / 2 : swing < 0 ? -(row / 2) : 0;
                Put(row, c + offset, cover(row - 1));
                Put(row, c + offset + 1, cover(row - 1));
            }

            int wrist = swing > 0 ? c + 3 : swing < 0 ? c - 4 : c;
            int first = last + 1;
            Put(first, wrist, skin);
            Put(first, wrist + 1, skin);
            Put(first, wrist + 2, skin);
            Put(first + 1, wrist, skin);
            Put(first + 1, wrist + 1, skin);

            return;
        }

        int sleeveRows = swing > 0 ? hand - 2 : swing < 0 ? hand - 2 : hand - 1;

        for (int row = 1; row <= sleeveRows; row++)
        {
            if (row > 2)
            {
                Put(row, 0, cover(row - 1));
            }

            Put(row, 1, cover(row - 1));
        }

        if (swing > 0)
        {
            Put(hand - 1, 1, cover(hand - 2));
            Put(hand - 1, 2, cover(hand - 2));
            Put(hand, 1, skin);
            Put(hand, 2, skin);
            Put(hand, 3, skin);
            Put(hand + 1, 2, skin);
            Put(hand + 1, 3, skin);
        }
        else if (swing < 0)
        {
            Put(hand - 1, 0, skin);
            Put(hand - 1, 1, skin);
            Put(hand, 1, skin);
        }
        else
        {
            Put(hand, 0, skin);
            Put(hand, 1, skin);
            Put(hand, 2, skin, Tone.Dark);
            Put(hand + 1, 0, skin, Tone.Dark);
            Put(hand + 1, 1, skin);
        }
    }

    // A pumping arm is drawn out by hand like a hanging one, as two bones this short bunch up into a bar across the chest
    // or poke out from behind the back in scraps. In profile the far arm swings a pixel wider, so that its fist shows past
    // the body.
    private (int Left, string[] Rows) Shape(Scene s, bool right, ArmPump pump)
    {
        if (s.View == Facing.Side)
        {
            (int origin, string[] rows) = pumps[pump];
            int wider = right || pump == ArmPump.Passing ? 0 : pump == ArmPump.Forward ? 1 : -1;

            return (Column(s) + origin + wider, rows);
        }

        (int x, int w) = s.TorsoSpan(1);
        string[] hung = s.Rig.Lithe ? [.. behind[pump].Select(line => "." + line[1..])] : behind[pump];

        return Sign(s.View, right) < 0 ? (x - 2, hung) : (x + w, [.. hung.Select(line => new string([.. line.Reverse()]))]);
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
