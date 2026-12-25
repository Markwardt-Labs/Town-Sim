namespace Markwardt.TownSim;

/// <summary>Paints the legs with their bottoms, hosiery and footwear, each leg ending in a foot, and the skirts that hang over them. What a leg wears is placed by its distance from the hip or from the ankle along the leg, so a hem, a cuff and the top of a boot are at the same height from every side and stay in place on a bent leg.</summary>
internal sealed class LegPainter
{
    // By cut: Trousers, Shorts, Skirt, Long skirt, Rolled up, Leggings, Wide trousers, Kilt, Capris, Cargo, Joggers, Bloomers, Culottes, Pleated skirt, Banded skirt, Maxi skirt, Patched, Striped skirt, Pencil skirt, Tiered skirt, Wrap skirt, Flared trousers, Breeches, Striped trousers, Harem trousers. How many rows below the hips the cloth of a leg reaches on a long leg and on a short one: 99 for down to the foot, 0 for a skirt, which leaves the legs bare.
    private readonly int[] longReach = [99, 2, 0, 0, 4, 99, 99, 0, 5, 99, 99, 4, 4, 0, 0, 0, 99, 0, 0, 0, 0, 99, 4, 99, 99];
    private readonly int[] shortReach = [99, 2, 0, 0, 3, 99, 99, 0, 3, 99, 99, 3, 3, 0, 0, 0, 99, 0, 0, 0, 0, 99, 3, 99, 99];
    private readonly int[] skirtRows = [0, 0, 3, 4, 0, 0, 0, 3, 0, 0, 0, 0, 0, 3, 3, 5, 0, 3, 4, 4, 4, 0, 0, 0, 0];

    // By footwear: Boots, Shoes, Sandals, Tall boots, Barefoot, Slippers, Clogs, Cuffed boots, Riding boots, Lace-ups, Gladiators, Sneakers, Mary janes, Wellingtons, Anklets, Greaves, Work boots, Fur boots, Heels, Wraps, Wooden sandals. How many rows of the leg above the foot the footwear closes round.
    private readonly int[] shafts = [1, 0, 0, 2, 0, 0, 0, 2, 2, 1, 0, 0, 0, 2, 0, 2, 1, 1, 0, 2, 0];
    private readonly TopPainter tops = new();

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

            return ((hx, hipY), (hx + (foot.F * scale) + Inset(s, right), groundY - back - (seated ? 0f : foot.U * scale)));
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

    /// <summary>Paints one leg with what it wears and its foot.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right leg.</param>
    /// <param name="far">Whether it is the far leg in profile, which is drawn darker.</param>
    /// <param name="feetOnly">Whether to paint only what goes over a skirt or the hem of a top that would hide it: the foot, and below a skirt the leg too.</param>
    /// <returns>The leg layer.</returns>
    public Layer Leg(Scene s, bool right, bool far, bool feetOnly = false)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        bool side = s.View == Facing.Side;
        int cut = s.Clothes.Top == 11 ? 2 : s.Clothes.Bottom;
        bool tall = Tall(s);
        int width = s.Rig.LegW;
        ((float hx, float hy), (float fx, float fy)) = Points(s, right);
        // The leg ends in the middle of the foot's two rows, so that a leg flung out level does not show below it.
        float ankle = fy - 0.5f;
        int row = (int)MathF.Floor(fy);
        int outward = side ? 1 : (s.View == Facing.Front) == right ? -1 : 1;
        // The profile facing left shows the wearer's left leg nearest, painted as the right one and turned around.
        Dressing wear = new(s, l, far, side ? right != s.Turned : right, cut, tall ? longReach[cut] : shortReach[cut], shafts[s.Clothes.Shoes]);
        Vec3? knee = Running(s, right) ? (right ? s.Pose.KneeR : s.Pose.KneeL) : null;
        // The second painting takes in the foot and the shaft of a boot, which go over any hem, and the leg below the hem of a skirt or a dress, so that the hem's line does not lie across it.
        int above = feetOnly ? HemRow(s, right) ?? int.MaxValue : int.MinValue;
        Func<float, int, int, (int Material, Tone Tone)> pick = feetOnly ? (d, u, y) => y > above || wear.Booted(d) ? wear.Pixel(d, u) : default : (d, u, y) => wear.Pixel(d, u);

        if (feetOnly)
        {
            // No line is drawn where what is painted again goes on from what is already there.
            l.Seam = Math.Min(above, row - 2 - wear.Shaft);
        }

        if (s.Pose.Mode == BodyMode.Sitting)
        {
            (float kx, float ky) = side ? (fx - 0.5f, hy) : (hx + ((fx - hx) * 0.5f), hy + 2f);
            float thigh = Distance(hx, hy, kx, ky);
            int thickness = width + (wear.Broad ? 1 : 0);

            wear.Total = thigh + Distance(kx, ky, fx, ankle);
            wear.Lap = thigh + 1f + (side && Length(s, right) is > 0 and int length ? Rows(s, length) : 0);
            // Seen from the front or from behind the two legs are each other's mirror image, so the one on the right of the picture is painted with the rounding turned around as well.
            bool mirrored = !side && outward > 0;

            Thick(l, (hx, hy), (kx, ky), thickness + 1, width, 0f, outward, mirrored, pick);
            Thick(l, (kx, ky), (fx, fy), thickness, width, thigh, outward, mirrored, pick);
        }
        else if (knee is { } bend)
        {
            float scale = Scale(s.Rig);
            (float kx, float ky) = (hx + (bend.F * scale) + Inset(s, right), hy - (bend.U * scale));
            float thigh = Distance(hx, hy, kx, ky);
            // Where the shin goes on down from the knee it paints the knee's row itself.
            bool joined = ankle > ky && MathF.Abs(ankle - ky) >= MathF.Abs(fx - kx) && MathF.Abs(ky - hy) >= MathF.Abs(kx - hx);

            wear.Total = thigh + Distance(kx, ky, fx, ankle);
            Limb(l, (hx, hy), (kx, ky), width, 0f, outward, joined, pick);
            Limb(l, (kx, ky), (fx, ankle), width, thigh, outward, false, pick);
        }
        else
        {
            wear.Total = Distance(hx, hy, fx, ankle);
            Limb(l, (hx, hy), (fx, ankle), width, 0f, outward, false, pick);
        }

        Vec3 stance = Stance(s, right);

        if (knee is not null && stance.U >= 2f && stance.F <= -2f)
        {
            wear.Kicked(fx, row);
        }
        else
        {
            // From the front a foot stepping toward the viewer shows its toe further out.
            bool near = Stepping(s, stance) && s.View == Facing.Front && Toward(s, stance) > 0f && stance.U == 0f;
            // One going away from the front shows only its heel, square, as feet do from behind.
            bool away = Stepping(s, stance) && s.View == Facing.Front && Toward(s, stance) < 0f;
            wear.Foot(right, fx, row, knee is null, near, away);
        }

        return l;
    }

    /// <summary>Paints the skirt or kilt that hangs over the legs, if the outfit has one.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when the legs are bare of skirts.</returns>
    public Layer? Skirt(Scene s)
    {
        bool dress = s.Clothes.Top == 11;
        bool side = s.View == Facing.Side;

        // The skirt of a dress is the top's own, except seated in profile, where it lies over the lap as a plain skirt does.
        int cut = dress ? 2 : s.Clothes.Bottom;

        if (dress ? !side || s.Pose.Mode != BodyMode.Sitting : skirtRows[cut] == 0)
        {
            return null;
        }

        Palette p = s.Palette;
        Layer l = new(16, 32, CharacterStrip.Margin);
        Ramp cloth = dress ? p.Top : p.Bottom;
        int mat = l.Register(cloth);
        int trim = l.Register(p.Trim with { Line = cloth.Line });
        int rise = s.Rig.TorsoRows - s.TorsoRows;
        int nearRows = Rows(s, Length(s, true));
        int farRows = Rows(s, Length(s, false));
        (int x, int w) = s.TorsoSpan(s.TorsoRows - 1);
        Layer nearLeg = Leg(s, true, false);
        Layer farLeg = Leg(s, false, side);

        for (int k = 1; k <= Math.Max(nearRows, farRows); k++)
        {
            int y = s.HipRow + k;
            int flare = Flare(cut, Math.Max(1, k - rise));
            // In profile the back of a skirt stays in line with the back, apart from a hem that hangs clear of the hips.
            int behind = side ? (y > 24 && flare > 0 && k >= Math.Max(nearRows, farRows) - 1 ? 1 : 0) : flare;
            int left = x - behind;
            int right = x + w - 1 + (side ? Math.Min(1, flare) : flare);

            foreach ((Layer leg, int rows) in new[] { (nearLeg, nearRows), (farLeg, farRows) })
            {
                if (k <= rows && Extent(leg, y) is { } legs)
                {
                    left = Math.Min(left, legs.Left);
                    right = Math.Max(right, legs.Right);
                }
            }

            left = side ? Math.Max(left, x - (y > 24 ? 1 : 0)) : left;

            for (int xx = left; xx <= right; xx++)
            {
                // A wrap skirt hangs lower on the wearer's left, and in profile what hangs lower on the far side shows below the near side's hem.
                int rows = side ? (k <= nearRows ? nearRows : farRows) : (s.View == Facing.Front) == (xx < 8) ? nearRows : farRows;

                if (k > rows)
                {
                    continue;
                }

                (bool trimmed, Tone tone) = Weave(s, cut, Math.Max(1, k - rise), k == rows, xx, left, right);

                if (tone != Tone.Auto)
                {
                    l.Set(xx, y, trimmed ? trim : mat, side && k > nearRows ? Tone.Dark : tone);
                }
            }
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

    // Legs are shorter on a child, and their stride with them.
    private static float Scale(Rig rig)
        => rig.Child ? 0.75f : 1f;

    // A gait's legs are written a pixel in from each hip so that both strides are the same length. A child's shorter stride must leave that pixel whole, or the stride led by the far leg is a pixel longer than the other.
    private float Inset(Scene s, bool right)
        => s.Pose.Evened && Running(s, right) ? (right ? 1f : -1f) * (1f - Scale(s.Rig)) : 0f;

    private float Distance(float x0, float y0, float x1, float y1)
        => MathF.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));

    private static bool Tall(Scene s)
        => s.Rig.FootY - s.Rig.HipY >= 8;

    // How many rows a skirt or a dress hangs below the hips over one leg: a pencil skirt is shorter on a short leg, and a wrap skirt on the wearer's right.
    private int Length(Scene s, bool right)
    {
        int cut = s.Clothes.Bottom;
        bool shortSide = s.View == Facing.Side ? right && !s.Turned : right;

        if (s.Clothes.Top == 11)
        {
            return tops.HemRows(s.Appearance);
        }

        return cut switch
        {
            18 when !Tall(s) => skirtRows[cut] - 1,
            20 when shortSide => skirtRows[cut] - 2,
            _ => skirtRows[cut],
        };
    }

    private int Rows(Scene s, int length)
    {
        int rows = length + s.Rig.TorsoRows - s.TorsoRows;

        if (s.Pose.Mode == BodyMode.Sitting)
        {
            // Seated in profile the cloth lies over the lap and hangs from the knees, so its hem is two rows higher than where it hangs from the hips.
            return s.View == Facing.Side ? Math.Max(1, length - 2) : rows;
        }

        // A crouch lowers the hips but not the hem, or the cloth would swallow feet that are only a row or two below it.
        return Math.Min(rows, s.Rig.HipY + length - s.HipRow);
    }

    // The last row a skirt or a dress covers over one leg, or null when neither is worn.
    private int? HemRow(Scene s, bool right)
        => Length(s, right) is > 0 and int length ? s.HipRow + Rows(s, length) : null;

    private (int Left, int Right)? Extent(Layer leg, int y)
    {
        int left = int.MaxValue;
        int right = int.MinValue;

        for (int x = -CharacterStrip.Margin; x < leg.Width + CharacterStrip.Margin; x++)
        {
            if (leg.Has(x, y))
            {
                left = Math.Min(left, x);
                right = Math.Max(right, x);
            }
        }

        return right < left ? null : (left, right);
    }

    // How many columns past the hips a row of a skirt stands out on each side.
    private int Flare(int cut, int k)
        => cut switch
        {
            3 => k / 2,
            7 => Math.Min(1, k - 1),
            15 => Math.Min(2, k / 2),
            18 => 0,
            19 => (k + 1) / 2,
            20 => Math.Min(1, k - 1),
            _ => Math.Min(2, k - 1),
        };

    // The tone of one pixel of a skirt, and whether it is in the trim's colour instead of the cloth's: lit on the left, shaded on the right, with the folds, pleats, checks, bands and tiers that tell the kinds apart. Auto leaves the pixel out.
    private (bool Trimmed, Tone Tone) Weave(Scene s, int cut, int k, bool hem, int x, int left, int right)
    {
        Tone draped = k == 1 ? Tone.Mid : x == left ? Tone.Light : x == right ? Tone.Dark : Tone.Mid;
        bool fold = k > 1 && x % 3 == 0 && x != left;

        return cut switch
        {
            7 => (false, x % 3 == 1 ? Tone.Dark : k == 2 ? Tone.Light : Tone.Mid),
            13 => (false, k == 1 ? Tone.Mid : x % 2 == 0 ? Tone.Light : Tone.Dark),
            14 when hem => (true, Tone.Mid),
            17 => (hem || x % 2 == 0, Tone.Mid),
            18 when hem && s.View == Facing.Back && x is 7 or 8 => (false, Tone.Auto),
            18 => (false, draped),
            19 => (false, k % 2 == 0 ? Tone.Light : k > 1 && x % 3 != 0 ? Tone.Dark : Tone.Mid),
            20 when s.View != Facing.Side && x == (s.View == Facing.Front ? 6 + k : 9 - k) => (false, Tone.Dark),
            _ => (false, fold && (hem || cut is 3 or 15) ? Tone.Dark : draped),
        };
    }

    // Paints a straight part of a leg a row at a time, or a column at a time where it lies level, asking for each pixel across it what is there: 0 is the inner column, or the back one in profile, and the columns past the leg's own width are for what stands out from it.
    private void Limb(Layer l, (float X, float Y) from, (float X, float Y) to, int width, float start, int outward, bool joined, Func<float, int, int, (int Material, Tone Tone)> pick)
    {
        float length = Distance(from.X, from.Y, to.X, to.Y);
        bool steep = MathF.Abs(to.Y - from.Y) >= MathF.Abs(to.X - from.X);
        (float a, float b) = steep ? (from.Y, to.Y) : (from.X, to.X);
        int first = (int)MathF.Floor(MathF.Min(a, b));
        int last = (int)MathF.Floor(MathF.Max(a, b)) - (joined ? 1 : 0);
        // A leg that lies level has its front uppermost when it points forward and lowermost when it trails.
        int turn = steep ? outward : to.X > from.X ? -1 : 1;

        for (int i = first; i <= last; i++)
        {
            float t = b == a ? 0f : Math.Clamp((i + 0.5f - a) / (b - a), 0f, 1f);
            float along = steep ? from.X + ((to.X - from.X) * t) : from.Y + ((to.Y - from.Y) * t);
            int low = (int)MathF.Floor(along - (width / 2f) + 0.5f);

            for (int u = -1; u <= width + 1; u++)
            {
                int across = turn > 0 ? low + u : low + width - 1 - u;
                (int x, int y) = steep ? (across, i) : (i, across);
                (int mat, Tone tone) = pick(start + (length * t), u, y);

                if (mat != 0)
                {
                    l.Set(x, y, mat, tone);
                }
            }
        }
    }

    // Paints a part of a seated leg as a thick stroke, which may be broader than the leg itself. A stroke whose edge lies exactly between two columns takes the one toward higher numbers, which is toward the middle of the body for the leg on the left of the picture: mirrored, the other leg takes the one toward lower numbers, or its knee, which lies on such an edge, would stand a pixel further out than the other's.
    private void Thick(Layer l, (float X, float Y) from, (float X, float Y) to, int thickness, int width, float start, int outward, bool mirrored, Func<float, int, int, (int Material, Tone Tone)> pick)
    {
        float length = Distance(from.X, from.Y, to.X, to.Y);
        int steps = Math.Max(1, (int)MathF.Ceiling(length * 3f));
        bool steep = MathF.Abs(to.Y - from.Y) >= MathF.Abs(to.X - from.X);
        int turn = steep ? outward : to.X > from.X ? -1 : 1;

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float x = from.X + ((to.X - from.X) * t);
            float y = from.Y + ((to.Y - from.Y) * t);
            int low = mirrored && steep ? (int)MathF.Ceiling(x + (thickness / 2f) - 0.5f) - thickness : (int)MathF.Floor((steep ? x : y) - (thickness / 2f) + 0.5f);

            for (int j = 0; j < thickness; j++)
            {
                (int px, int py) = steep ? (low + j, (int)MathF.Floor(y)) : ((int)MathF.Floor(x), low + j);
                (int mat, Tone tone) = pick(start + (length * t), (turn > 0 ? j : thickness - 1 - j) * width / thickness, py);

                if (mat != 0)
                {
                    l.Set(px, py, mat, tone);
                }
            }
        }
    }

    /// <summary>What one leg wears, which tells for any place on the leg what is seen there, and paints the foot.</summary>
    private sealed class Dressing
    {
        private readonly Scene s;
        private readonly Layer l;
        private readonly bool far;
        private readonly bool side;
        private readonly bool wearerRight;
        private readonly int cut;
        private readonly int reach;
        private readonly int shaft;
        private readonly int shoes;
        private readonly Legwear hose;
        private readonly int width;
        private readonly bool tall;
        private readonly int rise;
        private readonly bool open;
        private readonly bool shown;
        private readonly int skin;
        private readonly int pants;
        private readonly int boot;
        private readonly int sock;
        private readonly int cream;
        private readonly int gold;
        private readonly int steel;
        private readonly int wood;
        private readonly int fur;
        private readonly int cuff;
        private readonly int sheer;
        private readonly int patch;
        private readonly int stripe;
        private readonly int strap;
        private readonly bool pale;

        /// <summary>Works out what a leg wears.</summary>
        /// <param name="s">The scene.</param>
        /// <param name="l">The layer the leg is painted on.</param>
        /// <param name="far">Whether it is the far leg in profile, which is drawn darker.</param>
        /// <param name="wearerRight">Whether it is the wearer's own right leg.</param>
        /// <param name="cut">The cut of the bottoms.</param>
        /// <param name="reach">How many rows below the hips their cloth reaches.</param>
        /// <param name="shaft">How many rows above the foot the footwear closes round.</param>
        public Dressing(Scene s, Layer l, bool far, bool wearerRight, int cut, int reach, int shaft)
        {
            Palette p = s.Palette;
            // A dress is its own skirt, so what lies in a sitter's lap is the dress.
            Ramp cloth = Shaded(s.Clothes.Top == 11 ? p.Top : p.Bottom, far);
            Ramp leather = Shaded(p.Shoe, far);

            this.s = s;
            this.l = l;
            this.far = far;
            this.wearerRight = wearerRight;
            this.cut = cut;
            this.reach = reach;
            this.shaft = shaft;
            side = s.View == Facing.Side;
            shoes = s.Clothes.Shoes;
            hose = s.Clothes.Legs;
            width = s.Rig.LegW;
            tall = Tall(s);
            rise = s.Pose.Mode == BodyMode.Sitting ? 0 : s.Rig.TorsoRows - s.TorsoRows;
            open = shoes is 2 or 4 or 10 or 14 or 20;
            shown = !(side && far);
            pale = p.Shoe.Mid.Luma > 170f;
            skin = l.Register(Shaded(p.Skin, far));
            pants = l.Register(cloth);
            boot = l.Register(leather);
            sock = l.Register(Shaded(p.Hose, far));
            cream = l.Register(Shaded(p.White, far));
            gold = l.Register(Shaded(p.Gold, far) with { Line = leather.Line });
            steel = l.Register(Shaded(p.Silver, far) with { Line = leather.Line });
            wood = l.Register(Shaded(p.Hemp, far) with { Line = leather.Line });
            // Pale fur is lost on a pale boot, so there it is sheepskin.
            fur = l.Register(Shaded(pale ? p.Hemp : p.White, far) with { Line = leather.Line });
            cuff = Flat(Rgba.Mix(p.Shoe.Light, p.White.Light, 0.45f), leather);
            sheer = Flat(Rgba.Mix(p.Skin.Mid, p.Hose.Mid, 0.55f), Shaded(p.Hose, far));
            patch = Flat(Apart(p.Bottom.Mid, Rgba.Parse("c8b48c"), Rgba.Parse("7a5a3a")), cloth);
            stripe = Flat(Apart(p.Bottom.Mid, Rgba.Mix(p.Bottom.Light, p.White.Light, 0.6f), p.Bottom.Dark), cloth);
            // A thin strap lets the skin under it show, or one across both ankles is a dark band.
            strap = Flat(Rgba.Mix(p.Shoe.Mid, p.Skin.Mid, 0.35f), leather);
        }

        /// <summary>Gets or sets the length of the leg from the hip to the ankle, along its bend.</summary>
        public float Total { get; set; }

        /// <summary>Gets or sets how far from the hip along a seated leg what lies in the lap reaches: the thigh and the knee, and what a skirt hangs below them. None for a leg that is not seated.</summary>
        public float Lap { get; set; }

        /// <summary>Gets a value indicating whether the cut is broader than the leg all the way down.</summary>
        public bool Broad => cut is 6 or 11 or 12 or 24;

        /// <summary>Gets how many rows of the leg above the foot the footwear closes round, none for footwear that leaves the ankle bare.</summary>
        public int Shaft => open ? 0 : shaft;

        /// <summary>Tells whether a place on the leg is inside the footwear.</summary>
        /// <param name="d">How far from the hip it is along the leg.</param>
        /// <returns>True for the foot and for the shaft of a boot.</returns>
        public bool Booted(float d)
            => (int)MathF.Floor(Total - d) <= Shaft;

        /// <summary>Tells what is seen at a place on the leg.</summary>
        /// <param name="d">How far from the hip it is along the leg.</param>
        /// <param name="u">The column across the leg: 0 is the inner one, or the back one in profile, and those past the leg's own width are for what stands out from it.</param>
        /// <returns>The material and its tone, or no material where there is nothing.</returns>
        public (int Material, Tone Tone) Pixel(float d, int u)
        {
            int level = (int)MathF.Floor(Total - d);
            (int Material, Tone Tone) found = open ? default : Shod(level, u);

            if (found.Material == 0)
            {
                found = Clothed(level, d - rise, u);
            }

            if (found.Material == 0 && open)
            {
                found = Shod(level, u);
            }

            if (found.Material == 0)
            {
                // What hosiery has past the leg's own width shows only where the leg itself is bare of cloth.
                found = u >= 0 && u < width ? Hosed(level, u) : Clothed(level, d - rise, width - 1).Material == 0 ? Hosed(level, u) : default;
            }

            return found.Material != 0 || u < 0 || u >= width ? found : (skin, Tone.Mid);
        }

        /// <summary>Paints a foot two rows high: from the front a pixel broader than its leg toward the outside, in profile toward the toes, and from behind, as Stardew Valley's are, the square end of the leg with no toe showing.</summary>
        /// <param name="right">Whether it is the character's right leg.</param>
        /// <param name="fx">The column the leg comes down at, in pixel edges.</param>
        /// <param name="row">The row of the sole.</param>
        /// <param name="upright">Whether the foot stands on its sole below a straight leg.</param>
        /// <param name="near">Whether it steps toward the viewer.</param>
        /// <param name="away">Whether it steps away from the viewer.</param>
        public void Foot(bool right, float fx, int row, bool upright, bool near, bool away)
        {
            int left = (int)MathF.Floor(fx - (width / 2f) + 0.5f);
            bool square = s.View == Facing.Back || away;
            bool outwardLeft = !side && (s.View == Facing.Front) == right;
            // A child's arms are slim too, but its feet stay as broad as any, or shoes that small are lost under a crouch.
            bool dainty = s.Rig.Slim && !s.Rig.Child;
            int toeFrom = square || dainty ? left : outwardLeft ? left - 1 - (near ? 1 : 0) : left;
            int toeTo = square || dainty ? left + width - (side ? 0 : 1) : side ? left + width + 1 : outwardLeft ? left + width - 1 : left + width + (near ? 1 : 0);
            // In profile a foot that is standing on its sole shows its heel behind the leg.
            int sole = side && upright && !dainty ? toeFrom - 1 : toeFrom;
            int upperTo = side ? left + width : left + width - 1;
            int outer = outwardLeft ? left : left + width - 1;
            int inner = outwardLeft ? left + width - 1 : left;
            (int Material, Tone Tone) instep = Hosed(0, 0) is { Material: not 0 } covered ? covered : (skin, Tone.Mid);

            switch (shoes)
            {
                case 4 or 14:
                    l.Row(row, sole, toeTo, skin, square ? Tone.Dark : Tone.Light);
                    l.Row(row - 1, left, upperTo, skin, Tone.Mid);

                    if (shoes == 14)
                    {
                        l.Set(side ? left + width - 1 : outer, row - 1, gold, Tone.Light);
                    }

                    break;
                case 2 or 10:
                    l.Row(row, sole, toeTo, boot, Tone.Mid);
                    l.Row(row - 1, left, upperTo, instep.Material, instep.Tone);

                    if (shoes == 10)
                    {
                        l.Set(side ? left + width - 1 : outer, row - 1, boot, Tone.Dark);
                    }

                    break;
                case 20:
                    // The foot stands on a board whose two teeth show dark in it, under the heel and the ball of the foot, and the thong comes up between the toes.
                    l.Row(row, sole, toeTo, boot, square ? Tone.Mid : Tone.Light);
                    l.Row(row - 1, left, upperTo, instep.Material, instep.Tone);
                    l.Set(side ? left : outer, row, boot, Tone.Dark);

                    if (side)
                    {
                        l.Set(left + width, row, boot, Tone.Dark);
                    }

                    if (!square)
                    {
                        l.Set(side ? left + width : inner, row - 1, boot, Tone.Dark);
                    }

                    break;
                case 18 when side:
                    l.Row(row - 1, left, upperTo, instep.Material, instep.Tone);
                    l.Set(left, row - 1, boot, Tone.Dark);
                    l.Set(left, row, boot, Tone.Mid);
                    l.Row(row, left + width, toeTo, boot, Tone.Mid);
                    break;
                case 18 when square:
                    l.Row(row - 1, left, upperTo, boot, Tone.Dark);
                    l.Set(inner, row, boot, Tone.Mid);
                    break;
                case 18:
                    l.Row(row, toeFrom, toeTo, boot, Tone.Mid);
                    l.Row(row - 1, left, upperTo, instep.Material, instep.Tone);
                    break;
                case 19:
                    l.Row(row, sole, toeTo, boot, Tone.Mid);
                    l.Row(row - 1, left, upperTo, boot, Tone.Light);

                    if (!square)
                    {
                        l.Set(side ? toeTo : dainty ? outer : outwardLeft ? toeFrom : toeTo, row, instep.Material, instep.Material == skin ? Tone.Light : instep.Tone);
                    }

                    break;
                default:
                    l.Row(row, sole, toeTo, shoes switch { 6 => wood, 11 => cream, _ => boot }, shoes switch { 11 => Tone.Light, 12 or 16 => Tone.Dark, 5 when pale => Tone.Dark, _ => Tone.Mid });
                    l.Row(row - 1, left, upperTo, shoes == 5 ? cream : boot, Tone.Light);

                    if (shoes == 5 && (square || side))
                    {
                        // A slipper has no back, so the heel shows, in shade, from behind and at the back of a profile.
                        l.Row(row - 1, left, square ? upperTo : left, instep.Material, Tone.Dark);
                    }

                    Trimmings(row, left, upperTo, outer, side ? toeTo : outwardLeft ? toeFrom : toeTo, square);
                    break;
            }
        }

        /// <summary>Paints a foot kicked up behind, which hangs toes down, its sole turned back.</summary>
        /// <param name="fx">The column the leg ends at, in pixel edges.</param>
        /// <param name="row">The row of the foot.</param>
        public void Kicked(float fx, int row)
        {
            int bare = shoes is 4 or 14 ? skin : boot;
            int left = (int)MathF.Floor(fx - 0.5f);

            l.Row(row - 1, left, left + 1, bare, Tone.Light);
            l.Row(row, left, left + 1, bare, Tone.Mid);
            l.Set(left + 1, row + 1, bare, Tone.Dark);
        }

        private Ramp Shaded(Ramp ramp, bool dimmed)
            => dimmed ? ramp.Dimmed() : ramp;

        private int Flat(Rgba color, Ramp on)
            => l.Register(Ramp.Flat(far ? Rgba.Mix(color, on.Line, 0.4f) : color) with { Line = on.Line });

        // A colour for a detail on cloth, or another where the cloth is too near it in brightness for it to show.
        private Rgba Apart(Rgba ground, Rgba wanted, Rgba otherwise)
            => MathF.Abs(ground.Luma - wanted.Luma) >= 45f ? wanted : otherwise;

        // The small things on a closed shoe that tell its kind: the toe of a clog or a sneaker, which comes down over its sole of wood or rubber, laces, a buckle, a steel toe.
        private void Trimmings(int row, int left, int upperTo, int outer, int toe, bool square)
        {
            switch (shoes)
            {
                case 6 or 11:
                    l.Set(square ? outer : toe, row, boot, Tone.Mid);
                    break;
                case 9 when !square:
                    l.Set(side ? upperTo : outer, row - 1, cream, Tone.Light);
                    break;
                case 12:
                    l.Set(side ? left + width - 1 : outer, row - 1, gold, Tone.Light);
                    break;
                case 16 when !square:
                    l.Set(side ? upperTo : outer, row - 1, steel, Tone.Light);
                    break;
            }
        }

        // The footwear's own part of the leg above the foot: a shaft, a cuff, a band, laces, straps.
        private (int Material, Tone Tone) Shod(int level, int u)
        {
            bool body = u >= 0 && u < width;
            bool edge = u == width - 1;
            bool beyond = u == width;
            bool laced = s.View == Facing.Front ? u == 0 : side && edge;

            if (level < 1)
            {
                return body && !open && shoes != 18 ? (boot, Tone.Mid) : default;
            }

            return shoes switch
            {
                0 or 16 when level == 1 && body => (boot, edge ? Tone.Light : Tone.Mid),
                3 when level <= 2 && body => (boot, edge && level == 2 ? Tone.Light : Tone.Mid),
                7 when level == 2 && (body || beyond) => (cuff, Tone.Mid),
                7 when level == 1 && body => (boot, Tone.Mid),
                8 when level == 2 && body => edge && shown ? (gold, Tone.Light) : (boot, Tone.Dark),
                8 when level == 1 && body => (boot, Tone.Mid),
                9 when level == 1 && body => laced ? (cream, Tone.Light) : (boot, Tone.Mid),
                13 when level <= 2 && (body || beyond) => (boot, level == 2 ? Tone.Light : Tone.Mid),
                15 when level <= 2 && body => (boot, level == 2 ? Tone.Light : Tone.Mid),
                15 when level == 3 && beyond => (boot, Tone.Light),
                17 when level == 1 && (body || beyond) => (fur, edge || beyond ? Tone.Light : Tone.Mid),
                19 when level <= 2 && body => (boot, level == 2 ? Tone.Light : Tone.Mid),
                2 or 10 when level == 1 && body => (strap, Tone.Mid),
                10 when level <= (tall ? 3 : 2) && (level % 2 == 0 ? edge : u == 0) => (boot, Tone.Dark),
                14 when level == 1 && u == 0 => (gold, Tone.Mid),
                _ => default,
            };
        }

        // The cloth of the bottoms on the leg, by how far below the hips it is.
        private (int Material, Tone Tone) Clothed(int level, float drop, int u)
        {
            bool body = u >= 0 && u < width;

            if (reach == 0)
            {
                // Seated in profile a skirt lies over the thighs and the knees, which the skirt itself, hanging from the hips, does not reach.
                return body && side && drop < Lap ? (pants, Tone.Mid) : default;
            }

            if (!Covers(level, drop) || (!body && level < 1))
            {
                return default;
            }

            bool edge = u == width - 1;
            bool beyond = u == width;
            // The lowest row of the cloth is where it ends by itself or where a boot's top takes over.
            bool last = level == shaft + 1 || !Covers(level - 1, drop + 1f);
            bool pocket = drop >= 1.5f && drop < (tall ? 3.5f : 2.5f);
            float knee = tall ? 3f : 2f;

            return cut switch
            {
                4 when last => body || beyond ? (pants, Tone.Light) : default,
                5 when body => (pants, u == 0 ? Tone.Dark : Tone.Mid),
                6 when beyond => (pants, Tone.Mid),
                8 when last && body => (pants, Tone.Dark),
                9 when pocket && side && shown && body => (pants, drop < 2.5f ? Tone.Light : Tone.Dark),
                9 when pocket && !side && (beyond || edge) => (pants, edge && drop < 2.5f ? Tone.Light : Tone.Mid),
                10 when level == shaft + 1 => body ? (pants, Tone.Light) : default,
                10 when beyond && level <= shaft + 3 => (pants, Tone.Mid),
                11 when last => body ? (pants, Tone.Light) : default,
                11 or 12 when beyond => (pants, Tone.Mid),
                12 when last && u == width + 1 => (pants, Tone.Mid),
                16 when wearerRight && MathF.Abs(drop - knee) < 0.5f && body && (!side || edge) => (patch, Tone.Mid),
                16 when !wearerRight && MathF.Abs(drop - 2f) < 0.5f && shown && (side ? u == 0 : edge) => (patch, Tone.Mid),
                21 when beyond && level <= shaft + 2 => (pants, Tone.Mid),
                22 when beyond && drop < 2.5f => (pants, Tone.Mid),
                22 when last && body => (pants, Tone.Dark),
                23 when edge && shown => (stripe, Tone.Mid),
                24 when last => body ? (pants, Tone.Dark) : default,
                24 when beyond || (u == -1 && !side && drop < 2.5f) => (pants, Tone.Mid),
                _ => body ? (pants, Tone.Mid) : default,
            };
        }

        // Whether the cloth of the bottoms reaches a place on the leg. Whatever is worn covers a sitter's lap, and a cut that ends below the knee ends as far above the ankle on a seated leg, which is longer than a standing one, as it does standing.
        private bool Covers(int level, float drop)
            => reach >= 90 || drop < reach + 0.5f || (Lap > 0f && (drop < Lap || (reach >= 3 && level > (tall ? 6 : 4) - reach)));

        // What covers the bare part of the leg, by how far above the ankle it is.
        private (int Material, Tone Tone) Hosed(int level, int u)
        {
            bool body = u >= 0 && u < width;

            return hose switch
            {
                Legwear.Tights when body => (sock, Tone.Mid),
                Legwear.Socks when body && level <= 2 => (sock, Tone.Mid),
                Legwear.Striped when body && level <= 3 => (level % 2 == 0 ? sock : cream, Tone.Mid),
                Legwear.Stockings when body && level <= (tall ? 4 : 3) => (level == (tall ? 4 : 3) ? sock : sheer, Tone.Mid),
                Legwear.Warmers when (body || u == width) && level > shaft && level <= Math.Max(shaft + 1, tall ? 3 : 2) => (sock, level % 2 == 0 ? Tone.Mid : Tone.Light),
                Legwear.Fishnets when body => ((level + u) % 2 == 0 ? sock : skin, Tone.Mid),
                _ => default,
            };
        }
    }
}
