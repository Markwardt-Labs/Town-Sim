namespace Markwardt.TownSim;

/// <summary>Paints the legs with the eight bottoms and five kinds of footwear, and the skirts that hang over them.</summary>
internal sealed class LegPainter
{
    private readonly float[] pantLengths = [99f, 2.01f, 0f, 0f, 3.49f, 99f, 99f, 0f];
    private readonly float[] shoeLengths = [2.51f, 1.51f, 0.51f, 3.51f, 0f];

    /// <summary>Gets where a leg runs from and to on the canvas.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right leg.</param>
    /// <returns>The hip point then the foot point.</returns>
    public ((float X, float Y) Hip, (float X, float Y) Foot) Points(Scene s, bool right)
    {
        Vec3 foot = right ? s.Pose.FootR : s.Pose.FootL;
        float hipY = s.HipRow + 0.5f;
        float groundY = s.Rig.FootY + 0.5f;
        bool seated = s.Pose.Mode == BodyMode.Sitting;

        if (s.View == Facing.Side)
        {
            float hx = 5f + (s.Rig.SideW / 2f);

            return ((hx, hipY), (hx + foot.F, groundY - (seated ? 0f : foot.U)));
        }

        float sign = (s.View == Facing.Front) == right ? -1f : 1f;
        float x = 8f + (sign * (1f + (s.Rig.LegW / 2f)));
        float lift = seated ? 0f : foot.U;
        float fy = s.View == Facing.Front ? groundY - lift + (0.5f * MathF.Min(foot.F, 0f)) : groundY - lift - (0.5f * MathF.Max(foot.F, 0f));

        return ((x, hipY), (x + (sign * foot.S), fy));
    }

    /// <summary>Paints one leg with its trouser leg and shoe.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right leg.</param>
    /// <param name="far">Whether it is the far leg in profile, which is drawn darker.</param>
    /// <returns>The leg layer.</returns>
    public Layer Leg(Scene s, bool right, bool far)
    {
        Palette p = s.Palette;
        Appearance a = s.Appearance;
        bool dress = a.Top == 11;
        Layer l = new(16, 32) { Edge = dress ? p.Skin.Line : p.Bottom.Line };
        int bottomStyle = dress ? 2 : a.Bottom;
        float pantLen = dress ? 0f : pantLengths[bottomStyle];
        float shoeLen = shoeLengths[a.Shoes];
        int skin = l.Register(far ? Dim(p.Skin) : p.Skin);
        int pants = l.Register(far ? Dim(p.Bottom) : p.Bottom);
        int cuff = l.Register(Ramp.Flat(far ? Dim(p.Bottom).Light : p.Bottom.Light));
        int shoe = l.Register(far ? Dim(p.Shoe) : p.Shoe);
        int bootCuff = l.Register(Ramp.Flat(far ? Dim(p.Shoe).Light : p.Shoe.Light));
        int thickness = Math.Max(2, s.Rig.LegW + (bottomStyle == 5 ? -1 : bottomStyle == 6 ? 1 : 0));
        ((float hx, float hy), (float fx, float fy)) = Points(s, right);

        Func<float, float, int> pick = (d, e) =>
            e < shoeLen ? (a.Shoes is 0 or 3 && e >= shoeLen - 1f ? bootCuff : shoe)
            : d < pantLen ? (bottomStyle == 4 && d > 2.4f ? cuff : pants)
            : skin;

        if (s.Pose.Mode == BodyMode.Sitting)
        {
            Seated(l, s, thickness, hx, hy, fx, fy, pantLen, shoeLen, pick);
        }
        else
        {
            l.Stroke(hx, hy, fx, fy, thickness, pick);
        }

        if (s.View == Facing.Side)
        {
            int row = (int)MathF.Floor(fy);

            for (int y = row - (shoeLen > 1f ? 1 : 0); y <= row; y++)
            {
                int x = 15;

                while (x >= 0 && !l.Has(x, y))
                {
                    x--;
                }

                if (x >= 0)
                {
                    l.Set(x + 1, y, shoeLen > 0f ? shoe : skin);
                }
            }
        }

        if (shoeLen > 0f)
        {
            int row = (int)MathF.Floor(fy);

            for (int x = 0; x < 16; x++)
            {
                if (l.At(x, row) == shoe && a.Shoes is 0 or 1 or 3)
                {
                    l.Set(x, row, shoe, Tone.Dark);
                }
            }

            int top = row;

            while (top > 0 && ShoeAt(l, shoe, top - 1))
            {
                top--;
            }

            if (a.Shoes is 0 or 1 && top < row)
            {
                for (int x = 0; x < 16; x++)
                {
                    if (l.At(x, top) == shoe)
                    {
                        l.Set(x, top, shoe, Tone.Light);
                    }
                }
            }
        }

        if (pantLen > 4f)
        {
            int knee = (int)MathF.Round((hy + fy) / 2f);

            for (int x = 0; x < 16; x++)
            {
                if (l.At(x, knee) == pants && !l.Has(x - 1, knee))
                {
                    l.Set(x, knee, pants, Tone.Mid);
                }
            }
        }

        return l;
    }

    /// <summary>Paints the skirt, kilt or dress hem that hangs over the legs, if the outfit has one.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when the legs are bare of skirts.</returns>
    public Layer? Skirt(Scene s)
    {
        Appearance a = s.Appearance;

        if (a.Top == 11 || a.Bottom is not (2 or 3 or 7))
        {
            return null;
        }

        Palette p = s.Palette;
        Layer l = new(16, 32) { Edge = p.Bottom.Line };
        int mat = l.Register(p.Bottom);
        int rows = a.Bottom == 3 ? 4 : 3;
        (int x, int w) = s.TorsoSpan(s.Rig.TorsoRows - 1);
        float minFoot = MathF.Min(s.Pose.FootR.F, s.Pose.FootL.F);
        float maxFoot = MathF.Max(s.Pose.FootR.F, s.Pose.FootL.F);

        for (int k = 1; k <= rows; k++)
        {
            int flare = (k + 1) / 2;
            int left;
            int right;

            if (s.View == Facing.Side)
            {
                left = x - flare + (int)MathF.Round(minFoot * k / rows * 0.6f);
                right = x + w - 1 + flare + (int)MathF.Round(maxFoot * k / rows * 0.6f);
            }
            else
            {
                left = x - flare;
                right = x + w - 1 + flare;
            }

            l.Row(s.HipRow + k, left, right, mat);

            if (a.Bottom == 7)
            {
                for (int xx = left; xx <= right; xx++)
                {
                    l.Set(xx, s.HipRow + k, mat, (xx + k) % 3 == 0 ? Tone.Light : (xx + k) % 3 == 1 ? Tone.Dark : Tone.Mid);
                }
            }
        }

        return l;
    }

    private void Seated(Layer l, Scene s, int thickness, float hx, float hy, float fx, float fy, float pantLen, float shoeLen, Func<float, float, int> pick)
    {
        bool side = s.View == Facing.Side;
        (float kx, float ky) = side ? (fx - 0.5f, hy) : (hx + ((fx - hx) * 0.5f), hy + 1.5f);
        float thigh = MathF.Sqrt(((kx - hx) * (kx - hx)) + ((ky - hy) * (ky - hy)));
        float shin = MathF.Sqrt(((fx - kx) * (fx - kx)) + ((fy - ky) * (fy - ky)));

        l.Stroke(hx, hy, kx, ky, thickness + 1, (d, e) => pick(d, shin + e));
        l.Stroke(kx, ky, fx, fy, thickness, (d, e) => pick(thigh + d, e));
    }

    private static bool ShoeAt(Layer l, int shoe, int y)
    {
        for (int x = 0; x < 16; x++)
        {
            if (l.At(x, y) == shoe)
            {
                return true;
            }
        }

        return false;
    }

    private static Ramp Dim(Ramp r)
        => new(Rgba.Mix(r.Dark, Ramp.Outline, 0.35f), r.Dark, Rgba.Mix(r.Dark, r.Mid, 0.5f), r.Line);
}
