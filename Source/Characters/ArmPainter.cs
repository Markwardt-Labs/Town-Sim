namespace Markwardt.TownSim;

/// <summary>Paints an arm as two bones from the shoulder to wherever the pose puts the hand, with the sleeve continuing down it.</summary>
internal sealed class ArmPainter(TopPainter tops)
{
    /// <summary>Gets where the hand ends up on the canvas, which is also where a held tool is anchored.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <returns>The shoulder, and the hand clamped to the arm's reach.</returns>
    public ((float X, float Y) Shoulder, (float X, float Y) Hand) Points(Scene s, bool right)
    {
        Vec3 target = (s.View == Facing.Side ? (right ? s.Pose.ProfileR : s.Pose.ProfileL) : null) ?? (right ? s.Pose.HandR : s.Pose.HandL);
        float sy = s.TorsoTop + 1.5f;
        float sx;
        float sign = Sign(s.View, right);

        if (s.View == Facing.Side)
        {
            (int x, _) = s.TorsoSpan(1);
            sx = x + (s.Rig.SideW / 2f) + (right ? 0f : -0.5f);
        }
        else
        {
            (int x, int w) = s.TorsoSpan(1);
            float arm = s.Rig.ArmW / 2f;
            sx = sign < 0 ? Math.Max(1f + arm, x + 1f - arm) : Math.Min(15f - arm, x + w - 1f + arm);
        }

        (float dx, float dy) = Project(s.View, target, sign);
        float reach = s.Rig.ArmLength;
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
        Palette p = s.Palette;
        Ramp cloth = tops.SleeveRamp(s);
        Layer l = new(16, 32) { Edge = cloth.Line };
        float sleeve = MathF.Min(tops.SleeveLength(s.Appearance), s.Rig.ArmLength - 1.5f);
        int skin = l.Register(far ? Dim(p.Skin) : p.Skin);
        Ramp sleeveRamp = far ? Dim(cloth) : cloth;
        int sleeveMat = l.Register(sleeveRamp);
        int cuff = l.Register(new Ramp(sleeveRamp.Dark, sleeveRamp.Dark, sleeveRamp.Dark, sleeveRamp.Line));
        ((float sx, float sy), (float hx, float hy)) = Points(s, right);
        float dist = MathF.Sqrt(((hx - sx) * (hx - sx)) + ((hy - sy) * (hy - sy)));
        float half = s.Rig.ArmLength / 2f;
        (float ex, float ey) = (((sx + hx) / 2f), ((sy + hy) / 2f));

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
                float outward = Sign(s.View, right);

                if (nx * outward < 0f || (nx == 0f && ny < 0f))
                {
                    nx = -nx;
                    ny = -ny;
                }

                h = MathF.Abs(hx - sx) < 1.5f ? 0f : MathF.Min(h, 1.2f);
            }

            (ex, ey) = (ex + (nx * h), ey + (ny * h));
        }

        float first = MathF.Sqrt(((ex - sx) * (ex - sx)) + ((ey - sy) * (ey - sy)));
        float second = MathF.Sqrt(((hx - ex) * (hx - ex)) + ((hy - ey) * (hy - ey)));
        int arm = s.Rig.ArmW;

        int Cloth(float along)
            => sleeve >= 1.5f && along >= sleeve - 1f ? cuff : sleeveMat;

        l.Stroke(sx, sy, ex, ey, arm, (d, e) => d < sleeve ? Cloth(d) : skin);
        l.Stroke(ex, ey, hx, hy, arm, (d, e) => first + d < sleeve ? Cloth(first + d) : skin);

        return l;
    }

    private static Ramp Dim(Ramp r)
        => new(Rgba.Mix(r.Dark, Ramp.Outline, 0.35f), r.Dark, Rgba.Mix(r.Dark, r.Mid, 0.5f), r.Line);
}
