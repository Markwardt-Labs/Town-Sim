namespace Markwardt.TownSim;

/// <summary>Paints the legs with the eight bottoms and five kinds of footwear, each leg ending in a foot, and the skirts that hang over them.</summary>
internal sealed class LegPainter
{
    // Trousers and skirts by style: Trousers, Shorts, Skirt, Long skirt, Rolled up, Leggings, Wide trousers, Kilt, Capris, Cargo, Joggers, Bloomers, Culottes, Pleated skirt, Hem-trimmed skirt, Maxi skirt, Patched, Striped skirt.
    private readonly float[] pantLengths = [99f, 2.01f, 0f, 0f, 3.49f, 99f, 99f, 0f, 5.49f, 99f, 99f, 4.49f, 4.49f, 0f, 0f, 0f, 99f, 0f];
    private readonly int[] skirtRows = [0, 0, 3, 4, 0, 0, 0, 3, 0, 0, 0, 0, 0, 3, 3, 5, 0, 3];

    /// <summary>Gets where a leg runs from and to on the canvas.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right leg.</param>
    /// <returns>The hip point then the foot point.</returns>
    public ((float X, float Y) Hip, (float X, float Y) Foot) Points(Scene s, bool right)
    {
        Vec3 foot = Stance(s, right);
        float scale = Running(s, right) ? Scale(s.Rig) : 1f;
        float hipY = s.HipRow + 0.5f;
        float groundY = s.Rig.FootY + 0.5f;
        bool seated = s.Pose.Mode == BodyMode.Sitting;

        if (s.View == Facing.Side)
        {
            // The body is seen turned a little toward the viewer, so the far leg stands ahead of the near one, and higher while both are planted.
            float hx = right ? 7f : 9f;
            float back = !right && !seated && Planted(foot) && Planted(Stance(s, true)) ? 1f : 0f;

            return ((hx, hipY), (hx + (foot.F * scale), groundY - back - (seated ? 0f : foot.U * scale)));
        }

        float sign = (s.View == Facing.Front) == right ? -1f : 1f;
        float x = 8f + (sign * (1f + (s.Rig.LegW / 2f)));

        // Each leg goes straight down from the hip, as Stardew Valley's do, and a stepping foot is drawn by how near it comes to the viewer: one coming toward them stays down, one going away rises, and from behind, where it shows the sole, rises a row further. Otherwise the leading foot takes the weight and the trailing one comes up off the ground.
        float toward = Toward(s, foot);
        bool stepping = Stepping(s, foot);
        // In a walk the foot going away comes up only a row from the front too, so that the stride stays a stroll.
        float lift = stepping ? foot.U + (toward >= 0f ? 0f : s.View == Facing.Back || s.Pose.Stroll ? 1f : 2f) : foot.U + (!seated && foot.F <= -2.5f ? 1f : 0f);

        // Going away the foot only comes up a little, or the leg looks kicked back behind the body.
        lift = s.View == Facing.Back ? MathF.Min(lift, 2f) : lift;

        // The body never sinks toward its feet in a gait, so a foot comes up only as far as the body rises, or the leg would be drawn up into the torso.
        lift = s.Pose.Gait && !seated ? MathF.Min(lift, -s.Crouch) : lift;

        return ((x, hipY), (x + (sign * foot.S), groundY - lift));
    }

    /// <summary>Paints one leg with its trouser leg and shoe.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right leg.</param>
    /// <param name="far">Whether it is the far leg in profile, which is drawn darker.</param>
    /// <param name="feetOnly">Whether to paint only the foot, to go over a skirt that would hide it.</param>
    /// <returns>The leg layer.</returns>
    public Layer Leg(Scene s, bool right, bool far, bool feetOnly = false)
    {
        Palette p = s.Palette;
        OutfitVariant clothes = s.Clothes;
        bool dress = clothes.Top == 11;
        Layer l = new(16, 32, CharacterStrip.Margin);
        int bottomStyle = dress ? 2 : clothes.Bottom;
        float pantLen = dress ? 0f : pantLengths[bottomStyle];
        int skin = l.Register(far ? p.Skin.Dimmed() : p.Skin);
        int pants = l.Register(far ? p.Bottom.Dimmed() : p.Bottom);
        Ramp bottom = far ? p.Bottom.Dimmed() : p.Bottom;
        int cuff = l.Register(Ramp.Flat(bottom.Light) with { Line = bottom.Line });
        int thickness = Math.Max(2, s.Rig.LegW + (bottomStyle is 6 or 11 or 12 ? 1 : 0));
        // Trouser legs end at the same height from every side, however high the hips they hang from.
        int rise = s.Rig.TorsoRows - s.TorsoRows;
        ((float hx, float hy), (float fx, float fy)) = Points(s, right);
        Legwear hose = clothes.Legs;
        int sock = l.Register(far ? p.Hose.Dimmed() : p.Hose);
        int cream = l.Register(far ? p.White.Dimmed() : p.White);
        int gather = l.Register(Ramp.Flat(bottom.Dark) with { Line = bottom.Line });
        int patch = l.Register(Ramp.Flat(Rgba.Parse(far ? "8c7c5c" : "c8b48c")) with { Line = bottom.Line });
        float total = 0f;
        // The legs of a feminine body or a child are shorter, and what ends part of the way down them ends part of the way down theirs.
        float legScale = (s.Rig.FootY - s.Rig.HipY) / 8f;
        float length = pantLen is > 4f and < 90f ? pantLen * legScale : pantLen;

        int Bare(float d)
            => hose switch
            {
                Legwear.Tights => sock,
                Legwear.Socks when total - d <= 2.9f => sock,
                Legwear.Striped when total - d <= 3.9f => (int)MathF.Floor(total - d) % 2 == 0 ? sock : cream,
                Legwear.Stockings when total - d <= 4.6f * legScale => sock,
                _ => skin,
            };

        int Cover(float d)
        {
            if (length <= 0f || d >= length + rise)
            {
                return Bare(d);
            }

            return bottomStyle switch
            {
                4 when d > 2.4f + rise => cuff,
                8 when d > (4.4f * legScale) + rise => gather,
                10 when total - d is > 1.4f and < 3.2f => cuff,
                11 when d > (3.4f * legScale) + rise => gather,
                9 when d is > 2.5f and < 3.5f => cuff,
                16 when d is > 3.4f and < 4.6f => patch,
                _ => pants,
            };
        }

        // Bloomers and culottes are broader than the leg only as far as their cloth goes: the bare shin below is as thin as any other.
        bool cropped = bottomStyle is 11 or 12;
        int shinWidth = cropped ? s.Rig.LegW : thickness;
        int Cloth(float d)
            => d < length + rise ? Cover(d) : 0;

        Vec3? knee = Running(s, right) ? (right ? s.Pose.KneeR : s.Pose.KneeL) : null;
        // The leg ends in the middle of the foot's two rows, so that a leg flung out level does not show below it.
        float ankle = fy - 0.5f;
        total = MathF.Sqrt(((fx - hx) * (fx - hx)) + ((ankle - hy) * (ankle - hy)));

        if (!feetOnly && s.Pose.Mode == BodyMode.Sitting)
        {
            total += 1f;
            Seated(l, thickness, s.View == Facing.Side, (hx, hy), (fx, fy), Cover);
        }
        else if (knee is { } bend)
        {
            float scale = Scale(s.Rig);
            (float kx, float ky) = (hx + (bend.F * scale), hy - (bend.U * scale));
            float thigh = MathF.Sqrt(((kx - hx) * (kx - hx)) + ((ky - hy) * (ky - hy)));
            // A boot comes as far up the leg in profile as it does from the front, and a slanting shin carries its top with it, which drawn upright over the foot would miss it.
            float shaft = s.Clothes.Shoes switch { 0 or 9 => 2f, 3 or 7 or 8 or 13 => 3f, _ => 0f };
            int boot = l.Register(far ? p.Shoe.Dimmed() : p.Shoe);
            float shin = MathF.Sqrt(((fx - kx) * (fx - kx)) + ((ankle - ky) * (ankle - ky)));
            total = thigh + shin;

            if (feetOnly)
            {
                if (shaft > 0f)
                {
                    l.Line(hx, hy, kx, ky, thickness, d => thigh + shin - d < shaft ? boot : 0);
                    l.Line(kx, ky, fx, ankle, thickness, d => shin - d < shaft ? boot : 0);
                }
            }
            else
            {
                l.Line(hx, hy, kx, ky, shinWidth, d => thigh + shin - d < shaft ? boot : Cover(d));
                l.Line(kx, ky, fx, ankle, shinWidth, d => shin - d < shaft ? boot : Cover(thigh + d));

                if (cropped)
                {
                    l.Line(hx, hy, kx, ky, thickness, d => thigh + shin - d < shaft ? 0 : Cloth(d));
                    l.Line(kx, ky, fx, ankle, thickness, d => shin - d < shaft ? 0 : Cloth(thigh + d));
                }
            }
        }
        else if (!feetOnly && s.View != Facing.Side && bottomStyle == 6)
        {
            // A wide leg is broader than its shoe, so only a shoe's breadth of it goes on down among the foot's rows.
            l.Line(hx, hy, fx, ankle, s.Rig.LegW, Cover);
            l.Line(hx, hy, fx, ankle - 2f, thickness, Cover);
        }
        else if (!feetOnly)
        {
            l.Line(hx, hy, fx, ankle, shinWidth, Cover);

            if (cropped)
            {
                l.Line(hx, hy, fx, ankle - 2f, thickness, Cloth);
            }
        }

        Vec3 stance = Stance(s, right);

        if (knee is not null && stance.U >= 2f && stance.F <= -2f)
        {
            Kicked(l, s, far, fx, (int)MathF.Floor(fy), skin);
        }
        else
        {
            // From the front a foot stepping toward the viewer shows its toe further out.
            bool near = Stepping(s, stance) && s.View == Facing.Front && Toward(s, stance) > 0f && stance.U == 0f;
            // One going away from the front shows only its heel, square, as feet do from behind.
            bool away = Stepping(s, stance) && s.View == Facing.Front && Toward(s, stance) < 0f;
            Foot(l, s, right, far, fx, (int)MathF.Floor(fy), skin, knee is null, near, away);
        }

        return l;
    }

    // How far a foot is moved toward the viewer, seen from the front or behind.
    private static float Toward(Scene s, Vec3 foot)
        => s.View == Facing.Back ? -foot.F : foot.F;

    private static bool Stepping(Scene s, Vec3 foot)
        => s.Pose.Steps && s.View != Facing.Side && s.Pose.Mode != BodyMode.Sitting && MathF.Abs(foot.F) >= 2.5f;

    private static bool Planted(Vec3 foot)
        => foot.F == 0f && foot.U == 0f;

    private static Vec3 Stance(Scene s, bool right)
        => (s.View == Facing.Side ? (right ? s.Pose.ProfileFootR : s.Pose.ProfileFootL) : null) ?? (right ? s.Pose.FootR : s.Pose.FootL);

    private static bool Running(Scene s, bool right)
        => s.View == Facing.Side && (right ? s.Pose.KneeR : s.Pose.KneeL) is not null;

    // A walk or run in profile, which a child takes in shorter strides.
    private static bool Striding(Scene s, bool right)
        => Running(s, right) || (s.View == Facing.Side && s.Pose.Steps && s.Pose.Mode != BodyMode.Sitting);

    // Legs are shorter on a child, and their stride with them.
    private static float Scale(Rig rig)
        => rig.Child ? 0.75f : 1f;

    // A foot kicked up behind hangs toes down, its sole turned back.
    private void Kicked(Layer l, Scene s, bool far, float fx, int row, int skin)
    {
        int shoes = s.Clothes.Shoes;
        Ramp ramp = far ? s.Palette.Shoe.Dimmed() : s.Palette.Shoe;
        int shoe = l.Register(ramp);
        int bare = shoes is 4 or 14 ? skin : shoe;
        int left = (int)MathF.Floor(fx - 0.5f);

        l.Row(row - 1, left, left + 1, bare, Tone.Light);
        l.Row(row, left, left + 1, bare, Tone.Mid);
        l.Set(left + 1, row + 1, bare, Tone.Dark);
    }

    // A foot two rows high: from the front a pixel broader than its leg toward the outside, in profile toward the toes, and from behind, as Stardew Valley's are, the square end of the leg with no toe showing.
    private void Foot(Layer l, Scene s, bool right, bool far, float fx, int row, int skin, bool upright, bool near = false, bool away = false)
    {
        int shoes = s.Clothes.Shoes;
        Ramp ramp = far ? s.Palette.Shoe.Dimmed() : s.Palette.Shoe;
        int shoe = l.Register(ramp);
        int bare = shoes is 4 or 14 ? skin : shoe;
        int width = s.Rig.LegW;
        int left = (int)MathF.Floor(fx - (width / 2f) + 0.5f);
        bool side = s.View == Facing.Side;
        bool square = s.View == Facing.Back || away;
        bool outwardLeft = !side && (s.View == Facing.Front) == right;
        bool dainty = s.Rig.Slim;
        int toeFrom = square || dainty ? left : outwardLeft ? left - 1 - (near ? 1 : 0) : left;
        int toeTo = square || dainty ? left + width - (side ? 0 : 1) : side ? left + width + 1 : outwardLeft ? left + width - 1 : left + width + (near ? 1 : 0);

        // In profile a foot that is standing on its sole shows its heel behind the leg.
        int sole = side && upright && !dainty ? toeFrom - 1 : toeFrom;
        bool open = shoes is 2 or 10;
        l.Row(row, sole, toeTo, bare, Tone.Mid);
        l.Row(row - 1, left, side ? left + width : left + width - 1, open ? skin : bare, Tone.Light);

        if (open)
        {
            l.Set(left, row - 1, shoe, Tone.Mid);
        }
        else if (shoes is 0 or 9 && upright)
        {
            l.Row(row - 2, left, left + width - 1, shoe, Tone.Mid);
        }
        else if (shoes is 3 or 7 or 8 or 13 && upright)
        {
            l.Row(row - 3, left, left + width - 1, shoe, Tone.Mid);
            l.Row(row - 2, left, left + width - 1, shoe, Tone.Mid);
        }
        else if (shoes is 4 or 14)
        {
            l.Row(row - 1, left, side ? left + width : left + width - 1, skin, Tone.Mid);
        }

        Dressing(l, s, far, shoes, sole, toeTo, left, width, row, upright);
    }

    // What sets a kind of footwear apart from the plain one it is built on: another colour for the sole, a cuff, a strap, laces or a trim.
    private void Dressing(Layer l, Scene s, bool far, int shoes, int sole, int toeTo, int left, int width, int row, bool upright)
    {
        if (shoes < 5)
        {
            return;
        }

        Palette p = s.Palette;
        int Flat(Ramp ramp, Tone tone = Tone.Mid)
            => l.Register(Ramp.Flat(far ? ramp.Dimmed().Get(tone) : ramp.Get(tone)) with { Line = (far ? p.Shoe.Dimmed() : p.Shoe).Line });

        int right = left + width - 1;
        int outer = s.View == Facing.Side ? right : left;

        switch (shoes)
        {
            case 5:
                l.Row(row - 1, left, right + (s.View == Facing.Side ? 1 : 0), Flat(p.White, Tone.Light), Tone.Mid);
                break;
            case 6:
                l.Row(row, sole + 1, toeTo, Flat(p.Hemp), Tone.Mid);
                break;
            case 7 when upright:
                l.Row(row - 4, left, right, Flat(p.White, Tone.Dark), Tone.Mid);
                break;
            case 8 when upright:
                l.Row(row - 4, left, right, Flat(p.Belt), Tone.Mid);
                l.Set(outer, row - 4, Flat(p.Gold, Tone.Light), Tone.Mid);
                break;
            case 9 when upright:
                l.Set(outer, row - 2, Flat(p.White, Tone.Light), Tone.Mid);
                l.Set(outer, row - 1, Flat(p.White), Tone.Mid);
                break;
            case 10 when upright:
                l.Row(row - 2, left, right, Flat(p.Shoe, Tone.Dark), Tone.Mid);
                l.Row(row - 4, left, right, Flat(p.Shoe, Tone.Dark), Tone.Mid);
                break;
            case 11:
                l.Row(row, sole + 1, toeTo, Flat(p.White, Tone.Light), Tone.Mid);
                l.Set(outer, row - 1, Flat(p.White), Tone.Mid);
                break;
            case 12:
                l.Row(row, sole, toeTo, Flat(p.Shoe, Tone.Dark), Tone.Mid);
                l.Set(outer, row - 1, Flat(p.Gold, Tone.Light), Tone.Mid);
                break;
            case 13 when upright:
                l.Row(row - 4, left, right, Flat(p.Trim), Tone.Mid);
                break;
            case 14 when upright:
                l.Row(row - 2, left, right, Flat(p.Gold, Tone.Light), Tone.Mid);
                break;
        }
    }

    /// <summary>Paints the skirt, kilt or dress hem that hangs over the legs, if the outfit has one.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when the legs are bare of skirts.</returns>
    public Layer? Skirt(Scene s)
    {
        OutfitVariant a = s.Clothes;

        if (a.Top == 11 || skirtRows[a.Bottom] == 0)
        {
            return null;
        }

        Palette p = s.Palette;
        Layer l = new(16, 32, CharacterStrip.Margin);
        int mat = l.Register(p.Bottom);
        int trim = l.Register(p.Trim);
        int rise = s.Rig.TorsoRows - s.TorsoRows;
        int length = skirtRows[a.Bottom];
        int rows = length + rise;
        // A crouch lowers the hips but not the hem, or the cloth would swallow feet that are only a row or two below it.
        rows = s.Pose.Mode == BodyMode.Sitting ? rows : Math.Min(rows, s.Rig.HipY + length - s.HipRow);
        (int x, int w) = s.TorsoSpan(s.TorsoRows - 1);
        // A running stride is longer than any cloth would follow.
        float reach = Striding(s, true) ? 2.5f : float.MaxValue;
        float minFoot = Math.Clamp(MathF.Min(Stance(s, true).F, Stance(s, false).F), -reach, reach);
        float maxFoot = Math.Clamp(MathF.Max(Stance(s, true).F, Stance(s, false).F), -reach, reach);

        for (int k = 1; k <= rows; k++)
        {
            int flare = Math.Min(a.Bottom == 15 ? 2 : 9, (Math.Max(1, k - rise) + 1) / 2);
            int left;
            int right;

            if (s.View == Facing.Side)
            {
                left = Math.Max(x, x - flare + (int)MathF.Round(minFoot * k / rows * 0.6f));
                right = x + w - 1 + flare + (int)MathF.Round(maxFoot * k / rows * 0.6f);
            }
            else
            {
                left = x - flare;
                right = x + w - 1 + flare;
            }

            l.Row(s.HipRow + k, left, right, mat);

            for (int xx = left; xx <= right; xx++)
            {
                switch (a.Bottom)
                {
                    case 7:
                        l.Set(xx, s.HipRow + k, mat, (xx + k) % 3 == 0 ? Tone.Light : (xx + k) % 3 == 1 ? Tone.Dark : Tone.Mid);
                        break;
                    case 13:
                        l.Set(xx, s.HipRow + k, mat, xx % 2 == 0 ? Tone.Light : Tone.Dark);
                        break;
                    case 14 when k == rows:
                        l.Set(xx, s.HipRow + k, trim, Tone.Mid);
                        break;
                    case 17:
                        l.Set(xx, s.HipRow + k, xx % 2 == 0 || k == rows ? trim : mat, Tone.Mid);
                        break;
                }
            }
        }

        return l;
    }

    private void Seated(Layer l, int thickness, bool side, (float X, float Y) hip, (float X, float Y) foot, Func<float, int> cover)
    {
        (float kx, float ky) = side ? (foot.X - 0.5f, hip.Y) : (hip.X + ((foot.X - hip.X) * 0.5f), hip.Y + 2f);
        float thigh = MathF.Sqrt(((kx - hip.X) * (kx - hip.X)) + ((ky - hip.Y) * (ky - hip.Y)));

        l.Stroke(hip.X, hip.Y, kx, ky, thickness + 1, (d, e) => cover(d));
        l.Stroke(kx, ky, foot.X, foot.Y, thickness, (d, e) => cover(thigh + d));
    }
}
