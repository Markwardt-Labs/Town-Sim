namespace Markwardt.TownSim;

/// <summary>A character on screen: its shadow, body, held tool, hat, name and what it says.</summary>
internal sealed partial class ActorSprite : Node2D
{
    private readonly IArt art;
    private readonly ICharacterArt characters;
    private readonly Appearance look;
    private readonly Sprite2D horse;
    private readonly Sprite2D toolBehind;
    private readonly Sprite2D body;
    private readonly Sprite2D toolInFront;
    private readonly Sprite2D hat;
    private readonly Sprite2D gesture;
    private readonly Sprite2D ripple;
    private readonly Rect2 mount;
    private readonly Label label = new();
    private readonly Label bubble = new();
    private string? hatWorn;
    private string? dye;
    private Color tint = Colors.White;
    private Direction facing;
    private Vector2 moved;
    private bool placed;
    private float horseStep;
    private string current = "";
    private string lead = "";
    private float leadLeft;
    private string? stripDye;
    private string? stripped;
    private Texture2D? strip;
    private CharacterStrip? data;
    private float elapsed;
    private float duration;
    private float phase;
    private float lastSeconds;
    private int lastSwings;
    private float lastInvulnerable;
    private float hurtLeft;

    /// <summary>Makes a character.</summary>
    /// <param name="art">The sprites.</param>
    /// <param name="characters">The pictures of characters.</param>
    /// <param name="look">How the character looks.</param>
    public ActorSprite(IArt art, ICharacterArt characters, Appearance look)
    {
        this.art = art;
        this.characters = characters;
        this.look = look;
        mount = art.Region("horse");
        horse = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-16, -31), Visible = false };
        toolBehind = new Sprite2D { Centered = false, Visible = false };
        body = new Sprite2D { RegionEnabled = true, Centered = false, Offset = new Vector2(-8, -31) };
        toolInFront = new Sprite2D { Centered = false, Visible = false };
        hat = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Visible = false };
        AddChild(new Sprite2D { Texture = art.Get("shadow"), Position = new Vector2(0, -1) });
        AddChild(horse);
        AddChild(toolBehind);
        AddChild(body);
        AddChild(toolInFront);
        AddChild(hat);
        Style(label, 6, Colors.White);
        label.Position = new Vector2(-40, -48);
        Style(bubble, 6, new Color(1, 0.97f, 0.8f));
        bubble.Position = new Vector2(-48, -66);
        bubble.Size = new Vector2(96, 18);
        bubble.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        bubble.VerticalAlignment = VerticalAlignment.Bottom;
        bubble.GrowVertical = Control.GrowDirection.Begin;
        AddChild(label);
        AddChild(bubble);
        gesture = new Sprite2D { ZIndex = 21, Visible = false };
        AddChild(gesture);
        ripple = new Sprite2D { Texture = art.Get("soak_ripple"), Position = new Vector2(0, -3), ZIndex = 1, Visible = false };
        AddChild(ripple);
    }

    /// <summary>Gets the name of the animation being played.</summary>
    public string Animation => current;

    /// <summary>Plays an animation now, whatever the character is doing, until something else is asked for.</summary>
    /// <param name="animation">The animation.</param>
    /// <param name="seconds">How long a movement that plays once takes.</param>
    public void Play(string animation, float seconds)
    {
        Start(animation, seconds);
        Show();
    }

    /// <summary>Places the character and what it says; call before animating.</summary>
    /// <param name="target">The position of the feet in pixels.</param>
    /// <param name="direction">The way faced.</param>
    /// <param name="name">The name over the head, or empty.</param>
    /// <param name="saying">The speech bubble, or empty.</param>
    /// <param name="delta">The time passed.</param>
    public void Pose(Vector2 target, Direction direction, string name, string saying, float delta)
    {
        // Positions that arrive a few times a second are smoothed; a jump to somewhere else is not.
        Vector2 before = Position;
        Position = !placed || Position.DistanceTo(target) > 40 ? target : Position.Lerp(target, MathF.Min(1, delta * 20));
        moved = placed && before.DistanceTo(Position) < 40 ? Position - before : Vector2.Zero;
        placed = true;
        facing = direction;

        if (label.Text != name)
        {
            label.Text = name;
        }

        if (bubble.Text != saying)
        {
            bubble.Text = saying;
        }
    }

    /// <summary>Puts a hat on them or takes it off.</summary>
    /// <param name="worn">The hat's item, or null for none.</param>
    public void Wear(string? worn)
        => hatWorn = worn;

    /// <summary>Dyes their clothes, or gives them back as they came.</summary>
    /// <param name="color">The colour, or null for none.</param>
    public void Dress(Color? color)
        => dye = color?.ToHtml(false);

    /// <summary>Shows a gesture over their head or takes it away.</summary>
    /// <param name="icon">The gesture's picture, or null for none.</param>
    public void Gesture(Texture2D? icon)
    {
        gesture.Visible = icon is not null;
        gesture.Texture = icon;
    }

    /// <summary>Tints the character, as a hit flashes it.</summary>
    /// <param name="color">The tint.</param>
    public void Tint(Color color)
        => tint = color;

    /// <summary>Plays what they are doing and shows all of them; call after posing.</summary>
    /// <param name="status">What they are doing.</param>
    /// <param name="invulnerable">The seconds they cannot be hurt again, whose jump up is a hit.</param>
    /// <param name="delta">The time passed.</param>
    public void Animate(ActorStatus status, float invulnerable, float delta)
    {
        if (invulnerable > lastInvulnerable + 0.5f && invulnerable <= 1.05f)
        {
            hurtLeft = 0.3f;
        }

        lastInvulnerable = invulnerable;
        hurtLeft = MathF.Max(0, hurtLeft - delta);
        status = hurtLeft > 0 ? status with { Hurt = true, Seconds = hurtLeft } : status;
        string wanted = status.Animation;

        if (leadLeft > 0 && wanted == "wait")
        {
            leadLeft -= delta;
            wanted = lead;
        }
        else if (wanted == "wait" && current is not "wait" and not "cast")
        {
            lead = "cast";
            leadLeft = 0.4f;
            wanted = lead;
            Start(wanted, leadLeft);
        }
        else if (wanted != "wait")
        {
            leadLeft = 0;
        }

        bool again = data is { Info.Loops: false } && wanted == current && (status.Swings != lastSwings || status.Seconds > lastSeconds + 0.02f);

        if (wanted != current || again)
        {
            Start(wanted, status.Seconds);
        }

        lastSeconds = status.Seconds;
        lastSwings = status.Swings;
        Advance(status, delta);
        Show(status);
    }

    private void Start(string animation, float seconds)
    {
        Fetch(animation);
        current = data!.Info.Name;
        elapsed = 0;
        phase = 0;
        duration = seconds > 0.05f ? seconds : data.Info.Frames / data.Info.Fps;
    }

    private void Fetch(string animation)
    {
        if (strip is null || stripped != animation || stripDye != dye)
        {
            strip = characters.Strip(look, animation, out CharacterStrip painted, dye);
            data = painted;
            stripped = animation;
            stripDye = dye;
        }
    }

    private void Advance(ActorStatus status, float delta)
    {
        elapsed += delta;
        horseStep = status.Moving ? horseStep + (delta * 7) : 0;

        if (data is null)
        {
            return;
        }

        if (!data.Info.Loops)
        {
            phase = MathF.Min(data.Frames - 0.001f, elapsed / duration * data.Frames);
        }
        else if (current is "walk" or "swim")
        {
            // A step lasts as far as the feet carry it, so a slow walk does not skate.
            phase += moved.Length() > 0.01f ? moved.Length() / 7.5f : status.Moving ? delta * data.Info.Fps * 0.5f : 0;
        }
        else if (current == "ride")
        {
            phase += status.Moving ? delta * data.Info.Fps : 0;
        }
        else
        {
            phase += delta * data.Info.Fps;
        }
    }

    private void Show(ActorStatus status = default)
    {
        Fetch(current);
        CharacterStrip painted = data!;
        int frame = (int)phase % painted.Frames;
        bool lying = current is "down" or "sleep";
        Direction view = lying ? Direction.Down : facing;
        FrameAnchors anchors = painted.Anchors[((int)view * painted.Frames) + frame];
        bool mounted = current == "ride";
        float rise = mounted ? 9 : 0;

        body.Texture = strip;
        body.RegionRect = new Rect2(frame * 16, (int)view * 32, 16, 32);

        // A knocked out or sleeping figure is painted standing and laid on its side, head to the left, about the middle of its cell.
        body.Offset = lying ? new Vector2(-8, -16) : new Vector2(-8, -31 - rise);
        body.Position = lying ? new Vector2(0, -8) : Vector2.Zero;
        body.RotationDegrees = lying ? -90 : 0;
        body.Modulate = tint;
        horse.Visible = mounted;
        ripple.Visible = current is "soak" or "swim";

        if (mounted)
        {
            horse.RegionRect = new Rect2(mount.Position + new Vector2((int)horseStep % 2 * 32, (int)facing * 32), new Vector2(32, 32));
        }

        PlaceTool(status.Held, anchors, rise);
        PlaceHat(anchors, rise);
        PlaceLabels(painted, lying ? -11 : rise);
    }

    private void PlaceTool(string? held, FrameAnchors anchors, float rise)
    {
        toolBehind.Visible = false;
        toolInFront.Visible = false;

        if (held is null || !anchors.ToolVisible || !art.Has("item_" + held))
        {
            return;
        }

        ToolPlacement placement = characters.Place(anchors, held);
        Sprite2D tool = anchors.ToolBehind ? toolBehind : toolInFront;
        tool.Visible = true;
        tool.Texture = art.Get("item_" + held);
        tool.Offset = placement.Offset;
        tool.Position = placement.Hand + new Vector2(-8, -31 - rise);
        tool.RotationDegrees = placement.Degrees;
        tool.Modulate = tint;
    }

    private void PlaceHat(FrameAnchors anchors, float rise)
    {
        hat.Visible = hatWorn is not null && current is not ("down" or "sleep");

        if (!hat.Visible)
        {
            return;
        }

        // The hat is drawn with its skull line on row 7 of its own picture.
        hat.RegionRect = new Rect2(art.Region("hat_" + hatWorn).Position + new Vector2((int)facing * 16, 0), new Vector2(16, 20));
        hat.Position = new Vector2(anchors.HeadX - 16, anchors.HeadY - 38 - rise);
        hat.Modulate = tint;
    }

    private void PlaceLabels(CharacterStrip painted, float rise)
    {
        FrameAnchors top = painted.Anchors[(int)facing * painted.Frames];
        float y = top.HeadY - 31 - rise - (hat.Visible ? 21 : 15);
        label.Position = new Vector2(-40, y);
        bubble.Position = new Vector2(-48, y - 21);
        gesture.Position = new Vector2(0, y - 9);
        ripple.Position = new Vector2(0, current == "swim" ? -7 : -3);
    }

    private void Style(Label text, int size, Color color)
    {
        text.Size = new Vector2(80, 10);
        text.HorizontalAlignment = HorizontalAlignment.Center;
        text.ZIndex = 20;
        text.LabelSettings = new LabelSettings { FontSize = size, FontColor = color, OutlineSize = 3, OutlineColor = new Color(0.1f, 0.07f, 0.1f) };
    }
}
