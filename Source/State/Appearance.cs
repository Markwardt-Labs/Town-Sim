namespace Markwardt.TownSim;

/// <summary>Everything that makes a character look the way they do: body, hair, outfit and their colours, as indexes into the wardrobe.</summary>
[JsonConverter(typeof(AppearanceConverter))]
internal sealed record Appearance
{
    /// <summary>Gets the kind of body, which the head, height and widths go by.</summary>
    public BodyType Body { get; init; } = BodyType.Masculine;

    /// <summary>Gets a value indicating whether they are drawn as a child, which only the game itself decides.</summary>
    public bool Child { get; init; }

    /// <summary>Gets the skin tone, an index into <see cref="Wardrobe.SkinTones" />.</summary>
    public int Skin { get; init; } = 2;

    /// <summary>Gets the hairstyle, an index into <see cref="Wardrobe.Hairs" />; 0 is bald.</summary>
    public int Hair { get; init; } = 2;

    /// <summary>Gets the way the hairstyle is worn, an index into its <see cref="HairInfo.Variants" />.</summary>
    public int HairVariant { get; init; }

    /// <summary>Gets the hair colour, an index into <see cref="Wardrobe.HairColors" />.</summary>
    public int HairColor { get; init; } = 2;

    /// <summary>Gets the colour of what is worn in the hair, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int HairAccent { get; init; } = 5;

    /// <summary>Gets the eye colour, an index into <see cref="Wardrobe.EyeColors" />.</summary>
    public int Eyes { get; init; } = 1;

    /// <summary>Gets the shape of the eyebrows.</summary>
    public BrowShape Brows { get; init; } = BrowShape.Normal;

    /// <summary>Gets the eyebrow colour, an index into <see cref="Wardrobe.HairColors" />.</summary>
    public int BrowColor { get; init; } = 2;

    /// <summary>Gets the facial hair, an index into <see cref="Wardrobe.Beards" />; 0 is none. It takes the hair colour.</summary>
    public int Beard { get; init; }

    /// <summary>Gets the outfit, an index into <see cref="Wardrobe.Outfits" />.</summary>
    public int Outfit { get; init; }

    /// <summary>Gets the way the outfit is worn, an index into its <see cref="OutfitInfo.Variants" />.</summary>
    public int OutfitVariant { get; init; }

    /// <summary>Gets the outfit's first colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int OutfitColor { get; init; } = 5;

    /// <summary>Gets the outfit's second colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int OutfitColor2 { get; init; } = 13;

    /// <summary>Gets the outfit's third colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int OutfitColor3 { get; init; } = 20;

    /// <summary>Gets a value indicating whether a muffler is drawn over the outfit, as villagers wrap up in snow. It is never sent or kept.</summary>
    [JsonIgnore]
    public bool Wrapped { get; init; }

    /// <summary>Gets a short text that stands for the whole appearance, which is how it is sent and kept.</summary>
    [JsonIgnore]
    public string Code
        => $"{(int)Body}.{(Child ? 1 : 0)}.{Skin}.{Hair}.{HairVariant}.{HairColor}.{HairAccent}.{Eyes}.{(int)Brows}.{BrowColor}.{Beard}.{Outfit}.{OutfitVariant}.{OutfitColor}.{OutfitColor2}.{OutfitColor3}";

    /// <summary>Reads an appearance from its code, keeping every part inside what the wardrobe has.</summary>
    /// <param name="code">The text, from <see cref="Code" />.</param>
    /// <returns>The appearance, or null when the text is not one.</returns>
    public static Appearance? Parse(string? code)
    {
        string[] parts = (code ?? "").Split('.');

        if (parts.Length != 16 || parts.Any(part => !int.TryParse(part, out _)))
        {
            return null;
        }

        int[] n = [.. parts.Select(int.Parse)];
        int hair = Math.Clamp(n[3], 0, Wardrobe.Hairs.Count - 1);
        int outfit = Math.Clamp(n[11], 0, Wardrobe.Outfits.Count - 1);
        int colors = Wardrobe.ClothColors.Count - 1;

        return new Appearance
        {
            Body = (BodyType)Math.Clamp(n[0], 0, Wardrobe.Bodies.Count - 1),
            Child = n[1] == 1,
            Skin = Math.Clamp(n[2], 0, Wardrobe.SkinTones.Count - 1),
            Hair = hair,
            HairVariant = Math.Clamp(n[4], 0, Wardrobe.Hairs[hair].Variants.Count - 1),
            HairColor = Math.Clamp(n[5], 0, Wardrobe.HairColors.Count - 1),
            HairAccent = Math.Clamp(n[6], 0, colors),
            Eyes = Math.Clamp(n[7], 0, Wardrobe.EyeColors.Count - 1),
            Brows = (BrowShape)Math.Clamp(n[8], 0, Wardrobe.BrowShapes.Count - 1),
            BrowColor = Math.Clamp(n[9], 0, Wardrobe.HairColors.Count - 1),
            Beard = Math.Clamp(n[10], 0, Wardrobe.Beards.Count - 1),
            Outfit = outfit,
            OutfitVariant = Math.Clamp(n[12], 0, Wardrobe.Outfits[outfit].Variants.Count - 1),
            OutfitColor = Math.Clamp(n[13], 0, colors),
            OutfitColor2 = Math.Clamp(n[14], 0, colors),
            OutfitColor3 = Math.Clamp(n[15], 0, colors),
        };
    }
}

/// <summary>What an appearance's indexes stand for in the wardrobe.</summary>
internal static class AppearanceExtensions
{
    extension(Appearance look)
    {
        /// <summary>Gets the outfit worn, kept inside the wardrobe.</summary>
        public OutfitInfo Outfitting => Wardrobe.Outfits[Math.Clamp(look.Outfit, 0, Wardrobe.Outfits.Count - 1)];

        /// <summary>Gets the way the outfit is worn, kept inside its variants.</summary>
        public OutfitVariant Clothes => look.Outfitting.Variants[Math.Clamp(look.OutfitVariant, 0, look.Outfitting.Variants.Count - 1)];

        /// <summary>Gets the hairstyle, kept inside the wardrobe.</summary>
        public HairInfo Hairstyle => Wardrobe.Hairs[Math.Clamp(look.Hair, 0, Wardrobe.Hairs.Count - 1)];

        /// <summary>Gets the way the hairstyle is worn, kept inside its variants.</summary>
        public HairVariant Hairdo => look.Hairstyle.Variants[Math.Clamp(look.HairVariant, 0, look.Hairstyle.Variants.Count - 1)];

        /// <summary>Gets one of the outfit's three colours.</summary>
        /// <param name="part">Which, from 0.</param>
        /// <returns>The index into <see cref="Wardrobe.ClothColors" />.</returns>
        public int OutfitColorOf(int part)
            => part switch { 0 => look.OutfitColor, 1 => look.OutfitColor2, _ => look.OutfitColor3 };

        /// <summary>Gives the appearance with one of the outfit's three colours changed.</summary>
        /// <param name="part">Which, from 0.</param>
        /// <param name="color">The index into <see cref="Wardrobe.ClothColors" />.</param>
        /// <returns>The changed appearance.</returns>
        public Appearance WithOutfitColor(int part, int color)
            => part switch { 0 => look with { OutfitColor = color }, 1 => look with { OutfitColor2 = color }, _ => look with { OutfitColor3 = color } };

        /// <summary>Gives the appearance in another outfit, in its own colours.</summary>
        /// <param name="outfit">The index into <see cref="Wardrobe.Outfits" />.</param>
        /// <returns>The changed appearance.</returns>
        public Appearance Dressed(int outfit)
        {
            OutfitInfo info = Wardrobe.Outfits[outfit];
            int Made(int part)
                => part < info.Colors.Count ? info.Colors[part] : look.OutfitColorOf(part);

            return look with { Outfit = outfit, OutfitVariant = 0, OutfitColor = Made(0), OutfitColor2 = Made(1), OutfitColor3 = Made(2) };
        }
    }
}
