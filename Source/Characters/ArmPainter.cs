namespace Markwardt.TownSim;

/// <summary>Paints an arm with its hand. An arm that hangs, at rest or swinging in a stride, has a fixed shape: straight down beside the torso from the front or behind, and over its back half in profile. An arm doing something else is two bones from the shoulder to wherever the pose puts the hand.</summary>
internal sealed class ArmPainter(TopPainter tops)
{
    // Profile arms pumping in a run, from the shoulder: digits are how far along the arm a pixel is, which the sleeve goes by, the letters from a the same on its shaded side, h the fist and j its shade. Columns count from the column given, relative to the back of the torso. Every profile arm, these and the hanging ones, starts with the same two rows of shoulder in the same place, so that only the arm below it moves.
    private readonly Dictionary<ArmPump, (int Column, string[] Rows)> pumps = new()
    {
        [ArmPump.Back] = (-4, ["....a0", "....b1", "...c2.", "...d..", "..e...", "..h...", "..j..."]),
        [ArmPump.Passing] = (0, ["a0...", "b1...", "c2...", ".d3..", ".e4..", "..5hh", "...jj"]),
        [ArmPump.Forward] = (0, ["a0.....", "b1.....", "c2.....", ".d3....", "..e4.hh", "...55jj"]),
        [ArmPump.JogForward] = (-1, [".a0..", ".b1..", ".c2..", "d3...", "e4...", ".f5hh", "...jj"]),
    };

    // Profile arms that hang or swing, keyed by the swing and written like the pumping ones, with the hand in the last two rows.
    private readonly Dictionary<int, (int Column, string[] Rows)> hung = new()
    {
        // Swinging, the whole arm leans from the shoulder, as a sprinter's does, rather than bending at the elbow.
        [-1] = (-2, ["..a0", "..b1", "..c2", ".d3.", ".e4.", ".f5.", "g6..", "h...", "j..."]),
        // At rest it hangs straight down the back of the torso, curving in only over the shoulder.
        [0] = (-1, [".a0.", ".b1.", ".c2.", ".d3.", ".e4.", ".f5.", ".g6.", ".hj.", ".jj."]),
        [1] = (-2, ["..a0.....", "..b1.....", "...c2....", "....d3...", "....e4...", ".....f5..", "......g6.", ".......jh", ".......jj"]),
    };

    // The near arm swung forward reaches only a little past where it hangs, as far as the far one swings back, since all of it shows across the torso; the far one, mostly hidden behind the body, swings out to its fist past the chest.
    private readonly string[] nearForward = ["..a0..", "..b1..", "...c2.", "...d3.", "...e4.", "....f5", "....g6", "....jh", "....jj"];

    // The far arm held bent out before the chest shows only as its fist past it.
    private readonly string[] farFist = ["5.", "hh", "jj"];

    // The far arm, when both hang still, shows only as this much of it past the chest.
    private readonly string[] sliver = ["h", "j"];

    // From behind, columns count from two outside the torso's edge inward, so that the elbow juts out past the body. The fist thrown forward is out of sight beyond it, and the one driven back comes in to the hip.
    private readonly Dictionary<ArmPump, string[]> behind = new()
    {
        [ArmPump.Back] = [".0a", "1b.", "1b.", "2c.", "3d.", ".hh", ".jj"],
        [ArmPump.Passing] = [".0a", "1b.", "2c.", "3d.", "hh.", "jj."],
        [ArmPump.Forward] = [".0a", "1b.", "2c.", "d.."],
    };

    // Arms raised to carry something over the head, placed as Stardew Valley's farmer holds them and written like the pumping ones: from the front and behind the left arm, in profile the near one, the far one being out of sight. Rows start the given number above the neck and columns that many before the torso.
    private readonly Dictionary<Facing, (int Above, int Before, string[] Rows)> carrying = new()
    {
        [Facing.Front] = (4, 4, ["hh...", "hh...", "55...", "4e...", "33...", ".2c..", ".1b..", "..0a."]),
        [Facing.Side] = (7, 5, ["hh...", "jhh..", ".5e..", "4e...", "4e...", "33...", "3c...", ".2c..", ".2c..", "..1b.", "..1b.", "...0a"]),
        [Facing.Back] = (7, 4, ["hh...", "hh...", ".5e..", ".4e..", ".4e..", ".3d..", ".33..", "..2c.", "..2c.", "..1b.", "...0a"]),
    };

    private readonly Dictionary<Facing, (int Above, int Before, string[] Rows)> smallCarrying = new()
    {
        [Facing.Front] = (3, 3, ["hh..", "hh..", "3c..", "2c..", ".1b.", "..0a"]),
        [Facing.Side] = (4, 4, [".hh..", ".jhh.", "..3c.", ".2c..", "..1b.", "...0a"]),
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

        // In profile an arm that reaches starts at the back of the torso, as Stardew Valley's does, so that it shows long. The hand stays where the pose puts it from the middle.
        float root = s.View == Facing.Side ? (s.Rig.Child ? 1f : 2f) : 0f;

        return ((sx - root, sy), (sx + dx, sy + dy));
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
        Palette p = s.Palette;
        Wristwear worn = s.Clothes.Wrists;
        Ramp skinRamp = far ? p.Skin.Dimmed() : p.Skin;
        Layer l = new(16, 32, CharacterStrip.Margin);
        int forearm = l.Register(skinRamp);
        int skin = worn == Wristwear.Gloves ? l.Register(far ? p.Wrist.Dimmed() : p.Wrist) : forearm;
        int sleeve = l.Register(far ? cloth.Dimmed() : cloth);
        Ramp? band = tops.CuffRamp(s);
        int cuff = band is { } trim ? l.Register(Ramp.Flat(far ? trim.Dimmed().Mid : trim.Light) with { Line = cloth.Line }) : l.Register(Ramp.Flat(far ? cloth.Line : cloth.Dark) with { Line = cloth.Line });
        float length = tops.SleeveLength(s);
        float wrist = 5f;

        int Flat(Ramp ramp, Tone tone = Tone.Mid)
            => l.Register(Ramp.Flat(far ? ramp.Dimmed().Get(tone) : ramp.Get(tone)) with { Line = ramp.Line });

        int gold = worn is Wristwear.Bracelet or Wristwear.Bangles ? Flat(p.Gold, Tone.Light) : 0;
        int silver = worn is Wristwear.Cuff or Wristwear.Watch ? Flat(p.Silver) : 0;
        int leather = worn is Wristwear.Watch or Wristwear.Strap ? Flat(p.Belt) : 0;
        int cream = worn == Wristwear.Wrap ? Flat(p.White) : 0;
        int cream2 = worn == Wristwear.Wrap ? Flat(p.White, Tone.Dark) : 0;
        int cloth2 = worn is Wristwear.Wristband or Wristwear.Fingerless ? Flat(p.Wrist, worn == Wristwear.Fingerless ? Tone.Dark : Tone.Mid) : 0;

        // The wrist is the last row of the arm above the hand, counted from the shoulder.
        int Worn(float along)
        {
            int at = (int)MathF.Round(along - wrist);

            return worn switch
            {
                Wristwear.Bracelet when at == 0 => gold,
                Wristwear.Bangles when at is 0 or -2 => gold,
                Wristwear.Cuff when at is 0 or -1 => silver,
                Wristwear.Watch when at == 0 => silver,
                Wristwear.Watch when at == -1 => leather,
                Wristwear.Strap when at == 0 => leather,
                Wristwear.Wrap when at == 0 => cream2,
                Wristwear.Wrap when at == -1 => cream,
                Wristwear.Wristband when at is 0 or -1 => cloth2,
                Wristwear.Fingerless when at is 0 or -1 or -2 => cloth2,
                Wristwear.Gloves when at is 0 or -1 => skin,
                _ => 0,
            };
        }

        // A sleeve only a couple of pixels long is all cuff, which would leave none of its own colour to see.
        int Cover(float along)
            => worn != Wristwear.None && Worn(along) != 0 ? Worn(along) : along >= length ? forearm : along >= length - 1f && (length > 2.5f || band is not null) ? cuff : sleeve;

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

        return l;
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

    // Two bones throw the elbow of a fist raised in a sprint out past a masculine body's shoulders, so from the front that arm is drawn tucked in instead.
    private static bool Tucked(Scene s, bool right)
        => s.View == Facing.Front && (!s.Rig.HandsOut || s.Rig.Slim) && (right ? s.Pose.PumpR : s.Pose.PumpL) is not null && !Hangs(Target(s, right));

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

    // Where the drawing of a hanging or swinging arm goes in profile. The body is seen turned a little toward the viewer: the near arm hangs over the back half of the torso, and the far one, a column further forward, is mostly behind it.
    private (int Left, int Top, string[] Rows) Hung(Scene s, bool right, int swing)
    {
        (int x, int w) = s.TorsoSpan(1);

        if (!right && Peeks(s))
        {
            return (x + w + 1, s.TorsoTop + Along(s) - sliver.Length, sliver);
        }

        (int column, string[] rows) = right && swing > 0 ? (-2, nearForward) : hung[swing];

        // The shoulder is level with the one seen from the front.
        int left = x + column + (right ? 0 : 1);

        return (left, s.TorsoTop + 1, swing < 0 ? Pulled(Fit(rows, Along(s) - 1), left, x) : Fit(rows, Along(s) - 1));
    }

    // A hand swung back stops at the back of the torso, since past it beside the hips it reads as a butt sticking out.
    private static string[] Pulled(string[] rows, int left, int farthest)
        => [.. rows.Select(row => new string('.', Math.Max(0, farthest - left - (row.Length - row.TrimStart('.').Length))) + row)];

    // A slim body's pumping arm stops short of the back of the torso too.
    private static string[] Pulled(Scene s, string[] rows, int left, int farthest)
        => s.Rig.Slim ? Pulled(rows, left, farthest) : rows;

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

                    Put(row, 1, cover(along), s.Rig.Slim ? Tone.Mid : Tone.Dark);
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

        void Mitten(int row, int column)
        {
            if (s.Rig.Slim)
            {
                Put(row, Math.Max(1, column), skin);
                Put(row + 1, Math.Max(1, column), skin, Tone.Dark);

                return;
            }

            Put(row, column, skin);
            Put(row, column + 1, skin);
            Put(row + 1, column, skin, Tone.Dark);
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
        int resting = s.Rig.HandsOut && !s.Rig.Slim ? -1 : 0;

        // A walk is slow enough to read every pixel, so its arms keep their length and columns and only the hand moves a row. From the front the arm coming toward the viewer hangs a row longer than the other, which hangs as at rest and rides up with the body's rise on the step. From behind an arm coming toward the viewer hangs as at rest and kicks its hand out clear of the body, and one going away is shorter, ending in a dark nub as its hand passes out of sight.
        if (s.Pose.Stroll && toward != 0)
        {
            if (toward < 0 && s.View == Facing.Back)
            {
                Sleeve(hand - 2);
                Put(hand - 1, 1, skin, Tone.Dark);
            }
            else if (toward < 0)
            {
                Sleeve(hand - 1);
                Mitten(hand, resting);
            }
            else if (s.View == Facing.Back)
            {
                Sleeve(hand - 1);
                Put(hand, 1, skin);
                Put(hand + 1, 0, skin);
                Put(hand + 2, 0, skin, Tone.Dark);

                if (!s.Rig.Slim)
                {
                    Put(hand + 1, 1, skin);
                    Put(hand + 2, 1, skin, Tone.Dark);
                }
            }
            else
            {
                Sleeve(hand, 1);
                Mitten(hand + 1, resting);
            }

            return;
        }

        // An arm swung toward the viewer shows long with its hand, flaring out above it from the front, while from behind, swung back, it only drops a little from where it hangs at rest. One swung away is shorter, and from behind its hand is out of sight beyond the body.
        bool back = toward > 0 && s.View == Facing.Back;
        Sleeve(swing == 0 || back ? hand - 1 : hand - 2);

        if (back)
        {
            Mitten(hand, resting);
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
            Put(hand - 3, -1, cover(hand - 4));
            Put(hand - 2, -1, cover(hand - 3));
            Put(hand - 1, -1, cover(hand - 2));
            Put(hand - 1, 0, cover(hand - 2));
            Put(hand - 1, 1, cover(hand - 2));
            Put(hand, -1, skin);
            Put(hand, 0, skin);
            Put(hand, 1, skin);
            Put(hand + 1, 0, skin, Tone.Dark);
            Put(hand + 1, 1, skin, Tone.Dark);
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
            Mitten(hand, resting);
        }
    }

    // A pumping arm is drawn out by hand like a hanging one, as two bones this short bunch up into a bar across the chest or poke out from behind the back in scraps. In profile the far arm swings a pixel wider, so that its fist shows past the body.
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
            int wider = right ? 0 : pump switch { ArmPump.Forward => 1, _ => 0 };

            // A child's shorter arm leaves out the top row of the shoulder.
            return (x + column + wider, s.TorsoTop + 1, pump == ArmPump.Back ? Pulled(s, s.Rig.Child ? rows[1..] : rows, x + column + wider, x - 2) : s.Rig.Child ? rows[1..] : rows);
        }

        // A short torso has no room for all of the drawing, so rows come out of the arm.
        string[] drawn = Fit(behind[pump], s.Rig.TorsoRows - 1);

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
