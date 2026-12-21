namespace Markwardt.TownSim;

/// <summary>How a look is made to fit an attire: the defaults a new character is given for each, and the repairs that keep an attire to the outfits, hairstyles and options of its concept.</summary>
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

    /// <summary>Makes a look fit an attire: an outfit, hairstyle and helmet that the attire offers, with the options of each repaired to ones it offers.</summary>
    /// <param name="look">The look.</param>
    /// <param name="kind">The attire.</param>
    /// <returns>The look, changed only where it did not fit.</returns>
    public static Appearance Concept(Appearance look, AttireKind kind)
    {
        AttireConcepts concept = kind.Concept;
        Presentation shown = look.Body.Shown;
        int outfit = look.Outfit;

        if (outfit < 0 || outfit >= Wardrobe.Outfits.Count || !Wardrobe.Outfits[outfit].Suits(shown, concept))
        {
            outfit = Find(Wardrobe.Outfits, OutfitFor(kind, look.Body), concept, shown);
        }

        int hair = look.Hair;

        if (hair < 0 || hair >= Wardrobe.Hairs.Count || !Wardrobe.Hairs[hair].Suits(shown, concept))
        {
            hair = Find(Wardrobe.Hairs, kind == AttireKind.Combat ? "Ponytail" : "Short crop", concept, shown);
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

    /// <summary>Dresses a look in what a new character wears in an attire, keeping everything shared.</summary>
    /// <param name="look">The look, of which the body, skin, hair colour, eyes and beard are kept.</param>
    /// <param name="kind">The attire.</param>
    /// <returns>The look in the attire's default outfit, with the hairstyle it already has if the attire offers it.</returns>
    public static Appearance Default(Appearance look, AttireKind kind)
    {
        AttireConcepts concept = kind.Concept;
        Presentation shown = look.Body.Shown;
        int outfit = Find(Wardrobe.Outfits, OutfitFor(kind, look.Body), concept, shown);
        Appearance dressed = look.Dressed(outfit) with { OutfitChoices = Wardrobe.Outfits[outfit].Repaired(Choices.Usual, concept), Helmet = 0, HelmetChoices = default };

        if (kind == AttireKind.Combat)
        {
            dressed = dressed with { Helmet = 1, HelmetChoices = Wardrobe.Helmets[1].Repaired(Choices.Usual) };
        }

        return Concept(dressed, kind);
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
