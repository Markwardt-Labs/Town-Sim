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

    /// <summary>Gets the option picked on each axis of the hairstyle, which <see cref="HairInfo.Wear" /> puts together into the way it is worn.</summary>
    public Choices HairChoices { get; init; }

    /// <summary>Gets the hair colour, an index into <see cref="Wardrobe.HairColors" />.</summary>
    public int HairColor { get; init; } = 2;

    /// <summary>Gets the colour of what is worn in the hair, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int HairAccent { get; init; } = 5;

    /// <summary>Gets the eye colour, an index into <see cref="Wardrobe.EyeColors" />.</summary>
    public int Eyes { get; init; } = 1;

    /// <summary>Gets the facial hair, an index into <see cref="Wardrobe.Beards" />; 0 is none. It takes the hair colour.</summary>
    public int Beard { get; init; }

    /// <summary>Gets the outfit, an index into <see cref="Wardrobe.Outfits" />.</summary>
    public int Outfit { get; init; }

    /// <summary>Gets the option picked on each axis of the outfit, which <see cref="OutfitInfo.Wear" /> puts together into the way it is worn.</summary>
    public Choices OutfitChoices { get; init; }

    /// <summary>Gets the outfit's first colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int OutfitColor { get; init; } = 5;

    /// <summary>Gets the outfit's second colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int OutfitColor2 { get; init; } = 13;

    /// <summary>Gets the outfit's third colour, an index into <see cref="Wardrobe.ClothColors" />.</summary>
    public int OutfitColor3 { get; init; } = 20;

    /// <summary>Gets the helmet worn, an index into <see cref="Wardrobe.Helmets" />; 0 is none. Only the combat attire has one.</summary>
    public int Helmet { get; init; }

    /// <summary>Gets the option picked on each axis of the helmet, which <see cref="HelmetInfo.Wear" /> puts together into the way it is worn.</summary>
    public Choices HelmetChoices { get; init; }

    /// <summary>Gets a value indicating whether a muffler is drawn over the outfit, as villagers wrap up in snow. It is never sent or kept.</summary>
    [JsonIgnore]
    public bool Wrapped { get; init; }

    /// <summary>Gets how much of the head the hat worn covers, which the hair and what is worn in it give way to. It is never sent or kept: a hat is an item, and whoever draws the character with one says so here.</summary>
    [JsonIgnore]
    public HeadCover HeadCover { get; init; }

    /// <summary>Gets a short text that stands for the whole appearance, which is how it is sent and kept.</summary>
    [JsonIgnore]
    public string Code
        => $"{(int)Body}.{(Child ? 1 : 0)}.{Skin}.{Hair}.{HairChoices.Code}.{HairColor}.{HairAccent}.{Eyes}.{Beard}.{Outfit}.{OutfitChoices.Code}.{OutfitColor}.{OutfitColor2}.{OutfitColor3}.{Helmet}.{HelmetChoices.Code}";

    /// <summary>Reads an appearance from its code, keeping every part inside what the wardrobe has.</summary>
    /// <param name="code">The text, from <see cref="Code" />.</param>
    /// <returns>The appearance, or null when the text is not one.</returns>
    public static Appearance? Parse(string? code)
    {
        string[] parts = (code ?? "").Split('.');

        if (parts.Length != 16 || !Choices.TryParse(parts[4], out Choices hairChoices) || !Choices.TryParse(parts[10], out Choices outfitChoices) || !Choices.TryParse(parts[15], out Choices helmetChoices))
        {
            return null;
        }

        int[] n = new int[16];

        for (int part = 0; part < n.Length; part++)
        {
            if (part is not (4 or 10 or 15) && !int.TryParse(parts[part], out n[part]))
            {
                return null;
            }
        }

        int hair = Math.Clamp(n[3], 0, Wardrobe.Hairs.Count - 1);
        int outfit = Math.Clamp(n[9], 0, Wardrobe.Outfits.Count - 1);
        int helmet = Math.Clamp(n[14], 0, Wardrobe.Helmets.Count - 1);
        int colors = Wardrobe.ClothColors.Count - 1;

        return new Appearance
        {
            Body = (BodyType)Math.Clamp(n[0], 0, Wardrobe.Bodies.Count - 1),
            Child = n[1] == 1,
            Skin = Math.Clamp(n[2], 0, Wardrobe.SkinTones.Count - 1),
            Hair = hair,
            HairChoices = Wardrobe.Hairs[hair].Repaired(hairChoices),
            HairColor = Math.Clamp(n[5], 0, Wardrobe.HairColors.Count - 1),
            HairAccent = Math.Clamp(n[6], 0, colors),
            Eyes = Math.Clamp(n[7], 0, Wardrobe.EyeColors.Count - 1),
            Beard = Math.Clamp(n[8], 0, Wardrobe.Beards.Count - 1),
            Outfit = outfit,
            OutfitChoices = Wardrobe.Outfits[outfit].Repaired(outfitChoices),
            OutfitColor = Math.Clamp(n[11], 0, colors),
            OutfitColor2 = Math.Clamp(n[12], 0, colors),
            OutfitColor3 = Math.Clamp(n[13], 0, colors),
            Helmet = helmet,
            HelmetChoices = Wardrobe.Helmets[helmet].Repaired(helmetChoices),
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

        /// <summary>Gets the way the outfit is worn, put together from the options chosen on its axes.</summary>
        public OutfitVariant Clothes => look.Outfitting.Wear(look.OutfitChoices);

        /// <summary>Gets the hairstyle, kept inside the wardrobe.</summary>
        public HairInfo Hairstyle => Wardrobe.Hairs[Math.Clamp(look.Hair, 0, Wardrobe.Hairs.Count - 1)];

        /// <summary>Gets the way the hairstyle is worn, put together from the options chosen on its axes.</summary>
        public HairVariant Hairdo => look.Hairstyle.Wear(look.HairChoices);

        /// <summary>Gets the way the hairstyle is drawn: as it is worn, but for what a rule says the other choices hide, which is left out, so that nothing of it is left to see.</summary>
        public HairVariant HairShown => look.Hairstyle.Wear(look.Hairstyle.Seen(look.HairChoices));

        /// <summary>Gets the helmet worn, kept inside the wardrobe.</summary>
        public HelmetInfo Helm => Wardrobe.Helmets[Math.Clamp(look.Helmet, 0, Wardrobe.Helmets.Count - 1)];

        /// <summary>Gets the way the helmet is worn, put together from the options chosen on its axes.</summary>
        public HelmetVariant Helmeted => look.Helm.Wear(look.HelmetChoices);

        /// <summary>Gets what an attire changes about this look.</summary>
        public Attire Attire
            => new() { Outfit = look.Outfit, OutfitChoices = look.OutfitChoices, OutfitColor = look.OutfitColor, OutfitColor2 = look.OutfitColor2, OutfitColor3 = look.OutfitColor3, Hair = look.Hair, HairChoices = look.HairChoices, HairAccent = look.HairAccent, Helmet = look.Helmet, HelmetChoices = look.HelmetChoices };

        /// <summary>Gives the look in an attire, with every shared trait as it was.</summary>
        /// <param name="attire">The attire.</param>
        /// <returns>The changed look.</returns>
        public Appearance Wearing(Attire attire)
            => look with { Outfit = attire.Outfit, OutfitChoices = attire.OutfitChoices, OutfitColor = attire.OutfitColor, OutfitColor2 = attire.OutfitColor2, OutfitColor3 = attire.OutfitColor3, Hair = attire.Hair, HairChoices = attire.HairChoices, HairAccent = attire.HairAccent, Helmet = attire.Helmet, HelmetChoices = attire.HelmetChoices };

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

            return look with { Outfit = outfit, OutfitChoices = Choices.Usual, OutfitColor = Made(0), OutfitColor2 = Made(1), OutfitColor3 = Made(2) };
        }
    }
}
