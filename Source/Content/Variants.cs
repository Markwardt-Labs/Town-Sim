namespace Markwardt.TownSim;

/// <summary>The standard axes and options the wardrobe builds outfits and hairstyles from, so that one idea has one name and one meaning everywhere it applies. An option is named as the player sees it, and may be followed by a colon and a detail: the colour source of the piece it sets (<c>Sandals:Leather</c>), or the name of the accent a hair accessory shows (<c>Clip:Ties</c>).</summary>
internal static class Variants
{
    private static readonly string[] tallBoots = ["Tall boots", "Cuffed boots", "Riding boots", "Wellingtons", "Greaves", "Wraps"];

    /// <summary>Gets the combinations that do not work on any outfit that has the axes they name. Some cannot be worn at all, since they look wrong or make no sense: hosiery on bare feet or showing below capris, leg warmers over the straps of gladiators, straps up the shin under trousers, wide or flared trousers in tall boots, bracelets over long sleeves, ties over a cape, a hood on a shawl, short bottoms under a long coat, bands on sleeves that are not there. In the others one piece covers what another axis chose, which is then only not offered: hosiery under trousers or a long skirt, socks in a tall boot, the cuff of a sleeve under a glove, sleeves under a coat, what is worked on the chest or hips of a top (a print, patches, pockets, embroidery) under a layer that closes over it, and everything on the trunk of a top, with its belt, under what covers the whole trunk (a tabard, mail, a brigandine, plate).</summary>
    public static IReadOnlyList<VariantConflict> Rules { get; } =
    [
        Conflict(Is("Legwear", "Tights", "Socks", "Striped socks", "Stockings", "Fishnets"), Is("Shoes", "Sandals", "Barefoot", "Gladiators", "Anklets")),
        Conflict(Is("Legwear", "Leg warmers"), Is("Shoes", "Gladiators")),
        Conflict(Is("Legwear", "Tights", "Socks", "Striped socks", "Stockings", "Leg warmers", "Fishnets"), Is("Bottoms", "Capris")),
        Conflict(Is("Shoes", "Gladiators"), Is("Bottoms", "Trousers", "Leggings", "Wide trousers", "Cargo", "Joggers", "Patched", "Capris", "Culottes", "Maxi skirt", "Flared trousers", "Breeches", "Striped trousers", "Harem trousers")),
        Conflict(Is("Shoes", "Anklets"), Is("Bottoms", "Trousers", "Leggings", "Wide trousers", "Cargo", "Joggers", "Patched", "Maxi skirt", "Flared trousers", "Striped trousers")),
        Conflict(Is("Bottoms", "Wide trousers", "Flared trousers"), Is("Shoes", tallBoots)),
        Conflict(Is("Wrists", "Bracelet", "Cuff", "Bangles"), Is("Sleeves", "Long", "Cuffed")),
        Conflict(Is("Wrists", "Bracelet", "Cuff", "Bangles"), Is("Layer", "Cardigan", "Coat", "Jacket")),
        Conflict(Is("Neck", "Hood"), Is("Layer", "Shawl", "Fur mantle")),
        Conflict(Is("Neck", "Necktie", "Bowtie", "Cravat"), Is("Layer", "Cape", "Cloak", "Shawl", "Poncho")),
        Conflict(Is("Layer", "Coat", "Cloak"), Is("Bottoms", "Shorts", "Skirt", "Kilt", "Pleated skirt", "Banded skirt", "Striped skirt", "Bloomers", "Pencil skirt")),
        Conflict(Is("Design", "Sleeve bands"), Is("Sleeves", "None", "Rolled", "Cuffed", "Puffed")),
        Hides(Is("Legwear", "Tights", "Socks", "Striped socks", "Stockings", "Leg warmers", "Fishnets"), Is("Bottoms", "Trousers", "Leggings", "Wide trousers", "Cargo", "Joggers", "Patched", "Flared trousers", "Striped trousers", "Harem trousers")),
        Hides(Is("Legwear", "Socks", "Striped socks"), Is("Shoes", tallBoots)),
        Hides(Is("Legwear", "Socks", "Striped socks", "Stockings", "Leg warmers"), Is("Bottoms", "Maxi skirt")),
        Hides(Is("Legwear", "Stockings"), Is("Bottoms", "Long skirt"), Is("Shoes", tallBoots)),
        Hides(Is("Sleeves", "Cuffed"), Is("Wrists", "Wristband", "Watch", "Wrap", "Fingerless", "Gloves", "Gauntlets", "Bracers")),
        Hides(Is("Sleeves", "None", "Short", "Elbow", "Long", "Rolled", "Puffed"), Is("Layer", "Cardigan", "Coat", "Jacket")),
        Hides(Is("Design", "Star", "Heart", "Sun", "Moon", "Leaf", "Fish", "Paw", "Anchor", "Letters", "Emblem", "Flower", "Cross"), Is("Layer", "Apron", "Poncho", "Shawl")),
        Hides(Is("Design", "Patches"), Is("Layer", "Cardigan", "Coat")),
        Hides(Not("Design", "Plain", "Sleeve bands"), Is("Layer", "Tabard", "Mail", "Brigandine", "Plate", "Scales")),
        Hides(Is("Trim", "Pockets"), Is("Layer", "Vest", "Cardigan", "Coat", "Tabard", "Jacket")),
        Hides(Is("Trim", "Embroidery"), Is("Layer", "Poncho", "Tabard")),
        Hides(Is("Trim", "Epaulettes"), Is("Layer", "Cape", "Cloak", "Fur mantle")),
    ];

    /// <summary>Gets the combinations that do not work on any hairstyle that has the axes they name. Some cannot be worn at all: hair over an eye with an eye patch or glasses, headphones, ears, scarves and crowns where hair is tied up or something else sits, a tail or bun with a braid that hangs, which are two ways of tying the same hair, tips on a bun, and a braid round the crown under a band, a bow or a pair of ears that lies on it. In the others one piece takes the place of what another axis chose, which is then only not offered and not drawn: a length while the hair is tied up or braided, tips on hair cut short, a braid round the crown under a headscarf and a braided headband under whatever is worn round the head where it lies.</summary>
    public static IReadOnlyList<VariantConflict> HairRules { get; } =
    [
        Conflict(Is("Fringe", "Over left eye", "Over right eye"), Is("Accessory", "Eye patch", "Glasses")),
        Conflict(Is("Accessory", "Headphones"), Is("Ties", "Pigtails", "Low pigtails", "Double buns", "Side ponytail left", "Side ponytail right", "Top bun", "Half-up", "Low side bun left", "Low side bun right")),
        Conflict(Is("Accessory", "Cat ears", "Headscarf", "Tiara"), Is("Ties", "Top bun", "Double buns", "Half-up")),
        Conflict(Is("Accessory", "Flower crown"), Is("Ties", "Double buns")),
        Conflict(Is("Ornament", "Big bow"), Is("Accessory", "Tiara", "Headscarf", "Cat ears", "Headphones", "Goggles", "Flower crown")),
        Conflict(Is("Ornament", "Big bow"), Is("Ties", "Top bun", "Double buns", "Half-up")),
        Conflict(Is("Ornament", "Hairpins", "Leaf", "Feather", "Bell", "Ear flower"), Is("Accessory", "Headphones")),
        Conflict(Is("Ornament", "Hair stick"), Is("Accessory", "Headphones", "Headscarf", "Cat ears")),
        Conflict(Is("Ornament", "Feather"), Is("Accessory", "Cat ears")),
        Hides(Is("Streaks", "Accent tips", "Pale tips"), Is("Length", "Short")),
        Conflict(Is("Streaks", "Accent tips", "Pale tips"), Is("Ties", "Top bun", "Low bun", "Double buns", "Low side bun left", "Low side bun right")),
        Hides(Not("Length", "Default"), Is("Ties", "High ponytail", "Low ponytail", "Side ponytail left", "Side ponytail right", "Pigtails", "Low pigtails", "Top bun", "Low bun", "Double buns", "Low side bun left", "Low side bun right")),
        Hides(Not("Length", "Default"), Is("Braids", "Side braid left", "Side braid right", "Two braids", "Fishtail left", "Fishtail right")),
        Conflict(Is("Ties", "High ponytail", "Low ponytail", "Side ponytail left", "Side ponytail right", "Pigtails", "Low pigtails", "Top bun", "Low bun", "Double buns", "Low side bun left", "Low side bun right"), Is("Braids", "Side braid left", "Side braid right", "Two braids", "Fishtail left", "Fishtail right")),
        Conflict(Is("Braids", "Crown braid"), Is("Accessory", "Headband", "Bandana", "Tiara", "Flower crown", "Goggles", "Cat ears")),
        Hides(Is("Braids", "Crown braid"), Is("Accessory", "Headscarf")),
        Conflict(Is("Braids", "Crown braid"), Is("Ornament", "Big bow")),
        Hides(Is("Braids", "Braided headband"), Is("Accessory", "Headband", "Bandana", "Tiara", "Flower crown", "Headscarf")),
        Conflict(Is("Temples", "Shaved"), Is("Ties", "Pigtails", "Low pigtails")),
        Conflict(Is("Volume", "Fluffy"), Is("Ties", "Pigtails", "Double buns")),
        Conflict(Is("Volume", "Fluffy"), Is("Accessory", "Headphones")),
        Conflict(Is("Volume", "Tufted"), Is("Ties", "Top bun", "Double buns", "Half-up")),
    ];

    /// <summary>Makes the axis of the cut of trousers or skirt. The options are Trousers, Shorts, Skirt, Long skirt, Rolled up, Leggings, Wide trousers, Kilt, Capris, Cargo, Joggers, Bloomers, Culottes, Pleated skirt, Banded skirt, Maxi skirt, Patched, Striped skirt, Pencil skirt, Tiered skirt, Wrap skirt, Flared trousers, Breeches, Striped trousers and Harem trousers.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Bottoms.</returns>
    public static VariantAxis Bottoms(params string[] options)
        => Axis("Bottoms", options, (name, detail) => name switch
        {
            "Trousers" => Cut(name, 0, detail),
            "Shorts" => Cut(name, 1, detail),
            "Skirt" => Cut(name, 2, detail, Presentation.Feminine),
            "Long skirt" => Cut(name, 3, detail, Presentation.Feminine),
            "Rolled up" => Cut(name, 4, detail),
            "Leggings" => Cut(name, 5, detail),
            "Wide trousers" => Cut(name, 6, detail),
            "Kilt" => Cut(name, 7, detail, Presentation.Feminine),
            "Capris" => Cut(name, 8, detail),
            "Cargo" => Cut(name, 9, detail),
            "Joggers" => Cut(name, 10, detail),
            "Bloomers" => Cut(name, 11, detail, Presentation.Feminine),
            "Culottes" => Cut(name, 12, detail, Presentation.Feminine),
            "Pleated skirt" => Cut(name, 13, detail, Presentation.Feminine),
            "Banded skirt" => Cut(name, 14, detail, Presentation.Feminine),
            "Maxi skirt" => Cut(name, 15, detail, Presentation.Feminine),
            "Patched" => Cut(name, 16, detail),
            "Striped skirt" => Cut(name, 17, detail, Presentation.Feminine),
            "Pencil skirt" => Cut(name, 18, detail, Presentation.Feminine),
            "Tiered skirt" => Cut(name, 19, detail, Presentation.Feminine),
            "Wrap skirt" => Cut(name, 20, detail, Presentation.Feminine),
            "Flared trousers" => Cut(name, 21, detail),
            "Breeches" => Cut(name, 22, detail),
            "Striped trousers" => Cut(name, 23, detail),
            "Harem trousers" => Cut(name, 24, detail),
            _ => throw new ArgumentException($"There are no bottoms called {name}."),
        });

    /// <summary>Makes the axis of footwear. The options are Boots, Shoes, Sandals, Tall boots, Barefoot, Slippers, Clogs, Cuffed boots, Riding boots, Lace-ups, Gladiators, Sneakers, Mary janes, Wellingtons, Anklets, Greaves, Work boots, Fur boots, Heels, Wraps and Wooden sandals.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Shoes.</returns>
    public static VariantAxis Shoes(params string[] options)
        => Axis("Shoes", options, (name, detail) => name switch
        {
            "Boots" => Wear(name, 0, detail),
            "Shoes" => Wear(name, 1, detail),
            "Sandals" => Wear(name, 2, detail),
            "Tall boots" => Wear(name, 3, detail),
            "Barefoot" => Wear(name, 4, detail),
            "Slippers" => Wear(name, 5, detail),
            "Clogs" => Wear(name, 6, detail),
            "Cuffed boots" => Wear(name, 7, detail),
            "Riding boots" => Wear(name, 8, detail),
            "Lace-ups" => Wear(name, 9, detail),
            "Gladiators" => Wear(name, 10, detail),
            "Sneakers" => Wear(name, 11, detail),
            "Mary janes" => Wear(name, 12, detail, Presentation.Feminine),
            "Wellingtons" => Wear(name, 13, detail),
            "Anklets" => Wear(name, 14, detail, Presentation.Feminine),
            "Greaves" => Wear(name, 15, detail ?? "Steel"),
            "Work boots" => Wear(name, 16, detail),
            "Fur boots" => Wear(name, 17, detail),
            "Heels" => Wear(name, 18, detail, Presentation.Feminine),
            "Wraps" => Wear(name, 19, detail),
            "Wooden sandals" => Wear(name, 20, detail),
            _ => throw new ArgumentException($"There is no footwear called {name}."),
        });

    /// <summary>Makes the axis of what is worn about the neck. The options are None, Scarf, Muffler, Bandana, Bowtie, Necktie, Choker, Beads, Pendant, Pearls, Fur collar, Hood, Ruff, Cravat and Kerchief.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Neck.</returns>
    public static VariantAxis Neck(params string[] options)
        => Axis("Neck", options, (name, detail) => name switch
        {
            "None" => Option(name, new OutfitEffects { Neck = Neckwear.None, NeckCloth = Source(detail) }),
            "Scarf" => Option(name, new OutfitEffects { Neck = Neckwear.Scarf, NeckCloth = Source(detail) }),
            "Muffler" => Option(name, new OutfitEffects { Neck = Neckwear.Muffler, NeckCloth = Source(detail) }),
            "Bandana" => Option(name, new OutfitEffects { Neck = Neckwear.Bandana, NeckCloth = Source(detail) }),
            "Bowtie" => Option(name, new OutfitEffects { Neck = Neckwear.Bowtie, NeckCloth = Source(detail) }),
            "Necktie" => Option(name, new OutfitEffects { Neck = Neckwear.Necktie, NeckCloth = Source(detail) }),
            "Choker" => Option(name, new OutfitEffects { Neck = Neckwear.Choker, NeckCloth = Source(detail) }, Presentation.Feminine),
            "Beads" => Option(name, new OutfitEffects { Neck = Neckwear.Beads, NeckCloth = Source(detail) }, Presentation.Feminine),
            "Pendant" => Option(name, new OutfitEffects { Neck = Neckwear.Pendant, NeckCloth = Source(detail) }),
            "Pearls" => Option(name, new OutfitEffects { Neck = Neckwear.Pearls, NeckCloth = Source(detail) }, Presentation.Feminine),
            "Fur collar" => Option(name, new OutfitEffects { Neck = Neckwear.FurCollar, NeckCloth = Source(detail) }),
            "Hood" => Option(name, new OutfitEffects { Neck = Neckwear.Hood, NeckCloth = Source(detail) }),
            "Ruff" => Option(name, new OutfitEffects { Neck = Neckwear.Ruff, NeckCloth = Source(detail) }),
            "Cravat" => Option(name, new OutfitEffects { Neck = Neckwear.Cravat, NeckCloth = Source(detail) }),
            "Kerchief" => Option(name, new OutfitEffects { Neck = Neckwear.Kerchief, NeckCloth = Source(detail) }),
            "Gorget" => Option(name, new OutfitEffects { Neck = Neckwear.Gorget, NeckCloth = Source(detail) }),
            _ => throw new ArgumentException($"There is no neckwear called {name}."),
        });

    /// <summary>Makes the axis of what is printed on the top. The options are Plain, Stripes, Band, Star, Heart, Check and the twenty more that follow in the painter's list: Vertical stripes, Dots, Plaid, Sun, Moon, Leaf, Fish, Paw, Anchor, Letters, Halves, Emblem, Patches, Flower, Hem band, Sleeve bands, Diamonds, Cross, Chevrons and Gradient.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Design.</returns>
    public static VariantAxis Design(params string[] options)
        => Axis("Design", options, (name, detail) => name switch
        {
            "Plain" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.None, PrintCloth = Source(detail) }),
            "Stripes" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Stripes, PrintCloth = Source(detail) }),
            "Band" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Band, PrintCloth = Source(detail) }),
            "Star" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Star, PrintCloth = Source(detail) }),
            "Heart" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Heart, PrintCloth = Source(detail) }),
            "Check" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Check, PrintCloth = Source(detail) }),
            "Vertical stripes" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.VStripes, PrintCloth = Source(detail) }),
            "Dots" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Dots, PrintCloth = Source(detail) }),
            "Plaid" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Plaid, PrintCloth = Source(detail) }),
            "Sun" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Sun, PrintCloth = Source(detail) }),
            "Moon" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Moon, PrintCloth = Source(detail) }),
            "Leaf" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Leaf, PrintCloth = Source(detail) }),
            "Fish" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Fish, PrintCloth = Source(detail) }),
            "Paw" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Paw, PrintCloth = Source(detail) }),
            "Anchor" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Anchor, PrintCloth = Source(detail) }),
            "Letters" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Letters, PrintCloth = Source(detail) }),
            "Halves" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Halves, PrintCloth = Source(detail) }),
            "Emblem" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Emblem, PrintCloth = Source(detail) }),
            "Patches" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Patches, PrintCloth = Source(detail) }),
            "Flower" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Flower, PrintCloth = Source(detail) }),
            "Hem band" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.HemBand, PrintCloth = Source(detail) }),
            "Sleeve bands" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.SleeveBands, PrintCloth = Source(detail) }),
            "Diamonds" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Diamonds, PrintCloth = Source(detail) }),
            "Cross" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Cross, PrintCloth = Source(detail) }),
            "Chevrons" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Chevrons, PrintCloth = Source(detail) }),
            "Gradient" => Option(name, new OutfitEffects { Graphic = ShirtGraphic.Gradient, PrintCloth = Source(detail) }),
            _ => throw new ArgumentException($"There is no design called {name}."),
        });

    /// <summary>Makes the axis of how far the sleeves reach. The options are Default, None, Short, Elbow, Long, Rolled, Cuffed and Puffed.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Sleeves.</returns>
    public static VariantAxis Sleeves(params string[] options)
        => Axis("Sleeves", options, (name, detail) => name switch
        {
            "Default" => Option(name, new OutfitEffects { Sleeve = SleeveCut.Own }),
            "None" => Option(name, new OutfitEffects { Sleeve = SleeveCut.None }),
            "Short" => Option(name, new OutfitEffects { Sleeve = SleeveCut.Short }),
            "Elbow" => Option(name, new OutfitEffects { Sleeve = SleeveCut.Elbow }),
            "Long" => Option(name, new OutfitEffects { Sleeve = SleeveCut.Long }),
            "Rolled" => Option(name, new OutfitEffects { Sleeve = SleeveCut.Rolled }),
            "Cuffed" => Option(name, new OutfitEffects { Sleeve = SleeveCut.Cuffed }),
            "Puffed" => Option(name, new OutfitEffects { Sleeve = SleeveCut.Puffed }),
            _ => throw new ArgumentException($"There are no sleeves called {name}."),
        }) with
        { Describes = true };

    /// <summary>Makes the axis of what is worn over the top. The options are None, Vest, Apron, Cardigan, Cape, Cloak, Poncho, Tabard, Shawl, Shoulder sash, Braces, Coat, Jacket and Fur mantle, and the armour: Plate, Mail, Brigandine, Pauldrons and Scales.</summary>
    /// <param name="options">The options, the first being the usual one; one may be followed by the colour source of the garment.</param>
    /// <returns>The axis, named Layer.</returns>
    public static VariantAxis Layer(params string[] options)
        => Axis("Layer", options, (name, detail) => name switch
        {
            "None" => Option(name, new OutfitEffects { Over = Overwear.None, OverCloth = Source(detail) }),
            "Vest" => Option(name, new OutfitEffects { Over = Overwear.Vest, OverCloth = Source(detail) }),
            "Apron" => Option(name, new OutfitEffects { Over = Overwear.Apron, OverCloth = Source(detail) }),
            "Cardigan" => Option(name, new OutfitEffects { Over = Overwear.Cardigan, OverCloth = Source(detail) }),
            "Cape" => Option(name, new OutfitEffects { Over = Overwear.Cape, OverCloth = Source(detail) }),
            "Cloak" => Option(name, new OutfitEffects { Over = Overwear.Cloak, OverCloth = Source(detail) }),
            "Poncho" => Option(name, new OutfitEffects { Over = Overwear.Poncho, OverCloth = Source(detail) }),
            "Tabard" => Option(name, new OutfitEffects { Over = Overwear.Tabard, OverCloth = Source(detail) }),
            "Shawl" => Option(name, new OutfitEffects { Over = Overwear.Shawl, OverCloth = Source(detail) }),
            "Shoulder sash" => Option(name, new OutfitEffects { Over = Overwear.ShoulderSash, OverCloth = Source(detail) }),
            "Braces" => Option(name, new OutfitEffects { Over = Overwear.Braces, OverCloth = Source(detail) }),
            "Coat" => Option(name, new OutfitEffects { Over = Overwear.Coat, OverCloth = Source(detail) }),
            "Plate" => Option(name, new OutfitEffects { Over = Overwear.Plate, OverCloth = Source(detail) ?? ClothSource.Steel }),
            "Mail" => Option(name, new OutfitEffects { Over = Overwear.Mail, OverCloth = Source(detail) ?? ClothSource.Steel }),
            "Brigandine" => Option(name, new OutfitEffects { Over = Overwear.Brigandine, OverCloth = Source(detail) ?? ClothSource.Leather }),
            "Pauldrons" => Option(name, new OutfitEffects { Over = Overwear.Pauldrons, OverCloth = Source(detail) ?? ClothSource.Steel }),
            "Jacket" => Option(name, new OutfitEffects { Over = Overwear.Jacket, OverCloth = Source(detail) }),
            "Scales" => Option(name, new OutfitEffects { Over = Overwear.Scales, OverCloth = Source(detail) ?? ClothSource.Steel }),
            "Fur mantle" => Option(name, new OutfitEffects { Over = Overwear.Mantle, OverCloth = Source(detail) ?? ClothSource.Cream }),
            _ => throw new ArgumentException($"There is no garment called {name}."),
        });

    /// <summary>Makes the axis of what is worn on the wrists and hands. The options are None, Bracelet, Cuff, Bangles, Wristband, Watch, Strap, Wrap, Fingerless, Gloves, Gauntlets and Bracers.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Wrists.</returns>
    public static VariantAxis Wrists(params string[] options)
        => Axis("Wrists", options, (name, detail) => name switch
        {
            "None" => Option(name, new OutfitEffects { Wrists = Wristwear.None, WristCloth = Source(detail) }),
            "Bracelet" => Option(name, new OutfitEffects { Wrists = Wristwear.Bracelet, WristCloth = Source(detail) }),
            "Cuff" => Option(name, new OutfitEffects { Wrists = Wristwear.Cuff, WristCloth = Source(detail) }),
            "Bangles" => Option(name, new OutfitEffects { Wrists = Wristwear.Bangles, WristCloth = Source(detail) }),
            "Wristband" => Option(name, new OutfitEffects { Wrists = Wristwear.Wristband, WristCloth = Source(detail) }),
            "Watch" => Option(name, new OutfitEffects { Wrists = Wristwear.Watch, WristCloth = Source(detail) }),
            "Strap" => Option(name, new OutfitEffects { Wrists = Wristwear.Strap, WristCloth = Source(detail) }),
            "Wrap" => Option(name, new OutfitEffects { Wrists = Wristwear.Wrap, WristCloth = Source(detail) }),
            "Fingerless" => Option(name, new OutfitEffects { Wrists = Wristwear.Fingerless, WristCloth = Source(detail) }),
            "Gloves" => Option(name, new OutfitEffects { Wrists = Wristwear.Gloves, WristCloth = Source(detail) }),
            "Gauntlets" => Option(name, new OutfitEffects { Wrists = Wristwear.Gloves, WristCloth = Source(detail) ?? ClothSource.Steel }),
            "Bracers" => Option(name, new OutfitEffects { Wrists = Wristwear.Bracers, WristCloth = Source(detail) ?? ClothSource.Leather }),
            _ => throw new ArgumentException($"There is nothing for the wrists called {name}."),
        });

    /// <summary>Makes the axis of what covers the bare part of the legs. The options are Bare, Tights, Socks, Striped socks, Stockings, Leg warmers and Fishnets.</summary>
    /// <param name="options">The options, the first being the usual one; one may be followed by the colour source of the hosiery.</param>
    /// <returns>The axis, named Legwear.</returns>
    public static VariantAxis Legwear(params string[] options)
        => Axis("Legwear", options, (name, detail) => name switch
        {
            "Bare" => Option(name, new OutfitEffects { Legs = TownSim.Legwear.None, LegCloth = Source(detail) }),
            "Tights" => Option(name, new OutfitEffects { Legs = TownSim.Legwear.Tights, LegCloth = Source(detail) }),
            "Socks" => Option(name, new OutfitEffects { Legs = TownSim.Legwear.Socks, LegCloth = Source(detail) }),
            "Striped socks" => Option(name, new OutfitEffects { Legs = TownSim.Legwear.Striped, LegCloth = Source(detail) }),
            "Stockings" => Option(name, new OutfitEffects { Legs = TownSim.Legwear.Stockings, LegCloth = Source(detail) }),
            "Leg warmers" => Option(name, new OutfitEffects { Legs = TownSim.Legwear.Warmers, LegCloth = Source(detail) }),
            "Fishnets" => Option(name, new OutfitEffects { Legs = TownSim.Legwear.Fishnets, LegCloth = Source(detail) }),
            _ => throw new ArgumentException($"There is no legwear called {name}."),
        });

    /// <summary>Makes the axis of what closes a top at the waist. The options are Belt, None, Rope, Sash, Obi, Studded, Tool belt and Chain.</summary>
    /// <param name="options">The options, the first being the usual one; one may be followed by the colour source of the cloth.</param>
    /// <returns>The axis, named Belt.</returns>
    public static VariantAxis Belt(params string[] options)
        => Axis("Belt", options, (name, detail) => name switch
        {
            "Belt" => Option(name, new OutfitEffects { Waist = Waistwear.Belt, WaistCloth = Source(detail) }),
            "None" => Option(name, new OutfitEffects { Waist = Waistwear.None, WaistCloth = Source(detail) }),
            "Rope" => Option(name, new OutfitEffects { Waist = Waistwear.Rope, WaistCloth = Source(detail) }),
            "Sash" => Option(name, new OutfitEffects { Waist = Waistwear.Sash, WaistCloth = Source(detail) }),
            "Obi" => Option(name, new OutfitEffects { Waist = Waistwear.Obi, WaistCloth = Source(detail) }),
            "Studded" => Option(name, new OutfitEffects { Waist = Waistwear.Studded, WaistCloth = Source(detail) }),
            "Tool belt" => Option(name, new OutfitEffects { Waist = Waistwear.ToolBelt, WaistCloth = Source(detail) ?? ClothSource.Leather }),
            "Chain" => Option(name, new OutfitEffects { Waist = Waistwear.Chain, WaistCloth = Source(detail) }),
            _ => throw new ArgumentException($"There is no belt called {name}."),
        });

    /// <summary>Makes the axis of the detail worked into a top. The options are None, Pockets, Buttons, Embroidery, Lace, Fringe, Piping and Epaulettes.</summary>
    /// <param name="options">The options, the first being the usual one; one may be followed by the colour source of the trim.</param>
    /// <returns>The axis, named Trim.</returns>
    public static VariantAxis Trim(params string[] options)
        => Axis("Trim", options, (name, detail) => name switch
        {
            "None" => Option(name, new OutfitEffects { Trim = Trimming.None, TrimCloth = Source(detail) }),
            "Pockets" => Option(name, new OutfitEffects { Trim = Trimming.Pockets, TrimCloth = Source(detail) }),
            "Buttons" => Option(name, new OutfitEffects { Trim = Trimming.Buttons, TrimCloth = Source(detail) }),
            "Embroidery" => Option(name, new OutfitEffects { Trim = Trimming.Embroidery, TrimCloth = Source(detail) }),
            "Lace" => Option(name, new OutfitEffects { Trim = Trimming.Lace, TrimCloth = Source(detail) }),
            "Fringe" => Option(name, new OutfitEffects { Trim = Trimming.Fringe, TrimCloth = Source(detail) }),
            "Piping" => Option(name, new OutfitEffects { Trim = Trimming.Piping, TrimCloth = Source(detail) }),
            "Epaulettes" => Option(name, new OutfitEffects { Trim = Trimming.Epaulettes, TrimCloth = Source(detail) }),
            _ => throw new ArgumentException($"There is no trim called {name}."),
        });

    /// <summary>Makes the axis of what is worn in the hair or over the face. The options are None, Headband, Bow, Clip, Flower, Eye patch, Bandana, Flower crown, Goggles, Headphones, Circlet, Tiara, Cat ears, Headscarf and Glasses.</summary>
    /// <param name="options">The options, the first being the usual one; one with no colour of its own to name may be followed by the name of the accent that stays, as in <c>Clip:Ties</c>.</param>
    /// <returns>The axis, named Accessory.</returns>
    public static VariantAxis Accessory(params string[] options)
        => Axis("Accessory", options, (name, detail) => name switch
        {
            "None" => Worn(name, HairAccessory.None, null, detail),
            "Headband" => Worn(name, HairAccessory.Headband, "Headband", detail),
            "Bow" => Worn(name, HairAccessory.Bow, "Ribbon", detail),
            "Clip" => Worn(name, HairAccessory.Clip, "Clip", detail),
            "Flower" => Worn(name, HairAccessory.Flower, "Flower", detail),
            "Eye patch" => Worn(name, HairAccessory.EyePatch, null, detail),
            "Bandana" => Worn(name, HairAccessory.Bandana, "Bandana", detail, Presentation.Both),
            "Flower crown" => Worn(name, HairAccessory.FlowerCrown, "Blossoms", detail),
            "Goggles" => Worn(name, HairAccessory.Goggles, "Goggles", detail, Presentation.Both),
            "Headphones" => Worn(name, HairAccessory.Headphones, "Headphones", detail, Presentation.Both),
            "Circlet" => Worn(name, HairAccessory.Circlet, "Gem", detail),
            "Tiara" => Worn(name, HairAccessory.Tiara, "Gem", detail),
            "Cat ears" => Worn(name, HairAccessory.CatEars, "Ears", detail, Presentation.Both),
            "Headscarf" => Worn(name, HairAccessory.Headscarf, "Headscarf", detail),
            "Glasses" => Worn(name, HairAccessory.Glasses, "Frames", detail, Presentation.Both),
            _ => throw new ArgumentException($"There is no hair accessory called {name}."),
        });

    /// <summary>Makes the axis of the small things pinned in the hair, worn as well as the accessory. The options are None, Hairpins, Big bow, Leaf, Feather, Bell, Hair stick and Ear flower.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Ornament.</returns>
    public static VariantAxis Ornament(params string[] options)
        => Axis("Ornament", options, (name, detail) => name switch
        {
            "None" => Pinned(name, HairAccessory.None, null),
            "Hairpins" => Pinned(name, HairAccessory.Hairpins, null, Presentation.Feminine),
            "Big bow" => Pinned(name, HairAccessory.BigBow, "Bow", Presentation.Feminine),
            "Leaf" => Pinned(name, HairAccessory.Leaf, null),
            "Feather" => Pinned(name, HairAccessory.Feather, "Feather"),
            "Bell" => Pinned(name, HairAccessory.Bell, "Ribbon", Presentation.Feminine),
            "Hair stick" => Pinned(name, HairAccessory.HairStick, "Sticks"),
            "Ear flower" => Pinned(name, HairAccessory.EarFlower, "Flower", Presentation.Feminine),
            _ => throw new ArgumentException($"There is no ornament called {name}."),
        });

    /// <summary>Makes the axis of the fringe over the forehead. The options are Default, which is the hairstyle's own, Straight, Swept left, Swept right, Curtain, Wispy, Over left eye, Over right eye, Micro, Brushed back, Choppy, Heavy, which comes down over the brows, and Forelock, a single lock on a bare forehead.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Fringe.</returns>
    public static VariantAxis Fringe(params string[] options)
        => Axis("Fringe", options, (name, detail) => name switch
        {
            "Default" => Drawn(name, null),
            "Straight" => Drawn(name, "Fringe straight"),
            "Swept left" => Drawn(name, "Fringe swept left"),
            "Swept right" => Drawn(name, "Fringe swept right"),
            "Curtain" => Drawn(name, "Fringe curtain"),
            "Wispy" => Drawn(name, "Fringe wispy"),
            "Over left eye" => Drawn(name, "Fringe over eye left", EyeCover.Left),
            "Over right eye" => Drawn(name, "Fringe over eye right", EyeCover.Right),
            "Micro" => Drawn(name, "Fringe micro"),
            "Brushed back" => Drawn(name, "Fringe back"),
            "Choppy" => Drawn(name, "Fringe choppy"),
            "Heavy" => Drawn(name, "Fringe heavy"),
            "Forelock" => Drawn(name, "Fringe forelock"),
            _ => throw new ArgumentException($"There is no fringe called {name}."),
        }) with
        { Describes = true };

    /// <summary>Makes the axis of how long hair hangs, for the hairstyles whose lower part is a plain fall of hair. The options are Default, Short, Chin, Shoulder, Chest and Waist, straight or in waves by the kind named first, and Default is the hairstyle's own length, which changes nothing.</summary>
    /// <param name="kind">Straight or wavy.</param>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Length.</returns>
    public static VariantAxis Length(string kind, params string[] options)
        => new() { Name = "Length", Options = [.. options.Select(text => text == "Default" ? Drawn(text, null) : Drawn(text, $"Length {kind.ToLowerInvariant()} {text.ToLowerInvariant()}"))], Describes = true };

    /// <summary>Makes the axis of how hair is tied up. The options are Loose, which is the hairstyle's own, High ponytail, Low ponytail, Side ponytail left, Side ponytail right, Pigtails, Low pigtails, Top bun, Low bun, Double buns, Half-up, which ties only the crown and leaves the rest hanging, Low side bun left and Low side bun right.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Ties.</returns>
    public static VariantAxis Ties(params string[] options)
        => Axis("Ties", options, (name, detail) => name switch
        {
            "Loose" => Drawn(name, null),
            "High ponytail" => Drawn(name, "Ties high ponytail", accent: detail ?? "Ties"),
            "Low ponytail" => Drawn(name, "Ties low ponytail", accent: detail ?? "Ties"),
            "Side ponytail left" => Drawn(name, "Ties side ponytail left", accent: detail ?? "Ties"),
            "Side ponytail right" => Drawn(name, "Ties side ponytail right", accent: detail ?? "Ties"),
            "Pigtails" => Drawn(name, "Ties pigtails", accent: detail ?? "Ties"),
            "Low pigtails" => Drawn(name, "Ties low pigtails", accent: detail ?? "Ties"),
            "Top bun" => Drawn(name, "Ties top bun", accent: detail ?? "Ties"),
            "Low bun" => Drawn(name, "Ties low bun", accent: detail ?? "Ties"),
            "Double buns" => Drawn(name, "Ties double buns", accent: detail ?? "Ties"),
            "Half-up" => Drawn(name, "Ties half up", accent: detail ?? "Tie"),
            "Low side bun left" => Drawn(name, "Ties low side bun left", accent: detail ?? "Tie"),
            "Low side bun right" => Drawn(name, "Ties low side bun right", accent: detail ?? "Tie"),
            _ => throw new ArgumentException($"There is no way of tying hair called {name}."),
        });

    /// <summary>Makes the axis of braids. The options are None, Side braid left, Side braid right, Two braids, Fishtail left, Fishtail right, Crown braid and Braided headband.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Braids.</returns>
    public static VariantAxis Braids(params string[] options)
        => Axis("Braids", options, (name, detail) => name switch
        {
            "None" => Drawn(name, null),
            "Side braid left" => Drawn(name, "Braids side left", accent: detail ?? "Tie"),
            "Side braid right" => Drawn(name, "Braids side right", accent: detail ?? "Tie"),
            "Two braids" => Drawn(name, "Braids pair", accent: detail ?? "Ties"),
            "Fishtail left" => Drawn(name, "Braids fishtail left", accent: detail ?? "Tie"),
            "Fishtail right" => Drawn(name, "Braids fishtail right", accent: detail ?? "Tie"),
            "Crown braid" => Drawn(name, "Braids crown"),
            "Braided headband" => Drawn(name, "Braids headband"),
            _ => throw new ArgumentException($"There is no braid called {name}."),
        });

    /// <summary>Makes the axis of the sides of the head. The options are Default, Sideburns and Shaved.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Temples.</returns>
    public static VariantAxis Temples(params string[] options)
        => Axis("Temples", options, (name, detail) => name switch
        {
            "Default" => Drawn(name, null),
            "Sideburns" => Drawn(name, "Sides sideburns"),
            "Shaved" => Drawn(name, "Sides shaved"),
            _ => throw new ArgumentException($"There are no sides called {name}."),
        }) with
        { Describes = true };

    /// <summary>Makes the axis of a second colour in the hair. The options are None, Accent streak, Pale streak, Highlights, Accent tips and Pale tips.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Streaks.</returns>
    public static VariantAxis Streaks(params string[] options)
        => Axis("Streaks", options, (name, detail) => name switch
        {
            "None" => Drawn(name, null),
            "Accent streak" => Drawn(name, "Streak accent", accent: "Streak"),
            "Pale streak" => Drawn(name, "Streak pale"),
            "Highlights" => Drawn(name, "Streak highlights"),
            "Accent tips" => Drawn(name, "Streak ombre accent", accent: "Tips"),
            "Pale tips" => Drawn(name, "Streak ombre pale"),
            _ => throw new ArgumentException($"There is no streak called {name}."),
        });

    /// <summary>Makes the axis of how full the hair is. The options are Default, Fluffy and Tufted.</summary>
    /// <param name="options">The options, the first being the usual one.</param>
    /// <returns>The axis, named Volume.</returns>
    public static VariantAxis Volume(params string[] options)
        => Axis("Volume", options, (name, detail) => name switch
        {
            "Default" => Drawn(name, null),
            "Fluffy" => Drawn(name, "Volume fluffy"),
            "Tufted" => Drawn(name, "Volume tufted"),
            _ => throw new ArgumentException($"There is no volume called {name}."),
        }) with
        { Describes = true };

    /// <summary>Makes an axis of which side a hairstyle falls to, the second option being the drawing mirrored.</summary>
    /// <param name="name">The name of the axis, such as Parting or Side.</param>
    /// <returns>The axis, with the options Left and Right.</returns>
    public static VariantAxis Sides(string name)
        => new() { Name = name, Options = [new VariantOption { Name = "Left", Effects = new HairEffects() }, new VariantOption { Name = "Right", Effects = new HairEffects { Mirrored = true } }] };

    /// <summary>Makes a rule that some options cannot be worn together.</summary>
    /// <param name="picks">What must all hold for the combination to be one, from <see cref="Is" /> and <see cref="Not" />.</param>
    /// <returns>The rule.</returns>
    public static VariantConflict Conflict(params VariantPick[] picks)
        => new() { Picks = picks };

    /// <summary>Makes a rule that some options of an axis do not show while something else is worn. They can be worn with it, since that is what covering does, but are not offered while it is on.</summary>
    /// <param name="hidden">The options that do not show, from <see cref="Is" />.</param>
    /// <param name="under">What must all be worn for them to be hidden, from <see cref="Is" /> and <see cref="Not" />.</param>
    /// <returns>The rule.</returns>
    public static VariantConflict Hides(VariantPick hidden, params VariantPick[] under)
        => new() { Picks = [hidden, .. under], Hidden = true };

    /// <summary>Makes a condition that an axis has one of some options chosen.</summary>
    /// <param name="axis">The name of the axis.</param>
    /// <param name="options">The names of the options.</param>
    /// <returns>The condition.</returns>
    public static VariantPick Is(string axis, params string[] options)
        => new() { Axis = axis, Options = options };

    /// <summary>Makes a condition that an axis has none of some options chosen, which in a rule says that the other conditions need one of them.</summary>
    /// <param name="axis">The name of the axis.</param>
    /// <param name="options">The names of the options.</param>
    /// <returns>The condition.</returns>
    public static VariantPick Not(string axis, params string[] options)
        => new() { Axis = axis, Options = options, Negated = true };

    private static VariantAxis Axis(string name, string[] options, Func<string, string?, VariantOption> make)
        => new() { Name = name, Options = [.. options.Select(text => text.Split(':', 2)).Select(parts => make(parts[0], parts.Length > 1 ? parts[1] : null))] };

    private static VariantOption Option(string name, OutfitEffects effects, Presentation fit = Presentation.Both)
        => new() { Name = name, Effects = effects, Fit = fit };

    private static VariantOption Cut(string name, int bottom, string? detail, Presentation fit = Presentation.Both)
        => Option(name, new OutfitEffects { Bottom = bottom, BottomCloth = Source(detail) }, fit);

    private static VariantOption Wear(string name, int shoes, string? detail, Presentation fit = Presentation.Both)
        => Option(name, new OutfitEffects { Shoes = shoes, ShoeCloth = Source(detail) }, fit);

    private static VariantOption Worn(string name, HairAccessory accessory, string? accent, string? detail, Presentation? fit = null)
        => new() { Name = name, Effects = new HairEffects { Accessory = accessory, Accent = detail ?? accent }, Fit = accessory == HairAccessory.None ? Presentation.Both : fit ?? Presentation.Feminine };

    private static VariantOption Pinned(string name, HairAccessory ornament, string? accent, Presentation fit = Presentation.Both)
        => new() { Name = name, Effects = new HairEffects { Ornament = ornament, Accent = accent }, Fit = ornament == HairAccessory.None ? Presentation.Both : fit };

    private static VariantOption Drawn(string name, string? piece, EyeCover? cover = null, string? accent = null, Presentation fit = Presentation.Both)
        => new() { Name = name, Effects = new HairEffects { Piece = piece, Cover = cover, Accent = accent }, Fit = fit };

    private static ClothSource? Source(string? detail)
        => detail is null ? null : Enum.Parse<ClothSource>(detail);
}
