namespace Markwardt.TownSim;

/// <summary>A character shown animated, turning about on the spot, at the size they have in the game (one art pixel to one world pixel, over grass), for a screen where someone chooses how they look.</summary>
internal sealed partial class CharacterPreview(ScreenServices services) : Control
{
    private readonly int[] order = [(int)Direction.Down, (int)Direction.Right, (int)Direction.Up, (int)Direction.Left];
    private float time;
    private float turned;
    private string animation = "idle";

    /// <summary>Gets or sets how the character looks.</summary>
    public Appearance Look { get; set; } = Appearances.Plain;

    /// <summary>Gets or sets the animation played; one the painter does not know shows the character standing.</summary>
    public string Animation
    {
        get => animation;
        set
        {
            animation = value;
            time = 0;
        }
    }

    /// <summary>Gets or sets the hat they wear, or null for none.</summary>
    public string? Hat { get; set; }

    /// <summary>Gets the tool or weapon held in the animation being shown, which is drawn as the game draws it, or null when the animation holds none.</summary>
    public string? Tool
        => Animation switch
        {
            "hoe" => "hoe",
            "water" => "watering_can",
            "axe" => "axe",
            "pickaxe" => "pickaxe",
            "slash_a" or "slash_b" => "sword",
            "thrust" => "spear",
            "hammer" => "war_hammer",
            "bow" => "bow",
            "net" => "net",
            "cast" or "wait" or "reel" => "rod",
            _ => null,
        };

    /// <summary>Gets or sets the way they face.</summary>
    public Direction Facing { get; set; } = Direction.Down;

    /// <summary>Gets or sets a value indicating whether they turn through the four directions by themselves.</summary>
    public bool Turning { get; set; } = true;

    /// <summary>Gets the frame of the animation being shown.</summary>
    public int Frame { get; private set; }

    /// <summary>Gets how many frames the animation being shown has.</summary>
    public int Frames { get; private set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(80, 48);
        TextureFilter = TextureFilterEnum.Nearest;
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = true;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        time += (float)delta;

        if (Turning)
        {
            turned += (float)delta;
            Facing = (Direction)order[(int)(turned / 1.6f) % order.Length];
        }

        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        Texture2D strip = services.Characters.Strip(Look, Animation, out CharacterStrip data);
        Frames = data.Frames;
        float cycle = data.Info.Loops ? data.Frames : data.Frames + MathF.Max(1, data.Info.Fps * 0.7f);
        int step = (int)(time * data.Info.Fps % cycle);
        Frame = Math.Min(step, data.Frames - 1);

        Vector2 origin = new(MathF.Floor((Size.X - 16) / 2), MathF.Floor((Size.Y - 32) / 2));
        Ground();
        DrawSetTransform(origin + new Vector2(8, 30.5f), 0, new Vector2(1, 0.3f));
        DrawCircle(Vector2.Zero, 6.5f, new Color(0, 0, 0, 0.28f));
        DrawSetTransform(Vector2.Zero, 0, Vector2.One);

        FrameAnchors anchors = data.Anchors[((int)Facing * data.Frames) + Frame];
        string current = data.Info.Name;
        bool lying = current is "down" or "sleep";

        // A diver floats a little clear of their shadow, as in the game.
        origin.Y -= current == "swim" ? 3 : 0;

        if (anchors.ToolBehind)
        {
            Held(anchors, origin, data);
        }

        DrawTextureRectRegion(strip, new Rect2(origin, new Vector2(16, 32)), new Rect2(Frame * 16, (int)Facing * 32, 16, 32));

        if (!anchors.ToolBehind)
        {
            Held(anchors, origin, data);
        }

        if (current == "soak" && services.Art.Has("soak_ripple"))
        {
            Texture2D ripple = services.Art.Get("soak_ripple");
            DrawTexture(ripple, origin + new Vector2(8, 28) - (ripple.GetSize() / 2));
        }

        if (Hat is { } hat && !lying && services.Art.Has("hat_" + hat))
        {
            Rect2 region = services.Art.Region("hat_" + hat);
            DrawTextureRectRegion(services.Art.Sheet, new Rect2(origin + new Vector2(anchors.HeadX - 8, anchors.HeadY - 7), new Vector2(16, 20)), new Rect2(region.Position + new Vector2((int)Facing * 16, 0), new Vector2(16, 20)));
        }
    }

    private void Ground()
    {
        if (!services.Art.Has("grass0"))
        {
            return;
        }

        Texture2D tile = services.Art.Get("grass0");

        for (int y = 0; y < Size.Y; y += 16)
        {
            for (int x = 0; x < Size.X; x += 16)
            {
                DrawTexture(tile, new Vector2(x, y));
            }
        }
    }

    private void Held(FrameAnchors anchors, Vector2 origin, CharacterStrip data)
    {
        if (Tool is not { } item || !anchors.ToolVisible)
        {
            return;
        }

        // The same two ways the game draws a held item: a prop from the tool sheet, whose cell holds the body's cell in from its left and top edge, or the item's icon at half size.
        if (services.Characters.Tool(Look, Animation, item) is { } props)
        {
            DrawTextureRectRegion(props, new Rect2(origin - (Vector2.One * ((data.ToolWidth - 16) / 2)), new Vector2(data.ToolWidth, data.ToolHeight)), new Rect2((Frame * data.ToolWidth), (int)Facing * data.ToolHeight, data.ToolWidth, data.ToolHeight));
        }
        else if (services.Art.Has("item_" + item))
        {
            ToolPlacement placement = services.Characters.Place(anchors, item);
            DrawSetTransform(origin + placement.Hand, 0, new Vector2(0.5f, 0.5f));
            DrawTexture(services.Art.Get("item_" + item), placement.Offset);
            DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        }
    }
}
