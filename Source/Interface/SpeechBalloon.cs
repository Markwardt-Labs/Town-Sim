namespace Markwardt.TownSim;

/// <summary>A speech balloon on the screen: a speaker's name, their words wrapped into the balloon, and a tail to their head.</summary>
internal sealed partial class SpeechBalloon : Control
{
    private readonly IBubbleLayout layout;
    private readonly Font text;
    private readonly Font bold;
    private readonly IArt art;
    private int size;
    private readonly StyleBoxTexture body;
    private readonly Texture2D tail;
    private readonly Color ink = new(0.24f, 0.13f, 0.1f);
    private readonly Color tag = new(0.62f, 0.34f, 0.12f);
    private List<string> rows = [];
    private BubblePlace place;
    private float clock;

    /// <summary>Makes a balloon.</summary>
    /// <param name="art">The sprites and fonts.</param>
    /// <param name="layout">The sums of balloons.</param>
    public SpeechBalloon(IArt art, IBubbleLayout layout)
    {
        this.layout = layout;
        this.art = art;
        text = art.Lettering(7);
        bold = art.Emphasis;
        size = art.TextSize;
        tail = art.Get("ui_bubble_tail");
        body = new StyleBoxTexture { Texture = art.Sheet, RegionRect = art.Region("ui_bubble") };
        body.SetTextureMarginAll(3);
        MouseFilter = MouseFilterEnum.Ignore;
        Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
    }

    /// <summary>Gets the words in the balloon.</summary>
    public string Words { get; private set; } = "";

    /// <summary>Gets the name of the one speaking, shown over the words.</summary>
    public string Speaker { get; private set; } = "";

    /// <summary>Gets the rows the words were wrapped into.</summary>
    public IReadOnlyList<string> Rows => rows;

    /// <summary>Gets or sets a value indicating whether the speaker waits for the player to move on, which a small mark under the balloon says.</summary>
    public bool More { get; set; }

    /// <summary>Gets where the balloon was put.</summary>
    public BubblePlace Place => place;

    /// <summary>Sets what is said and by whom, and works out how big the balloon is.</summary>
    /// <param name="words">The words.</param>
    /// <param name="name">The name of the speaker, or nothing.</param>
    public void Say(string words, string name)
    {
        if (words == Words && name == Speaker && size == art.TextSize)
        {
            return;
        }

        (Words, Speaker, size) = (words, name, art.TextSize);
        rows = [.. layout.Wrap(words, Measure, size / 8f)];
        Vector2 across = layout.Size(rows, Measure, name.Length > 0 ? bold.GetStringSize(name, HorizontalAlignment.Left, -1, size).X : 0);
        Size = new Vector2(across.X, ((rows.Count + (name.Length > 0 ? 1 : 0)) * LineHeight) + (layout.MarginY * 2));
        QueueRedraw();
    }

    /// <summary>Puts the balloon over a speaker's head, in from the edges of the screen.</summary>
    /// <param name="head">The point over the head.</param>
    /// <param name="feet">The point under the feet.</param>
    /// <param name="screen">The part of the screen it may use.</param>
    /// <param name="listener">The figure of whoever is spoken to, to be left in view; empty for nobody.</param>
    public void Put(Vector2 head, Vector2 feet, Rect2 screen, Rect2 listener = default)
    {
        place = layout.Place(Size, head, feet, screen, listener);
        Position = place.Box.Position;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        clock += (float)delta;

        if (More)
        {
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        body.Draw(GetCanvasItem(), new Rect2(Vector2.Zero, Size));
        float tailX = place.TailX - Position.X;

        if (place.Below)
        {
            DrawTextureRect(tail, new Rect2(tailX - 2, 2, 5, -5), false);
        }
        else
        {
            DrawTexture(tail, new Vector2(tailX - 2, Size.Y - 2));
        }

        float top = layout.MarginY;

        if (Speaker.Length > 0)
        {
            DrawString(bold, new Vector2(layout.MarginX, top + ((LineHeight - bold.GetHeight(size)) / 2) + bold.GetAscent(size)), Speaker, HorizontalAlignment.Left, -1, size, tag);
            top += LineHeight;
        }

        foreach (string row in rows)
        {
            DrawString(text, new Vector2(layout.MarginX, top + ((LineHeight - text.GetHeight(size)) / 2) + text.GetAscent(size)), row, HorizontalAlignment.Left, -1, size, ink);
            top += LineHeight;
        }

        if (More && (int)(clock * 2.5f) % 2 == 0)
        {
            float x = Size.X - 13;
            float y = Size.Y - 2;
            DrawColoredPolygon([new Vector2(x - 1, y - 1), new Vector2(x + 7, y - 1), new Vector2(x + 3, y + 4)], new Color(0.06f, 0.1f, 0.17f));
            DrawColoredPolygon([new Vector2(x + 1, y), new Vector2(x + 5, y), new Vector2(x + 3, y + 2)], new Color(0.98f, 0.8f, 0.32f));
        }
    }

    private float LineHeight => layout.LineHeight * size / 8;

    private float Measure(string row)
        => text.GetStringSize(row, HorizontalAlignment.Left, -1, size).X;
}
