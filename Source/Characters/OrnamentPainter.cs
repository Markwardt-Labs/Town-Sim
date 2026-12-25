namespace Markwardt.TownSim;

/// <summary>Paints the things worn in the hair that are not part of its drawing: pins, bows, bands, crowns, ears, goggles and the like, in all three views, fitted to the head's outline.</summary>
internal sealed class OrnamentPainter
{
    private readonly Ramp leaf = Ramp.From("4c9c4c");
    private readonly Ramp glass = Ramp.From("7cc4e8");
    private readonly Ramp steel = Ramp.From("4a4a5a");

    /// <summary>Tells whether something is worn on the wearer's left only, so that it shows in the profile facing left and not in the one facing right.</summary>
    /// <param name="worn">What is worn.</param>
    /// <returns>True for a pin, bow, leaf, feather, bell or flower behind the ear.</returns>
    public bool Sided(HairAccessory worn)
        => worn is HairAccessory.Hairpins or HairAccessory.BigBow or HairAccessory.Leaf or HairAccessory.Feather or HairAccessory.Bell or HairAccessory.EarFlower;

    /// <summary>Paints one thing onto a layer.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="l">The layer.</param>
    /// <param name="worn">What is worn.</param>
    public void Paint(Scene s, Layer l, HairAccessory worn)
    {
        if (Sided(worn) && s.View == Facing.Side && !s.Turned)
        {
            return;
        }

        Pen p = new(s, l, this);

        switch (worn)
        {
            case HairAccessory.Hairpins:
                p.Pins();
                break;
            case HairAccessory.BigBow:
                p.BigBow();
                break;
            case HairAccessory.Bandana:
                p.Bandana();
                break;
            case HairAccessory.FlowerCrown:
                p.FlowerCrown();
                break;
            case HairAccessory.Leaf:
                p.Leaf();
                break;
            case HairAccessory.Feather:
                p.Feather();
                break;
            case HairAccessory.Goggles:
                p.Goggles();
                break;
            case HairAccessory.HairStick:
                p.Sticks();
                break;
            case HairAccessory.Headphones:
                p.Headphones();
                break;
            case HairAccessory.Circlet:
                p.Circlet();
                break;
            case HairAccessory.Tiara:
                p.Tiara();
                break;
            case HairAccessory.CatEars:
                p.CatEars();
                break;
            case HairAccessory.Headscarf:
                p.Headscarf();
                break;
            case HairAccessory.Bell:
                p.Bell();
                break;
            case HairAccessory.EarFlower:
                p.EarFlower();
                break;
        }
    }

    private sealed class Pen
    {
        private readonly Scene s;
        private readonly Layer l;
        private readonly OrnamentPainter owner;
        private readonly int accent;
        private readonly int gold;
        private readonly int leather;
        private readonly int green;
        private readonly int blue;
        private readonly int grey;
        private readonly int hair;
        private readonly int left;
        private readonly int right;
        private readonly int top;
        private readonly int edge;
        private readonly int away;
        private readonly bool front;
        private readonly bool side;

        public Pen(Scene scene, Layer layer, OrnamentPainter painter)
        {
            s = scene;
            l = layer;
            owner = painter;
            accent = l.Register(s.Palette.Accent);
            gold = l.Register(s.Palette.Gold);
            leather = l.Register(s.Palette.Belt);
            green = l.Register(owner.leaf);
            blue = l.Register(owner.glass);
            grey = l.Register(owner.steel);
            hair = l.Register(s.Palette.Hair);
            (int a, int b) = s.Head.Span(s.View, 2);
            left = s.HeadX + a;
            right = s.HeadX + b;
            top = s.HeadY;
            front = s.View == Facing.Front;
            side = s.View == Facing.Side;
            // The wearer's left is on the right seen from the front and on the left seen from behind; in profile what is worn there sits at the back of the crown.
            edge = front ? right : left + (side ? 1 : 0);
            away = front ? 1 : -1;
        }

        public void Pins()
        {
            int x = side ? left + 3 : edge - (front ? 1 : -1);
            int y = top + 3;
            l.Set(x - 1, y, gold, Tone.Light);
            l.Set(x + 1, y, gold, Tone.Light);
            l.Set(x, y + 1, gold, Tone.Mid);
            l.Set(x - 1, y + 2, gold, Tone.Mid);
            l.Set(x + 1, y + 2, gold, Tone.Mid);
        }

        public void BigBow()
        {
            int cx = side ? left + 4 : front ? right - 2 : left + 2;
            int y = top - 1;
            int span = side ? 2 : 3;

            for (int dx = -span; dx <= span; dx++)
            {
                bool loop = Math.Abs(dx) >= 1;
                l.Set(cx + dx, y + 1, accent, loop ? Tone.Light : Tone.Dark);
                l.Set(cx + dx, y + 2, accent, loop ? Tone.Mid : Tone.Dark);

                if (Math.Abs(dx) >= 2)
                {
                    l.Set(cx + dx, y, accent, Tone.Light);
                }
            }

            l.Set(cx - 1, y + 3, accent, Tone.Mid);
            l.Set(cx + 1, y + 3, accent, Tone.Dark);
        }

        public void Bandana()
        {
            int y = top + 2;
            int from = left - 1;
            int to = right + 1;

            if (side)
            {
                (int a, int b) = s.Head.Span(s.View, 3);
                from = s.HeadX + a - 1;
                to = s.HeadX + b + 1;
            }

            for (int x = from; x <= to; x++)
            {
                l.Set(x, y, accent, (x + y) % 2 == 0 ? Tone.Light : Tone.Mid);
                l.Set(x, y + 1, accent, Tone.Dark);
            }

            if (!front)
            {
                int kx = side ? from - 1 : (left + right) / 2;
                l.Set(kx, y + 1, accent, Tone.Dark);
                l.Set(kx - 1, y + 2, accent, Tone.Mid);
                l.Set(kx + 1, y + 2, accent, Tone.Mid);
                l.Set(kx - 1, y + 3, accent, Tone.Dark);
                l.Set(kx + 1, y + 3, accent, Tone.Dark);
            }
        }

        public void FlowerCrown()
        {
            int y = top + 2;
            int from = left - 1;
            int to = right + 1;

            for (int x = from; x <= to; x++)
            {
                l.Set(x, y, green, Tone.Mid);
            }

            int[] at = side ? [from + 2, (from + to) / 2, to - 1] : [from + 2, (from + to) / 2, to - 2];

            foreach (int x in at)
            {
                l.Set(x, y - 1, accent, Tone.Light);
                l.Set(x - 1, y, accent, Tone.Mid);
                l.Set(x + 1, y, accent, Tone.Mid);
                l.Set(x, y + 1, accent, Tone.Dark);
                l.Set(x, y, gold, Tone.Light);
            }
        }

        public void Leaf()
        {
            int x = side ? left + 3 : edge - away;
            int y = top + 2;
            l.Set(x, y, green, Tone.Light);
            l.Set(x + away, y + 1, green, Tone.Mid);
            l.Set(x, y + 1, green, Tone.Light);
            l.Set(x, y + 2, green, Tone.Mid);
            l.Set(x - away, y + 3, green, Tone.Dark);
        }

        public void Feather()
        {
            int x = side ? left + 3 : edge - away;
            int y = top + 3;

            for (int i = 0; i < 5; i++)
            {
                l.Set(x + (away * i / 2), y - i, accent, i == 0 ? Tone.Dark : Tone.Mid);
                l.Set(x + (away * ((i / 2) + 1)), y - i, accent, Tone.Light);
            }

            l.Set(x + away, y - 5, accent, Tone.Light);
        }

        public void Goggles()
        {
            int y = top + 3;
            int from = left - 1;
            int to = right + 1;

            for (int x = from; x <= to; x++)
            {
                l.Set(x, y, accent, Tone.Dark);
            }

            if (Back())
            {
                return;
            }

            int[] lenses = side ? [right - 3] : [left + 1, right - 3];

            foreach (int lx in lenses)
            {
                l.Rect(lx, y - 3, 3, 3, gold, Tone.Mid);
                l.Set(lx + 1, y - 2, blue, Tone.Light);
                l.Set(lx, y - 2, blue, Tone.Mid);
                l.Set(lx + 2, y - 2, blue, Tone.Mid);
            }

            if (!side)
            {
                l.Row(y - 2, left + 4, right - 4, gold, Tone.Mid);
            }
        }

        public void Sticks()
        {
            int cx = side ? left + 2 : front ? right - 2 : (left + right) / 2;
            int y = top + 3;
            int dir = front ? 1 : side ? -1 : 1;

            for (int i = 0; i < 5; i++)
            {
                l.Set(cx + (dir * i / 2), y - i, leather, Tone.Mid);
                l.Set(cx + 2 + (dir * i / 2), y - i, leather, Tone.Light);
            }

            l.Set(cx + (dir * 2), y - 4, accent, Tone.Mid);
            l.Set(cx + 2 + (dir * 2), y - 4, accent, Tone.Light);
        }

        public void Headphones()
        {
            int y = top;

            if (side)
            {
                int cx = left + 3;
                l.Row(y, cx - 1, cx + 2, grey, Tone.Mid);
                l.Column(cx, y + 1, y + 4, grey, Tone.Mid);
                l.Rect(cx - 1, y + 5, 3, 4, accent, Tone.Mid);
                l.Set(cx - 1, y + 5, accent, Tone.Light);
                return;
            }

            l.Row(y, left + 1, right - 1, grey, Tone.Mid);
            l.Set(left, y + 1, grey, Tone.Mid);
            l.Set(right, y + 1, grey, Tone.Mid);
            l.Column(left - 1, y + 2, y + 4, grey, Tone.Mid);
            l.Column(right + 1, y + 2, y + 4, grey, Tone.Mid);
            l.Rect(left - 2, y + 5, 2, 4, accent, Tone.Mid);
            l.Rect(right + 1, y + 5, 2, 4, accent, Tone.Mid);
            l.Set(left - 2, y + 5, accent, Tone.Light);
            l.Set(right + 2, y + 5, accent, Tone.Light);
        }

        public void Circlet()
        {
            int y = top + 3;
            int from = left - 1;
            int to = right + 1;

            for (int x = from; x <= to; x++)
            {
                l.Set(x, y, gold, x % 2 == 0 ? Tone.Light : Tone.Mid);
            }

            if (front)
            {
                int cx = (left + right) / 2;
                l.Set(cx, y, accent, Tone.Light);
                l.Set(cx + 1, y, accent, Tone.Mid);
                l.Set(cx, y + 1, accent, Tone.Dark);
            }
            else if (side && s.Turned == false)
            {
                l.Set(right - 1, y, accent, Tone.Light);
                l.Set(right - 1, y + 1, accent, Tone.Dark);
            }
            else if (side)
            {
                l.Set(right - 1, y, accent, Tone.Light);
                l.Set(right - 1, y + 1, accent, Tone.Dark);
            }
        }

        public void Tiara()
        {
            int y = top + 2;
            int cx = (left + right) / 2;

            for (int x = left - 1; x <= right + 1; x++)
            {
                l.Set(x, y, gold, Tone.Mid);
            }

            if (side)
            {
                l.Set(cx, y - 1, gold, Tone.Light);
                l.Set(cx, y - 2, gold, Tone.Light);
                l.Set(cx + 2, y - 1, gold, Tone.Light);
                l.Set(cx - 2, y - 1, gold, Tone.Light);
                l.Set(right - 1, y + 1, accent, Tone.Light);
                return;
            }

            l.Set(left + 1, y - 1, gold, Tone.Light);
            l.Set(right - 1, y - 1, gold, Tone.Light);
            l.Set(cx, y - 1, gold, Tone.Light);
            l.Set(cx + 1, y - 1, gold, Tone.Light);
            l.Set(cx, y - 2, gold, Tone.Light);
            l.Set(cx + 1, y - 2, gold, Tone.Light);

            if (front)
            {
                l.Set(cx, y, accent, Tone.Light);
                l.Set(cx + 1, y, accent, Tone.Mid);
            }
        }

        public void CatEars()
        {
            int y = top;

            if (side)
            {
                int cx = left + 4;
                l.Set(cx, y - 1, hair, Tone.Dark);
                l.Row(y, cx - 1, cx + 1, hair, Tone.Mid);
                l.Row(y + 1, cx - 1, cx + 2, hair, Tone.Mid);
                l.Set(cx, y, accent, Tone.Mid);
                return;
            }

            foreach (bool leftEar in (ReadOnlySpan<bool>)[true, false])
            {
                int x = leftEar ? left : right;
                int dir = leftEar ? 1 : -1;
                l.Set(x, y - 1, hair, Tone.Dark);
                l.Set(x, y, hair, Tone.Mid);
                l.Set(x + dir, y, hair, Tone.Mid);
                l.Set(x, y + 1, hair, Tone.Mid);
                l.Set(x + dir, y + 1, hair, Tone.Light);
                l.Set(x + (2 * dir), y + 1, hair, Tone.Mid);

                if (front)
                {
                    l.Set(x + dir, y, accent, Tone.Mid);
                }
            }
        }

        public void Headscarf()
        {
            int y = top;
            int rows = Back() ? 5 : 4;

            for (int r = 0; r < rows; r++)
            {
                int from = left - (r == 0 ? -1 : 0);
                int to = right + (r == 0 ? -1 : 0);

                for (int x = from; x <= to; x++)
                {
                    l.Set(x, y + r, accent, r == rows - 1 ? Tone.Dark : (x + r) % 3 == 0 ? Tone.Light : Tone.Mid);
                }
            }

            if (front)
            {
                l.Set(right + 1, y + 3, accent, Tone.Mid);
                l.Set(right + 2, y + 3, accent, Tone.Light);
                l.Set(right + 1, y + 4, accent, Tone.Dark);
                l.Set(right + 2, y + 5, accent, Tone.Mid);
            }
            else
            {
                int kx = side ? left - 1 : (left + right) / 2;
                l.Set(kx, y + rows, accent, Tone.Mid);
                l.Set(kx + 1, y + rows, accent, Tone.Light);
                l.Set(kx - 1, y + rows + 1, accent, Tone.Dark);
                l.Set(kx + 2, y + rows + 1, accent, Tone.Dark);
            }
        }

        public void Bell()
        {
            int x = side ? left + 3 : edge - away;
            int y = top + 1;
            l.Set(x, y, accent, Tone.Light);
            l.Set(x - away, y, accent, Tone.Mid);
            l.Set(x, y + 1, accent, Tone.Dark);
            l.Rect(x - 1, y + 2, 2, 2, gold, Tone.Mid);
            l.Set(x - 1, y + 2, gold, Tone.Light);
        }

        public void EarFlower()
        {
            (int a, int b) = s.Head.Span(s.View, s.Rig.EyeRow);
            int x = s.HeadX + (side ? a + 1 : front ? b + 1 : a - 1);
            int y = top + s.Rig.EyeRow - 1;
            l.Set(x, y - 1, accent, Tone.Light);
            l.Set(x - 1, y, accent, Tone.Mid);
            l.Set(x + 1, y, accent, Tone.Mid);
            l.Set(x, y + 1, accent, Tone.Dark);
            l.Set(x, y, gold, Tone.Light);
        }

        private bool Back()
            => s.View == Facing.Back;
    }
}
