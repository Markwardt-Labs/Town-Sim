namespace Markwardt.TownSim;

/// <summary>How characters are first dressed: the presets of older saves, a random person in the starting outfit for a newcomer, a child's inheritance and a traveller's variation.</summary>
internal static class Appearances
{
    /// <summary>Gets the look of someone who has none yet.</summary>
    public static Appearance Plain { get; } = new();

    /// <summary>Gets what a new character starts as: normal eyebrows and no facial hair, in the farmhand's outfit in a dark blue shirt, black trousers and dark brown boots.</summary>
    public static Appearance Starting { get; } = new() { Brows = BrowShape.Normal, Beard = 0, Outfit = 0, OutfitVariant = 0, OutfitColor = 13, OutfitColor2 = 4, OutfitColor3 = 20 };

    /// <summary>Gets the parts a new character starts with as <see cref="Starting" /> has them, rather than by chance.</summary>
    public static AppearancePart StartingParts { get; } = AppearancePart.Brows | AppearancePart.Beard | AppearancePart.Outfit | AppearancePart.OutfitColor | AppearancePart.OutfitColor2 | AppearancePart.OutfitColor3;

    /// <summary>Gets the eight looks farmers could once wear, as appearances; the index is the old look.</summary>
    public static IReadOnlyList<Appearance> Farmers { get; } =
    [
        new() { Body = BodyType.Masculine, Skin = 2, Hair = 2, HairColor = 3, Eyes = 1, OutfitColor = 5, OutfitColor2 = 13, OutfitColor3 = 17, BrowColor = 3 },
        new() { Body = BodyType.Masculine, Skin = 1, Hair = 5, HairColor = 6, Eyes = 4, OutfitColor = 12, OutfitColor2 = 21, OutfitColor3 = 3, BrowColor = 6 },
        new() { Body = BodyType.Feminine, Skin = 4, Hair = 13, HairColor = 1, Eyes = 1, HairAccent = 16, Outfit = 8, OutfitColor = 0, OutfitColor2 = 9, OutfitColor3 = 3, BrowColor = 1 },
        new() { Body = BodyType.Feminine, Skin = 1, Hair = 9, HairColor = 9, Eyes = 1, Outfit = 1, OutfitColor = 13, OutfitColor2 = 0, OutfitColor3 = 17, BrowColor = 9 },
        new() { Body = BodyType.Broad, Skin = 6, Hair = 1, HairColor = 1, Eyes = 0, OutfitColor = 6, OutfitColor2 = 21, OutfitColor3 = 20, BrowColor = 1 },
        new() { Body = BodyType.Masculine, Skin = 3, Hair = 3, HairColor = 12, Eyes = 3, Outfit = 3, OutfitColor = 0, OutfitColor2 = 17, OutfitColor3 = 3, BrowColor = 12 },
        new() { Body = BodyType.Feminine, Skin = 1, Hair = 11, HairColor = 13, Eyes = 4, Outfit = 7, OutfitVariant = 0, OutfitColor = 16, OutfitColor2 = 0, BrowColor = 13 },
        new() { Body = BodyType.Curvy, Skin = 5, Hair = 17, HairColor = 1, Eyes = 1, Outfit = 6, OutfitVariant = 1, OutfitColor = 7, OutfitColor2 = 13, OutfitColor3 = 20, BrowColor = 1 },
    ];

    /// <summary>Gets the look a farmer of an older save is given for the look they wore.</summary>
    /// <param name="look">The old look, from 0.</param>
    /// <returns>The nearest appearance.</returns>
    public static Appearance Farmer(int look)
        => Farmers[Math.Clamp(look, 0, Farmers.Count - 1)];

    /// <summary>Tells whether every part of an appearance is something the wardrobe has.</summary>
    /// <param name="look">The appearance.</param>
    /// <returns>True when nothing is out of range.</returns>
    public static bool Valid(Appearance look)
    {
        bool Cloth(int color)
            => color >= 0 && color < Wardrobe.ClothColors.Count;

        return Enum.IsDefined(look.Body) && Enum.IsDefined(look.Brows)
            && look.BrowColor >= 0 && look.BrowColor < Wardrobe.HairColors.Count
            && look.Skin >= 0 && look.Skin < Wardrobe.SkinTones.Count
            && look.Hair >= 0 && look.Hair < Wardrobe.Hairs.Count
            && look.HairVariant >= 0 && look.HairVariant < Wardrobe.Hairs[look.Hair].Variants.Count
            && look.HairColor >= 0 && look.HairColor < Wardrobe.HairColors.Count
            && Cloth(look.HairAccent)
            && look.Eyes >= 0 && look.Eyes < Wardrobe.EyeColors.Count
            && look.Beard >= 0 && look.Beard < Wardrobe.Beards.Count
            && look.Outfit >= 0 && look.Outfit < Wardrobe.Outfits.Count
            && look.OutfitVariant >= 0 && look.OutfitVariant < Wardrobe.Outfits[look.Outfit].Variants.Count
            && Cloth(look.OutfitColor) && Cloth(look.OutfitColor2) && Cloth(look.OutfitColor3);
    }

    /// <summary>Makes an appearance fit for a player: what the wardrobe has, grown up.</summary>
    /// <param name="look">The appearance asked for.</param>
    /// <returns>The same look as an adult.</returns>
    public static Appearance Grown(Appearance look)
        => look with { Child = false };

    /// <summary>Makes a newcomer: a random person with a masculine or feminine body and normal eyebrows in the starting outfit, who differs from the ones already in the game while they can.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="worn">How the others look.</param>
    /// <returns>The appearance.</returns>
    public static Appearance Pleasant(Random random, IEnumerable<Appearance> worn)
    {
        List<Appearance> taken = [.. worn];
        Appearance made = Starting;

        for (int attempt = 0; attempt < 24; attempt++)
        {
            made = Reroll(random, Starting, StartingParts | AppearancePart.Body) with { Body = random.Next(2) == 0 ? BodyType.Masculine : BodyType.Feminine };

            if (!taken.Any(other => other.Skin == made.Skin && other.Hair == made.Hair && other.HairColor == made.HairColor))
            {
                break;
            }
        }

        return made;
    }

    /// <summary>Draws every part of a look again by chance but those kept. The eyebrows are always normal or long, the facial hair and anything worn in the hair more often none than not, the skin is never the colour of the outfit's first colour, the hair never that colour or the skin's, the outfit's colours differ from each other, and the eyebrows take the hair's colour.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="look">The look to change.</param>
    /// <param name="kept">The parts left as they are.</param>
    /// <returns>The changed look.</returns>
    public static Appearance Reroll(Random random, Appearance look, AppearancePart kept = AppearancePart.None)
    {
        bool Drawn(AppearancePart part)
            => !kept.HasFlag(part);

        int Any(int count)
            => random.Next(count);

        int clothes = Wardrobe.ClothColors.Count;
        string skinNow = Wardrobe.SkinTones[look.Skin];
        int[] firsts = [.. Enumerable.Range(0, clothes).Where(color => Drawn(AppearancePart.Skin) || !Near(Wardrobe.ClothColors[color], skinNow))];
        int first = Drawn(AppearancePart.OutfitColor) ? firsts[Any(firsts.Length)] : look.OutfitColor;
        string top = Wardrobe.ClothColors[first];

        int[] skins = [.. Enumerable.Range(0, Wardrobe.SkinTones.Count).Where(tone => !Near(Wardrobe.SkinTones[tone], top))];
        int skin = Drawn(AppearancePart.Skin) && skins.Length > 0 ? skins[Any(skins.Length)] : look.Skin;

        // The last four hair colors are the unnatural ones, which turn up now and then.
        int natural = Wardrobe.HairColors.Count - 4;
        bool fantasy = random.Next(12) == 0;
        int[] colors = [.. Enumerable.Range(fantasy ? natural : 0, fantasy ? 4 : natural).Where(color => !Near(Wardrobe.HairColors[color], top) && !Near(Wardrobe.HairColors[color], Wardrobe.SkinTones[skin]))];
        int hairColor = Drawn(AppearancePart.HairColor) && colors.Length > 0 ? colors[Any(colors.Length)] : look.HairColor;
        int[] seconds = [.. Enumerable.Range(0, clothes).Where(color => color != first)];
        int second = Drawn(AppearancePart.OutfitColor2) ? seconds[Any(seconds.Length)] : look.OutfitColor2;
        int[] thirds = [.. Enumerable.Range(0, clothes).Where(color => color != first && color != second)];

        int hair = Drawn(AppearancePart.Hair) ? (random.Next(20) == 0 ? 0 : random.Next(1, Wardrobe.Hairs.Count)) : look.Hair;
        int hairVariants = Wardrobe.Hairs[hair].Variants.Count;
        // Mostly worn the usual way, otherwise any of the rest.
        int hairVariant = !Drawn(AppearancePart.Hair) ? look.HairVariant : hairVariants > 1 && random.Next(5) < 2 ? random.Next(1, hairVariants) : 0;
        int outfit = Drawn(AppearancePart.Outfit) ? Any(Wardrobe.Outfits.Count) : look.Outfit;

        return look with
        {
            Body = Drawn(AppearancePart.Body) ? (BodyType)Any(Wardrobe.Bodies.Count) : look.Body,
            Skin = skin,
            Hair = hair,
            HairVariant = hairVariant,
            HairColor = hairColor,
            HairAccent = Drawn(AppearancePart.HairAccent) ? Any(clothes) : look.HairAccent,
            Eyes = Drawn(AppearancePart.Eyes) ? Any(Wardrobe.EyeColors.Count) : look.Eyes,
            Brows = Drawn(AppearancePart.Brows) ? (random.Next(10) < 7 ? BrowShape.Normal : BrowShape.Long) : look.Brows,
            BrowColor = Drawn(AppearancePart.BrowColor) ? hairColor : look.BrowColor,
            Beard = Drawn(AppearancePart.Beard) ? (random.Next(5) < 2 ? random.Next(1, Wardrobe.Beards.Count) : 0) : look.Beard,
            Outfit = outfit,
            OutfitVariant = Drawn(AppearancePart.Outfit) ? Any(Wardrobe.Outfits[outfit].Variants.Count) : look.OutfitVariant,
            OutfitColor = first,
            OutfitColor2 = second,
            OutfitColor3 = Drawn(AppearancePart.OutfitColor3) ? thirds[Any(thirds.Length)] : look.OutfitColor3,
        };
    }

    /// <summary>Gives a child the looks of their parents and an outfit of their own.</summary>
    /// <param name="girl">Whether they are drawn as a girl, which is the old second look.</param>
    /// <param name="first">One parent.</param>
    /// <param name="second">The other parent, or null when it is not known.</param>
    /// <param name="id">The child's identifier, which settles whom they take after.</param>
    /// <returns>The child's appearance.</returns>
    public static Appearance Child(bool girl, Appearance first, Appearance? second, int id)
    {
        Appearance other = second ?? first;
        bool takesFirst = id % 2 == 0;
        int skin = (first.Skin + other.Skin + (id % 3 == 0 ? 1 : 0)) / 2;
        int[] boyHair = [2, 4, 3, 5, 8, 7];
        int[] girlHair = [9, 13, 14, 15, 16, 10];
        int[] boyOutfits = [0, 1, 2, 5];
        int[] girlOutfits = [7, 8, 1, 2];
        int[] shirt = [9, 12, 5, 7, 15, 10, 13];
        int outfit = (girl ? girlOutfits : boyOutfits)[id % 4];
        Appearance dressed = Plain.Dressed(outfit);

        return dressed with
        {
            Body = Young(takesFirst ? first.Body : other.Body, girl),
            Child = true,
            Skin = Math.Clamp(skin, 0, Wardrobe.SkinTones.Count - 1),
            Hair = (girl ? girlHair : boyHair)[id % 6],
            HairColor = takesFirst ? first.HairColor : other.HairColor,
            HairAccent = shirt[(id + 2) % shirt.Length],
            BrowColor = takesFirst ? first.HairColor : other.HairColor,
            Eyes = takesFirst ? other.Eyes : first.Eyes,
            OutfitVariant = id % 3 == 0 ? Wardrobe.Outfits[outfit].Variants.Count - 1 : 0,
            OutfitColor = shirt[(id + (girl ? 3 : 0)) % shirt.Length],
        };
    }

    /// <summary>Varies a traveller's look by the diner, so two of the same kind at the tavern do not match.</summary>
    /// <param name="guest">The look of the kind of traveller.</param>
    /// <param name="id">The diner's identifier.</param>
    /// <returns>The appearance.</returns>
    public static Appearance Diner(Appearance guest, int id)
    {
        int[] tints = [0, 4, 9, 13, 18, 21];
        return guest with { OutfitColor = id % 3 == 0 ? guest.OutfitColor : tints[(guest.OutfitColor + id) % tints.Length], OutfitColor2 = id % 2 == 0 ? guest.OutfitColor2 : tints[(guest.OutfitColor2 + id) % tints.Length] };
    }

    // A child takes after a parent's build, though not after their age, and a girl's or boy's own shape.
    private static BodyType Young(BodyType parent, bool girl)
        => parent == BodyType.Broad ? BodyType.Broad : girl ? BodyType.Feminine : BodyType.Masculine;

    private static bool Near(string first, string second)
    {
        int one = Convert.ToInt32(first, 16);
        int two = Convert.ToInt32(second, 16);
        int red = (one >> 16) - (two >> 16);
        int green = ((one >> 8) & 255) - ((two >> 8) & 255);
        int blue = (one & 255) - (two & 255);
        return (red * red) + (green * green) + (blue * blue) < 45 * 45;
    }
}
