namespace Markwardt.TownSim;

/// <summary>Draws the neighbors hiding at hide and seek: a head over a bush or rock, or half a figure leaning out past a trunk or a wall, never wholly out of sight.</summary>
internal interface IHidingPeeks
{
    /// <summary>Gets where each hider drawn now can be seen, in pixels of the world, by villager.</summary>
    IReadOnlyDictionary<string, Rect2> Areas { get; }

    /// <summary>Forgets every picture of a hider, as when the map they stand on is put away.</summary>
    void Clear();

    /// <summary>Has whoever hides behind a tile give themselves away.</summary>
    /// <param name="cover">The tile of what they hide behind.</param>
    /// <param name="giggle">True for a giggle, false for a rustle of what hides them.</param>
    void Tell(Cell cover, bool giggle);

    /// <summary>Puts each hider of the map shown where they peek from.</summary>
    /// <param name="layer">Where things stand, sorted by how low on the screen they are.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map shown.</param>
    /// <param name="cover">Gets the picture of what a hider is behind, or null when it is not drawn.</param>
    /// <param name="dressed">Gets how a villager looks and the hat they wear.</param>
    /// <param name="delta">The seconds since the last call.</param>
    void Step(Node2D layer, GameState state, string map, Func<HiderState, Sprite2D?> cover, Func<string, (Appearance Look, string? Hat)> dressed, float delta);
}

/// <inheritdoc />
internal sealed class HidingPeeks(IArt art, ICharacterArt characters) : IHidingPeeks
{
    private readonly Dictionary<string, Peek> peeks = [];
    private readonly Dictionary<string, Rect2> areas = [];
    private readonly Dictionary<(Appearance Look, string? Hat), (ImageTexture Picture, int Head)> figures = [];
    private readonly Dictionary<Texture2D, Image?> pictures = [];
    // How much of a head shows over low cover, and of a figure beside tall cover, at their boldest and at their shyest.
    private readonly int over = 11;
    private readonly int overShy = 6;
    private readonly int past = 8;
    private readonly int pastShy = 5;
    // Room above the frame's head for a hat.
    private readonly int headroom = 8;
    private readonly CanvasItemMaterial unshaded = new() { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
    private Image? atlas;
    private float clock;

    /// <inheritdoc />
    public IReadOnlyDictionary<string, Rect2> Areas => areas;

    /// <inheritdoc />
    public void Clear()
    {
        peeks.Clear();
        areas.Clear();
        // The pictures they were measured against are made afresh with the map.
        pictures.Clear();
    }

    /// <inheritdoc />
    public void Tell(Cell cover, bool giggle)
    {
        foreach (Peek peek in peeks.Values.Where(peek => peek.Cover == cover))
        {
            if (giggle)
            {
                peek.Giggling = 1.8f;
            }
            else
            {
                peek.Rustling = 0.6f;
            }
        }
    }

    /// <inheritdoc />
    public void Step(Node2D layer, GameState state, string map, Func<HiderState, Sprite2D?> cover, Func<string, (Appearance Look, string? Hat)> dressed, float delta)
    {
        clock += delta;
        areas.Clear();

        foreach (string gone in peeks.Keys.Where(villager => !state.Seek.Hiders.Any(hider => hider.Villager == villager && Shown(state, map, hider))).ToList())
        {
            Still(peeks[gone]);
            peeks[gone].Node.QueueFree();
            peeks.Remove(gone);
        }

        foreach (HiderState hider in state.Seek.Hiders.Where(hider => Shown(state, map, hider)))
        {
            if (!peeks.TryGetValue(hider.Villager, out Peek? peek))
            {
                peeks[hider.Villager] = peek = Make(layer);
            }

            peek.Cover = hider.Cover;

            if (cover(hider) is not { } thing)
            {
                peek.Node.Visible = false;
                continue;
            }

            (Appearance look, string? hat) = dressed(hider.Villager);
            Place(peek, hider, thing, Figure(look, hat), delta);
            areas[hider.Villager] = new Rect2(peek.Node.Position + peek.Figure.Offset, peek.Figure.RegionRect.Size);
        }
    }

    private bool Shown(GameState state, string map, HiderState hider)
        => hider.Map == map && !hider.Found && state.Seek.Count <= 0;

    private Peek Make(Node2D layer)
    {
        Peek peek = new()
        {
            Node = new Node2D(),
            Figure = new Sprite2D { Centered = false, RegionEnabled = true },
            Leaves = new Sprite2D { Texture = art.Get("hide_leaves"), Centered = false },
            Bubble = new Sprite2D { Texture = art.Get("hide_giggle"), Centered = false, Material = unshaded, ZIndex = 20, Visible = false },
        };
        peek.Node.AddChild(peek.Figure);
        peek.Node.AddChild(peek.Leaves);
        peek.Node.AddChild(peek.Bubble);
        layer.AddChild(peek.Node);
        return peek;
    }

    private void Place(Peek peek, HiderState hider, Sprite2D thing, (ImageTexture Picture, int Head) figure, float delta)
    {
        Still(peek);
        peek.Giggling = MathF.Max(0, peek.Giggling - delta);
        peek.Rustling = MathF.Max(0, peek.Rustling - delta);

        // Mostly bold, with a quick duck every few seconds, each to their own time.
        float turn = (clock + (hider.Villager.Length * 0.7f)) % 3.6f;
        bool shy = turn > 2.8f && peek.Giggling <= 0;
        Vector2 size = thing.Texture.GetSize();
        Vector2 corner = thing.Position + thing.Offset - (thing.Centered ? size / 2 : Vector2.Zero);
        float centre = (hider.Cover.X * 16) + (hider.Place == "bush" ? 16 : 8);
        float foot = (hider.Cover.Y + 1) * 16;
        Vector2 at;

        peek.Figure.Texture = figure.Picture;

        if (hider.Side == 0)
        {
            float top = corner.Y + Top(thing.Texture, (int)(centre - corner.X));
            int shown = shy ? overShy : over;
            // A few rows more than show reach down behind the cover, so that no gap opens between them.
            peek.Figure.RegionRect = new Rect2(0, figure.Head, 16, shown + 3);
            at = new Vector2(centre - 8, top - shown);
            peek.Node.Position = new Vector2(centre, thing.Position.Y - 0.5f);
            peek.Leaves.Position = new Vector2(centre - 8, top - 4) - peek.Node.Position;
        }
        else
        {
            float feet = foot - 3;
            float edge = corner.X + Edge(thing.Texture, hider.Side, (int)(feet - 16 - corner.Y), (int)(feet - 6 - corner.Y));
            int width = shy ? pastShy : past;
            int height = headroom + 31 - figure.Head;
            peek.Figure.RegionRect = new Rect2(hider.Side < 0 ? 2 : 14 - width, figure.Head, width, height);
            at = new Vector2(hider.Side < 0 ? edge - width + 1 : edge - 1, feet - height + 1);
            peek.Node.Position = new Vector2(at.X, thing.Position.Y + 0.5f);
            peek.Leaves.Position = new Vector2(hider.Side < 0 ? at.X - 5 : at.X - 3, feet - 6) - peek.Node.Position;
        }

        peek.Figure.Offset = at - peek.Node.Position;
        peek.Node.Visible = true;
        peek.Bubble.Visible = peek.Giggling > 0;
        peek.Bubble.Position = at + new Vector2(hider.Side < 0 ? -8 : hider.Side > 0 ? 0 : 6, -12 - ((int)(clock * 6) % 2)) - peek.Node.Position;

        if (peek.Rustling > 0)
        {
            peek.Shaken = thing;
            peek.Shake = new Vector2((int)(clock * 24) % 2 == 0 ? 1 : -1, 0);
            thing.Offset += peek.Shake;
        }

        peek.Leaves.FlipH = peek.Rustling > 0 && (int)(clock * 12) % 2 == 0;
    }

    private void Still(Peek peek)
    {
        if (peek.Shaken is { } thing && GodotObject.IsInstanceValid(thing))
        {
            thing.Offset -= peek.Shake;
        }

        peek.Shaken = null;
    }

    // A villager standing and facing out, with their hat on, on a frame with room for it.
    private (ImageTexture Picture, int Head) Figure(Appearance look, string? hat)
    {
        if (!figures.TryGetValue((look, hat), out (ImageTexture Picture, int Head) made))
        {
            characters.Strip(look with { HeadCover = Hats.Cover(hat) }, "idle", out CharacterStrip idle);
            Image sheet = Image.CreateFromData(idle.Frames * 16, 4 * 32, false, Image.Format.Rgba8, idle.Pixels);
            Image picture = Image.CreateEmpty(16, headroom + 32, false, Image.Format.Rgba8);
            picture.BlitRect(sheet, new Rect2I(0, (int)Direction.Down * 32, 16, 32), new Vector2I(0, headroom));
            FrameAnchors anchors = idle.Anchors[(int)Direction.Down * idle.Frames];

            if (hat is not null)
            {
                Rect2 region = art.Region("hat_" + hat);

                if (atlas is null)
                {
                    atlas = art.Sheet.GetImage();
                    atlas.Convert(Image.Format.Rgba8);
                }

                picture.BlendRect(atlas, new Rect2I((int)region.Position.X + ((int)Direction.Down * 16), (int)region.Position.Y, 16, 20), new Vector2I(anchors.HeadX - 8, anchors.HeadY + headroom - 7));
            }

            int head = picture.GetUsedRect().Position.Y;
            figures[(look, hat)] = made = (ImageTexture.CreateFromImage(picture), head);
        }

        return made;
    }

    private Image? Picture(Texture2D texture)
    {
        if (!pictures.TryGetValue(texture, out Image? image))
        {
            pictures[texture] = image = texture.GetImage();
        }

        return image;
    }

    // The first row of a picture with anything painted near a column.
    private int Top(Texture2D texture, int column)
    {
        if (Picture(texture) is not { } image)
        {
            return 0;
        }

        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = Math.Max(0, column - 4); x < Math.Min(image.GetWidth(), column + 4); x++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    return y;
                }
            }
        }

        return 0;
    }

    // How far to one side a picture is painted across some rows: its left edge, or the column just past its right one.
    private int Edge(Texture2D texture, int side, int from, int to)
    {
        int width = (int)texture.GetSize().X;

        if (Picture(texture) is not { } image)
        {
            return side < 0 ? 0 : width;
        }

        int edge = side < 0 ? width : 0;

        for (int y = Math.Max(0, from); y <= Math.Min(image.GetHeight() - 1, to); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    edge = side < 0 ? Math.Min(edge, x) : Math.Max(edge, x + 1);
                }
            }
        }

        return edge;
    }

    private sealed class Peek
    {
        public required Node2D Node { get; init; }

        public required Sprite2D Figure { get; init; }

        public required Sprite2D Leaves { get; init; }

        public required Sprite2D Bubble { get; init; }

        public Cell Cover { get; set; }

        public float Giggling { get; set; }

        public float Rustling { get; set; }

        public Sprite2D? Shaken { get; set; }

        public Vector2 Shake { get; set; }
    }
}
