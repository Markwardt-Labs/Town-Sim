namespace Markwardt.TownSim;

/// <summary>A character on screen: its shadow, body, held tool, hat, name and what it says.</summary>
internal sealed partial class ActorSprite : Node2D
{
    private readonly IArt art;
    private readonly ICharacterArt characters;
    private readonly Appearance look;
    private readonly Random fidgets;
    private readonly Sprite2D shadow;
    private readonly Sprite2D horse;
    private readonly Sprite2D hull;
    private readonly Sprite2D toolBehind;
    private readonly Sprite2D body;
    private readonly Sprite2D toolInFront;
    private readonly Sprite2D hat;
    private readonly Sprite2D shaftBehind;
    private readonly Sprite2D shaft;
    private readonly Sprite2D canopy;
    private readonly Rect2 shaftArea;
    private readonly Sprite2D ripple;
    private readonly Sprite2D prize;
    private readonly Sprite2D load;
    private Rect2 mount;
    private readonly Rect2 boatBack;
    private readonly Rect2 boatFront;
    private readonly Rect2 shipBack;
    private readonly Rect2 shipFront;
    private readonly Label label = new();
    private readonly Label bubble = new() { Visible = false };
    private readonly Sprite2D badge = new() { Centered = false, ZIndex = 20, Visible = false };
    private string badged = "";
    private readonly Sprite2D tail;
    private float crownY;
    private string? hatWorn;
    private Rect2 hatArea;
    private Appearance? hatted;
    private Color? shelter;

    // What the labels hold, since reading a label's text back makes a new string of it.
    private string named = "";
    private string said = "";
    private string? dye;
    private Color tint = Colors.White;
    private Direction facing;
    private Vector2 moved;
    private bool placed;
    private float horseStep;
    private int stepHalf = -1;
    private string? driving;
    private float cast = 1;
    private string livery = "";
    private Rect2 vehicleBack;
    private Rect2 vehicleFront;
    private bool aloft;
    private bool afloat;
    private bool ship;
    private float oarStep;
    private float bobbing;
    private string current = "";
    private string lead = "";
    private float leadLeft;
    private string? stripDye;
    private string? stripped;
    private Texture2D? strip;
    private readonly float widest = 120;
    private float width = 10;
    private int lettered;
    private CharacterStrip? data;
    private float elapsed;
    private float duration;
    private float phase;
    private float strides;
    private float lastSeconds;
    private int lastSwings;
    private float lastInvulnerable;
    private float hurtLeft;
    private float fidgetIn;
    private float fidgetLeft;
    private Direction fidgetFacing;

    /// <summary>Makes a character.</summary>
    /// <param name="art">The sprites.</param>
    /// <param name="characters">The pictures of characters.</param>
    /// <param name="look">How the character looks.</param>
    public ActorSprite(IArt art, ICharacterArt characters, Appearance look)
    {
        this.art = art;
        this.characters = characters;
        this.look = look;
        fidgets = new Random(look.Code.Aggregate(17, (hash, letter) => (hash * 31) + letter));
        fidgetIn = 2 + (fidgets.NextSingle() * 6);
        mount = art.Region("horse");
        boatBack = art.Region("boat_back");
        boatFront = art.Region("boat_front");
        shipBack = art.Region("ship_back");
        shipFront = art.Region("ship_front");
        horse = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-16, -31), Visible = false };
        toolBehind = new Sprite2D { Centered = false, Visible = false };
        body = new Sprite2D { RegionEnabled = true, Centered = false, Offset = new Vector2(-8, -31) };
        toolInFront = new Sprite2D { Centered = false, Visible = false };
        hat = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Visible = false };
        // The near side of a boat hangs on the body, so that it hides the legs and lies under whatever is held.
        hull = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-16, -24), Visible = false };
        shaftArea = art.Region("umbrella_shaft");
        shaftBehind = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Visible = false };
        shaft = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Visible = false };
        canopy = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, RegionRect = art.Region("umbrella_canopy"), Centered = false, Visible = false };
        shadow = new Sprite2D { Texture = art.Get("shadow"), Position = new Vector2(0, -1) };
        AddChild(shadow);
        AddChild(horse);
        AddChild(toolBehind);
        AddChild(shaftBehind);
        AddChild(body);
        body.AddChild(hull);
        AddChild(shaft);
        AddChild(toolInFront);
        AddChild(hat);
        AddChild(canopy);
        // Words and signs are read in the dark as well as by day.
        CanvasItemMaterial unshaded = new() { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        label.Material = bubble.Material = badge.Material = unshaded;
        Style(label, 6, Colors.White);
        label.Position = new Vector2(-40, -48);
        Style(bubble, 6, new Color(0.24f, 0.13f, 0.1f));
        bubble.LabelSettings.OutlineSize = 0;
        StyleBoxTexture balloon = new() { Texture = art.Sheet, RegionRect = art.Region("ui_bubble") };
        balloon.SetTextureMarginAll(3);
        (balloon.ContentMarginLeft, balloon.ContentMarginRight, balloon.ContentMarginTop, balloon.ContentMarginBottom) = (4, 4, 2, 2);
        bubble.AddThemeStyleboxOverride("normal", balloon);
        bubble.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        bubble.VerticalAlignment = VerticalAlignment.Bottom;
        bubble.GrowVertical = Control.GrowDirection.Begin;
        // What is said lies over names and signs, its own neighbors' among them.
        bubble.ZIndex = 22;
        AddChild(label);
        AddChild(badge);
        AddChild(bubble);
        tail = new Sprite2D { Texture = art.Get("ui_bubble_tail"), Centered = false, Material = unshaded, ZIndex = 22, Visible = false };
        AddChild(tail);
        ripple = new Sprite2D { Texture = art.Get("soak_ripple"), Position = new Vector2(0, -3), ZIndex = 1, Visible = false };
        AddChild(ripple);
        prize = new Sprite2D { Scale = new Vector2(0.5f, 0.5f), ZIndex = 21, Visible = false };
        AddChild(prize);
        load = new Sprite2D { Visible = false };
        AddChild(load);
    }

    /// <summary>Gets the name of the animation being played.</summary>
    public string Animation => current;

    /// <summary>Gets where the name is written in the world, or an empty area when none is shown.</summary>
    public Rect2 NameArea
    {
        get
        {
            if (named.Length == 0 || !Visible || !label.Visible)
            {
                return default;
            }

            float wide = label.LabelSettings.Font.GetStringSize(named, HorizontalAlignment.Left, -1, label.LabelSettings.FontSize).X;
            return new Rect2(Position + label.Position + new Vector2((label.Size.X - wide) / 2, 1), new Vector2(wide, 8));
        }
    }

    /// <summary>Gets the point just over the head, on the map in pixels, which a speech bubble points to.</summary>
    public Vector2 Crown => Position + new Vector2(0, crownY);

    /// <summary>Shows the picture of a role beside the name, or nothing.</summary>
    /// <param name="role">The role's identifier, or empty for none.</param>
    public void Badge(string role)
    {
        if (badged != role)
        {
            badged = role;
            badge.Texture = role.Length > 0 ? art.Get("role_" + role) : null;
        }

        badge.Visible = role.Length > 0 && named.Length > 0 && label.Visible;

        if (badge.Visible)
        {
            float wide = label.LabelSettings.Font.GetStringSize(named, HorizontalAlignment.Left, -1, label.LabelSettings.FontSize).X;
            badge.Position = label.Position + new Vector2(40 - (wide / 2) - 10, 0);
        }
    }

    /// <summary>Writes the name higher up for this frame, clear of somebody else's.</summary>
    /// <param name="by">How far, in pixels.</param>
    public void RaiseName(float by)
    {
        label.Position -= new Vector2(0, by);
        badge.Position -= new Vector2(0, by);
    }

    /// <summary>Gets where the speech bubble is in the world, or an empty area when nothing is said.</summary>
    public Rect2 SpeechArea => Visible && bubble.Visible ? new Rect2(Position + bubble.Position, bubble.Size) : default;

    /// <summary>Moves the speech bubble for this frame, clear of somebody else's. The tail stays on the speaker, and is left off a bubble moved up, down or away from them.</summary>
    /// <param name="by">How far, in pixels.</param>
    public void MoveSpeech(Vector2 by)
    {
        bubble.Position += by;
        tail.Visible = bubble.Visible && by.Y == 0 && tail.Position.X >= bubble.Position.X && tail.Position.X + tail.Texture.GetWidth() <= bubble.Position.X + bubble.Size.X;
    }

    /// <summary>Gets where the business end of a painted tool is, from the feet, or null when none is shown.</summary>
    public Vector2? Tip { get; private set; }

    /// <summary>Gets a value indicating whether they are still getting over a blow that took health, which is all that flickers red.</summary>
    public bool Smarting { get; private set; }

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

        if (named != name)
        {
            label.Text = named = name;
        }

        // What is said is lettered at the player's text size, which may be changed while it shows.
        if (said != saying || lettered != art.TextSize)
        {
            bubble.LabelSettings.FontSize = lettered = art.TextSize;
            bubble.Text = said = saying;
            bubble.Visible = tail.Visible = saying.Length > 0;
            // As wide as the words, up to a width past which they wrap.
            width = Math.Min(widest * lettered / art.LetteringSize, MathF.Ceiling(bubble.LabelSettings.Font.GetStringSize(saying, HorizontalAlignment.Left, -1, bubble.LabelSettings.FontSize).X) + 10);
        }
    }

    /// <summary>Stretches the shadow under the feet the way the shadows of everything else are, keeping it centred under them.</summary>
    /// <param name="length">How long it is, where 1 is a plain shadow.</param>
    public void Cast(float length)
    {
        cast = length;
        Shade();
    }

    /// <summary>Puts a hat on them or takes it off.</summary>
    /// <param name="worn">The hat's item, or null for none.</param>
    public void Wear(string? worn)
    {
        if (worn == hatWorn)
        {
            return;
        }

        hatWorn = worn;
        hatArea = worn is null ? default : art.Region("hat_" + worn);

        // A helmet takes the place of hair and hat alike, so under one the hat changes nothing.
        HeadCover cover = look.Helmet != 0 ? HeadCover.None : Hats.Cover(worn);
        hatted = cover == HeadCover.None ? null : look with { HeadCover = cover };
        strip = null;
    }

    /// <summary>Gets a value indicating whether an open umbrella is over them.</summary>
    public bool Sheltered => canopy.Visible;

    /// <summary>Gives them an umbrella to hold open while standing or walking, or puts it away.</summary>
    /// <param name="color">The colour of its cloth, or null for none.</param>
    public void Shelter(Color? color)
        => shelter = color;

    /// <summary>Dyes their clothes, or gives them back as they came.</summary>
    /// <param name="color">The colour, or null for none.</param>
    public void Dress(Color? color)
        => dye = color?.ToHtml(false);

    /// <summary>Gets or sets what is told each time a foot comes down on a walk or a run.</summary>
    public Action? Footfall { get; set; }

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
        // Only a blow that took health grants a whole second; a parry or a block grants less, and getting up grants more.
        if (invulnerable > lastInvulnerable + 0.5f && invulnerable <= 1.05f)
        {
            hurtLeft = 0.3f;
            Smarting = true;
        }

        Smarting &= invulnerable > 0;

        Fidget(status, delta);
        lastInvulnerable = invulnerable;
        hurtLeft = MathF.Max(0, hurtLeft - delta);
        string wanted = status.Animation;

        // A hit only recoils a figure that is standing or walking; anyone mid stroke keeps the stroke and is shaken instead.
        if (hurtLeft > 0 && wanted is "idle" or "walk" or "run" or "sprint")
        {
            status = status with { Hurt = true, Seconds = hurtLeft };
            wanted = status.Animation;
        }

        // Some movements are led into by another: a cast before the wait for a bite, a collapse before lying knocked out. Someone first seen already down has had theirs.
        (string Animation, float Seconds)? opening = wanted switch { "wait" => ("cast", 0.4f), "down" when current.Length > 0 => ("fall", 0.9f), _ => null };

        if (opening is not { } first)
        {
            leadLeft = 0;
        }
        else if (leadLeft > 0 && lead == first.Animation)
        {
            leadLeft -= delta;
            wanted = lead;
        }
        else if (current != wanted && current != first.Animation)
        {
            (lead, leadLeft) = first;
            wanted = lead;
            Start(wanted, leadLeft);
        }

        bool again = leadLeft <= 0 && data is { Info.Loops: false } && wanted == current && (status.Swings != lastSwings || status.Seconds > lastSeconds + 0.02f);

        if (wanted != current || again)
        {
            Start(wanted, status.Seconds);
        }

        lastSeconds = status.Seconds;
        lastSwings = status.Swings;
        Advance(status, delta);
        Show(status);
    }

    private void Fidget(ActorStatus status, float delta)
    {
        if (!status.Fidgets || status.Animation != "idle")
        {
            fidgetLeft = 0;
            return;
        }

        if (fidgetLeft > 0)
        {
            fidgetLeft -= delta;
            return;
        }

        fidgetIn -= delta;

        if (fidgetIn <= 0)
        {
            fidgetLeft = 0.9f + fidgets.NextSingle();
            fidgetFacing = facing == Direction.Left ? Direction.Right : facing == Direction.Right ? Direction.Left : fidgets.Next(2) == 0 ? Direction.Left : Direction.Right;
            fidgetIn = 4 + (fidgets.NextSingle() * 8);
        }
    }

    private void Start(string animation, float seconds)
    {
        Fetch(animation);
        current = data!.Info.Name;
        elapsed = 0;
        phase = 0;
        strides = 0;
        duration = seconds > 0.05f ? seconds : data.Info.Frames / data.Info.Fps;
    }

    private void Fetch(string animation)
    {
        if (strip is null || stripped != animation || stripDye != dye)
        {
            // The hair gives way to a hat only while the hat is on, and lying down it is off.
            strip = characters.Strip(hatted is not null && animation is not ("down" or "sleep") ? hatted : look, animation, out CharacterStrip painted, dye);
            data = painted;
            stripped = animation;
            stripDye = dye;
        }
    }

    private void Advance(ActorStatus status, float delta)
    {
        elapsed += delta;
        horseStep = status.Moving ? horseStep + (delta * 7) : 0;
        afloat = status.Afloat;
        ship = afloat && status.Map == "sea";
        oarStep = status.Moving ? oarStep + (delta * 3) : 0;
        bobbing = afloat ? bobbing + delta : 0;

        if (data is null)
        {
            return;
        }

        if (!data.Info.Loops)
        {
            phase = data.Info.FrameAt(elapsed / duration);
        }
        else if (current == "run")
        {
            // A cycle covers the ground the everyday pace of 80 pixels a second does in the time its frames add up to, so the feet keep up at any speed and the frames keep their uneven timing.
            float cycle = data.Info.Frames / data.Info.Fps;
            strides += moved.Length() > 0.01f ? moved.Length() / (80f * cycle) : status.Moving ? delta * 0.5f / cycle : 0;
            phase = data.Info.FrameAt(strides % 1f);
        }
        else if (current is "walk" or "sprint" or "swim" || current.EndsWith("_walk", StringComparison.Ordinal))
        {
            // A step lasts as far as the feet carry it, so a slow walk does not skate.
            phase += moved.Length() > 0.01f ? moved.Length() / 8f : status.Moving ? delta * data.Info.Fps * 0.5f : 0;
        }
        else if (current == "ride")
        {
            // A rotor turns whether or not it is going anywhere.
            phase += status.Moving || status.Driving == "gyrocopter" ? delta * data.Info.Fps : 0;
        }
        else
        {
            phase += delta * data.Info.Fps;
        }

        Tread(status);
    }

    // A foot comes down twice in a cycle, as it passes its first frame and again as it passes its middle one.
    private void Tread(ActorStatus status)
    {
        if (data is null || !(current is "walk" or "run" or "sprint" || current.EndsWith("_walk", StringComparison.Ordinal)) || (!status.Moving && moved.Length() <= 0.01f) || status.Afloat)
        {
            stepHalf = -1;
            return;
        }

        int half = (int)phase % data.Info.Frames * 2 / data.Info.Frames;

        if (half != stepHalf)
        {
            stepHalf = half;
            Footfall?.Invoke();
        }
    }

    private void Show(ActorStatus status = default)
    {
        bool carrying = status.Carries && status.Held is { } thing && current is "idle" or "walk" or "run" or "sprint" && art.Has("item_" + thing);
        Fetch(carrying ? "carry_" + current : current);
        CharacterStrip painted = data!;
        // With nothing to show for it, what is picked up only comes to the chest, since empty hands raised overhead read as a cheer.
        int frame = current == "pickup" && status.Prize is null ? Math.Min((int)phase % painted.Frames, 1) : (int)phase % painted.Frames;
        bool lying = current is "down" or "sleep";
        Direction turned = fidgetLeft > 0 ? fidgetFacing : facing;
        // As in Stardew Valley, eating, drinking, waving, laughing, playing and collapsing all face the viewer, whichever way they were turned.
        Direction view = lying || current is "eat" or "drink" or "wave" or "alarm" or "play" or "laugh" or "fall" or "angel" ? Direction.Down : turned;
        FrameAnchors anchors = painted.Anchors[((int)view * painted.Frames) + frame];
        bool mounted = current == "ride";
        // A diver floats a little clear of the sea bed, and a bather sits down into the pool. A boat rocks a pixel up and down on the water, and its rower with it.
        float bob = afloat && (int)(bobbing * 1.6f) % 2 == 1 ? 1 : 0;
        // A seated figure is painted as tall as a standing one, so it is drawn lower to bring its hips to the seat.
        float settled = current is "sit" or "dine" or "ride" || (afloat && !lying) ? 4 : 0;
        string? vehicle = mounted ? status.Driving : null;
        Board(vehicle, status.RidePaint ?? "");
        // A gyrocopter and whoever flies it hang clear of the ground, over their own shadow.
        float lift = vehicle == "gyrocopter" ? 14 : 0;
        float seat = vehicle switch { null => 7, "velocipede" => 5, "tractor" => 9, "strider" => 13, "gyrocopter" => 7, _ => 5 };
        // In profile a rider sits back from the horse's head, which would otherwise be behind their face.
        float astride = !mounted || vehicle is not null ? 0 : view switch { Direction.Left => 4, Direction.Right => -4, _ => 0 };
        float rise = mounted ? seat + lift : status.Lift + current switch { "swim" => 3, "soak" => -5, _ => 0 } - bob - settled;
        bool tucked = current == "sleep" && status.Tucked;

        body.Texture = strip;
        body.RegionRect = new Rect2(frame * CharacterStrip.CellWidth, (int)view * 32, CharacterStrip.CellWidth, 32);

        // A knocked out or sleeping figure is painted standing and laid on its side, head to the left, about the middle of its cell.
        body.Offset = lying ? new Vector2(-8 - CharacterStrip.Margin, -16) : new Vector2(-8 - CharacterStrip.Margin, -31 - rise);
        body.Position = lying ? new Vector2(0, -8 - status.Lift) : Vector2.Zero;
        body.RotationDegrees = lying ? -90 : 0;

        // In bed only the head and shoulders show, on the pillow, above the line of the blanket.
        if (tucked)
        {
            int shown = anchors.HeadY + 12;
            body.RegionRect = new Rect2(frame * CharacterStrip.CellWidth, 0, CharacterStrip.CellWidth, shown);
            body.Offset = new Vector2(-8 - CharacterStrip.Margin, -14 - shown);
            body.Position = Vector2.Zero;
            body.RotationDegrees = 0;
        }

        body.Modulate = tint;
        horse.Modulate = tint;
        bool boating = afloat && !lying;
        horse.Visible = mounted || boating;
        hull.Visible = boating || vehicle is not null;
        ripple.Visible = current == "soak";
        // Whoever is making an angel lies flat, seen from above, and casts none.
        shadow.Visible = !tucked && !boating && current is not ("soak" or "angel");

        if (vehicle is not null)
        {
            // The far side of it lies behind the driver and the near side hangs on them, as a boat's does.
            Vector2 cell = new((int)phase % 4 * 48, (int)facing * 48);
            horse.Offset = hull.Offset = new Vector2(-24, -46);
            horse.Position = hull.Position = new Vector2(0, -lift);
            horse.RegionRect = new Rect2(vehicleBack.Position + cell, new Vector2(48, 48));
            hull.RegionRect = new Rect2(vehicleFront.Position + cell, new Vector2(48, 48));
        }
        else if (mounted)
        {
            horse.Offset = new Vector2(-16, -31);
            horse.Position = Vector2.Zero;
            horse.RegionRect = new Rect2(mount.Position + new Vector2((int)horseStep % 2 * 32, (int)facing * 32), new Vector2(32, 32));
        }
        else if (boating && ship)
        {
            horse.Offset = hull.Offset = new Vector2(-24, -34);
            horse.Position = hull.Position = new Vector2(0, bob);
            horse.RegionRect = new Rect2(shipBack.Position + new Vector2(0, (int)facing * 48), new Vector2(48, 48));
            hull.RegionRect = new Rect2(shipFront.Position + new Vector2((int)oarStep % 2 * 48, (int)facing * 48), new Vector2(48, 48));
        }
        else if (boating)
        {
            horse.Offset = new Vector2(-16, -24);
            horse.Position = new Vector2(0, bob);
            horse.RegionRect = new Rect2(boatBack.Position + new Vector2(0, (int)facing * 32), new Vector2(32, 32));
            hull.Offset = new Vector2(-16, -24);
            hull.Position = new Vector2(0, bob);
            hull.RegionRect = new Rect2(boatFront.Position + new Vector2((int)oarStep % 2 * 32, (int)facing * 32), new Vector2(32, 32));
        }

        string? held = status.Tethered && status.Held is { } rod && (rod == "rod" || rod.StartsWith("rod_", StringComparison.Ordinal)) ? "rod_bare" + rod["rod".Length..] : status.Held;
        // Both hands are on the levers of an engine.
        held = vehicle is null ? held : null;
        bool open = vehicle is null && shelter is not null && current is "idle" or "walk" or "run" or "sprint" or "wave" or "sit" or "ride";
        PlaceTool(open && held == "umbrella" ? null : held, anchors, rise, frame, view, painted, status.Style is not null);
        PlacePrize(status.Prize, anchors, rise, frame);
        PlaceLoad(carrying ? status.Held : null, anchors, rise);
        PlaceHat(anchors, rise, view);
        PlaceUmbrella(open, anchors, rise, view);
        // The rotor stands higher than any hat, so a name goes above it.
        PlaceLabels(painted, tucked ? 0 : lying ? status.Lift - 11 : rise + (lift > 0 ? 8 : 0));
        Move(new Vector2(astride, 0));
        Jolt();
    }

    // The pictures of a vehicle are looked up as they get on it, and whoever is up in the air is drawn over what is below.
    private void Board(string? vehicle, string paint)
    {
        if (vehicle != driving || paint != livery)
        {
            if (vehicle is null)
            {
                mount = art.Region("horse".Painted(paint));
            }
            else
            {
                vehicleBack = art.Region($"ride_{vehicle}_back".Painted(paint));
                vehicleFront = art.Region($"ride_{vehicle}_front".Painted(paint));
            }
        }

        driving = vehicle;
        livery = paint;
        Shade();
        bool flying = vehicle == "gyrocopter";

        if (flying != aloft)
        {
            aloft = flying;
            ZIndex += flying ? 5 : -5;
        }
    }

    // The shadow of a vehicle is broader than that of whoever walks.
    private void Shade()
        => shadow.Scale = new Vector2(0.65f + (0.35f * cast), 1) * (driving is null ? Vector2.One : new Vector2(2, 1.5f));

    private void PlacePrize(string? item, FrameAnchors anchors, float rise, int frame)
    {
        // A catch is held up from its second frame, and what is picked once it is over the head.
        bool aloft = (current == "catch" && frame > 0) || (current == "pickup" && frame > 1);
        prize.Visible = item is not null && aloft && art.Has("item_" + item);

        if (prize.Visible)
        {
            // What was picked rests between the raised hands, its foot on the hair, and higher over a hat. A catch hangs above the head instead, since the hands are on the rod.
            float above = current == "pickup" ? 6 + (hatWorn is null ? 0 : 4) : 12 + (frame == 1 ? 0 : 1);
            prize.Texture = art.Get("item_" + item);
            prize.Position = new Vector2(anchors.HeadX - 8, anchors.HeadY - 31 - rise - above);
        }
    }

    // What is carried overhead is drawn full size between the raised hands, its foot on the hair, and higher over a hat.
    private void PlaceLoad(string? item, FrameAnchors anchors, float rise)
    {
        load.Visible = item is not null;

        if (load.Visible)
        {
            load.Texture = art.Get("item_" + item);
            load.Position = new Vector2(anchors.HeadX - 8, anchors.HeadY - 31 - rise - 7 - (hatWorn is null ? 0 : 4));
            load.Modulate = tint;
        }
    }

    private void Jolt()
    {
        // Where less is to move, nobody is shaken.
        if (art.Access.ReducedMotion || hurtLeft <= 0.05f || current is "hurt" or "down" or "sleep")
        {
            return;
        }

        Vector2 shake = new((int)(hurtLeft * 40) % 2 == 0 ? 1 : -1, 0);
        horse.Position += shake;
        Move(shake);
    }

    // Shifts the figure and everything it wears or holds.
    private void Move(Vector2 by)
    {
        body.Position += by;
        toolBehind.Position += by;
        toolInFront.Position += by;
        hat.Position += by;
        shaft.Position += by;
        shaftBehind.Position += by;
        canopy.Position += by;
        load.Position += by;
        prize.Position += by;
    }

    private void PlaceTool(string? held, FrameAnchors anchors, float rise, int frame, Direction view, CharacterStrip painted, bool armed)
    {
        toolBehind.Visible = false;
        toolInFront.Visible = false;
        Tip = null;

        if (held is null || !anchors.ToolVisible)
        {
            return;
        }

        Sprite2D tool = anchors.ToolBehind ? toolBehind : toolInFront;

        if (characters.Tool(look, current, held, dye) is { } props)
        {
            // The cell of a prop holds the body's cell in from its left and top edge.
            tool.Visible = true;
            tool.Texture = props;
            tool.RegionEnabled = true;
            tool.RegionRect = new Rect2(frame * painted.ToolWidth, (int)view * painted.ToolHeight, painted.ToolWidth, painted.ToolHeight);
            // The cell is as much wider than the body on the right as on the left, and that much taller above it.
            int margin = (painted.ToolWidth - 16) / 2;
            tool.Offset = new Vector2(-8 - margin, -31 - margin - rise);
            tool.Position = Vector2.Zero;
            tool.Scale = Vector2.One;
            tool.RotationDegrees = 0;
            tool.FlipV = false;
            tool.Modulate = tint;

            if (characters.Tips(look, current, held, dye) is { } tips)
            {
                (float x, float y) = tips[((int)view * painted.Frames) + frame];
                Tip = tool.Offset + new Vector2(x, y);
            }

            return;
        }

        if (!art.Has("item_" + held))
        {
            return;
        }

        // A weapon with no prop of its own is its picture at full size, held by its grip and turned the way the stroke points. Food, produce and gifts are held at half size, upright by their middle, as a figure carries something it is about to eat or give.
        ToolPlacement placement = characters.Place(anchors, held);
        ToolGrip grip = characters.Grip(held);
        bool wielded = armed && grip.Wielded;
        bool turns = wielded && !grip.Upright;
        float degrees = turns ? Mathf.Wrap(placement.Degrees, -180f, 180f) : 0f;
        Vector2 middle = wielded ? new Vector2(0.5f, 0.5f) : Vector2.Zero;
        tool.Visible = true;
        tool.Texture = art.Get("item_" + held);
        tool.RegionEnabled = false;
        tool.Offset = placement.Offset - middle;
        tool.Position = placement.Hand + new Vector2(-8, -31 - rise) + middle;
        // A crossbow pointed at the viewer or away is foreshortened along its length.
        bool aimed = turns && grip.BaseAngle == 90f && MathF.Abs(MathF.Abs(degrees) - 90f) < 1f;
        tool.Scale = !wielded ? new Vector2(0.5f, 0.5f) : aimed ? new Vector2(0.75f, 1f) : Vector2.One;
        tool.RotationDegrees = degrees;
        // A crossbow turned over to point left keeps its trigger underneath.
        tool.FlipV = turns && grip.BaseAngle == 90f && MathF.Abs(degrees) > 135f;
        tool.Modulate = tint;
    }

    private void PlaceHat(FrameAnchors anchors, float rise, Direction turned)
    {
        hat.Visible = hatWorn is not null && look.Helmet == 0 && current is not ("down" or "sleep");

        if (!hat.Visible)
        {
            return;
        }

        // The hat is drawn with its skull line on row 7 of its own picture.
        hat.RegionRect = new Rect2(hatArea.Position + new Vector2((int)turned * 16, 0), new Vector2(16, 20));
        hat.Position = new Vector2(anchors.HeadX - 16, anchors.HeadY - 38 - rise);
        hat.Modulate = tint;
    }

    // The canopy rides just clear of the head, or of the hat on it, and the shaft runs down from it to the hand.
    private void PlaceUmbrella(bool open, FrameAnchors anchors, float rise, Direction turned)
    {
        canopy.Visible = open;
        shaft.Visible = open && turned != Direction.Up;
        shaftBehind.Visible = open && turned == Direction.Up;

        if (!open)
        {
            return;
        }

        float side = turned == Direction.Left ? -1 : 1;
        float top = anchors.HeadY - 43 - rise - (hat.Visible ? 3 : 0);
        float length = MathF.Min(shaftArea.Size.Y, -8 - rise - (top + 8));
        Sprite2D stick = turned == Direction.Up ? shaftBehind : shaft;
        stick.RegionRect = new Rect2(shaftArea.Position + new Vector2(0, shaftArea.Size.Y - length), new Vector2(shaftArea.Size.X, length));
        stick.FlipH = side < 0;
        stick.Position = new Vector2(anchors.HeadX - 8 + (side * 5) - 2, top + 8);
        stick.Modulate = tint;
        canopy.Position = new Vector2(anchors.HeadX - 8 - 11 + side, top);
        canopy.Modulate = shelter!.Value * tint;
    }

    private void PlaceLabels(CharacterStrip painted, float rise)
    {
        FrameAnchors top = painted.Anchors[(int)facing * painted.Frames];
        float y = top.HeadY - 31 - rise - (canopy.Visible ? hat.Visible ? 30 : 27 : load.Visible ? hat.Visible ? 30 : 26 : hat.Visible ? 21 : 15) - (prize.Visible ? 12 : 0);
        label.Position = new Vector2(-40, y);
        crownY = y + 6;
        // A control grows to fit its words but never shrinks again by itself, and it hangs from its foot, above the head. Its least height is that of the words wrapped to the width it has, so the width is given before the height is asked.
        bubble.Size = new Vector2(width, 10);
        bubble.UpdateMinimumSize();
        bubble.Size = new Vector2(width, 10);
        // It comes down to the head when no name is in the way.
        float foot = named.Length > 0 ? y - 4 : y + 4;
        bubble.Position = new Vector2(-MathF.Floor(width / 2), foot - bubble.Size.Y);
        tail.Position = new Vector2(-2, foot - 2);
        tail.Visible = bubble.Visible;
        ripple.Position = new Vector2(0, -3);
    }

    private void Style(Label text, int size, Color color)
    {
        text.Size = new Vector2(80, 10);
        text.HorizontalAlignment = HorizontalAlignment.Center;
        text.ZIndex = 20;
        text.LabelSettings = new LabelSettings { Font = art.Lettering(size), FontSize = art.LetteringSize, FontColor = color, OutlineSize = 3, OutlineColor = new Color(0.1f, 0.07f, 0.1f) };
    }
}
