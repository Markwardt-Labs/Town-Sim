namespace Markwardt.TownSim;

/// <summary>Paints the helmet of the combat attire over the head, in all three views: the shell over the hair, which is not drawn under it, and for the helmets that close over the face the front of it, with the eyes seen through slits.</summary>
internal sealed class HelmetPainter
{
    private readonly Ramp slit = Ramp.Flat(Rgba.Parse("1a1620"));
    private readonly Ramp bone = Ramp.From("e6dcc0");

    /// <summary>Paints the helmet.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when no helmet is worn.</returns>
    public Layer? Paint(Scene s)
    {
        if (!s.Helmeted)
        {
            return null;
        }

        Layer l = new(16, 32, CharacterStrip.Margin);
        Pen pen = new(s, l, this);

        switch (s.Helmet.Style)
        {
            case HelmetStyle.Cap:
                pen.Cap(false);
                break;
            case HelmetStyle.Nasal:
                pen.Cap(true);
                break;
            case HelmetStyle.Kettle:
                pen.Kettle();
                break;
            case HelmetStyle.Great:
                pen.Great();
                break;
            case HelmetStyle.Crested:
                pen.Crested();
                break;
            case HelmetStyle.Coif:
                pen.Coif();
                break;
            case HelmetStyle.Mask:
                pen.Mask();
                break;
        }

        return l;
    }

    private sealed class Pen
    {
        private readonly Scene s;
        private readonly Layer l;
        private readonly HelmetVariant v;
        private readonly int metal;
        private readonly int gold;
        private readonly int plume;
        private readonly int dark;
        private readonly int horn;
        private readonly int x0;
        private readonly int y0;
        private readonly bool front;
        private readonly bool side;

        public Pen(Scene scene, Layer layer, HelmetPainter owner)
        {
            s = scene;
            l = layer;
            v = scene.Helmet;
            metal = l.Register(Ramp.From(HelmetInfo.Metals[Math.Clamp(v.Metal, 0, HelmetInfo.Metals.Count - 1)]));
            gold = l.Register(s.Palette.Gold);
            plume = l.Register(s.Palette.Accent);
            dark = l.Register(owner.slit);
            horn = l.Register(owner.bone);
            x0 = s.HeadX;
            y0 = s.HeadY;
            front = s.View == Facing.Front;
            side = s.View == Facing.Side;
        }

        public void Cap(bool nasal)
        {
            NeckGuard();
            Dome(0, 3);
            Rim(4, 3, side ? 11 : 12);

            if (v.Cheeks)
            {
                Cheeks();
            }

            if (nasal)
            {
                if (front)
                {
                    l.Column(x0 + 7, y0 + 5, y0 + 7, metal, Tone.Mid);
                    l.Column(x0 + 8, y0 + 5, y0 + 7, metal, Tone.Dark);
                }
                else if (side)
                {
                    l.Column(x0 + 10, y0 + 5, y0 + 7, metal, Tone.Dark);
                }
            }

            Plumage(0);
        }

        public void Kettle()
        {
            NeckGuard();
            int back = v.Wide ? 2 : 3;
            int forward = v.Wide ? 13 : 12;

            if (side)
            {
                Span(0, 5, 9);
                Span(1, 4, 9);
                Span(2, 4, 10);
                Span(3, 4, 10);
                Rim(4, back, forward);
                l.Row(y0 + 5, x0 + back + 1, x0 + forward - 2, metal, Tone.Dark);
            }
            else
            {
                Span(0, 5, 10);
                Span(1, 4, 11);
                Span(2, 4, 11);
                Span(3, 4, 11);
                Rim(4, v.Wide ? 1 : 2, v.Wide ? 14 : 13);
                l.Row(y0 + 5, x0 + (v.Wide ? 2 : 3), x0 + (v.Wide ? 13 : 12), metal, Tone.Dark);
            }

            Plumage(0);
        }

        public void Great()
        {
            // From behind the helm is closed whether or not its visor is up.
            bool raised = v.Face == HelmetFace.Raised && !Back();
            int bottom = raised ? 4 : 9;

            if (side)
            {
                for (int row = 0; row <= bottom; row++)
                {
                    Span(row, row == 0 ? 4 : 3, row == 0 ? 9 : 11);
                }
            }
            else
            {
                for (int row = 0; row <= bottom; row++)
                {
                    Span(row, row == 0 ? 4 : 3, row == 0 ? 11 : 12);
                }
            }

            Rim(0, side ? 4 : 4, side ? 9 : 11, true);

            if (raised)
            {
                Visor();
                Cheeks();
            }
            else
            {
                Sights();
            }

            Plumage(0);
        }

        public void Crested()
        {
            NeckGuard();
            Dome(0, 3);
            Rim(4, 3, side ? 11 : 12);

            if (v.Cheeks)
            {
                Cheeks();
            }

            switch (v.Crest)
            {
                case HelmetCrest.Horns:
                    Horns();
                    break;
                case HelmetCrest.Wings:
                    Wings();
                    break;
                case HelmetCrest.Antlers:
                    Antlers();
                    break;
                default:
                    Spikes();
                    break;
            }

            Plumage(0);
        }

        public void Coif()
        {
            int cowl = 3;

            if (side)
            {
                for (int row = 0; row <= 8 + cowl; row++)
                {
                    (int from, int to) = row switch { 0 => (5, 9), 1 => (4, 10), <= 3 => (3, 10), <= 8 => (3, 7), _ => (3, 8) };
                    int clamp = row > 8 ? Math.Max(from, s.BackX(Math.Min(s.TorsoRows - 1, row - 9 + 1)) - x0) : from;
                    Mail(row, clamp, to);
                }

                Mail(4, 8, 10);
                Mail(5, 8, 9);
            }
            else
            {
                for (int row = 0; row <= 8 + cowl; row++)
                {
                    (int from, int to) = row switch { 0 => (5, 10), 1 => (4, 11), <= 8 => (3, 12), _ => (4, 11) };

                    if (front && row is >= 3 and <= 8)
                    {
                        Mail(row, from, 4);
                        Mail(row, 11, to);
                        continue;
                    }

                    Mail(row, from, to);
                }

                if (front)
                {
                    Mail(3, 5, 10);
                    l.Row(y0 + 3, x0 + 5, x0 + 10, metal, Tone.Dark);
                }
            }

            if (v.Capped)
            {
                Dome(0, 2);
                Rim(3, 3, side ? 10 : 12);
            }

            Trimming();
        }

        public void Mask()
        {
            if (side)
            {
                NeckGuard();
            }

            Dome(0, 3);
            Rim(4, 3, side ? 10 : 12);

            if (Back())
            {
                Span(5, 3, 12);
                Span(6, 3, 12);
                Span(7, 4, 11);
                Span(8, 5, 10);
                Plumage(0);
                return;
            }

            if (side)
            {
                Span(5, 6, 11);
                Span(6, 6, 11);
                Span(7, 6, 11);
                Span(8, 6, 10);
                l.Row(y0 + 6, x0 + 7, x0 + 9, dark, Tone.Mid);
                MaskMouth(true);
            }
            else
            {
                Span(5, 3, 12);
                Span(6, 3, 12);
                Span(7, 3, 12);
                Span(8, 4, 11);
                l.Row(y0 + 6, x0 + 5, x0 + 6, dark, Tone.Mid);
                l.Row(y0 + 6, x0 + 9, x0 + 10, dark, Tone.Mid);
                MaskMouth(false);
            }

            Plumage(0);
        }

        private bool Back()
            => s.View == Facing.Back;

        private void Span(int row, int from, int to, Tone tone = Tone.Auto)
            => l.Row(y0 + row, x0 + from, x0 + to, metal, tone);

        private void Dome(int top, int rows)
        {
            if (side)
            {
                int[][] spans = [[5, 9], [4, 10], [3, 10], [3, 10]];

                for (int row = top; row < top + rows + 1; row++)
                {
                    Span(row, spans[row][0], spans[row][1]);
                }
            }
            else
            {
                int[][] spans = [[5, 10], [4, 11], [3, 12], [3, 12]];

                for (int row = top; row < top + rows + 1; row++)
                {
                    Span(row, spans[row][0], spans[row][1]);
                }
            }
        }

        private void Rim(int row, int from, int to, bool top = false)
        {
            int mat = v.Banded ? gold : metal;
            l.Row(y0 + row, x0 + from, x0 + to, mat, v.Banded ? Tone.Mid : Tone.Dark);

            if (top && v.Banded)
            {
                l.Row(y0 + row, x0 + from, x0 + to, gold, Tone.Light);
            }
        }

        private void NeckGuard()
        {
            if (front)
            {
                return;
            }

            (int from, int to) = side ? (3, 5) : (4, 11);

            for (int row = 4; row <= 7; row++)
            {
                Span(row, from, to, row % 2 == 0 ? Tone.Dark : Tone.Mid);
            }
        }

        private void Cheeks()
        {
            if (side)
            {
                Span(5, 3, 4);
                Span(6, 3, 4);
                Span(7, 4, 5);
                return;
            }

            for (int row = 5; row <= 7; row++)
            {
                Span(row, 3, 4);
                Span(row, 11, 12);
            }
        }

        private void Visor()
        {
            if (side)
            {
                Span(-1, 6, 11);
                Span(-2, 7, 11);
                return;
            }

            Span(-1, 4, 11, Tone.Dark);
            Span(-2, 5, 10, Tone.Dark);
        }

        private void Sights()
        {
            if (Back())
            {
                // A plain seam: a bright band here would show on no other side.
                l.Column(x0 + 7, y0 + 1, y0 + 9, metal, Tone.Light);
                l.Column(x0 + 8, y0 + 1, y0 + 9, metal, Tone.Dark);
                return;
            }

            int eye = y0 + 6;

            if (side)
            {
                l.Row(eye, x0 + 7, x0 + 11, dark, Tone.Mid);

                if (v.Face == HelmetFace.Cross)
                {
                    l.Column(x0 + 9, y0 + 4, y0 + 9, metal, Tone.Dark);
                }

                if (v.Face == HelmetFace.Breaths)
                {
                    foreach (int row in (int[])[8, 9])
                    {
                        l.Set(x0 + 9, y0 + row, dark, Tone.Mid);
                        l.Set(x0 + 11, y0 + row, dark, Tone.Mid);
                    }
                }

                return;
            }

            l.Row(eye, x0 + 4, x0 + 11, dark, Tone.Mid);
            l.Row(eye - 1, x0 + 3, x0 + 12, metal, Tone.Dark);

            if (v.Face == HelmetFace.Cross)
            {
                l.Column(x0 + 7, y0 + 3, y0 + 9, metal, Tone.Light);
                l.Column(x0 + 8, y0 + 3, y0 + 9, metal, Tone.Dark);
            }

            if (v.Face == HelmetFace.Breaths)
            {
                foreach (int row in (int[])[8, 9])
                {
                    for (int col = 5; col <= 10; col += 2)
                    {
                        l.Set(x0 + col, y0 + row, dark, Tone.Mid);
                    }
                }
            }
        }

        private void MaskMouth(bool profile)
        {
            if (v.Face == HelmetFace.Plain)
            {
                return;
            }

            if (profile)
            {
                l.Set(x0 + 9, y0 + 8, dark, Tone.Mid);
                return;
            }

            if (v.Face == HelmetFace.Grim)
            {
                l.Row(y0 + 8, x0 + 6, x0 + 9, dark, Tone.Mid);
            }
            else
            {
                l.Set(x0 + 5, y0 + 7, dark, Tone.Mid);
                l.Row(y0 + 8, x0 + 6, x0 + 9, dark, Tone.Mid);
                l.Set(x0 + 10, y0 + 7, dark, Tone.Mid);
            }
        }

        private void Mail(int row, int from, int to)
        {
            for (int col = from; col <= to; col++)
            {
                l.Set(x0 + col, y0 + row, metal, (col + row) % 2 == 0 ? Tone.Mid : Tone.Dark);
            }
        }

        private void Trimming()
        {
            if (!v.Banded)
            {
                return;
            }

            l.Row(y0 + 4, x0 + (side ? 3 : 3), x0 + (side ? 7 : 12), gold, Tone.Mid);
        }

        private void Plumage(int top)
        {
            if (v.Plume == HelmetPlume.None)
            {
                return;
            }

            int cx = side ? 6 : 7;
            int y = y0 + top;

            switch (v.Plume)
            {
                case HelmetPlume.Plume:
                    if (side)
                    {
                        l.Row(y - 2, x0 + 3, x0 + 6, plume, Tone.Mid);
                        l.Row(y - 1, x0 + 3, x0 + 5, plume, Tone.Light);
                        l.Row(y, x0 + 3, x0 + 4, plume, Tone.Dark);
                    }
                    else
                    {
                        l.Row(y - 1, x0 + cx, x0 + cx + 1, plume, Tone.Mid);
                        l.Row(y - 2, x0 + cx - 1, x0 + cx + 2, plume, Tone.Light);
                        l.Row(y - 3, x0 + cx, x0 + cx + 1, plume, Tone.Mid);
                    }

                    break;
                case HelmetPlume.Ridge:
                    if (side)
                    {
                        l.Row(y - 1, x0 + 4, x0 + 9, plume, Tone.Mid);
                        l.Row(y - 2, x0 + 5, x0 + 8, plume, Tone.Light);
                        l.Row(y, x0 + 3, x0 + 4, plume, Tone.Dark);
                    }
                    else
                    {
                        l.Row(y - 1, x0 + cx, x0 + cx + 1, plume, Tone.Mid);
                        l.Row(y - 2, x0 + cx, x0 + cx + 1, plume, Tone.Light);
                    }

                    break;
                default:
                    l.Row(y - 1, x0 + cx - 1, x0 + cx + 1, plume, Tone.Mid);
                    l.Set(x0 + cx, y - 2, plume, Tone.Light);
                    break;
            }
        }

        private void Horns()
        {
            if (side)
            {
                l.Set(x0 + 7, y0 - 1, horn, Tone.Light);
                l.Set(x0 + 8, y0 - 2, horn, Tone.Mid);
                l.Set(x0 + 9, y0 - 3, horn, Tone.Mid);
                return;
            }

            if (Back())
            {
                l.Set(x0 + 3, y0 + 1, horn, Tone.Mid);
                l.Set(x0 + 2, y0, horn, Tone.Mid);
                l.Set(x0 + 2, y0 - 1, horn, Tone.Light);
                l.Set(x0 + 3, y0 - 2, horn, Tone.Light);
                l.Set(x0 + 12, y0 + 1, horn, Tone.Mid);
                l.Set(x0 + 13, y0, horn, Tone.Mid);
                l.Set(x0 + 13, y0 - 1, horn, Tone.Light);
                l.Set(x0 + 12, y0 - 2, horn, Tone.Light);
                return;
            }

            foreach ((int sign, int center) in ((int, int)[])[(-1, 3), (1, 12)])
            {
                l.Set(x0 + center, y0 + 1, horn, Tone.Mid);
                l.Set(x0 + center + sign, y0, horn, Tone.Mid);
                l.Set(x0 + center + sign, y0 - 1, horn, Tone.Light);
                l.Set(x0 + center, y0 - 2, horn, Tone.Light);
            }
        }

        private void Wings()
        {
            if (side)
            {
                l.Row(y0 + 1, x0 + 2, x0 + 4, horn, Tone.Light);
                l.Row(y0, x0 + 1, x0 + 3, horn, Tone.Mid);
                l.Row(y0 - 1, x0, x0 + 2, horn, Tone.Light);
                return;
            }

            foreach ((int sign, int center) in ((int, int)[])[(-1, 3), (1, 12)])
            {
                for (int row = -2; row <= 2; row++)
                {
                    int reach = 3 - Math.Abs(row - 1);
                    int from = sign < 0 ? center - reach : center;
                    int to = sign < 0 ? center : center + reach;
                    l.Row(y0 + row, x0 + from, x0 + to, horn, row <= 0 ? Tone.Light : Tone.Mid);
                }
            }
        }

        private void Antlers()
        {
            if (side)
            {
                l.Column(x0 + 6, y0 - 3, y0, horn, Tone.Mid);
                l.Set(x0 + 5, y0 - 2, horn, Tone.Light);
                l.Set(x0 + 7, y0 - 3, horn, Tone.Light);
                return;
            }

            foreach ((int sign, int center) in ((int, int)[])[(-1, 4), (1, 11)])
            {
                l.Column(x0 + center, y0 - 3, y0, horn, Tone.Mid);
                l.Set(x0 + center + sign, y0 - 2, horn, Tone.Light);
                l.Set(x0 + center + sign, y0 - 4, horn, Tone.Light);
            }
        }

        private void Spikes()
        {
            if (side)
            {
                l.Set(x0 + 6, y0 - 1, metal, Tone.Light);
                l.Set(x0 + 6, y0 - 2, metal, Tone.Light);
                return;
            }

            foreach (int center in (int[])[5, 10])
            {
                l.Set(x0 + center, y0 - 1, metal, Tone.Light);
                l.Set(x0 + center, y0 - 2, metal, Tone.Light);
            }
        }
    }
}
