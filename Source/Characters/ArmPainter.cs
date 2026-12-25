namespace Markwardt.TownSim;

/// <summary>Paints an arm with its hand. An arm that hangs, at rest or swinging in a stride, has a fixed shape: straight down beside the torso from the front or behind, and down the middle of it in profile, with a column of the back behind it. An arm doing something else is two bones from the shoulder to wherever the pose puts the hand.</summary>
internal sealed class ArmPainter(TopPainter tops)
{
    // Profile arms pumping in a run, from the shoulder: digits are how far along the arm a pixel is, which the sleeve goes by, the letters from a the same on its shaded side, which is its front, h the fist and j its shade. Columns count from the column given, relative to the back of the torso. Every profile arm, these and the hanging ones, starts with the same two rows of shoulder in the same place, in the middle of the body with a column of back behind it, so that only the arm below it moves.
    private readonly Dictionary<ArmPump, (int Column, string[] Rows)> pumps = new()
    {
        [ArmPump.Back] = (0, [".0a", ".1b", "2c.", "3d.", "4e.", "hj.", "jj."]),
        [ArmPump.Passing] = (1, ["0a...", "1b...", "2c...", ".3d..", ".4e..", "..5hh", "...jj"]),
        [ArmPump.Forward] = (1, ["0a.....", "1b.....", "2c.....", ".3d....", "..4e.hh", "...55jj"]),
        [ArmPump.JogForward] = (0, [".0a..", ".1b..", ".2c..", "3d...", "4e...", ".5fhh", "...jj"]),
    };

    // Profile arms that hang or swing, keyed by the swing and written like the pumping ones, with the hand in the last two rows.
    private readonly Dictionary<int, (int Column, string[] Rows)> hung = new()
    {
        // Swung back, the arm leans from the shoulder as far as the line of the back, which nothing passes.
        [-1] = (0, [".0a", ".1b", ".2c", "3d.", "4e.", "5f.", "6g.", "hj.", "jj."]),
        // At rest it hangs straight down the middle of the body, over the near leg.
        [0] = (1, ["0a", "1b", "2c", "3d", "4e", "5f", "6g", "hj", ".j"]),
        [1] = (-1, ["..a0.....", "..b1.....", "...c2....", "....d3...", "....e4...", ".....f5..", "......g6.", ".......jh", ".......jj"]),
    };

    // The near arm swung forward reaches only as far as the front of the body, since all of it shows across the torso; the far one, mostly hidden behind the body, swings out to its fist past the chest.
    private readonly string[] nearForward = ["0a...", "1b...", ".2c..", ".3d..", ".4e..", "..5f.", "..6g.", "..hj.", "..jj."];

    // The far arm held bent out before the chest shows only as its fist past it.
    private readonly string[] farFist = ["5.", "hh", "jj"];

    // From behind, columns count from two outside the torso's edge inward, so that the elbow juts out past the body. The fist thrown forward is out of sight beyond it, and the one driven back comes in to the hip.
    private readonly Dictionary<ArmPump, string[]> behind = new()
    {
        [ArmPump.Back] = [".0a", "1b.", "1b.", "2c.", "3d.", ".hh", ".jj"],
        [ArmPump.Passing] = [".0a", "1b.", "2c.", "3d.", "hh.", "jj."],
        [ArmPump.Forward] = [".0a", "1b.", "2c.", "d.."],
    };

    // The same for a slim body, whose arm is a pixel wide below the shoulder.
    private readonly Dictionary<ArmPump, string[]> slimBehind = new()
    {
        [ArmPump.Back] = [".0a", ".1.", "2..", "2..", "3..", ".h.", ".j."],
        [ArmPump.Passing] = [".0a", ".1.", ".2.", ".3.", ".h.", ".j."],
        [ArmPump.Forward] = [".0a", ".1.", "2..", "c.."],
    };

    // Arms raised to carry something over the head, placed as Stardew Valley's farmer holds them and written like the pumping ones: from the front and behind the left arm, in profile the near one, straight up beside the head so that no elbow stands out behind the back, the far one being out of sight. Rows start the given number above the neck and columns that many before the torso.
    private readonly Dictionary<Facing, (int Above, int Before, string[] Rows)> carrying = new()
    {
        [Facing.Front] = (4, 4, ["hh...", "hh...", "55...", "4e...", "33...", ".2c..", ".1b..", "..0a."]),
        [Facing.Side] = (7, 5, ["...hh.", "...jhh", "...5e.", "...4e.", "...4e.", "...33.", "...3c.", "...2c.", "....2c", ".....1b", ".....1b", ".....0a"]),
        [Facing.Back] = (7, 4, ["hh...", "hh...", ".5e..", ".4e..", ".4e..", ".3d..", ".33..", "..2c.", "..2c.", "..1b.", "...0a"]),
    };

    private readonly Dictionary<Facing, (int Above, int Before, string[] Rows)> smallCarrying = new()
    {
        [Facing.Front] = (3, 3, ["hh..", "hh..", "3c..", "2c..", ".1b.", "..0a"]),
        [Facing.Side] = (4, 4, ["...hh.", "...jhh", "...3c.", "...2c.", "....1b", "....0a"]),
        [Facing.Back] = (5, 3, ["hh..", "hh..", ".3c.", ".2c.", ".2c.", "..1b", "..0a"]),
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

            return ((sx, sy), (sx + around, s.TorsoTop + hand + (Toward(s, swing) < 0 ? 0 : 1)));
        }

        (float dx, float dy) = Project(s.View, target, sign);
        // An arm thrown up over the head stretches a little, so that the hand clears the hair. One held straight up to show something or to wave stretches further, to the top of the head, and one driven down into a blow to below the waist.
        float stretch = s.Pose.ArmOver && target.U > 0f && target.S >= 0f ? (target.U >= 9f ? 4f : 2f) : target.U <= -9f ? 2f : 0f;
        float reach = s.Rig.ArmLength + stretch;
        float len = MathF.Sqrt((dx * dx) + (dy * dy));

        if (len > reach)
        {
            dx *= reach / len;
            dy *= reach / len;
        }

        // In profile an arm that reaches starts a column behind where it hangs, against the line of the back and never past it, so that it shows long. The hand stays where the pose puts it from the middle.
        float root = s.View == Facing.Side ? 1f : 0f;

        return ((sx - root, sy), (sx + dx, sy + dy));
    }

    /// <summary>Tells whether an arm is out doing something, rather than hanging at the side or pumping in a run.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <returns>True for an arm reaching somewhere.</returns>
    public bool Reaches(Scene s, bool right)
        => Pump(s, right) is null && !Hangs(Target(s, right));

    /// <summary>Tells whether an arm hangs or swings at the side of the body, where it shows from behind just as it does from the front, rather than reaching or pumping ahead of the body, which hides it from behind.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="right">Whether it is the character's right arm.</param>
    /// <returns>True for an arm at the side.</returns>
    public bool Beside(Scene s, bool right)
        => Pump(s, right) is null && Hangs(Target(s, right));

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
        // In a profile painted to be turned around, the near arm is the wearer's left.
        Ramp cloth = tops.SleeveRamp(s, right == s.Turned);
        Palette p = s.Palette;
        Wristwear worn = s.Clothes.Wrists;

        // A watch goes on the wearer's left wrist alone. The other arm still makes room for it, so that a band round its sleeve sits as high as on the arm that wears it.
        bool wears = worn != Wristwear.Watch || right == s.Turned;
        Ramp skinRamp = far ? p.Skin.Dimmed() : p.Skin;
        Layer l = new(16, 32, CharacterStrip.Margin);
        int forearm = l.Register(skinRamp);
        Ramp glove = far ? p.Wrist.Dimmed() : p.Wrist;

        // A fingerless glove covers the hand and leaves the fingers, which are the shaded pixels of a hand, bare.
        int skin = worn == Wristwear.Gloves ? l.Register(glove) : worn == Wristwear.Fingerless ? l.Register(glove with { Dark = skinRamp.Dark }) : forearm;
        Ramp sleeved = far ? cloth.Dimmed() : cloth;

        // A puffed sleeve stands out from the arm, so it is in the lit tone of its cloth.
        int sleeve = l.Register(tops.Puffed(s) ? sleeved with { Mid = sleeved.Light, Dark = sleeved.Mid } : sleeved);
        Ramp? band = tops.CuffRamp(s);
        int cuff = band is { } trim ? l.Register(Ramp.Flat(far ? trim.Dimmed().Mid : trim.Light) with { Line = cloth.Line }) : l.Register(Ramp.Flat(far ? cloth.Line : cloth.Dark) with { Line = cloth.Line });
        float length = tops.SleeveLength(s);
        float wrist = 5f;

        int Flat(Ramp ramp, Tone tone = Tone.Mid)
            => l.Register(Ramp.Flat(far ? ramp.Dimmed().Get(tone) : ramp.Get(tone)) with { Line = ramp.Line });

        int gold = worn is Wristwear.Bracelet or Wristwear.Bangles ? Flat(p.Gold, Tone.Light) : 0;
        int gold2 = worn == Wristwear.Bangles ? Flat(p.Gold, Tone.Dark) : 0;
        int silver = worn is Wristwear.Cuff or Wristwear.Watch ? Flat(p.Silver) : 0;
        int leather = worn is Wristwear.Watch or Wristwear.Strap ? Flat(p.Belt) : 0;
        int cream = worn == Wristwear.Wrap ? Flat(p.White) : 0;
        int cream2 = worn == Wristwear.Wrap ? Flat(p.White, Tone.Dark) : 0;
        int cloth2 = worn is Wristwear.Wristband or Wristwear.Fingerless ? Flat(p.Wrist, worn == Wristwear.Fingerless ? Tone.Dark : Tone.Mid) : 0;
        int guard = worn == Wristwear.Bracers ? Flat(p.Wrist, Tone.Dark) : 0;
        int guard2 = worn == Wristwear.Bracers ? Flat(p.Wrist, Tone.Light) : 0;

        // The wrist is the last row of the arm above the hand, counted from the shoulder.
        int Worn(float along)
        {
            int at = (int)MathF.Round(along - wrist);

            return worn switch
            {
                Wristwear.Bracelet when at == 0 => gold,
                Wristwear.Bangles when at == 0 => gold,
                Wristwear.Bangles when at == -1 => gold2,
                Wristwear.Cuff when at is 0 or -1 => silver,
                Wristwear.Watch when at == 0 => silver,
                Wristwear.Watch when at == -1 => leather,
                Wristwear.Strap when at == 0 => leather,
                Wristwear.Wrap when at == 0 => cream2,
                Wristwear.Wrap when at == -1 => cream,
                Wristwear.Wristband when at is 0 or -1 => cloth2,
                Wristwear.Fingerless when at == 0 => cloth2,
                Wristwear.Gloves when at is 0 or -1 => skin,
                Wristwear.Bracers when at == 0 => guard,
                Wristwear.Bracers when at == -1 => guard2,
                _ => 0,
            };
        }

        // A cape, cloak, shawl, poncho or mantle of fur lies over the shoulders, so the first row of the arm is in the garment's colour. One row leaves the end of the shortest sleeve to see below it.
        int mantle = s.Clothes.Over is Overwear.Cape or Overwear.Cloak or Overwear.Shawl or Overwear.Poncho or Overwear.Mantle ? l.Register(far ? p.Over.Dimmed() : p.Over) : 0;

        // An epaulette lies on the shoulder of a sleeve, where a mantle would cover it.
        int epaulette = s.Clothes.Trim == Trimming.Epaulettes && length >= 1f ? Flat(p.Trim, Tone.Light) : 0;

        // A band round the end of a long sleeve would lie under what is worn on the wrist, so it sits above that instead.
        bool banded = s.Clothes.Graphic == ShirtGraphic.SleeveBands && band is not null && s.Clothes.Sleeve is not (SleeveCut.Rolled or SleeveCut.Cuffed or SleeveCut.Puffed);

        int Lift()
        {
            int lift = 0;

            while (banded && lift < 2 && Worn(MathF.Ceiling(length - 1f) - lift) != 0)
            {
                lift++;
            }

            return lift;
        }

        // A sleeve only a couple of pixels long is all cuff, which would leave none of its own colour to see.
        int Cover(float along)
        {
            if (along < 1f && (mantle != 0 || epaulette != 0))
            {
                return mantle != 0 ? mantle : epaulette;
            }

            if (wears && Worn(along) != 0)
            {
                return Worn(along);
            }

            float end = length - Lift();

            return along >= length ? forearm : along >= end - 1f && along < end && (length > 2.5f || band is not null) ? cuff : sleeve;
        }

        if (s.Pose.Carry)
        {
            wrist = Last((s.Rig.Child ? smallCarrying : carrying)[s.View].Rows);
            Carrying(l, s, right, skin, Cover);
        }
        else if (Pump(s, right) is { } pump)
        {
            (int left, int top, string[] rows) = Pumping(s, right, pump);
            wrist = Last(rows);
            l.Stamp(rows, left, top, letter => Drawn(letter, skin, Cover));
            Shoulder(l, s, rows, left, top, skin, Cover);
        }
        else if (Hangs(Target(s, right)) || Tucked(s, right))
        {
            wrist = s.View == Facing.Side ? Last(Hung(s, right, Swing(Target(s, right))).Rows) : s.Rig.TorsoRows - 4;
            Hanging(l, s, right, skin, Cover);
        }
        else
        {
            wrist = s.Rig.ArmLength - 1f;
            Reaching(l, s, right, skin, Cover);
        }

        if (tops.Puffed(s))
        {
            Puff(l, s, sleeve);
        }

        return l;
    }

    // A puffed sleeve stands a pixel proud of the arm: out from the body seen from the front or behind, and in profile toward the back as far as the line of the back, past which it would be a hump, and toward the chest otherwise.
    private void Puff(Layer l, Scene s, int sleeve)
    {
        int back = s.BackX(1);

        for (int y = 0; y < 32; y++)
        {
            int first = -1;
            int last = -1;

            for (int x = 0; x < 16; x++)
            {
                if (l.Has(x, y) && l.At(x, y) == sleeve)
                {
                    first = first < 0 ? x : first;
                    last = x;
                }
            }

            if (first >= 0)
            {
                l.Set((s.View == Facing.Side ? first > back : first + last < 15) ? first - 1 : last + 1, y, sleeve, Tone.Light);
            }
        }
    }

    // The farthest along the arm a drawing of it goes, before the hand.
    private static float Last(string[] rows)
        => rows.SelectMany(row => row).Where(letter => char.IsAsciiDigit(letter) || letter is >= 'a' and <= 'g').Select(letter => char.IsAsciiDigit(letter) ? letter - '0' : letter - 'a').DefaultIfEmpty(5).Max();

    private static Vec3 Target(Scene s, bool right)
    {
        Vec3 target = (s.View == Facing.Side ? (right ? s.Pose.ProfileR : s.Pose.ProfileL) : null) ?? (right ? s.Pose.HandR : s.Pose.HandL);

        // A profile sitter's shoulders come down towards the hips, but what their hands reach for below the chest does not.
        bool reachingDown = s.View == Facing.Side && s.Pose.Mode == BodyMode.Sitting && !Hangs(target) && target.U <= -3f;

        return reachingDown ? target with { U = target.U + s.Rig.TorsoRows - s.TorsoRows } : target;
    }

    // How many torso rows a hanging arm is drawn along: an arm keeps its length over a profile's longer legs, but not over a seat.
    private static int Along(Scene s)
        => s.Pose.Mode == BodyMode.Sitting ? s.TorsoRows : s.Rig.TorsoRows;

    // The pumps are how arms look from the side, and the sprint's from behind too. Seen from the front or behind, an arm tucked up in a run is drawn like the one a sprint drives back.
    private static ArmPump? Pump(Scene s, bool right)
    {
        if (s.View != Facing.Side && (right ? s.Pose.TuckR : s.Pose.TuckL))
        {
            return ArmPump.Back;
        }

        ArmPump? pump = right ? s.Pose.PumpR : s.Pose.PumpL;

        return s.View switch
        {
            Facing.Side => pump,
            Facing.Back when pump is not ArmPump.JogForward => pump,
            _ => null,
        };
    }

    // Two bones throw the elbow of a fist raised in a sprint out past the shoulders, so from the front that arm is drawn tucked in instead.
    private static bool Tucked(Scene s, bool right)
        => s.View == Facing.Front && (right ? s.Pose.PumpR : s.Pose.PumpL) is not null && !Hangs(Target(s, right));

    private static bool Hangs(Vec3 target)
        => target.U <= -4.4f && MathF.Abs(target.S) <= 0.6f && MathF.Abs(target.F) <= 4f;

    // How many columns a torso row stands out past the shoulders on each side, or in from them when negative.
    private static int Spread(Scene s, int row)
        => (s.TorsoSpan(row).Width - s.TorsoSpan(1).Width) / 2;

    private static int Swing(Vec3 target)
        => target.F >= 2f ? 1 : target.F <= -2f ? -1 : 0;

    // Whether a swing brings the arm toward the viewer (1), away from them (-1) or neither, seen from the front or behind.
    private static int Toward(Scene s, int swing)
        => s.View == Facing.Back ? -swing : swing;

    private static int Column(Scene s)
    {
        (int x, int w) = s.TorsoSpan(1);

        return x + (w / 2) - 1;
    }

    // Where the drawing of a hanging or swinging arm goes in profile. The body is seen turned a little toward the viewer: the near arm hangs down the middle of the torso with a column of back behind it, and the far one is behind the body, out of sight until it swings forward past the chest.
    private (int Left, int Top, string[] Rows) Hung(Scene s, bool right, int swing)
    {
        (int x, _) = s.TorsoSpan(1);
        (int column, string[] rows) = right && swing > 0 ? (1, nearForward) : hung[swing];
        int left = x + column;

        return (left, s.TorsoTop + 1, swing < 0 ? Pulled(Fit(rows, Along(s) - 1), left, x) : Fit(rows, Along(s) - 1));
    }

    // A hand or elbow swung back stops at the back of the torso, since past it it reads as a hunched back or a butt sticking out.
    private static string[] Pulled(string[] rows, int left, int farthest)
        => [.. rows.Select(row => new string('.', Math.Max(0, farthest - left - (row.Length - row.TrimStart('.').Length))) + row)];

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

    // A drawn arm in profile grows out of the top of the torso: its shoulder goes up into the torso's first row, so that the corner of the back is the arm's, with no line across the top where the two meet.
    private void Shoulder(Layer l, Scene s, string[] rows, int left, int top, int skin, Func<float, int> cover)
    {
        if (s.View != Facing.Side || top != s.TorsoTop + 1)
        {
            return;
        }

        l.Stamp([rows[0]], left, s.TorsoTop, letter => Drawn(letter, skin, cover));
        l.Seam = s.TorsoTop - 1;
    }

    private void Carrying(Layer l, Scene s, bool right, int skin, Func<float, int> cover)
    {
        if (s.View == Facing.Side && !right)
        {
            return;
        }

        (int above, int before, string[] rows) = (s.Rig.Child ? smallCarrying : carrying)[s.View];
        (int x, int w) = s.TorsoSpan(1);
        bool mirrored = s.View != Facing.Side && Sign(s.View, right) > 0;
        // The broadest bodies have no column to spare for the outline, so their arms stay a column in.
        int left = mirrored ? Math.Min(15, x + w + before) - rows[0].Length : Math.Max(1, x - before);
        l.Stamp(mirrored ? [.. rows.Select(line => new string([.. line.Reverse()]))] : rows, left, s.TorsoTop - above, letter => Drawn(letter, skin, cover));
    }

    // Rows count down from the neck; the hand starts two rows above the pelvis, so that it shows beside the hips.
    private void Hanging(Layer l, Scene s, bool right, int skin, Func<float, int> cover)
    {
        int swing = Swing(Target(s, right));

        if (s.View == Facing.Side)
        {
            (int left, int at, string[] rows) = Hung(s, right, swing);
            l.Stamp(rows, left, at, letter => Drawn(letter, skin, cover));
            Shoulder(l, s, rows, left, at, skin, cover);

            return;
        }

        int top = s.TorsoTop;
        int hand = s.Rig.TorsoRows - 2;
        int elbow = s.Rig.Child ? 2 : 4;
        float sleeved = tops.SleeveLength(s);
        float sign = Sign(s.View, right);
        (int x, int w) = s.TorsoSpan(1);

        // Columns count from two outside the torso's edge and run inward, following the side of the body where that widens or narrows below the shoulders.
        void Put(int row, int column, int material, Tone tone = Tone.Mid)
        {
            int around = s.Rig.Slim ? Math.Max(0, Spread(s, row)) : Spread(s, row);
            l.Set(sign < 0 ? Math.Max(1, x - 2 + column - around) : Math.Min(14, x + w + 1 - column + around), top + row, material, tone);
        }

        // Below the elbow the sleeve can be moved down or up, so that its cuff travels with a hand that does.
        void Sleeve(int rows, int drop = 0)
        {
            for (int row = 1; row <= rows; row++)
            {
                if (row >= elbow)
                {
                    int along = row - 1 >= elbow ? Math.Max(elbow, row - 1 - drop) : row - 1;

                    if (!s.Rig.Slim)
                    {
                        Put(row, 0, cover(along));
                    }

                    // Bare skin is shaded on the side toward the body. A sleeve is not: the shade of cloth is as dark as a line, and beside the line between arm and body it makes a band two pixels broad.
                    Put(row, 1, cover(along), s.Rig.Slim || along < sleeved ? Tone.Mid : Tone.Dark);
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
        }

        void Mitten(int row, int column = 0)
        {
            if (s.Rig.Slim)
            {
                Put(row, Math.Max(1, column), skin);
                Put(row + 1, Math.Max(1, column), skin, Tone.Dark);

                return;
            }

            // The fingers curl in toward the leg, which rounds the end of the arm off.
            Put(row, column, skin);
            Put(row, column + 1, skin);
            Put(row + 1, column + 1, skin, Tone.Dark);
        }

        // The elbow stays where the arm hangs at rest, and the higher the fist the further it comes in across the chest.
        if (Tucked(s, right))
        {
            // A broad body keeps the fist below its three rows of shoulder, or it would stick out past them.
            int fist = Math.Max(s.Rig.Slim || s.Rig.Child ? 2 : 4, hand - (int)MathF.Round((Target(s, right).U + 4.5f) * 2f));
            Sleeve(fist - 1);

            if (!s.Rig.Slim)
            {
                Put(fist, 0, cover(fist - 1), Tone.Dark);
            }

            Put(fist, 1, cover(fist - 1));
            Put(fist + 1, 1, cover(fist - 1), Tone.Dark);
            Mitten(fist, fist <= 5 ? 2 : 1);

            return;
        }

        int toward = Toward(s, swing);

        // A walk is slow enough to read every pixel, so its arms keep their length and columns and only the hand moves a row: the arm coming toward the viewer hangs a row longer than the other, which hangs as at rest and rides up with the body's rise on the step. From behind that is the arm swinging back, so the hand drops on the same side of the screen in both views.
        if (s.Pose.Stroll && toward != 0)
        {
            if (toward < 0)
            {
                Sleeve(hand - 1);
                Mitten(hand);
            }
            else
            {
                Sleeve(hand, 1);
                Mitten(hand + 1);
            }

            return;
        }

        // An arm swung toward the viewer shows long with its hand, flaring out above it from the front, while from behind, swung back, it only drops a little from where it hangs at rest. One swung away is shorter, and from behind its hand is out of sight beyond the body.
        bool back = toward > 0 && s.View == Facing.Back;
        Sleeve(swing == 0 || back ? hand - 1 : hand - 2);

        if (back)
        {
            Mitten(hand);
        }
        else if (toward > 0 && s.Rig.Slim)
        {
            Put(hand - 3, 1, cover(hand - 4));
            Put(hand - 2, 1, cover(hand - 3));
            Put(hand - 1, 1, cover(hand - 2));
            Put(hand, 1, skin);
            Put(hand + 1, 1, skin, Tone.Dark);
        }
        else if (toward > 0)
        {
            // The wrist behind the fist is shaded, or wrist and fist run together into a pale blob.
            Put(hand - 1, 0, cover(hand - 2), Tone.Dark);
            Put(hand - 1, 1, cover(hand - 2), Tone.Dark);
            Put(hand, -1, skin);
            Put(hand, 0, skin);
            Put(hand, 1, skin, Tone.Dark);
            Put(hand + 1, -1, skin, Tone.Dark);
            Put(hand + 1, 0, skin, Tone.Dark);
        }
        else if (toward < 0 && s.View == Facing.Back)
        {
            Put(hand - 1, 1, skin, Tone.Dark);
        }
        else if (toward < 0)
        {
            if (!s.Rig.Slim)
            {
                Put(hand - 1, 0, skin);
            }

            Put(hand - 1, 1, skin);
            Put(hand, 1, skin, Tone.Dark);
        }
        else
        {
            Mitten(hand);
        }
    }

    // A pumping arm is drawn out by hand like a hanging one, as two bones this short bunch up into a bar across the chest or poke out from behind the back in scraps. In profile both arms pump from the same place, so the far one shows only where its fist passes the chest.
    private (int Left, int Top, string[] Rows) Pumping(Scene s, bool right, ArmPump pump)
    {
        (int x, int w) = s.TorsoSpan(1);

        if (s.View == Facing.Side)
        {
            if (!right && pump == ArmPump.JogForward)
            {
                return (x + w + 1, s.TorsoTop + 3, farFist);
            }

            (int column, string[] rows) = pumps[pump];

            // A child's shorter arm leaves out the top row of the shoulder.
            return (x + column, s.TorsoTop + 1, Pulled(s.Rig.Child ? rows[1..] : rows, x + column, x));
        }

        // A short torso has no room for all of the drawing, so rows come out of the arm.
        string[] drawn = Fit((s.Rig.Slim ? slimBehind : behind)[pump], s.Rig.TorsoRows - 1);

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
