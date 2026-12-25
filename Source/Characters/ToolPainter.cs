namespace Markwardt.TownSim;

/// <summary>Paints the tools and weapons a character holds as small props gripped in the hand, drawn from lines and polygons along the direction the pose points them, so that every angle is as clean as a hand drawn one and a tool is sized to the body (a hoe or an axe is about fifteen pixels long beside a thirty pixel figure) rather than being a turned icon.</summary>
internal sealed class ToolPainter
{
    private readonly Dictionary<int, (string Light, string Mid, string Dark)> tiers = new()
    {
        [0] = ("bcac98", "908070", "645450"),
        [1] = ("ffb478", "dc7840", "9c482c"),
        [2] = ("f4f8ff", "b0bcd0", "68708c"),
        [3] = ("fff490", "f4c430", "b87c1c"),
        [4] = ("d8fff4", "5ee0c8", "2a8c86"),
    };

    private readonly HashSet<string> families = ["hoe", "axe", "pickaxe", "sword", "rod", "rod_bare", "watering_can", "net", "spear", "war_hammer", "khopesh", "gladius", "obsidian_blade"];

    // What is on the end of a toasting stick, raw and then done.
    private readonly Dictionary<string, (string Light, string Mid, string Dark)> morsels = new()
    {
        ["skewer_marshmallow"] = ("ffffff", "fffaf4", "ece0e0"),
        ["skewer_toasted_marshmallow"] = ("ffe0a0", "e0a050", "94582c"),
        ["skewer_corn"] = ("fff6a8", "f8d040", "c09020"),
        ["skewer_roast_corn"] = ("fcd860", "d89828", "7c4418"),
        ["skewer_potato"] = ("ecd09c", "c8a064", "8c6c40"),
        ["skewer_baked_potato"] = ("d09858", "a06830", "5c3418"),
        ["skewer_wild_mushroom"] = ("e8a880", "c0684c", "7c3830"),
        ["skewer_mushroom_skewer"] = ("c07c48", "8c4c2c", "4c2418"),
        ["skewer_apple"] = ("ff8c70", "d8383c", "8c1c34"),
        ["skewer_baked_apple"] = ("e07848", "a83c28", "601c20"),
        ["skewer_trout"] = ("e8f4f0", "98b8b8", "587888"),
        ["skewer_spit_trout"] = ("f0c070", "c0782c", "6c3c18"),
        ["skewer_hazelnut"] = ("d8a060", "a87038", "6c4020"),
        ["skewer_roast_hazelnuts"] = ("a86838", "784420", "442410"),
    };

    /// <summary>Gets how many pixels the tool sheet's cell is larger than the body's cell on the left, right and top, which is the room a tool has to reach past the figure: a thrust spear reaches some 24 pixels from the middle.</summary>
    public int Margin => 16;

    /// <summary>Gets the width of a cell of the tool sheet.</summary>
    public int CellWidth => 16 + (2 * Margin);

    /// <summary>Gets the height of a cell of the tool sheet.</summary>
    public int CellHeight => 32 + Margin + 8;

    /// <summary>Tells whether an item is painted as a prop when held.</summary>
    /// <param name="item">The item's identifier.</param>
    /// <returns>True for a tool or weapon this painter draws.</returns>
    public bool Has(string? item)
        => item is not null && (families.Contains(Family(item).Name) || morsels.ContainsKey(item));

    /// <summary>Tells whether a tool's head, guard or spout lies in the plane of the swing, so that it points forward and back of the character and is drawn end on from the front or behind.</summary>
    /// <param name="item">The item's identifier.</param>
    /// <returns>True for a hoe, axe, pickaxe, war hammer, sword or watering can; a spear, net and rod look the same from every side.</returns>
    public bool Headed(string item)
        => Family(item).Name is "hoe" or "axe" or "pickaxe" or "war_hammer" or "sword" or "gladius" or "khopesh" or "obsidian_blade" or "watering_can";

    /// <summary>Splits an item into its family and its tier, 0 for the plain one and 1 to 4 for copper, iron, gold and mythril.</summary>
    /// <param name="item">The item's identifier, such as "hoe_2".</param>
    /// <returns>The family, such as "hoe", and the tier.</returns>
    public (string Name, int Tier) Family(string item)
    {
        int cut = item.LastIndexOf('_');

        return cut > 0 && int.TryParse(item[(cut + 1)..], out int tier) ? (item[..cut], Math.Clamp(tier, 0, 4)) : (item, 0);
    }

    /// <summary>Paints a held tool onto the tool sheet's cell, gripped at the hand and pointing the way the pose says.</summary>
    /// <param name="s">The scene of the frame.</param>
    /// <param name="item">The item held.</param>
    /// <param name="grip">The hand, in pixel edges of the body's cell.</param>
    /// <param name="direction">The way the business end points on the screen, right and down; it need not be a unit length.</param>
    /// <param name="reach">How much of its length shows, 1 for a tool pointing across the view and less when it points at or away from the viewer.</param>
    /// <param name="across">Where the head's own axis lands on the screen, per pixel of the head's width, or null to turn it square to the direction; a head that points at the viewer or away is drawn end on.</param>
    /// <param name="target">The cell, <see cref="CellWidth" /> by <see cref="CellHeight" />, whose body sits at <see cref="Margin" /> from the left and top.</param>
    /// <returns>Where the business end lands on the cell, in pixels from its left and top.</returns>
    public (float X, float Y) Paint(Scene s, string item, (float X, float Y) grip, (float X, float Y) direction, float reach, (float X, float Y)? across, Pixmap target)
    {
        (string family, int tier) = Family(item);
        float length = MathF.Sqrt((direction.X * direction.X) + (direction.Y * direction.Y));
        (float ax, float ay) = length < 0.01f ? (0.7071f, -0.7071f) : (direction.X / length, direction.Y / length);
        // A head is fixed on its shaft, so the side it stands out to turns with the shaft: the side that leads a stroke swung over and down ahead. A blade, the bit of a hoe and the foot of a watering can therefore come down toward the ground, and never change sides between two frames of one stroke.
        (float nx, float ny) = (-ay, ax);

        (float X, float Y)? facing = across;

        float k = Math.Clamp(reach, 0.45f, 1f);
        float ox = grip.X + Margin;
        float oy = grip.Y + Margin;
        (float X, float Y) At(float along, float across)
            => (ox + (ax * along * k) + (nx * across), oy + (ay * along * k) + (ny * across));

        Layer wood = new(CellWidth, CellHeight);
        Layer metal = new(CellWidth, CellHeight);
        Layer fine = new(CellWidth, CellHeight);
        Ramp haft = new(Rgba.Parse("7e4e2a"), Rgba.Parse("b07840"), Rgba.Parse("d8a866"), Rgba.Parse("3a2018"));
        (string light, string mid, string dark) = tiers[tier];
        Ramp steel = new(Rgba.Parse(dark), Rgba.Parse(mid), Rgba.Parse(light), Rgba.Mix(Rgba.Parse(dark), Ramp.Outline, 0.55f));
        int w = wood.Register(haft);
        int m = metal.Register(steel);

        void Shaft(float from, float to, int mat)
        {
            (float x0, float y0) = At(from, 0);
            (float x1, float y1) = At(to, 0);
            wood.Stroke(x0, y0, x1, y1, 1, (d, e) => mat);
        }

        void Plate(Layer layer, int mat, params (float Along, float Across)[] corners)
            => layer.Polygon([.. corners.Select(c => At(c.Along, c.Across))], mat);

        if (morsels.TryGetValue(item, out (string Light, string Mid, string Dark) food))
        {
            Shaft(-2f, 11f, w);
            int f = metal.Register(new Ramp(Rgba.Parse(food.Dark), Rgba.Parse(food.Mid), Rgba.Parse(food.Light), Rgba.Mix(Rgba.Parse(food.Dark), Ramp.Outline, 0.55f)));
            Plate(metal, f, (9.6f, -1.2f), (11f, -2.4f), (13f, -2.4f), (14.4f, -1.2f), (14.4f, 1.2f), (13f, 2.4f), (11f, 2.4f), (9.6f, 1.2f));
        }

        switch (family)
        {
            case "hoe":
                Shaft(-2f, 12f, w);

                if (facing is { } hoe)
                {
                    EndOn(metal, m, At(11.4f, 0f), hoe, 0.9f, 5.2f, 1.7f, 1.7f);
                }
                else
                {
                    Plate(metal, m, (10.4f, -1f), (12.6f, -1f), (12.6f, 5.2f), (10.4f, 5.2f));
                }

                break;
            case "axe":
                Shaft(-2f, 12f, w);

                if (facing is { } axe)
                {
                    EndOn(metal, m, At(10.8f, 0f), axe, 1.4f, 5f, 1.5f, 2.4f);
                }
                else
                {
                    Plate(metal, m, (9.4f, -1.2f), (12.4f, -1.2f), (12.4f, 0.2f), (13.6f, 5f), (8.2f, 5f), (9.4f, 0.2f));
                }

                break;
            case "pickaxe":
                Shaft(-2f, 12f, w);

                if (facing is { } pick)
                {
                    EndOn(metal, m, At(11.6f, 0f), pick, 1.6f, 5.4f, 2.1f, 0.7f);
                }
                else
                {
                    foreach (int side in new[] { -1, 1 })
                    {
                        Plate(metal, m, (11.4f, 0f), (12.6f, 0f), (12.6f, side * 2f), (11.8f, side * 4.4f), (9.8f, side * 5.4f), (10.4f, side * 3.6f), (10.8f, side * 2f));
                    }
                }

                break;
            case "sword" or "gladius" or "khopesh" or "obsidian_blade":
                Sword(family, tier, wood, metal, w, m, At, facing);
                break;
            case "spear":
                Shaft(-3f, 13f, w);
                Plate(metal, m, (12f, 0f), (13.8f, 2.4f), (19f, 0f), (13.8f, -2.4f));
                break;
            case "war_hammer":
                Shaft(-2f, 12f, w);

                if (facing is { } hammer)
                {
                    EndOn(metal, m, At(11.6f, 0f), hammer, 3.2f, 3.2f, 2.1f, 2.1f);
                }
                else
                {
                    Plate(metal, m, (10f, -3.2f), (13.2f, -3.2f), (13.2f, 3.2f), (10f, 3.2f));
                }

                break;
            case "net":
                Shaft(-2f, 10f, w);
                Net(fine, At);
                break;
            case "rod" or "rod_bare":
                Rod(fine, At, s, ax, family == "rod");
                break;
            case "watering_can":
                Can(wood, metal, fine, w, m, At, s, ax, facing);
                break;
        }

        metal.Commit(target, Rgba.Parse("2c2838"));
        wood.Commit(target, Rgba.Parse("3a2018"), true, family is not ("rod" or "rod_bare" or "net"));
        fine.Commit(target, null, false, false);
        return At(16f, 0f);
    }

    // A head seen along its own axis, from before the figure or behind it: a block on the shaft's end with the spike or blade running out toward the viewer (down) or away (up), shortened by the angle.
    private void EndOn(Layer metal, int mat, (float X, float Y) at, (float X, float Y) outward, float behind, float ahead, float baseHalf, float endHalf)
    {
        float up = outward.Y < 0f ? -1f : 1f;
        float foreshort = MathF.Abs(outward.Y);
        float near = -behind * foreshort;
        float far = ahead * foreshort;
        metal.Polygon(
        [
            (at.X - baseHalf, at.Y + (up * MathF.Min(near, -1.2f))),
            (at.X + baseHalf, at.Y + (up * MathF.Min(near, -1.2f))),
            (at.X + endHalf, at.Y + (up * MathF.Max(far, 0.9f))),
            (at.X - endHalf, at.Y + (up * MathF.Max(far, 0.9f))),
        ], mat);
    }

    private void Sword(string family, int tier, Layer wood, Layer metal, int w, int m, Func<float, float, (float X, float Y)> at, (float X, float Y)? facing)
    {
        Ramp blade = family switch
        {
            "gladius" => new Ramp(Rgba.Parse("68708c"), Rgba.Parse("b0bcd0"), Rgba.Parse("f4f8ff"), Rgba.Parse("2c3040")),
            "khopesh" => new Ramp(Rgba.Parse("9c482c"), Rgba.Parse("dc7840"), Rgba.Parse("ffd8a0"), Rgba.Parse("4a2418")),
            "obsidian_blade" => new Ramp(Rgba.Parse("2a1e3c"), Rgba.Parse("4c3a6c"), Rgba.Parse("9a84c8"), Rgba.Parse("140c20")),
            _ => default,
        };
        int bladeMat = family == "sword" ? m : metal.Register(blade);
        int guard = metal.Register(Ramp.From(family == "sword" && tier == 3 ? "ee5a48" : "f4c430"));
        (float x0, float y0) = at(-2f, 0f);
        (float x1, float y1) = at(1.5f, 0f);
        wood.Stroke(x0, y0, x1, y1, 1, (d, e) => w);

        if (facing is { } end)
        {
            EndOn(metal, guard, at(2f, 0f), end, 4f, 4f, 1.6f, 1.6f);
            metal.Polygon([at(2.8f, -1.2f), at(family == "khopesh" ? 12.6f : 12f, -1.2f), at(15f, 0f), at(family == "khopesh" ? 12.6f : 12f, 1.2f), at(2.8f, 1.2f)], bladeMat);

            if (family == "khopesh")
            {
                EndOn(metal, bladeMat, at(12.4f, 0f), end, 0.5f, 3.4f, 1.1f, 0.8f);
            }

            return;
        }

        metal.Polygon([at(1.2f, -3f), at(2.8f, -3f), at(2.8f, 3f), at(1.2f, 3f)], guard);

        if (family == "khopesh")
        {
            metal.Polygon([at(2.8f, -0.9f), at(9f, -1.3f), at(12.6f, -0.6f), at(13.2f, 2.6f), at(11.6f, 2.8f), at(10.8f, 0.9f), at(8f, 0.9f), at(2.8f, 0.9f)], bladeMat);
        }
        else
        {
            metal.Polygon([at(2.8f, -1.3f), at(12f, -1.3f), at(15f, 0f), at(12f, 1.3f), at(2.8f, 1.3f)], bladeMat);
        }
    }

    private void Rod(Layer fine, Func<float, float, (float X, float Y)> at, Scene s, float ax, bool tackled)
    {
        int tip = fine.Register(Ramp.Flat(Rgba.Parse("6c4428")));
        int reel = fine.Register(Ramp.Flat(Rgba.Parse("c4c8d4")));
        int cork = fine.Register(Ramp.Flat(Rgba.Parse("d8a866")));
        (float bx, float by) = at(-3f, 0f);
        (float cx, float cy) = at(3f, 0f);
        (float tx, float ty) = at(16f, 0f);
        fine.Stroke(bx, by, cx, cy, 1, (d, e) => cork);
        fine.Stroke(cx, cy, tx, ty, 1, (d, e) => tip);
        (float rx, float ry) = at(0.5f, 1.4f);
        fine.Set((int)MathF.Floor(rx), (int)MathF.Floor(ry), reel);

        if (tackled && s.Pose.Line > 0f)
        {
            Line(fine, s, tx, ty, ax);
        }
    }

    private void Line(Layer fine, Scene s, float tx, float ty, float ax)
    {
        int thread = fine.Register(Ramp.Flat(Rgba.Parse("ece8da")));
        int red = fine.Register(Ramp.Flat(Rgba.Parse("e0443c")));
        int white = fine.Register(Ramp.Flat(Rgba.Parse("fafaf2")));
        float forward = ax < -0.2f ? -1f : 1f;
        float water = s.Rig.FootY + Margin + 1.5f;
        tx = MathF.Min(tx, CellWidth - 2f);
        float drop = s.View == Facing.Side ? MathF.Max(5f, water - ty) * s.Pose.Line : 3f + (3f * s.Pose.Line);
        float endY = MathF.Min(CellHeight - 3f, ty + drop);
        float endX = MathF.Min(CellWidth - 2f, tx + (s.View == Facing.Side ? forward * 3f * s.Pose.Line : 0f));
        float bendX = ((tx + endX) / 2f) - (forward * 1.6f);
        float bendY = ((ty + endY) / 2f) + 1f;
        (int X, int Y) last = ((int)MathF.Floor(tx), (int)MathF.Floor(ty));

        for (int i = 1; i <= 40; i++)
        {
            float t = i / 40f;
            float u = 1f - t;
            int x = (int)MathF.Floor((u * u * tx) + (2f * u * t * bendX) + (t * t * endX));
            int y = (int)MathF.Floor((u * u * ty) + (2f * u * t * bendY) + (t * t * endY));

            if ((x, y) != last && !fine.Has(x, y) && y < (int)MathF.Floor(endY))
            {
                fine.Set(x, y, thread);
                last = (x, y);
            }
        }

        int fx = (int)MathF.Floor(endX);
        int fy = (int)MathF.Floor(endY);
        fine.Set(fx, fy, red);
        fine.Set(fx, fy + 1, white);
    }

    private void Net(Layer fine, Func<float, float, (float X, float Y)> at)
    {
        int rim = fine.Register(Ramp.Flat(Rgba.Parse("9a6a38")));
        int mesh = fine.Register(Ramp.Flat(Rgba.Parse("dde8f0")));
        (float cx, float cy) = at(13f, 0f);

        for (int y = (int)MathF.Floor(cy - 4f); y <= (int)MathF.Ceiling(cy + 4f); y++)
        {
            for (int x = (int)MathF.Floor(cx - 4f); x <= (int)MathF.Ceiling(cx + 4f); x++)
            {
                float d = MathF.Sqrt(((x + 0.5f - cx) * (x + 0.5f - cx)) + ((y + 0.5f - cy) * (y + 0.5f - cy)));

                if (d <= 3.6f && d > 2.6f)
                {
                    fine.Set(x, y, rim);
                }
                else if (d <= 2.6f && (x + y) % 2 == 0)
                {
                    fine.Set(x, y, mesh);
                }
            }
        }
    }

    private void Can(Layer wood, Layer metal, Layer fine, int w, int m, Func<float, float, (float X, float Y)> at, Scene s, float ax, (float X, float Y)? facing)
    {
        int spout = metal.Register(Ramp.Flat(Rgba.Parse("7c8498")));

        if (facing is { } end)
        {
            (float cx, float cy) = at(2f, 0f);
            metal.Polygon([(cx - 2.8f, cy - 2.4f), (cx + 2.8f, cy - 2.4f), (cx + 2.8f, cy + 2.4f), (cx - 2.8f, cy + 2.4f)], m);
            EndOn(metal, spout, (cx, cy), end, 0f, 4.5f, 0.9f, 0.7f);
            float top = end.Y > 0f ? cy - 3.6f : cy - 1.4f;
            float foot = end.Y > 0f ? cy - 2.4f : cy + 1.4f;
            wood.Stroke(cx - 1.5f, foot, cx - 1.5f, top, 1, (d, e) => w);
            wood.Stroke(cx - 1.5f, top, cx + 1.5f, top, 1, (d, e) => w);
            wood.Stroke(cx + 1.5f, top, cx + 1.5f, foot, 1, (d, e) => w);

            // The water leaves what is seen of the can: the end of the spout from the front, and from behind, where the can hides the spout, its outer side. There it is poured away from the viewer, so it falls close beside the can and does not arc out to the side.
            if (end.Y > 0f)
            {
                Drops(fine, s, (cx, cy + MathF.Max(4.5f * end.Y, 0.9f)), 0f);
            }
            else
            {
                float outward = ax < 0f ? -1f : 1f;
                Drops(fine, s, (cx + (2.5f * outward), cy), outward * 0.3f);
            }

            return;
        }

        metal.Polygon([at(-2f, -2.8f), at(5f, -2.8f), at(5f, 2.8f), at(-2f, 2.8f)], m);
        metal.Polygon([at(4.6f, 0.2f), at(9.8f, -1.6f), at(10.4f, -0.4f), at(5f, 2.6f)], spout);
        metal.Polygon([at(9.8f, -2.8f), at(11.2f, -2.8f), at(11.2f, 1f), at(9.8f, 1f)], spout);
        (float hx0, float hy0) = at(-1.2f, -3f);
        (float hx1, float hy1) = at(-1.2f, -5f);
        (float hx2, float hy2) = at(3f, -5f);
        (float hx3, float hy3) = at(3f, -3f);
        wood.Stroke(hx0, hy0, hx1, hy1, 1, (d, e) => w);
        wood.Stroke(hx1, hy1, hx2, hy2, 1, (d, e) => w);
        wood.Stroke(hx2, hy2, hx3, hy3, 1, (d, e) => w);

        Drops(fine, s, at(12f, -0.9f), MathF.Abs(ax) < 0.3f ? 0f : ax < 0f ? -1f : 1f);
    }

    private void Drops(Layer fine, Scene s, (float X, float Y) from, float forward)
    {
        int drops = (int)MathF.Round(6f * s.Pose.Pour);

        if (drops > 0)
        {
            int light = fine.Register(Ramp.Flat(Rgba.Parse("dff4ff")));
            int deep = fine.Register(Ramp.Flat(Rgba.Parse("6cb8f0")));
            (float ox, float oy) = from;

            for (int i = 1; i <= drops; i++)
            {
                int x = (int)MathF.Floor(ox + (forward * 1.3f * i));
                int y = (int)MathF.Floor(MathF.Min(s.Rig.FootY + Margin, oy + (0.3f * i * i)));
                fine.Set(x, y, i % 2 == 0 ? deep : light);

                if (i >= 3)
                {
                    fine.Set(x, y + 1, i % 2 == 0 ? light : deep);
                }
            }
        }
    }
}
