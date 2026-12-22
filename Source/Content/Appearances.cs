namespace Markwardt.TownSim;

/// <summary>How characters are first dressed: the presets of older saves, a random person in the starting outfit for a newcomer, a child's inheritance and a traveller's variation.</summary>
internal static class Appearances
{
    /// <summary>Gets the look of someone who has none yet.</summary>
    public static Appearance Plain { get; } = new();

    /// <summary>Gets what a new character starts as: no facial hair, in the farmhand's outfit in a dark blue shirt, black trousers and dark brown boots.</summary>
    public static Appearance Starting { get; } = new() { Beard = 0, Outfit = 0, OutfitColor = 13, OutfitColor2 = 4, OutfitColor3 = 20 };

    /// <summary>Gets the parts a new character starts with as <see cref="Starting" /> has them, rather than by chance.</summary>
    public static AppearancePart StartingParts { get; } = AppearancePart.Beard | AppearancePart.Outfit | AppearancePart.OutfitColor | AppearancePart.OutfitColor2 | AppearancePart.OutfitColor3;

    /// <summary>Gets every part there is, which is all a request to lock may name.</summary>
    public static AppearancePart Parts { get; } = Enum.GetValues<AppearancePart>().Aggregate(AppearancePart.None, (all, part) => all | part);

    /// <summary>Gets the eight looks farmers could once wear, as appearances; the index is the old look.</summary>
    public static IReadOnlyList<Appearance> Farmers { get; } =
    [
        new() { Body = BodyType.Masculine, Skin = 2, Hair = 2, HairColor = 3, Eyes = 1, OutfitColor = 5, OutfitColor2 = 13, OutfitColor3 = 17 },
        new() { Body = BodyType.Masculine, Skin = 1, Hair = 5, HairColor = 6, Eyes = 4, OutfitColor = 12, OutfitColor2 = 21, OutfitColor3 = 3 },
        new() { Body = BodyType.Feminine, Skin = 4, Hair = 13, HairColor = 1, Eyes = 1, HairAccent = 16, Outfit = 8, OutfitColor = 0, OutfitColor2 = 9, OutfitColor3 = 3 },
        new() { Body = BodyType.Feminine, Skin = 1, Hair = 9, HairColor = 9, Eyes = 1, Outfit = 1, OutfitColor = 13, OutfitColor2 = 0, OutfitColor3 = 17 },
        new() { Body = BodyType.Masculine, Skin = 6, Hair = 1, HairColor = 1, Eyes = 0, OutfitColor = 6, OutfitColor2 = 21, OutfitColor3 = 20 },
        new() { Body = BodyType.Masculine, Skin = 3, Hair = 3, HairColor = 12, Eyes = 3, Outfit = 3, OutfitColor = 0, OutfitColor2 = 17, OutfitColor3 = 3 },
        new() { Body = BodyType.Feminine, Skin = 1, Hair = 11, HairColor = 13, Eyes = 4, Outfit = 7, OutfitColor = 16, OutfitColor2 = 0 },
        new() { Body = BodyType.Feminine, Skin = 5, Hair = 17, HairColor = 1, Eyes = 1, Outfit = 6, OutfitChoices = new("11"), OutfitColor = 7, OutfitColor2 = 13, OutfitColor3 = 20 },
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

        return Enum.IsDefined(look.Body)
            && look.Skin >= 0 && look.Skin < Wardrobe.SkinTones.Count
            && look.Hair >= 0 && look.Hair < Wardrobe.Hairs.Count
            && Wardrobe.Hairs[look.Hair].Valid(look.HairChoices)
            && look.HairColor >= 0 && look.HairColor < Wardrobe.HairColors.Count
            && Cloth(look.HairAccent)
            && look.Eyes >= 0 && look.Eyes < Wardrobe.EyeColors.Count
            && look.Beard >= 0 && look.Beard < Wardrobe.Beards.Count
            && look.Outfit >= 0 && look.Outfit < Wardrobe.Outfits.Count
            && Wardrobe.Outfits[look.Outfit].Valid(look.OutfitChoices)
            && Cloth(look.OutfitColor) && Cloth(look.OutfitColor2) && Cloth(look.OutfitColor3);
    }

    /// <summary>Tells whether three attires are all something the wardrobe has: each a valid look of its concept, sharing every trait and with a helmet only in the combat attire.</summary>
    /// <param name="attires">The attires.</param>
    /// <returns>True when nothing is out of range or out of place.</returns>
    public static bool Valid(Attires attires)
    {
        Appearance[] all = [attires.Warm, attires.Cold, attires.Combat];

        bool Fits(Appearance look, AttireKind kind)
            => Valid(look) && Wardrobe.Outfits[look.Outfit].Valid(look.OutfitChoices, kind.Concept) && Wardrobe.Outfits[look.Outfit].Concepts.HasFlag(kind.Concept)
                && Wardrobe.Hairs[look.Hair].Valid(look.HairChoices, kind.Concept) && Wardrobe.Hairs[look.Hair].Concepts.HasFlag(kind.Concept)
                && look.Helmet >= 0 && look.Helmet < Wardrobe.Helmets.Count && Wardrobe.Helmets[look.Helmet].Valid(look.HelmetChoices) && (kind == AttireKind.Combat || look.Helmet == 0);

        return Fits(attires.Warm, AttireKind.Warm) && Fits(attires.Cold, AttireKind.Cold) && Fits(attires.Combat, AttireKind.Combat)
            && all.All(look => look.Body == all[0].Body && look.Skin == all[0].Skin && look.HairColor == all[0].HairColor && look.Eyes == all[0].Eyes && look.Beard == all[0].Beard && look.Child == all[0].Child);
    }

    /// <summary>Makes attires fit for a player: what the wardrobe has, grown up.</summary>
    /// <param name="attires">The attires asked for.</param>
    /// <returns>The same attires as an adult.</returns>
    public static Attires Grown(Attires attires)
        => attires with { Warm = Grown(attires.Warm), Cold = Grown(attires.Cold), Combat = Grown(attires.Combat) };

    /// <summary>Makes an appearance fit for a player: what the wardrobe has, grown up.</summary>
    /// <param name="look">The appearance asked for.</param>
    /// <returns>The same look as an adult.</returns>
    public static Appearance Grown(Appearance look)
        => look with { Child = false };

    /// <summary>Makes a newcomer: a random person with normal eyebrows in the starting outfit, who differs from the ones already in the game while they can.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="worn">How the others look.</param>
    /// <returns>The appearance.</returns>
    public static Appearance Pleasant(Random random, IEnumerable<Appearance> worn)
    {
        List<Appearance> taken = [.. worn];
        Appearance made = Starting;

        for (int attempt = 0; attempt < 24; attempt++)
        {
            made = Reroll(random, Starting, StartingParts);

            if (!taken.Any(other => other.Skin == made.Skin && other.Hair == made.Hair && other.HairColor == made.HairColor))
            {
                break;
            }
        }

        return made;
    }

    /// <summary>Draws every part of a look again by chance but those kept. The eyebrows are always normal or long, the facial hair and anything worn in the hair more often none than not, the skin is never the colour of the outfit's first colour, the hair never that colour or the skin's, the outfit's colours differ from each other, and the eyebrows take the hair's colour. Unless any body is asked for, only what suits the body drawn or kept is drawn: feminine bodies get no facial hair and only feminine hairstyles, options and outfits, masculine bodies only masculine ones, with no hair accessories, skirts, pinks, purples or cyans.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="look">The look to change.</param>
    /// <param name="kept">The parts left as they are.</param>
    /// <param name="kind">The attire the outfit and hairstyle are drawn for, which offers only what suits it, or null for any.</param>
    /// <param name="anyBody">Whether everything is drawn whatever the body, rather than only what suits it.</param>
    /// <returns>The changed look.</returns>
    public static Appearance Reroll(Random random, Appearance look, AppearancePart kept = AppearancePart.None, AttireKind? kind = null, bool anyBody = false)
    {
        AttireConcepts concept = kind?.Concept ?? AttireConcepts.All;
        bool Drawn(AppearancePart part)
            => !kept.HasFlag(part);

        int Any(int count)
            => random.Next(count);

        T Pick<T>(IReadOnlyList<T> options)
            => options[Any(options.Count)];

        BodyType body = Drawn(AppearancePart.Body) ? (BodyType)Any(Wardrobe.Bodies.Count) : look.Body;
        Presentation shown = anyBody ? Presentation.Both : body.Shown;
        bool Fits(Presentation fit)
            => (fit & shown) != Presentation.None;

        bool Colored(IReadOnlyList<int> unsuited, int color)
            => shown != Presentation.Masculine || !unsuited.Contains(color);

        int clothes = Wardrobe.ClothColors.Count;
        string skinNow = Wardrobe.SkinTones[look.Skin];
        // A padlocked color is kept clear of by those drawn around it.
        bool Free(AppearancePart part, int held, int color)
            => Drawn(part) || color != held;

        bool Dressy(int color)
            => Colored(Wardrobe.FeminineClothColors, color);

        int[] firsts = [.. Enumerable.Range(0, clothes).Where(color => Dressy(color) && (Drawn(AppearancePart.Skin) || !Near(Wardrobe.ClothColors[color], skinNow)) && Free(AppearancePart.OutfitColor2, look.OutfitColor2, color) && Free(AppearancePart.OutfitColor3, look.OutfitColor3, color))];
        int first = Drawn(AppearancePart.OutfitColor) && firsts.Length > 0 ? firsts[Any(firsts.Length)] : look.OutfitColor;
        string top = Wardrobe.ClothColors[first];

        int[] skins = [.. Enumerable.Range(0, Wardrobe.SkinTones.Count).Where(tone => !Near(Wardrobe.SkinTones[tone], top))];
        int skin = Drawn(AppearancePart.Skin) && skins.Length > 0 ? skins[Any(skins.Length)] : look.Skin;

        // The last four hair colors are the unnatural ones, which turn up now and then.
        int natural = Wardrobe.HairColors.Count - 4;
        bool fantasy = random.Next(12) == 0;
        int[] colors = [.. Enumerable.Range(fantasy ? natural : 0, fantasy ? 4 : natural).Where(color => Colored(Wardrobe.FeminineHairColors, color) && !Near(Wardrobe.HairColors[color], top) && !Near(Wardrobe.HairColors[color], Wardrobe.SkinTones[skin]))];
        int hairColor = Drawn(AppearancePart.HairColor) && colors.Length > 0 ? colors[Any(colors.Length)] : look.HairColor;
        int[] seconds = [.. Enumerable.Range(0, clothes).Where(color => Dressy(color) && color != first && Free(AppearancePart.OutfitColor3, look.OutfitColor3, color))];
        int second = Drawn(AppearancePart.OutfitColor2) && seconds.Length > 0 ? seconds[Any(seconds.Length)] : look.OutfitColor2;
        int[] thirds = [.. Enumerable.Range(0, clothes).Where(color => Dressy(color) && color != first && color != second)];
        int[] accents = [.. Enumerable.Range(0, clothes).Where(Dressy)];

        int[] styles = [.. Enumerable.Range(1, Wardrobe.Hairs.Count - 1).Where(index => Fits(Wardrobe.Hairs[index].Fit) && Wardrobe.Hairs[index].Suits(shown, concept))];
        int hair = Drawn(AppearancePart.Hair) ? (styles.Length == 0 || (random.Next(20) == 0 && Fits(Wardrobe.Hairs[0].Fit) && Wardrobe.Hairs[0].Suits(shown, concept)) ? 0 : styles[Any(styles.Length)]) : look.Hair;
        // Mostly worn the usual way, otherwise any of the rest that suits the body and goes together.
        Choices hairChoices = Drawn(AppearancePart.Hair) ? Wardrobe.Hairs[hair].Drawn(random, shown, Math.Pow(0.6, 1.0 / Math.Max(1, Wardrobe.Hairs[hair].Axes.Count)), concept) : look.HairChoices;

        int[] outfits = [.. Enumerable.Range(0, Wardrobe.Outfits.Count).Where(index => Fits(Wardrobe.Outfits[index].Fit) && Wardrobe.Outfits[index].Suits(shown, concept))];
        int outfit = Drawn(AppearancePart.Outfit) ? outfits[Any(outfits.Length)] : look.Outfit;

        return look with
        {
            Body = body,
            Skin = skin,
            Hair = hair,
            HairChoices = hairChoices,
            HairColor = hairColor,
            HairAccent = Drawn(AppearancePart.HairAccent) ? Pick(accents) : look.HairAccent,
            Eyes = Drawn(AppearancePart.Eyes) ? Any(Wardrobe.EyeColors.Count) : look.Eyes,
            Beard = !Drawn(AppearancePart.Beard) ? look.Beard : shown != Presentation.Feminine && random.Next(5) < 2 ? random.Next(1, Wardrobe.Beards.Count) : 0,
            Outfit = outfit,
            OutfitChoices = Drawn(AppearancePart.Outfit) ? Wardrobe.Outfits[outfit].Drawn(random, shown, 0, concept) : look.OutfitChoices,
            OutfitColor = first,
            OutfitColor2 = second,
            OutfitColor3 = Drawn(AppearancePart.OutfitColor3) && thirds.Length > 0 ? thirds[Any(thirds.Length)] : look.OutfitColor3,
        };
    }

    /// <summary>Draws every part of the attires again by chance but those kept: the shared traits once, then the outfit, hairstyle and, for the combat attire, helmet of each attire from what it offers.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="attires">The attires to change.</param>
    /// <param name="kept">The parts left as they are, in every attire.</param>
    /// <param name="known">The attires drawn again, or null for all three; the others only take the shared traits.</param>
    /// <param name="anyBody">Whether everything is drawn whatever the body, rather than only what suits it.</param>
    /// <returns>The changed attires.</returns>
    public static Attires Reroll(Random random, Attires attires, AppearancePart kept = AppearancePart.None, IReadOnlyList<AttireKind>? known = null, bool anyBody = false)
    {
        Appearance shared = Reroll(random, attires.Warm, kept, AttireKind.Warm, anyBody);
        AppearancePart same = kept | AppearancePart.Body | AppearancePart.Skin | AppearancePart.HairColor | AppearancePart.Eyes | AppearancePart.Beard;
        bool coldKnown = known is null || known.Contains(AttireKind.Cold);
        bool combatKnown = known is null || known.Contains(AttireKind.Combat);
        Appearance cold = coldKnown ? Reroll(random, shared.Wearing(attires.Cold.Attire), same, AttireKind.Cold, anyBody) : attires.Cold;
        Appearance combat = combatKnown ? Reroll(random, shared.Wearing(attires.Combat.Attire), same, AttireKind.Combat, anyBody) : attires.Combat;

        if (combatKnown && !kept.HasFlag(AppearancePart.Helmet))
        {
            Presentation shown = anyBody ? Presentation.Both : combat.Body.Shown;
            int[] helmets = [.. Enumerable.Range(1, Wardrobe.Helmets.Count - 1).Where(index => (Wardrobe.Helmets[index].Fit & shown) != Presentation.None)];
            int helmet = helmets[random.Next(helmets.Length)];
            combat = combat with { Helmet = helmet, HelmetChoices = Wardrobe.Helmets[helmet].Drawn(random, shown, 0.4) };
        }

        return attires.With(AttireKind.Warm, shared).With(AttireKind.Cold, cold).With(AttireKind.Combat, combat).With(AttireKind.Warm, shared);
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
        Presentation shown = girl ? Presentation.Feminine : Presentation.Masculine;
        int[] tints = [.. Enumerable.Range(0, shirt.Length).Select(index => shirt[index]).Where(color => girl || !Wardrobe.FeminineClothColors.Contains(color))];
        int[] heirlooms = [.. new[] { takesFirst ? first.HairColor : other.HairColor, first.HairColor, other.HairColor }.Where(color => girl || !Wardrobe.FeminineHairColors.Contains(color))];

        return dressed with
        {
            Body = girl ? BodyType.Feminine : BodyType.Masculine,
            Child = true,
            Skin = Math.Clamp(skin, 0, Wardrobe.SkinTones.Count - 1),
            Hair = (girl ? girlHair : boyHair)[id % 6],
            HairColor = heirlooms.Length > 0 ? heirlooms[0] : 1,
            HairAccent = tints[(id + 2) % tints.Length],
            Eyes = takesFirst ? other.Eyes : first.Eyes,
            OutfitChoices = Wardrobe.Outfits[outfit].Cut(shown, id % 3 == 0),
            OutfitColor = tints[(id + (girl ? 3 : 0)) % tints.Length],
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
