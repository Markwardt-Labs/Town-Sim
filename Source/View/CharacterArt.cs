namespace Markwardt.TownSim;

/// <summary>The pictures of characters, painted from their appearance the first time they are wanted and kept.</summary>
internal interface ICharacterArt
{
    /// <summary>Gets the strip of an animation: its frames side by side and a row for each way faced.</summary>
    /// <param name="appearance">How the character looks.</param>
    /// <param name="animation">The animation; an unknown one gives the idle strip.</param>
    /// <param name="data">The strip's frame count and where the hand and head are in each frame.</param>
    /// <param name="dye">The colour the outfit's first part is dyed, as hex, or null for the colour it was made with.</param>
    /// <returns>The picture.</returns>
    Texture2D Strip(Appearance appearance, string animation, out CharacterStrip data, string? dye = null);

    /// <summary>Gets the sheet of a held tool or weapon painted as a prop, laid out like the body's strip but with larger cells so that the tool can reach past the figure.</summary>
    /// <param name="appearance">How the character looks.</param>
    /// <param name="animation">The animation; an unknown one gives the idle strip.</param>
    /// <param name="item">The tool or weapon held.</param>
    /// <param name="dye">The colour the outfit's first part is dyed, as hex, or null.</param>
    /// <returns>The picture, or null when the item has no prop or the animation never shows a tool.</returns>
    Texture2D? Tool(Appearance appearance, string animation, string item, string? dye = null);

    /// <summary>Gets where a prop's business end is in each frame, on its cell of the sheet <see cref="Tool" /> gives, indexed as the anchors of the strip are.</summary>
    /// <param name="appearance">How the character looks.</param>
    /// <param name="animation">The animation.</param>
    /// <param name="item">The item held.</param>
    /// <param name="dye">A hex colour that replaces the outfit's first colour, or null.</param>
    /// <returns>The places, or null when no prop is painted.</returns>
    (float X, float Y)[]? Tips(Appearance appearance, string animation, string item, string? dye = null);

    /// <summary>Gets how an item is held in the hand.</summary>
    /// <param name="item">The item.</param>
    /// <returns>Which pixel of its picture is held and how it is turned when held.</returns>
    ToolGrip Grip(string item);

    /// <summary>Gets where and how a held item's picture goes in one frame, which every screen that draws a held item uses so that none turns it differently; the painter has already mirrored the angle for facing left.</summary>
    /// <param name="anchors">The frame's anchors.</param>
    /// <param name="item">The item held.</param>
    /// <returns>The placement.</returns>
    ToolPlacement Place(FrameAnchors anchors, string item);

    /// <summary>Gets a character's head and shoulders, three times as large, for a screen to show.</summary>
    /// <param name="appearance">How the character looks.</param>
    /// <returns>A square of 48 pixels.</returns>
    Texture2D Portrait(Appearance appearance);

    /// <summary>Gets a character standing still as seen from the front, at the size they have in the game, for a screen that shows many looks side by side. One costs a small part of a strip to paint, and only the latest are kept.</summary>
    /// <param name="appearance">How the character looks.</param>
    /// <param name="dye">A hex colour that replaces the outfit's first colour, or null.</param>
    /// <returns>A picture 16 wide and 32 high.</returns>
    Texture2D Standing(Appearance appearance, string? dye = null);
}

/// <inheritdoc />
internal sealed class CharacterArt(ICharacterPainter painter) : ICharacterArt
{
    // Keyed by the appearance itself, which compares by value, so that asking for a picture already made builds no text.
    private readonly Dictionary<(Appearance Look, string Animation, string? Dye), (ImageTexture Texture, CharacterStrip Data)> strips = [];
    private readonly Dictionary<string, ImageTexture> portraits = [];
    private readonly int standingKept = 512;
    private readonly Dictionary<(Appearance Look, string? Dye), ImageTexture> standing = [];
    private readonly Queue<(Appearance Look, string? Dye)> standingOrder = new();
    private readonly Dictionary<(Appearance Look, string Animation, string? Dye, string Item), ImageTexture?> tools = [];
    private readonly Dictionary<(Appearance Look, string Animation, string? Dye, string Item), (float X, float Y)[]?> tips = [];

    /// <inheritdoc />
    public Texture2D Strip(Appearance appearance, string animation, out CharacterStrip data, string? dye = null)
    {
        string name = painter.Find(animation)?.Name ?? "idle";
        (Appearance, string, string?) key = (appearance, name, dye);

        if (!strips.TryGetValue(key, out (ImageTexture Texture, CharacterStrip Data) made))
        {
            CharacterStrip strip = painter.Paint(appearance, name, dye);
            Image image = Image.CreateFromData(strip.Frames * CharacterStrip.CellWidth, 4 * 32, false, Image.Format.Rgba8, strip.Wide);
            strips[key] = made = (ImageTexture.CreateFromImage(image), strip);
        }

        data = made.Data;
        return made.Texture;
    }

    /// <inheritdoc />
    public Texture2D? Tool(Appearance appearance, string animation, string item, string? dye = null)
    {
        if (!painter.HasProp(item))
        {
            return null;
        }

        (Appearance, string, string?, string) key = (appearance, animation, dye, item);

        if (!tools.TryGetValue(key, out ImageTexture? made))
        {
            string name = painter.Find(animation)?.Name ?? "idle";
            CharacterStrip strip = painter.Paint(appearance, name, dye, item);
            made = strip.Tools is null || !strip.Anchors.Any(anchors => anchors.ToolVisible) ? null : ImageTexture.CreateFromImage(Image.CreateFromData(strip.Frames * strip.ToolWidth, 4 * strip.ToolHeight, false, Image.Format.Rgba8, strip.Tools));
            tools[key] = made;
            tips[key] = strip.Tips;
        }

        return made;
    }

    /// <inheritdoc />
    public (float X, float Y)[]? Tips(Appearance appearance, string animation, string item, string? dye = null)
        => Tool(appearance, animation, item, dye) is null ? null : tips[(appearance, animation, dye, item)];

    /// <inheritdoc />
    public ToolGrip Grip(string item)
        => painter.Grip(item);

    /// <inheritdoc />
    public ToolPlacement Place(FrameAnchors anchors, string item)
    {
        ToolGrip grip = painter.Grip(item);

        // The anchor's angle turns an icon whose business end points at 45 degrees.
        return new ToolPlacement(new Vector2(anchors.HandX, anchors.HandY), new Vector2(-grip.X, -grip.Y), anchors.ToolAngle + 45 - grip.BaseAngle);
    }

    /// <inheritdoc />
    public Texture2D Portrait(Appearance appearance)
    {
        if (!portraits.TryGetValue(appearance.Code, out ImageTexture? portrait))
        {
            byte[] standing = painter.Front(appearance);
            byte[] bust = new byte[16 * 16 * 4];

            int stride = 16 * 4;
            int top = 0;

            // A child stands lower in the frame, so the bust starts where their head does.
            while (appearance.Child && top < (standing.Length / stride) - 16 && Enumerable.Range(0, 16).All(x => standing[(top * stride) + (x * 4) + 3] == 0))
            {
                top++;
            }

            Array.Copy(standing, top * stride, bust, 0, bust.Length);

            Image image = Image.CreateFromData(16, 16, false, Image.Format.Rgba8, bust);
            image.Resize(48, 48, Image.Interpolation.Nearest);
            portraits[appearance.Code] = portrait = ImageTexture.CreateFromImage(image);
        }

        return portrait;
    }

    /// <inheritdoc />
    public Texture2D Standing(Appearance appearance, string? dye = null)
    {
        if (!standing.TryGetValue((appearance, dye), out ImageTexture? made))
        {
            // A screen of choices asks for every look it offers each time a colour changes, so the oldest make way.
            while (standingOrder.Count >= standingKept)
            {
                standing.Remove(standingOrder.Dequeue());
            }

            standing[(appearance, dye)] = made = ImageTexture.CreateFromImage(Image.CreateFromData(16, 32, false, Image.Format.Rgba8, painter.Front(appearance, dye)));
            standingOrder.Enqueue((appearance, dye));
        }

        return made;
    }
}

/// <summary>Faces of the villagers, painted from what they wear now.</summary>
internal static class CharacterArtExtensions
{
    extension(ICharacterArt art)
    {
        /// <summary>Gets a villager's head and shoulders in the attire they have on at the moment, painted live and kept for each attire.</summary>
        /// <param name="state">The game, which says what they wear where they are.</param>
        /// <param name="info">Their fixed character.</param>
        /// <returns>A square of 48 pixels.</returns>
        public Texture2D Face(GameState state, VillagerInfo info)
        {
            AttireKind kind = state.Villagers.TryGetValue(info.Id, out VillagerState? living) && living.Arrived ? state.Attire(living) : AttireKind.Warm;
            return art.Portrait(info.Attires.Worn(kind, kind == AttireKind.Combat));
        }
    }
}
