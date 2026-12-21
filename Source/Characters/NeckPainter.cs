namespace Markwardt.TownSim;

/// <summary>Paints the neckwear that is not a scarf or a muffler: the small pieces at the collar, jewellery, collars of fur and pleats, and a hood hanging down behind.</summary>
internal sealed class NeckPainter
{
    /// <summary>Paints what is worn about the neck, over the torso and under the chin.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when it is not one of the pieces painted here.</returns>
    public Layer? Paint(Scene s)
    {
        Neckwear worn = s.Clothes.Neck;

        if (worn < Neckwear.Bandana)
        {
            return null;
        }

        Palette p = s.Palette;
        Layer l = new(16, 32, CharacterStrip.Margin);
        int cloth = l.Register(p.Neck);
        int gold = l.Register(p.Gold);
        int white = l.Register(p.White);
        int cord = l.Register(Ramp.Flat(p.Belt.Mid) with { Line = p.Belt.Line });
        int y = s.TorsoTop;
        (int x, int w) = s.TorsoSpan(0);
        int front = x + w - 1;
        bool face = s.View == Facing.Front;
        bool side = s.View == Facing.Side;
        bool back = s.View == Facing.Back;

        switch (worn)
        {
            case Neckwear.Bandana:
                if (side)
                {
                    l.Rect(x, y, w, 2, cloth);
                    l.Set(front, y + 2, cloth, Tone.Dark);
                }
                else
                {
                    l.Row(y, 5, 10, cloth, Tone.Light);
                    l.Row(y + 1, back ? 5 : 6, back ? 10 : 9, cloth);

                    if (face)
                    {
                        l.Row(y + 2, 7, 8, cloth, Tone.Mid);
                        l.Set(8, y + 3, cloth, Tone.Dark);
                    }
                    else
                    {
                        l.Row(y + 2, 7, 8, cloth, Tone.Dark);
                        l.Set(7, y + 3, cloth, Tone.Dark);
                    }
                }

                break;
            case Neckwear.Bowtie:
                if (side)
                {
                    l.Row(y, x, front, cloth, Tone.Dark);
                    l.Set(front, y + 1, cloth, Tone.Light);
                    l.Set(front - 1, y + 1, cloth, Tone.Mid);
                }
                else if (face)
                {
                    l.Row(y + 1, 5, 6, cloth, Tone.Light);
                    l.Row(y + 1, 9, 10, cloth, Tone.Light);
                    l.Row(y + 1, 7, 8, cloth, Tone.Dark);
                    l.Set(5, y + 2, cloth, Tone.Dark);
                    l.Set(10, y + 2, cloth, Tone.Dark);
                    l.Set(5, y, cloth, Tone.Mid);
                    l.Set(10, y, cloth, Tone.Mid);
                }
                else
                {
                    l.Row(y, 6, 9, cloth, Tone.Dark);
                }

                break;
            case Neckwear.Necktie:
                if (side)
                {
                    l.Column(front, y + 1, y + 5, cloth);
                    l.Set(front - 1, y + 1, cloth, Tone.Dark);
                }
                else if (face)
                {
                    l.Row(y + 1, 7, 8, cloth, Tone.Dark);
                    l.Column(7, y + 2, y + 5, cloth, Tone.Light);
                    l.Column(8, y + 2, y + 5, cloth, Tone.Mid);
                    l.Set(8, y + 6, cloth, Tone.Dark);
                }
                else
                {
                    l.Row(y, 6, 9, cloth, Tone.Dark);
                }

                break;
            case Neckwear.Choker:
                l.Row(y, side ? x : 6, side ? front : 9, cloth, Tone.Mid);

                if (face)
                {
                    l.Set(7, y, gold, Tone.Light);
                }
                else if (back)
                {
                    l.Set(8, y + 1, cloth, Tone.Dark);
                }

                break;
            case Neckwear.Beads:
                if (side)
                {
                    l.Set(front, y, cloth, Tone.Light);
                    l.Set(front, y + 1, gold, Tone.Light);
                    l.Set(front, y + 2, cloth, Tone.Light);
                    l.Set(front - 1, y, gold, Tone.Light);
                }
                else if (face)
                {
                    l.Set(6, y, cloth, Tone.Light);
                    l.Set(9, y, cloth, Tone.Light);
                    l.Set(6, y + 1, gold, Tone.Light);
                    l.Set(9, y + 1, gold, Tone.Light);
                    l.Set(7, y + 2, cloth, Tone.Light);
                    l.Set(8, y + 2, cloth, Tone.Light);
                }
                else
                {
                    l.Set(6, y, cloth, Tone.Light);
                    l.Set(7, y, gold, Tone.Light);
                    l.Set(8, y, cloth, Tone.Light);
                    l.Set(9, y, gold, Tone.Light);
                }

                break;
            case Neckwear.Pendant:
                if (side)
                {
                    l.Row(y, x, front, cord);
                    l.Column(front, y + 1, y + 2, cord);
                    l.Set(front, y + 3, gold, Tone.Light);
                }
                else if (face)
                {
                    l.Set(6, y, cord);
                    l.Set(9, y, cord);
                    l.Set(7, y + 1, cord);
                    l.Set(8, y + 1, cord);
                    l.Rect(7, y + 2, 2, 2, gold, Tone.Mid);
                    l.Set(7, y + 2, gold, Tone.Light);
                }
                else
                {
                    l.Row(y, 6, 9, cord);
                }

                break;
            case Neckwear.Pearls:
                if (side)
                {
                    l.Row(y, x, front, white, Tone.Light);
                    l.Set(front, y + 1, white, Tone.Mid);
                }
                else if (face)
                {
                    l.Set(6, y, white, Tone.Light);
                    l.Set(9, y, white, Tone.Light);
                    l.Row(y + 1, 6, 9, white, Tone.Light);
                    l.Set(7, y + 1, white, Tone.Mid);
                    l.Set(9, y + 1, white, Tone.Mid);
                }
                else
                {
                    l.Row(y, 6, 9, white, Tone.Light);
                    l.Set(7, y, white, Tone.Mid);
                    l.Set(9, y, white, Tone.Mid);
                }

                break;
            case Neckwear.FurCollar:
                if (side)
                {
                    Fur(l, cloth, x - 1, y, w + 2, 3);
                }
                else
                {
                    Fur(l, cloth, 4, y, 8, 2);
                    Fur(l, cloth, back ? 5 : 4, y + 2, back ? 6 : 2, 1);

                    if (!back)
                    {
                        Fur(l, cloth, 10, y + 2, 2, 1);
                    }
                }

                break;
            case Neckwear.Hood:
                if (face)
                {
                    l.Row(y, 5, 10, cloth, Tone.Mid);
                    l.Row(y + 1, 4, 5, cloth, Tone.Dark);
                    l.Row(y + 1, 10, 11, cloth, Tone.Dark);
                    l.Set(6, y + 1, cloth, Tone.Light);
                    l.Set(9, y + 1, cloth, Tone.Light);
                    l.Set(6, y + 2, white, Tone.Light);
                    l.Set(9, y + 2, white, Tone.Light);
                }
                else if (back)
                {
                    l.Rect(4, y, 8, 4, cloth);
                    l.Row(y, 4, 11, cloth, Tone.Light);
                    l.Column(7, y + 1, y + 3, cloth, Tone.Dark);
                    l.Column(8, y + 1, y + 3, cloth, Tone.Dark);
                }
                else
                {
                    l.Rect(x - 2, y, 3, 4, cloth);
                    l.Row(y, x - 2, x + 1, cloth, Tone.Light);
                    l.Row(y + 1, x + 1, front, cloth, Tone.Mid);
                }

                break;
            case Neckwear.Gorget:
                int steel = l.Register(p.Silver);

                if (side)
                {
                    l.Rect(x, y, w, 2, steel);
                    l.Set(front, y + 2, steel, Tone.Dark);
                }
                else
                {
                    l.Row(y, 4, 11, steel, Tone.Light);
                    l.Row(y + 1, 5, 10, steel, Tone.Mid);
                    l.Row(y + 2, face ? 6 : 5, face ? 9 : 10, steel, Tone.Dark);
                }

                break;
            case Neckwear.Ruff:
                for (int row = 0; row < 3; row++)
                {
                    int from = side ? x - 1 : 4 + row;
                    int to = side ? front : 11 - row;

                    for (int at = from; at <= to; at++)
                    {
                        l.Set(at, y + row, white, (at + row) % 2 == 0 ? Tone.Light : Tone.Dark);
                    }
                }

                break;
            case Neckwear.Cravat:
                if (side)
                {
                    l.Rect(front - 1, y, 2, 4, white, Tone.Mid);
                    l.Set(front, y + 3, white, Tone.Dark);
                }
                else if (face)
                {
                    l.Row(y, 6, 9, white, Tone.Mid);
                    l.Rect(6, y + 1, 4, 2, white, Tone.Light);
                    l.Row(y + 2, 7, 8, white, Tone.Mid);
                    l.Row(y + 3, 7, 8, white, Tone.Dark);
                    l.Set(8, y + 1, white, Tone.Mid);
                    l.Set(7, y + 2, white, Tone.Dark);
                }
                else
                {
                    l.Row(y, 6, 9, white, Tone.Mid);
                }

                break;
            default:
                if (side)
                {
                    l.Rect(x, y, w, 2, cloth);
                    l.Set(x - 1, y + 1, cloth, Tone.Dark);
                    l.Set(x - 1, y + 2, cloth, Tone.Dark);
                }
                else
                {
                    l.Row(y, 6, 9, cloth, Tone.Light);
                    l.Row(y + 1, 5, 10, cloth, Tone.Mid);

                    if (face)
                    {
                        l.Row(y + 2, 9, 10, cloth, Tone.Dark);
                        l.Set(10, y + 3, cloth, Tone.Dark);
                    }
                    else
                    {
                        l.Row(y + 2, 7, 8, cloth, Tone.Dark);
                    }
                }

                break;
        }

        return l;
    }

    private void Fur(Layer l, int material, int x, int y, int width, int rows)
    {
        for (int row = 0; row < rows; row++)
        {
            for (int at = x; at < x + width; at++)
            {
                l.Set(at, y + row, material, (at + row) % 2 == 0 ? Tone.Light : Tone.Mid);
            }
        }
    }
}
