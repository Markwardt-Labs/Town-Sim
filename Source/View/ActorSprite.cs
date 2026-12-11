namespace Markwardt.TownSim;

/// <summary>A walking character: its shadow, sheet, name and what it says.</summary>
internal sealed partial class ActorSprite : Node2D
{
    private readonly Rect2 sheet;
    private readonly Sprite2D body;
    private readonly Sprite2D horse;
    private readonly Sprite2D hat;
    private readonly Sprite2D outfit;
    private readonly Rect2 overlay;
    private readonly Sprite2D gesture;
    private readonly Sprite2D ripple;
    private readonly IArt art;
    private readonly Rect2 mount;
    private readonly Label label = new();
    private readonly Label bubble = new();
    private float walked;
    private bool placed;

    /// <summary>Makes a character.</summary>
    /// <param name="art">The sprites.</param>
    /// <param name="sprite">The walk sheet.</param>
    public ActorSprite(IArt art, string sprite)
    {
        this.art = art;
        sheet = art.Region(sprite);
        mount = art.Region("horse");
        horse = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-16, -31), Visible = false };
        body = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-8, -23) };
        AddChild(new Sprite2D { Texture = art.Get("shadow"), Position = new Vector2(0, -1) });
        AddChild(horse);
        AddChild(body);

        // Only a farmer's clothes can be dyed: the overlay holds just their shirt, in shades of grey that the dye multiplies.
        overlay = sprite.StartsWith("char_player", StringComparison.Ordinal) ? art.Region("outfit_" + sprite["char_".Length..]) : default;
        outfit = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Visible = false };
        body.AddChild(outfit);

        // A child of the body, so it tips over and flashes along with it.
        hat = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Visible = false };
        body.AddChild(hat);
        Style(label, 6, Colors.White);
        label.Position = new Vector2(-40, -34);
        Style(bubble, 6, new Color(1, 0.97f, 0.8f));
        bubble.Position = new Vector2(-48, -52);
        bubble.Size = new Vector2(96, 18);
        bubble.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        bubble.VerticalAlignment = VerticalAlignment.Bottom;
        bubble.GrowVertical = Control.GrowDirection.Begin;
        AddChild(label);
        AddChild(bubble);
        gesture = new Sprite2D { ZIndex = 21, Visible = false };
        AddChild(gesture);
        ripple = new Sprite2D { Texture = art.Get("soak_ripple"), Position = new Vector2(0, -3), ZIndex = 1, Visible = false };
        body.AddChild(ripple);
    }

    /// <summary>Shows the character as it is now.</summary>
    /// <param name="target">The position of the feet in pixels.</param>
    /// <param name="facing">The way faced.</param>
    /// <param name="moving">Whether walking.</param>
    /// <param name="name">The name over the head, or empty.</param>
    /// <param name="saying">The speech bubble, or empty.</param>
    /// <param name="delta">The time passed.</param>
    public void Pose(Vector2 target, Direction facing, bool moving, string name, string saying, float delta)
    {
        // Positions that arrive a few times a second are smoothed; a jump to somewhere else is not.
        Position = !placed || Position.DistanceTo(target) > 40 ? target : Position.Lerp(target, MathF.Min(1, delta * 20));
        placed = true;
        walked = moving ? walked + (delta * 7) : 0;
        body.RegionRect = new Rect2(sheet.Position + new Vector2((int)walked % 4 * 16, (int)facing * 24), new Vector2(16, 24));

        Fit();

        if (label.Text != name)
        {
            label.Text = name;
        }

        if (bubble.Text != saying)
        {
            bubble.Text = saying;
        }
    }

    /// <summary>Puts a horse under them or takes it away; call after posing.</summary>
    /// <param name="mounted">Whether they are riding.</param>
    /// <param name="facing">The way they face.</param>
    public void Ride(bool mounted, Direction facing)
    {
        horse.Visible = mounted;
        body.Offset = new Vector2(-8, mounted ? -32 : -23);
        label.Position = new Vector2(-40, mounted ? -43 : -34);
        bubble.Position = new Vector2(-48, mounted ? -61 : -52);

        if (mounted)
        {
            // The rider sits still while the horse steps.
            horse.RegionRect = new Rect2(mount.Position + new Vector2((int)walked % 2 * 32, (int)facing * 32), new Vector2(32, 32));
            body.RegionRect = new Rect2(sheet.Position + new Vector2(0, (int)facing * 24), new Vector2(16, 24));
        }

        Fit();
    }

    /// <summary>Sinks them to the shoulders in the water of a pool, or lifts them out; call after riding.</summary>
    /// <param name="soaking">Whether they are in a pool.</param>
    public void Soak(bool soaking)
    {
        ripple.Visible = soaking;

        if (!soaking)
        {
            return;
        }

        // Only head and shoulders show above the water, and a ripple covers where the body ends.
        body.RegionRect = new Rect2(body.RegionRect.Position, new Vector2(16, 15));
        body.Offset = new Vector2(-8, -14);
        label.Position = new Vector2(-40, -25);
        bubble.Position = new Vector2(-48, -43);
        Fit();
    }

    /// <summary>Dyes their clothes, or gives them back as they came; call after posing and riding.</summary>
    /// <param name="tint">The colour, or null for none.</param>
    public void Dress(Color? tint)
    {
        outfit.Visible = tint is not null && overlay.Size != default;

        if (tint is { } colour)
        {
            outfit.Modulate = colour;
            Fit();
        }
    }

    /// <summary>Tips the character over or tints it.</summary>
    /// <param name="down">Whether knocked out.</param>
    /// <param name="tint">The tint.</param>
    public void Look(bool down, Color tint)
    {
        body.Rotation = down ? MathF.PI / 2 : 0;
        body.Position = down ? new Vector2(-12, -6) : Vector2.Zero;
        body.Modulate = tint;
    }

    /// <summary>Shows a gesture over their head or takes it away; call after riding.</summary>
    /// <param name="icon">The gesture's picture, or null for none.</param>
    public void Gesture(Texture2D? icon)
    {
        gesture.Visible = icon is not null;
        gesture.Texture = icon;
        gesture.Position = new Vector2(0, label.Position.Y - 6);
    }

    /// <summary>Puts a hat on them or takes it off; call after posing and riding.</summary>
    /// <param name="worn">The hat's item, or null for none.</param>
    public void Wear(string? worn)
    {
        hat.Visible = worn is not null;

        if (worn is null)
        {
            return;
        }

        // The hat has a frame for each way faced, and dips with the head on every other step.
        int frame = (int)(body.RegionRect.Position.X - sheet.Position.X) / 16;
        int facing = (int)(body.RegionRect.Position.Y - sheet.Position.Y) / 24;
        hat.RegionRect = new Rect2(art.Region("hat_" + worn).Position + new Vector2(facing * 16, 0), new Vector2(16, 20));
        hat.Offset = body.Offset + new Vector2(0, -4 + (frame % 2));
    }

    private void Fit()
    {
        outfit.Offset = body.Offset;
        outfit.RegionRect = new Rect2(overlay.Position + (body.RegionRect.Position - sheet.Position), body.RegionRect.Size);
    }

    private void Style(Label text, int size, Color color)
    {
        text.Size = new Vector2(80, 10);
        text.HorizontalAlignment = HorizontalAlignment.Center;
        text.ZIndex = 20;
        text.LabelSettings = new LabelSettings { FontSize = size, FontColor = color, OutlineSize = 3, OutlineColor = new Color(0.1f, 0.07f, 0.1f) };
    }
}
