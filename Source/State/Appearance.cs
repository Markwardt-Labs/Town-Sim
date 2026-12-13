namespace Markwardt.TownSim;

/// <summary>Everything that makes a character look the way they do: body, hair, clothes and their colours, as indexes into the wardrobe.</summary>
[JsonConverter(typeof(AppearanceConverter))]
internal sealed record Appearance
{
    /// <summary>Gets the kind of body, which the head, height and widths go by.</summary>
    public BodyType Body { get; init; } = BodyType.Average;

    /// <summary>Gets a value indicating whether they are drawn as a child, which only the game itself decides.</summary>
    public bool Child { get; init; }

    /// <summary>Gets the skin tone, an index into <see cref="Wardrobe.SkinTones" />.</summary>
    public int Skin { get; init; } = 2;

    /// <summary>Gets the hairstyle, an index into <see cref="Wardrobe.HairStyles" />; 0 is bald.</summary>
    public int Hair { get; init; } = 3;

    /// <summary>Gets the hair colour, an index into <see cref="Wardrobe.HairColors" />.</summary>
    public int HairColor { get; init; } = 2;

    /// <summary>Gets the eye colour, an index into <see cref="Wardrobe.EyeColors" />.</summary>
    public int Eyes { get; init; } = 1;

    /// <summary>Gets the facial hair, an index into <see cref="Wardrobe.Beards" />; 0 is none. It takes the hair colour.</summary>
    public int Beard { get; init; }

    /// <summary>Gets the top, an index into <see cref="Wardrobe.Tops" />. A dress is also the bottom.</summary>
    public int Top { get; init; }

    /// <summary>Gets the top's colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int TopColor { get; init; } = 5;

    /// <summary>Gets the bottom, an index into <see cref="Wardrobe.Bottoms" />.</summary>
    public int Bottom { get; init; }

    /// <summary>Gets the bottom's colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int BottomColor { get; init; } = 13;

    /// <summary>Gets the shoes, an index into <see cref="Wardrobe.Shoes" />.</summary>
    public int Shoes { get; init; }

    /// <summary>Gets the shoes' colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int ShoeColor { get; init; } = 20;

    /// <summary>Gets the accessory, an index into <see cref="Wardrobe.Accessories" />; 0 is none.</summary>
    public int Accessory { get; init; }

    /// <summary>Gets the shape of the eyebrows.</summary>
    public BrowShape Brows { get; init; } = BrowShape.Normal;

    /// <summary>Gets the eyebrow colour, an index into <see cref="Wardrobe.HairColors" />.</summary>
    public int BrowColor { get; init; } = 2;

    /// <summary>Gets a short text that stands for the whole appearance, which is how it is sent and kept in a cache key.</summary>
    [JsonIgnore]
    public string Code
        => $"{(int)Body}.{(Child ? 1 : 0)}.{Skin}.{Hair}.{HairColor}.{Eyes}.{Beard}.{Top}.{TopColor}.{Bottom}.{BottomColor}.{Shoes}.{ShoeColor}.{Accessory}.{(int)Brows}.{BrowColor}";

    /// <summary>Reads an appearance from its code, keeping every part inside what the wardrobe has. The codes of older saves, which gave the head and the build (or a gender and the build) in place of a body type, are read too.</summary>
    /// <param name="code">The text, from <see cref="Code" />.</param>
    /// <returns>The appearance, or null when the text is not one.</returns>
    public static Appearance? Parse(string? code)
    {
        string[] parts = (code ?? "").Split('.');

        // Sixteen parts is the form written now. Older ones have one part more for the head, and the oldest also lack the eyebrows.
        if (parts.Length is not (15 or 16 or 17) || parts.Any(part => !int.TryParse(part, out _)))
        {
            return null;
        }

        int[] all = [.. parts.Select(int.Parse)];
        bool current = all.Length == 16;
        BodyType body = current
            ? (BodyType)Math.Clamp(all[0], 0, Wardrobe.Bodies.Count - 1)
            : Older(all.Length == 15 ? all[0] switch { 0 => 1, 1 => 2, _ => 0 } : all[0], all[1]);

        // From the child flag on, every form has the same parts in the same order.
        int[] n = all[(current ? 1 : 2)..];
        bool browless = n.Length == 13;

        return new Appearance
        {
            Body = body,
            Child = n[0] == 1,
            Skin = Math.Clamp(n[1], 0, Wardrobe.SkinTones.Count - 1),
            Hair = Math.Clamp(n[2], 0, Wardrobe.HairStyles.Count - 1),
            HairColor = Math.Clamp(n[3], 0, Wardrobe.HairColors.Count - 1),
            Eyes = Math.Clamp(n[4], 0, Wardrobe.EyeColors.Count - 1),
            Beard = Math.Clamp(n[5], 0, Wardrobe.Beards.Count - 1),
            Top = Math.Clamp(n[6], 0, Wardrobe.Tops.Count - 1),
            TopColor = Math.Clamp(n[7], 0, Wardrobe.ClothColors.Count - 1),
            Bottom = Math.Clamp(n[8], 0, Wardrobe.Bottoms.Count - 1),
            BottomColor = Math.Clamp(n[9], 0, Wardrobe.ClothColors.Count - 1),
            Shoes = Math.Clamp(n[10], 0, Wardrobe.Shoes.Count - 1),
            ShoeColor = Math.Clamp(n[11], 0, Wardrobe.ClothColors.Count - 1),
            Accessory = Math.Clamp(n[12], 0, Wardrobe.Accessories.Count - 1),
            Brows = browless ? BrowShape.Normal : (BrowShape)Math.Clamp(n[13], 0, Wardrobe.BrowShapes.Count - 1),
            BrowColor = Math.Clamp(browless ? n[3] : n[14], 0, Wardrobe.HairColors.Count - 1),
        };
    }

    // The nearest body type to an old head (0 round, 1 tapered, 2 square, 3 short, 4 tall, 5 wide) and build (0 slim, 1 average, 2 broad).
    private static BodyType Older(int head, int build)
        => build switch
        {
            >= 2 => BodyType.Stout,
            <= 0 => head switch { 3 => BodyType.Petite, 4 => BodyType.Lanky, _ => BodyType.Average },
            _ => head switch { 2 => BodyType.Athletic, 4 => BodyType.Lanky, _ => BodyType.Average },
        };
}
