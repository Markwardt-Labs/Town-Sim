namespace Markwardt.TownSim;

/// <summary>How characters are first dressed: the presets of older saves, a random person in the starting clothes for a newcomer, a child's inheritance and a traveller's variation.</summary>
internal static class Appearances
{
    /// <summary>Gets the look of someone who has none yet.</summary>
    public static Appearance Plain { get; } = new();

    /// <summary>Gets what a new character starts in: a dark blue T-shirt, black trousers and dark brown boots, with no accessory or facial hair.</summary>
    public static Appearance Starting { get; } = new() { Top = 0, TopColor = 13, Bottom = 0, BottomColor = 4, Shoes = 0, ShoeColor = 20, Accessory = 0, Beard = 0 };

    /// <summary>Gets the eight looks farmers could once wear, as appearances; the index is the old look.</summary>
    public static IReadOnlyList<Appearance> Farmers { get; } =
    [
        new() { Body = BodyType.Athletic, Skin = 2, Hair = 2, HairColor = 3, Eyes = 1, Top = 0, TopColor = 5, Bottom = 0, BottomColor = 13, Shoes = 0, ShoeColor = 17, BrowColor = 3 },
        new() { Body = BodyType.Athletic, Skin = 1, Hair = 5, HairColor = 6, Eyes = 4, Top = 0, TopColor = 12, Bottom = 0, BottomColor = 21, Shoes = 0, ShoeColor = 3, BrowColor = 6 },
        new() { Body = BodyType.Average, Skin = 4, Hair = 13, HairColor = 1, Eyes = 1, Top = 0, TopColor = 9, Bottom = 0, BottomColor = 18, Shoes = 0, ShoeColor = 3, BrowColor = 1 },
        new() { Body = BodyType.Average, Skin = 1, Hair = 9, HairColor = 9, Eyes = 1, Top = 0, TopColor = 15, Bottom = 0, BottomColor = 3, Shoes = 0, ShoeColor = 17, BrowColor = 9 },
        new() { Body = BodyType.Athletic, Skin = 6, Hair = 1, HairColor = 1, Eyes = 0, Top = 0, TopColor = 6, Bottom = 0, BottomColor = 21, Shoes = 0, ShoeColor = 20, BrowColor = 1 },
        new() { Body = BodyType.Average, Skin = 3, Hair = 3, HairColor = 12, Eyes = 3, Top = 0, TopColor = 0, Bottom = 0, BottomColor = 17, Shoes = 0, ShoeColor = 3, BrowColor = 12 },
        new() { Body = BodyType.Average, Skin = 1, Hair = 11, HairColor = 13, Eyes = 4, Top = 0, TopColor = 16, Bottom = 0, BottomColor = 13, Shoes = 0, ShoeColor = 17, BrowColor = 13 },
        new() { Body = BodyType.Average, Skin = 5, Hair = 17, HairColor = 1, Eyes = 1, Top = 0, TopColor = 7, Bottom = 0, BottomColor = 13, Shoes = 0, ShoeColor = 20, BrowColor = 1 },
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
        => Enum.IsDefined(look.Body) && Enum.IsDefined(look.Brows)
            && look.BrowColor >= 0 && look.BrowColor < Wardrobe.HairColors.Count
            && look.Skin >= 0 && look.Skin < Wardrobe.SkinTones.Count
            && look.Hair >= 0 && look.Hair < Wardrobe.HairStyles.Count
            && look.HairColor >= 0 && look.HairColor < Wardrobe.HairColors.Count
            && look.Eyes >= 0 && look.Eyes < Wardrobe.EyeColors.Count
            && look.Beard >= 0 && look.Beard < Wardrobe.Beards.Count
            && look.Top >= 0 && look.Top < Wardrobe.Tops.Count
            && look.TopColor >= 0 && look.TopColor < Wardrobe.ClothColors.Count
            && look.Bottom >= 0 && look.Bottom < Wardrobe.Bottoms.Count
            && look.BottomColor >= 0 && look.BottomColor < Wardrobe.ClothColors.Count
            && look.Shoes >= 0 && look.Shoes < Wardrobe.Shoes.Count
            && look.ShoeColor >= 0 && look.ShoeColor < Wardrobe.ClothColors.Count
            && look.Accessory >= 0 && look.Accessory < Wardrobe.Accessories.Count;

    /// <summary>Makes an appearance fit for a player: what the wardrobe has, grown up.</summary>
    /// <param name="look">The appearance asked for.</param>
    /// <returns>The same look as an adult.</returns>
    public static Appearance Grown(Appearance look)
        => look with { Child = false };

    /// <summary>Makes a newcomer: a random person in the starting clothes, who differs from the ones already in the game while they can.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="worn">How the others look.</param>
    /// <returns>The appearance.</returns>
    public static Appearance Pleasant(Random random, IEnumerable<Appearance> worn)
    {
        List<Appearance> taken = [.. worn];
        Appearance made = Starting;

        for (int attempt = 0; attempt < 24; attempt++)
        {
            made = Reroll(random, Starting);

            if (!taken.Any(other => other.Skin == made.Skin && other.Hair == made.Hair && other.HairColor == made.HairColor))
            {
                break;
            }
        }

        return made;
    }

    /// <summary>Draws again what a newcomer gets by chance, which is the person: the body type, skin, hair, eyes and eyebrows. The clothes, accessory and facial hair stay as they are, the skin is never the color of the top, and the hair is never the color of the top or the skin.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="look">The look to change.</param>
    /// <returns>The changed look.</returns>
    public static Appearance Reroll(Random random, Appearance look)
    {
        string top = Wardrobe.ClothColors[look.TopColor];
        int[] skins = [.. Enumerable.Range(0, Wardrobe.SkinTones.Count).Where(tone => !Near(Wardrobe.SkinTones[tone], top))];
        int skin = skins[random.Next(skins.Length)];

        // The last four hair colors are the unnatural ones, which turn up now and then.
        int natural = Wardrobe.HairColors.Count - 4;
        bool fantasy = random.Next(12) == 0;
        int[] colors = [.. Enumerable.Range(fantasy ? natural : 0, fantasy ? 4 : natural).Where(color => !Near(Wardrobe.HairColors[color], top) && !Near(Wardrobe.HairColors[color], Wardrobe.SkinTones[skin]))];
        int hairColor = colors[random.Next(colors.Length)];

        return look with
        {
            Body = (BodyType)random.Next(Wardrobe.Bodies.Count),
            Skin = skin,
            Hair = random.Next(20) == 0 ? 0 : random.Next(1, Wardrobe.HairStyles.Count),
            HairColor = hairColor,
            Eyes = random.Next(Wardrobe.EyeColors.Count),
            Brows = random.Next(20) switch { < 3 => BrowShape.None, < 14 => BrowShape.Normal, < 19 => BrowShape.Long, _ => BrowShape.Unibrow },
            BrowColor = hairColor,
        };
    }

    /// <summary>Gives a child the looks of their parents and the dress of the two children of older saves.</summary>
    /// <param name="girl">Whether they are drawn in the girl's clothes, which is the old second look.</param>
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
        int[] boyTops = [0, 1, 6, 9];
        int[] girlTops = [11, 0, 5, 11];
        int[] shirt = [9, 12, 5, 7, 15, 10, 13];

        return new Appearance
        {
            Body = Young(takesFirst ? first.Body : other.Body),
            Child = true,
            Skin = Math.Clamp(skin, 0, Wardrobe.SkinTones.Count - 1),
            Hair = (girl ? girlHair : boyHair)[id % 6],
            HairColor = takesFirst ? first.HairColor : other.HairColor,
            BrowColor = takesFirst ? first.HairColor : other.HairColor,
            Eyes = takesFirst ? other.Eyes : first.Eyes,
            Top = (girl ? girlTops : boyTops)[id % (girl ? girlTops.Length : boyTops.Length)],
            TopColor = shirt[(id + (girl ? 3 : 0)) % shirt.Length],
            Bottom = girl ? 2 : id % 3 == 0 ? 1 : 0,
            BottomColor = girl ? 19 : 13,
            Shoes = 1,
            ShoeColor = girl ? 17 : 20,
        };
    }

    /// <summary>Varies a traveller's look by the diner, so two of the same kind at the tavern do not match.</summary>
    /// <param name="guest">The look of the kind of traveller.</param>
    /// <param name="id">The diner's identifier.</param>
    /// <returns>The appearance.</returns>
    public static Appearance Diner(Appearance guest, int id)
    {
        int[] tints = [0, 4, 9, 13, 18, 21];
        return guest with { TopColor = id % 3 == 0 ? guest.TopColor : tints[(guest.TopColor + id) % tints.Length], BottomColor = id % 2 == 0 ? guest.BottomColor : tints[(guest.BottomColor + id) % tints.Length] };
    }

    // A child takes after a parent's body, though not after their age.
    private static BodyType Young(BodyType parent)
        => parent == BodyType.Elder ? BodyType.Average : parent;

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
