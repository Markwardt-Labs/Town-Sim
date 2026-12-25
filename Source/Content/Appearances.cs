namespace Markwardt.TownSim;

/// <summary>How characters are first dressed: the presets of older saves, a random person in the starting outfit for a newcomer, a child's inheritance and a traveller's variation.</summary>
internal static class Appearances
{
    // Each is written as a villager's attire is: the outfit, its options and its three colours. A child's skin is their parents', so the first two colours are never ones that skin has too.
    private static readonly string[] boyWear =
    [
        "Overalls|Bottoms=Shorts,Shoes=Sneakers,Design=Patches|12,7,0",
        "Graphic tee|Design=Star,Bottoms=Shorts,Shoes=Sneakers|5,13,7",
        "Farmhand|Bottoms=Rolled up,Layer=Braces,Shoes=Barefoot,Belt=None|0,2,20",
        "Sailor|Bottoms=Shorts,Neck=Kerchief|0,12,3",
        "Graphic tee|Design=Paw,Bottoms=Shorts,Shoes=Sandals|7,10,20",
        "Overalls|Bottoms=Rolled up,Shoes=Barefoot,Sleeves=None|9,0,20",
        "School uniform|Bottoms=Shorts,Neck=Bowtie,Legwear=Socks,Layer=Braces|0,13,5",
        "Graphic tee|Design=Sun,Bottoms=Cargo,Shoes=Sneakers|12,3,7",
        "Farmhand|Design=Plaid,Bottoms=Patched,Belt=None|5,13,20",
        "Graphic tee|Design=Halves,Bottoms=Shorts,Shoes=Sneakers|10,13,7",
        "Overalls|Design=Leaf,Bottoms=Shorts,Shoes=Sandals|21,7,20",
        "Graphic tee|Design=Stripes,Bottoms=Shorts,Shoes=Sneakers|6,13,0",
    ];

    private static readonly string[] girlWear =
    [
        "Sundress|Design=Flower,Shoes=Mary janes,Legwear=Socks|16,0,0",
        "Pinafore|Shoes=Mary janes,Legwear=Striped socks,Design=Heart|5,0,20",
        "Overalls|Bottoms=Shorts,Shoes=Sneakers,Design=Flower|15,7,0",
        "Blouse and skirt|Bottoms=Pleated skirt,Shoes=Mary janes,Legwear=Socks,Neck=Bowtie|0,12,3",
        "Sundress|Design=Dots,Sleeves=Puffed|7,0,0",
        "Graphic tee|Design=Heart,Bottoms=Shorts,Shoes=Sneakers|10,13,0",
        "School uniform|Bottoms=Pleated skirt,Neck=Bowtie,Legwear=Socks,Shoes=Mary janes|0,13,5",
        "Pinafore|Bottoms=Tiered skirt,Legwear=Socks,Design=Dots,Sleeves=Puffed|9,0,20",
        "Sundress|Design=Hem band,Trim=Lace|12,0,0",
        "Graphic tee|Design=Flower,Bottoms=Bloomers,Shoes=Sandals|16,0,5",
        "Sailor|Bottoms=Pleated skirt,Shoes=Mary janes|0,12,3",
        "Overalls|Design=Patches,Bottoms=Rolled up,Shoes=Barefoot|5,0,20",
    ];

    // Each is a hairstyle and its options.
    private static readonly string[] boyHair = ["Bowl|", "Messy|", "Spiky|", "Short crop|", "Shaggy|", "Side part|", "Curtains|"];

    private static readonly string[] girlHair = ["Twin tails|", "Bob|Accessory=Bow", "Pigtail braids|", "Ponytail|Accessory=Bow", "Space buns|", "Pixie|Accessory=Clip", "Bun|Accessory=Flower"];

    // The cloth colours that go with any other: the creams, grays and browns.
    private static readonly int[] quietCloth = [0, 1, 2, 3, 4, 18, 19, 20];

    // The cloth colours of which an outfit bears only one.
    private static readonly int[] loudCloth = [5, 6, 7, 8, 9, 11, 12, 14, 15, 16];

    // The cloth colours that skin has too: the browns, the maroon and the dusty pink.
    private static readonly int[] fleshCloth = [17, 18, 19, 20, 22];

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

    /// <summary>Draws every part of a look again by chance but those kept. The eyebrows are always normal or long, the facial hair and anything worn in the hair more often none than not, and the eyebrows take the hair's colour. So that the look reads and goes together, the skin is never the colour of any of the outfit's three colours, the hair never the first colour or the skin's, what is worn in the hair never the hair's colour, no two of the outfit's colours are alike, one of them at most is a loud one and the second and third are more often quiet ones than not, and each of the outfit's options is more often the usual one than not. Unless any body is asked for, only what suits the body drawn or kept is drawn: feminine bodies get no facial hair and only feminine hairstyles, options and outfits, masculine bodies only masculine ones, with no hair accessories, skirts, pinks, purples or cyans.</summary>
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

        bool Alike(int one, int two)
            => one == two || Near(Wardrobe.ClothColors[one], Wardrobe.ClothColors[two], 66);

        // Cloth of about the skin's colour looks like no clothes at all, and a brown or a pink does so from much further off than a cream, a gray or a dark blue.
        bool Bare(int color, int tone)
            => Near(Wardrobe.ClothColors[color], Wardrobe.SkinTones[tone], fleshCloth.Contains(color) ? 70 : 45);

        // A padlocked color is kept clear of by those drawn around it.
        bool Free(AppearancePart part, int held, int color)
            => Drawn(part) || !Alike(color, held);

        bool Dressy(int color)
            => Colored(Wardrobe.FeminineClothColors, color);

        bool Quiet(int color)
            => quietCloth.Contains(color);

        // Three colours drawn apart rarely go together: an outfit has one loud colour at most, no two that are alike, and its second and third are more often quiet ones than not.
        int Beside(int[] worn, int quietly, int tone, int held)
        {
            int[] going = [.. Enumerable.Range(0, clothes).Where(color => Dressy(color) && !Bare(color, tone) && worn.All(other => !Alike(color, other) && !(loudCloth.Contains(color) && loudCloth.Contains(other))))];
            int[] quiet = [.. going.Where(Quiet)];
            int[] bright = [.. going.Where(color => !Quiet(color))];
            int[] from = quiet.Length > 0 && (bright.Length == 0 || random.Next(10) < quietly) ? quiet : bright;

            return from.Length > 0 ? from[Any(from.Length)] : held;
        }

        int[] firsts = [.. Enumerable.Range(0, clothes).Where(color => Dressy(color) && (Drawn(AppearancePart.Skin) || !Bare(color, look.Skin)) && Free(AppearancePart.OutfitColor2, look.OutfitColor2, color) && Free(AppearancePart.OutfitColor3, look.OutfitColor3, color))];
        int first = Drawn(AppearancePart.OutfitColor) && firsts.Length > 0 ? firsts[Any(firsts.Length)] : look.OutfitColor;
        string top = Wardrobe.ClothColors[first];

        int[] skins = [.. Enumerable.Range(0, Wardrobe.SkinTones.Count).Where(tone => !Bare(first, tone))];
        int skin = Drawn(AppearancePart.Skin) && skins.Length > 0 ? skins[Any(skins.Length)] : look.Skin;

        // The unnatural hair colors turn up now and then.
        bool fantasy = random.Next(12) == 0;
        int[] colors = [.. Enumerable.Range(0, Wardrobe.HairColors.Count).Where(color => Wardrobe.UnnaturalHairColors.Contains(color) == fantasy && Colored(Wardrobe.FeminineHairColors, color) && !Near(Wardrobe.HairColors[color], top) && !Near(Wardrobe.HairColors[color], Wardrobe.SkinTones[skin]))];
        int hairColor = Drawn(AppearancePart.HairColor) && colors.Length > 0 ? colors[Any(colors.Length)] : look.HairColor;
        int second = Drawn(AppearancePart.OutfitColor2) ? Beside(Drawn(AppearancePart.OutfitColor3) ? [first] : [first, look.OutfitColor3], Quiet(first) ? 3 : 6, skin, look.OutfitColor2) : look.OutfitColor2;
        int third = Drawn(AppearancePart.OutfitColor3) ? Beside([first, second], Quiet(first) && Quiet(second) ? 0 : 7, skin, look.OutfitColor3) : look.OutfitColor3;
        // A bow, band or streak of the hair's own colour would not show.
        int[] accents = [.. Enumerable.Range(0, clothes).Where(color => Dressy(color) && !Near(Wardrobe.ClothColors[color], Wardrobe.HairColors[hairColor], 60))];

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
            OutfitChoices = Drawn(AppearancePart.Outfit) ? Wardrobe.Outfits[outfit].Drawn(random, shown, 0.6, concept) : look.OutfitChoices,
            OutfitColor = first,
            OutfitColor2 = second,
            OutfitColor3 = third,
        };
    }

    /// <summary>Draws every part of the attires again by chance but those kept: the shared traits once, then the outfit and, for the combat attire, helmet of each attire from what it offers. The hairstyle, what is worn in it and the first colour drawn for the warm attire go through all three, so that it is the same person in each.</summary>
    /// <param name="random">The chance.</param>
    /// <param name="attires">The attires to change.</param>
    /// <param name="kept">The parts left as they are, in every attire.</param>
    /// <param name="known">The attires drawn again, or null for all three; the others only take the shared traits.</param>
    /// <param name="anyBody">Whether everything is drawn whatever the body, rather than only what suits it.</param>
    /// <returns>The changed attires.</returns>
    public static Attires Reroll(Random random, Attires attires, AppearancePart kept = AppearancePart.None, IReadOnlyList<AttireKind>? known = null, bool anyBody = false)
    {
        Appearance shared = Reroll(random, attires.Warm, kept, AttireKind.Warm, anyBody);
        AppearancePart same = kept | AppearancePart.Body | AppearancePart.Skin | AppearancePart.HairColor | AppearancePart.Eyes | AppearancePart.Beard | AppearancePart.Hair | AppearancePart.HairAccent | AppearancePart.OutfitColor;
        bool coldKnown = known is null || known.Contains(AttireKind.Cold);
        bool combatKnown = known is null || known.Contains(AttireKind.Combat);

        Appearance Alike(Appearance own)
        {
            Appearance worn = shared.Wearing(own.Attire);

            return worn with
            {
                Hair = kept.HasFlag(AppearancePart.Hair) ? worn.Hair : shared.Hair,
                HairChoices = kept.HasFlag(AppearancePart.Hair) ? worn.HairChoices : shared.HairChoices,
                HairAccent = kept.HasFlag(AppearancePart.HairAccent) ? worn.HairAccent : shared.HairAccent,
                OutfitColor = kept.HasFlag(AppearancePart.OutfitColor) ? worn.OutfitColor : shared.OutfitColor,
            };
        }

        Appearance cold = coldKnown ? Reroll(random, Alike(attires.Cold), same, AttireKind.Cold, anyBody) : attires.Cold;
        Appearance combat = combatKnown ? Reroll(random, Alike(attires.Combat), same, AttireKind.Combat, anyBody) : attires.Combat;

        if (combatKnown && !kept.HasFlag(AppearancePart.Helmet))
        {
            Presentation shown = anyBody ? Presentation.Both : combat.Body.Shown;
            int[] helmets = [.. Enumerable.Range(1, Wardrobe.Helmets.Count - 1).Where(index => (Wardrobe.Helmets[index].Fit & shown) != Presentation.None)];
            int helmet = helmets[random.Next(helmets.Length)];
            combat = combat with { Helmet = helmet, HelmetChoices = Wardrobe.Helmets[helmet].Drawn(random, shown, 0.4) };
        }

        return attires.With(AttireKind.Warm, shared).With(AttireKind.Cold, cold).With(AttireKind.Combat, combat).With(AttireKind.Warm, shared);
    }

    /// <summary>Gives a child the looks of their parents and a child's clothes and hair of their own: one of twelve outfits and one of seven hairstyles for a boy or a girl, each worn as it was drawn for a child rather than with whatever options the wardrobe allows.</summary>
    /// <param name="girl">Whether they are drawn as a girl, which is the old second look.</param>
    /// <param name="first">One parent.</param>
    /// <param name="second">The other parent, or null when it is not known.</param>
    /// <param name="id">The child's identifier, which settles whom they take after and what they wear.</param>
    /// <returns>The child's appearance.</returns>
    public static Appearance Child(bool girl, Appearance first, Appearance? second, int id)
    {
        Appearance other = second ?? first;
        bool takesFirst = id % 2 == 0;
        int skin = (first.Skin + other.Skin + (id % 3 == 0 ? 1 : 0)) / 2;
        string[] wear = Chosen(girl ? girlWear : boyWear, id).Split('|');
        string[] style = Chosen(girl ? girlHair : boyHair, id).Split('|');
        int[] colors = [.. wear[2].Split(',').Select(int.Parse)];
        int[] ties = [5, 7, 12, 9, 0];
        (int outfit, Choices outfitChoices) = Named(Wardrobe.Outfits, wear[0], wear[1]);
        (int hair, Choices hairChoices) = Named(Wardrobe.Hairs, style[0], style[1]);
        int[] heirlooms = [.. new[] { takesFirst ? first.HairColor : other.HairColor, first.HairColor, other.HairColor }.Where(color => girl || !Wardrobe.FeminineHairColors.Contains(color))];

        return Plain with
        {
            Body = girl ? BodyType.Feminine : BodyType.Masculine,
            Child = true,
            Skin = Math.Clamp(skin, 0, Wardrobe.SkinTones.Count - 1),
            Hair = hair,
            HairChoices = hairChoices,
            HairColor = heirlooms.Length > 0 ? heirlooms[0] : 1,
            HairAccent = Chosen(ties, id),
            Eyes = takesFirst ? other.Eyes : first.Eyes,
            Outfit = outfit,
            OutfitChoices = outfitChoices,
            OutfitColor = colors[0],
            OutfitColor2 = colors[1],
            OutfitColor3 = colors[2],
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

    private static T Chosen<T>(T[] options, int id)
        => options[(int)((uint)id % (uint)options.Length)];

    private static (int Index, Choices Choices) Named(IReadOnlyList<IVariantSet> sets, string name, string picks)
    {
        int index = Enumerable.Range(0, sets.Count).FirstOrDefault(at => sets[at].Name == name, -1);

        if (index < 0)
        {
            throw new InvalidOperationException($"There is no {name} for a child to wear.");
        }

        IVariantSet set = sets[index];
        Choices choices = default;

        foreach (string pick in picks.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] named = pick.Split('=');
            int axis = set.AxisOf(named[0]);
            int option = axis < 0 ? -1 : Enumerable.Range(0, set.Axes[axis].Options.Count).FirstOrDefault(at => set.Axes[axis].Options[at].Name == named[1], -1);

            if (option < 0)
            {
                throw new InvalidOperationException($"A child wears {pick}, which {name} does not have.");
            }

            choices = choices.With(axis, option);
        }

        return (index, choices);
    }

    private static bool Near(string first, string second, int within = 45)
    {
        int one = Convert.ToInt32(first, 16);
        int two = Convert.ToInt32(second, 16);
        int red = (one >> 16) - (two >> 16);
        int green = ((one >> 8) & 255) - ((two >> 8) & 255);
        int blue = (one & 255) - (two & 255);
        return (red * red) + (green * green) + (blue * blue) < within * within;
    }
}
