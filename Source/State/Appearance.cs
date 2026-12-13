namespace Markwardt.TownSim;

/// <summary>Everything that makes a character look the way they do: body, hair, clothes and their colours, as indexes into the wardrobe.</summary>
[JsonConverter(typeof(AppearanceConverter))]
internal sealed record Appearance
{
    /// <summary>Gets the outline of the head.</summary>
    public HeadShape Head { get; init; } = HeadShape.Round;

    /// <summary>Gets how slight or sturdy the body is.</summary>
    public Build Build { get; init; } = Build.Average;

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
        => $"{(int)Head}.{(int)Build}.{(Child ? 1 : 0)}.{Skin}.{Hair}.{HairColor}.{Eyes}.{Beard}.{Top}.{TopColor}.{Bottom}.{BottomColor}.{Shoes}.{ShoeColor}.{Accessory}.{(int)Brows}.{BrowColor}";

    /// <summary>Reads an appearance from its code, keeping every part inside what the wardrobe has. A code of an older save, which begins with a gender and ends at the accessory, is read too.</summary>
    /// <param name="code">The text, from <see cref="Code" />.</param>
    /// <returns>The appearance, or null when the text is not one.</returns>
    public static Appearance? Parse(string? code)
    {
        string[] parts = (code ?? "").Split('.');

        int older = 15;

        if ((parts.Length != older && parts.Length != older + 2) || parts.Any(part => !int.TryParse(part, out _)))
        {
            return null;
        }

        int[] n = [.. parts.Select(int.Parse)];
        bool old = n.Length == older;
        HeadShape head = !old ? (HeadShape)Math.Clamp(n[0], 0, Wardrobe.HeadShapes.Count - 1) : n[0] switch { 0 => HeadShape.Tapered, 1 => HeadShape.Square, _ => HeadShape.Round };

        return new Appearance
        {
            Head = head,
            Build = (Build)Math.Clamp(n[1], 0, 2),
            Child = n[2] == 1,
            Skin = Math.Clamp(n[3], 0, Wardrobe.SkinTones.Count - 1),
            Hair = Math.Clamp(n[4], 0, Wardrobe.HairStyles.Count - 1),
            HairColor = Math.Clamp(n[5], 0, Wardrobe.HairColors.Count - 1),
            Eyes = Math.Clamp(n[6], 0, Wardrobe.EyeColors.Count - 1),
            Beard = Math.Clamp(n[7], 0, Wardrobe.Beards.Count - 1),
            Top = Math.Clamp(n[8], 0, Wardrobe.Tops.Count - 1),
            TopColor = Math.Clamp(n[9], 0, Wardrobe.ClothColors.Count - 1),
            Bottom = Math.Clamp(n[10], 0, Wardrobe.Bottoms.Count - 1),
            BottomColor = Math.Clamp(n[11], 0, Wardrobe.ClothColors.Count - 1),
            Shoes = Math.Clamp(n[12], 0, Wardrobe.Shoes.Count - 1),
            ShoeColor = Math.Clamp(n[13], 0, Wardrobe.ClothColors.Count - 1),
            Accessory = Math.Clamp(n[14], 0, Wardrobe.Accessories.Count - 1),
            Brows = old ? BrowShape.Normal : (BrowShape)Math.Clamp(n[15], 0, Wardrobe.BrowShapes.Count - 1),
            BrowColor = Math.Clamp(old ? n[5] : n[16], 0, Wardrobe.HairColors.Count - 1),
        };
    }
}
