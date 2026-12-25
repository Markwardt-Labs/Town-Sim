namespace Markwardt.TownSim;

/// <summary>How a look is made to fit an attire: the defaults a new character is given for each, and the repairs that keep an attire to the outfits, helmets and options of its concept.</summary>
internal static class AttireDefaults
{
    /// <summary>Gets the outfit each attire starts with, by name, for a masculine and a feminine body.</summary>
    /// <param name="kind">The attire.</param>
    /// <param name="body">The body.</param>
    /// <returns>The name of the outfit.</returns>
    public static string OutfitFor(AttireKind kind, BodyType body)
        => kind switch
        {
            AttireKind.Warm => body == BodyType.Feminine ? "Sundress" : "Farmhand",
            AttireKind.Cold => "Winter parka",
            _ => "Chain mail",
        };

    /// <summary>Makes a look fit an attire: an outfit and helmet that the attire offers and a hairstyle there is, with the options of each repaired to ones it offers. Anything may be worn on either body, so nothing is replaced for not suiting it unless no way of wearing it does.</summary>
    /// <param name="look">The look.</param>
    /// <param name="kind">The attire.</param>
    /// <returns>The look, changed only where it did not fit.</returns>
    public static Appearance Concept(Appearance look, AttireKind kind)
    {
        AttireConcepts concept = kind.Concept;
        Presentation shown = look.Body.Shown;
        int outfit = look.Outfit;

        if (outfit < 0 || outfit >= Wardrobe.Outfits.Count || !Wardrobe.Outfits[outfit].Suits(Presentation.Both, concept))
        {
            outfit = Find(Wardrobe.Outfits, OutfitFor(kind, look.Body), concept, shown);
        }

        int hair = look.Hair;

        if (hair < 0 || hair >= Wardrobe.Hairs.Count)
        {
            hair = Find(Wardrobe.Hairs, "Short crop", concept, shown);
        }

        int helmet = kind == AttireKind.Combat ? Math.Clamp(look.Helmet, 0, Wardrobe.Helmets.Count - 1) : 0;
        OutfitInfo outfitting = Wardrobe.Outfits[outfit];
        Appearance fitted = look with
        {
            Outfit = outfit,
            OutfitChoices = outfitting.Repaired(outfit == look.Outfit ? look.OutfitChoices : Choices.Usual, concept),
            Hair = hair,
            HairChoices = Wardrobe.Hairs[hair].Repaired(hair == look.Hair ? look.HairChoices : Choices.Usual, concept),
            Helmet = helmet,
            HelmetChoices = Wardrobe.Helmets[helmet].Repaired(helmet == look.Helmet ? look.HelmetChoices : Choices.Usual),
        };

        return outfit == look.Outfit ? fitted : fitted.Dressed(outfit) with { OutfitChoices = outfitting.Repaired(Choices.Usual, concept), HairAccent = look.HairAccent };
    }

    /// <summary>Makes a look in an attire keep to what suits its body: hairstyle, outfit, helmet, their options, the facial hair and the colors that are not for that body are changed for ones that are, and everything else stays.</summary>
    /// <param name="look">The look.</param>
    /// <param name="kind">The attire.</param>
    /// <returns>The look, changed only where it did not suit the body.</returns>
    public static Appearance Matched(Appearance look, AttireKind kind)
    {
        AttireConcepts concept = kind.Concept;
        Presentation shown = look.Body.Shown;
        Appearance fitted = Concept(look, kind);
        int outfit = Wardrobe.Outfits[fitted.Outfit].Matches(shown, concept) ? fitted.Outfit : Instead(Wardrobe.Outfits, OutfitFor(kind, look.Body), concept, shown);
        int hair = Wardrobe.Hairs[fitted.Hair].Matches(shown, concept) ? fitted.Hair : Instead(Wardrobe.Hairs, look.Body == BodyType.Feminine ? "Bob" : "Spiky", concept, shown);
        int helmet = fitted.Helmet == 0 || Wardrobe.Helmets[fitted.Helmet].Matches(shown, concept) ? fitted.Helmet : 1;

        int Color(int color, IReadOnlyList<int> unsuited, int instead)
            => shown == Presentation.Masculine && unsuited.Contains(color) ? instead : color;

        return fitted with
        {
            Outfit = outfit,
            OutfitChoices = Wardrobe.Outfits[outfit].Fitted(outfit == fitted.Outfit ? fitted.OutfitChoices : Choices.Usual, shown, concept),
            Hair = hair,
            HairChoices = Wardrobe.Hairs[hair].Fitted(hair == fitted.Hair ? fitted.HairChoices : Choices.Usual, shown, concept),
            Helmet = helmet,
            HelmetChoices = Wardrobe.Helmets[helmet].Fitted(helmet == fitted.Helmet ? fitted.HelmetChoices : Choices.Usual, shown),
            Beard = shown == Presentation.Feminine ? 0 : fitted.Beard,
            HairColor = Color(fitted.HairColor, Wardrobe.FeminineHairColors, Appearances.Plain.HairColor),
            HairAccent = Color(fitted.HairAccent, Wardrobe.FeminineClothColors, Appearances.Starting.OutfitColor),
            OutfitColor = Color(fitted.OutfitColor, Wardrobe.FeminineClothColors, Appearances.Starting.OutfitColor),
            OutfitColor2 = Color(fitted.OutfitColor2, Wardrobe.FeminineClothColors, Appearances.Starting.OutfitColor2),
            OutfitColor3 = Color(fitted.OutfitColor3, Wardrobe.FeminineClothColors, Appearances.Starting.OutfitColor3),
        };
    }

    /// <summary>Dresses a look in what a new character wears in an attire, keeping everything shared.</summary>
    /// <param name="look">The look, of which the body, skin, hair colour, eyes and beard are kept.</param>
    /// <param name="kind">The attire.</param>
    /// <returns>The look in the attire's default outfit, with the hairstyle it already has and, so that it is the same person in it, the first colour of what it wore unless that is one of the outfit's own other two.</returns>
    public static Appearance Default(Appearance look, AttireKind kind)
    {
        AttireConcepts concept = kind.Concept;
        Presentation shown = look.Body.Shown;
        int outfit = Find(Wardrobe.Outfits, OutfitFor(kind, look.Body), concept, shown);
        Appearance dressed = look.Dressed(outfit) with { OutfitChoices = Wardrobe.Outfits[outfit].Repaired(Choices.Usual, concept), Helmet = 0, HelmetChoices = default };

        if (look.OutfitColor != dressed.OutfitColor2 && look.OutfitColor != dressed.OutfitColor3)
        {
            dressed = dressed with { OutfitColor = look.OutfitColor };
        }

        if (kind == AttireKind.Combat)
        {
            dressed = dressed with { Helmet = 1, HelmetChoices = Wardrobe.Helmets[1].Repaired(Choices.Usual) };
        }

        return Concept(dressed, kind);
    }

    // What is put on in place of something that does not suit the body: the named one when it does, and otherwise the first that does past the first of all, which is no hair.
    private static int Instead(IReadOnlyList<IVariantSet> sets, string name, AttireConcepts concept, Presentation shown)
    {
        int[] matching = [.. Enumerable.Range(0, sets.Count).Where(index => sets[index].Matches(shown, concept))];

        return matching.OrderByDescending(index => sets[index].Name == name).ThenBy(index => index == 0).First();
    }

    private static int Find(IReadOnlyList<OutfitInfo> outfits, string name, AttireConcepts concept, Presentation shown)
    {
        int found = outfits.ToList().FindIndex(outfit => outfit.Name == name && outfit.Suits(shown, concept));

        return found >= 0 ? found : outfits.ToList().FindIndex(outfit => outfit.Suits(shown, concept));
    }

    private static int Find(IReadOnlyList<HairInfo> hairs, string name, AttireConcepts concept, Presentation shown)
    {
        int found = hairs.ToList().FindIndex(hair => hair.Name == name && hair.Suits(shown, concept));

        return found >= 0 ? found : hairs.ToList().FindIndex(hair => hair.Suits(shown, concept));
    }
}
