namespace Markwardt.TownSim;

/// <summary>Which attire concepts every outfit, hairstyle and option of the wardrobe fits: warm for light, short and airy, cold for heavy, long and wrapped up, combat for armour, practical and tied back. What is not listed here fits every attire.</summary>
internal static class AttireTags
{
    private static readonly AttireConcepts w = AttireConcepts.Warm;
    private static readonly AttireConcepts c = AttireConcepts.Cold;
    private static readonly AttireConcepts b = AttireConcepts.Combat;

    /// <summary>Gets the concepts of each outfit by name.</summary>
    public static IReadOnlyDictionary<string, AttireConcepts> OutfitConcepts { get; } = new Dictionary<string, AttireConcepts>
    {
        ["Farmhand"] = w,
        ["Overalls"] = w | c,
        ["Graphic tee"] = w,
        ["Button-up"] = w | c,
        ["Waistcoat"] = w | c,
        ["Hoodie"] = c,
        ["Sweater"] = c,
        ["Sundress"] = w,
        ["Blouse and skirt"] = w | c,
        ["Apron"] = w,
        ["Jacket"] = c | b,
        ["Tunic"] = w | c | b,
        ["Summer"] = w,
        ["Winter"] = c,
        ["Flannel"] = w | c,
        ["Sailor"] = w,
        ["Raincoat"] = c,
        ["Pinafore"] = w | c,
        ["Cardigan"] = c,
        ["School uniform"] = w | c,
        ["Poncho traveler"] = c | b,
        ["Chef whites"] = w,
        ["Blacksmith"] = w | b,
        ["Fisher"] = w | c,
        ["Merchant"] = w | c,
        ["Scholar robe"] = w | c,
        ["Monk robe"] = w | c | b,
        ["Hiking"] = w | b,
        ["Pajamas"] = w | c,
        ["Festival tunic"] = w | c,
        ["Cloak and tunic"] = c | b,
        ["Beachwear"] = w,
        ["Winter parka"] = c,
        ["Lab coat"] = w,
        ["Gardener"] = w,
        ["Dancer"] = w,
        ["Guard"] = w | c | b,
        ["Island sarong"] = w,
        ["Scarf and coat"] = c,
        ["Cozy"] = c,
        ["Chain mail"] = b,
        ["Plate armour"] = b,
        ["Leather armour"] = b | c,
        ["Ranger"] = b | c,
        ["Gambeson"] = b | c,
        ["Knight"] = b,
        ["Battle robe"] = b | c,
        ["Berserker"] = b,
    };

    /// <summary>Gets the concepts of each hairstyle that is not for every attire: the ones that suit a fight, being short, tied back or cropped.</summary>
    public static IReadOnlyList<string> CombatHair { get; } =
        ["Bald", "Buzz", "Short crop", "Side part", "Slicked back", "Pixie", "Ponytail", "Bun", "Braid", "Mohawk", "Undercut", "Top knot", "Fauxhawk", "Flat top", "Monk tonsure", "Fishtail braid", "Chignon", "French twist", "Pigtail braids", "Twin tails", "Quiff", "Wolf cut"];

    private static IReadOnlyDictionary<string, AttireConcepts> Options { get; } = new Dictionary<string, AttireConcepts>
    {
        ["Bottoms:Shorts"] = w,
        ["Bottoms:Capris"] = w,
        ["Bottoms:Rolled up"] = w | b,
        ["Bottoms:Skirt"] = w,
        ["Bottoms:Bloomers"] = w,
        ["Bottoms:Culottes"] = w,
        ["Bottoms:Pleated skirt"] = w | c,
        ["Bottoms:Banded skirt"] = w,
        ["Bottoms:Striped skirt"] = w,
        ["Bottoms:Long skirt"] = w | c,
        ["Bottoms:Maxi skirt"] = w | c,
        ["Bottoms:Kilt"] = w | c | b,
        ["Bottoms:Wide trousers"] = w | c,
        ["Bottoms:Leggings"] = w | c | b,
        ["Bottoms:Joggers"] = w | c,
        ["Shoes:Sandals"] = w,
        ["Shoes:Barefoot"] = w,
        ["Shoes:Slippers"] = w,
        ["Shoes:Clogs"] = w,
        ["Shoes:Gladiators"] = w | b,
        ["Shoes:Anklets"] = w,
        ["Shoes:Sneakers"] = w,
        ["Shoes:Mary janes"] = w | c,
        ["Shoes:Shoes"] = w | c,
        ["Shoes:Wellingtons"] = c,
        ["Shoes:Tall boots"] = c | b,
        ["Shoes:Riding boots"] = c | b,
        ["Shoes:Cuffed boots"] = c | b,
        ["Neck:Scarf"] = c,
        ["Neck:Muffler"] = c,
        ["Neck:Bandana"] = w | b,
        ["Neck:Kerchief"] = w,
        ["Neck:Hood"] = c | b,
        ["Neck:Fur collar"] = c,
        ["Neck:Ruff"] = w | c,
        ["Neck:Cravat"] = w | c,
        ["Neck:Necktie"] = w | c,
        ["Neck:Bowtie"] = w | c,
        ["Neck:Choker"] = w,
        ["Neck:Beads"] = w,
        ["Neck:Pendant"] = w | c,
        ["Neck:Pearls"] = w,
        ["Sleeves:None"] = w,
        ["Sleeves:Short"] = w,
        ["Sleeves:Elbow"] = w,
        ["Sleeves:Long"] = c | b,
        ["Sleeves:Rolled"] = w | b,
        ["Sleeves:Cuffed"] = c | b,
        ["Wrists:Bracelet"] = w,
        ["Wrists:Cuff"] = w | b,
        ["Wrists:Bangles"] = w,
        ["Wrists:Wristband"] = w | b,
        ["Wrists:Watch"] = w | c,
        ["Wrists:Fingerless"] = c | b,
        ["Wrists:Gloves"] = c | b,
        ["Layer:Vest"] = w | c | b,
        ["Layer:Apron"] = w,
        ["Layer:Braces"] = w | b,
        ["Layer:Sash"] = w | b,
        ["Layer:Poncho"] = c,
        ["Layer:Cape"] = c | b,
        ["Layer:Cloak"] = c | b,
        ["Layer:Shawl"] = c,
        ["Layer:Cardigan"] = c,
        ["Layer:Coat"] = c | b,
        ["Legwear:Tights"] = c,
        ["Legwear:Stockings"] = c,
        ["Legwear:Socks"] = w | c,
        ["Legwear:Striped socks"] = w | c,
        ["Belt:Rope"] = w | b,
        ["Belt:Sash"] = w,
        ["Belt:Obi"] = w,
        ["Belt:Studded"] = c | b,
        ["Layer:Plate"] = b,
        ["Layer:Mail"] = b,
        ["Layer:Brigandine"] = b | c,
        ["Layer:Pauldrons"] = b,
        ["Shoes:Greaves"] = b,
        ["Wrists:Gauntlets"] = b,
        ["Neck:Gorget"] = b,
        ["Trim:Embroidery"] = w | c,
        ["Trim:Lace"] = w,
        ["Trim:Fringe"] = w | c,
    };

    private static IReadOnlyDictionary<string, AttireConcepts> HairOptions { get; } = new Dictionary<string, AttireConcepts>
    {
        ["Accessory:Goggles"] = w | b,
        ["Accessory:Headphones"] = w | c,
        ["Accessory:Circlet"] = w,
        ["Accessory:Tiara"] = w,
        ["Accessory:Cat ears"] = w | c,
        ["Accessory:Flower crown"] = w,
        ["Accessory:Flower"] = w,
        ["Accessory:Bow"] = w | c,
        ["Accessory:Headscarf"] = w | c,
        ["Accessory:Eye patch"] = w | c | b,
        ["Ornament:Hairpins"] = w | c,
        ["Ornament:Big bow"] = w,
        ["Ornament:Leaf"] = w | b,
        ["Ornament:Bell"] = w,
        ["Ornament:Hair stick"] = w | c,
        ["Length:Short"] = w | b,
        ["Length:Chin"] = w | b,
        ["Length:Chest"] = w | c,
        ["Length:Waist"] = w | c,
        ["Streaks:Highlights"] = w | c,
        ["Streaks:Accent tips"] = w | c,
        ["Streaks:Pale tips"] = w | c,
        ["Volume:Fluffy"] = w | c,
    };

    /// <summary>Tags the outfits with the attires they and their options fit.</summary>
    /// <param name="outfits">The outfits.</param>
    /// <returns>The outfits, tagged.</returns>
    public static IReadOnlyList<OutfitInfo> Tag(IReadOnlyList<OutfitInfo> outfits)
        => [.. outfits.Select(outfit => outfit with { Concepts = OutfitConcepts.GetValueOrDefault(outfit.Name, AttireConcepts.All), Axes = Axes(outfit.Axes, Options) })];

    /// <summary>Tags the hairstyles with the attires they and their options fit.</summary>
    /// <param name="hairs">The hairstyles.</param>
    /// <returns>The hairstyles, tagged.</returns>
    public static IReadOnlyList<HairInfo> Tag(IReadOnlyList<HairInfo> hairs)
        => [.. hairs.Select(hair => hair with { Concepts = CombatHair.Contains(hair.Name) ? AttireConcepts.All : w | c, Axes = Axes(hair.Axes, HairOptions) })];

    private static IReadOnlyList<VariantAxis> Axes(IReadOnlyList<VariantAxis> axes, IReadOnlyDictionary<string, AttireConcepts> table)
        => [.. axes.Select(axis => axis with { Options = [.. axis.Options.Select(option => table.TryGetValue($"{axis.Name}:{option.Name}", out AttireConcepts concepts) ? option with { Concepts = concepts } : option)] })];
}
