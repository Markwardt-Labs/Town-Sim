namespace Markwardt.TownSim;

/// <summary>What a character can be dressed in and coloured with. The indexes in an appearance point into these lists, so entries are only ever added at the end.</summary>
internal static class Wardrobe
{
    // These come first: static properties are made in the order they are written, and the hairstyles below use them.
    private static HairVariant Plain { get; } = new() { Name = "Plain" };

    private static HairVariant Banded { get; } = new() { Fit = Presentation.Feminine, Name = "Headband", Accessory = HairAccessory.Headband, Accent = "Headband" };

    private static HairVariant Bowed { get; } = new() { Fit = Presentation.Feminine, Name = "Bow", Accessory = HairAccessory.Bow, Accent = "Ribbon" };

    private static HairVariant Clipped { get; } = new() { Fit = Presentation.Feminine, Name = "Clip", Accessory = HairAccessory.Clip, Accent = "Clip" };

    private static HairVariant Flowered { get; } = new() { Fit = Presentation.Feminine, Name = "Flower", Accessory = HairAccessory.Flower, Accent = "Flower" };

    private static HairVariant Patched { get; } = new() { Fit = Presentation.Feminine, Name = "Eye patch", Accessory = HairAccessory.EyePatch };

    private static HairVariant Tied { get; } = new() { Name = "Ties", Accent = "Ties" };

    /// <summary>Gets the skin tones as hex colours, from palest to deepest.</summary>
    public static IReadOnlyList<string> SkinTones { get; } = ["fbe3d0", "f6d0b0", "f0be94", "e0a678", "c98a5e", "b07048", "8c5232", "6c3c26", "50291a", "3c1f15"];

    /// <summary>Gets the hair colours as hex colours.</summary>
    public static IReadOnlyList<string> HairColors { get; } =
    [
        "22141c", "3c2216", "5c361c", "7e4824", "a8642e", "cc9034", "ecc45e", "f6e49a",
        "ac3424", "de5c26", "8c8a98", "c8c8d6", "e8e8f4", "3858b0", "50ac64", "b454c0",
    ];

    /// <summary>Gets the indices of the hair colours that masculine bodies are not drawn in.</summary>
    public static IReadOnlyList<int> FeminineHairColors { get; } = [15];

    /// <summary>Gets the names of the body types, in the order of <see cref="BodyType" />.</summary>
    public static IReadOnlyList<string> Bodies { get; } = ["Masculine", "Feminine"];

    /// <summary>Gets the eye colours as hex colours.</summary>
    public static IReadOnlyList<string> EyeColors { get; } = ["1c1418", "4a2c1a", "7a5028", "3c6c3c", "3c6ca8", "6c8cb8", "7a7a84", "8c3c6c"];

    /// <summary>Gets the colours clothes can have, as hex colours.</summary>
    public static IReadOnlyList<string> ClothColors { get; } =
    [
        "f6f0e2", "cfc6b6", "8c8796", "3c3648", "1e1a28", "d0423a", "ee7832", "f6c436",
        "9acc34", "40aa48", "34907a", "40bcd0", "3478d0", "3a4aa4", "6c44b0", "b850c0",
        "f070a4", "843838", "94582c", "d0a468", "5e381e", "4c6234", "e0aaa0", "98bce0",
    ];

    /// <summary>Gets the indices of the cloth colours that masculine bodies are not drawn in: the pinks, purples and cyans.</summary>
    public static IReadOnlyList<int> FeminineClothColors { get; } = [11, 14, 15, 16, 22];

    /// <summary>Gets the hairstyles with their variants, each drawn by the hair book entry of the same index; 0 is bald.</summary>
    public static IReadOnlyList<HairInfo> Hairs { get; } =
    [
        Hair(Presentation.Masculine, "Bald"),
        Hair(Presentation.Masculine, "Buzz", Plain, Patched),
        Hair("Short crop", Plain, Banded),
        Hair("Side part", new HairVariant { Name = "Left" }, new HairVariant { Name = "Right", Mirrored = true }, new HairVariant { Name = "Left, headband", Fit = Presentation.Feminine, Accessory = HairAccessory.Headband, Accent = "Headband" }, new HairVariant { Name = "Right, headband", Mirrored = true, Fit = Presentation.Feminine, Accessory = HairAccessory.Headband, Accent = "Headband" }),
        Hair("Messy", Plain, Banded, Patched),
        Hair(Presentation.Masculine, "Spiky", Plain, Banded),
        Hair(Presentation.Masculine, "Slicked back", Plain),
        Hair("Bowl", Plain, Clipped),
        Hair("Shaggy", Plain, Patched),
        Hair(Presentation.Feminine, "Bob", Plain, Banded, Bowed, Clipped),
        Hair(Presentation.Feminine, "Pixie", Plain, Clipped, Flowered, Patched),
        Hair(Presentation.Feminine, "Long straight", Plain, Banded, Flowered, Bowed),
        Hair(Presentation.Feminine, "Long wavy", Plain, Flowered, Banded),
        Hair("Ponytail", Tied, new HairVariant { Name = "Bow", Fit = Presentation.Feminine, Accessory = HairAccessory.Bow, Accent = "Ribbon" }),
        Hair(Presentation.Feminine, "Twin tails", Tied, new HairVariant { Name = "Ties and clip", Fit = Presentation.Feminine, Accessory = HairAccessory.Clip, Accent = "Ties" }),
        Hair("Bun", Tied, new HairVariant { Name = "Flower", Fit = Presentation.Feminine, Accessory = HairAccessory.Flower, Accent = "Flower" }),
        Hair(Presentation.Feminine, "Braid", new HairVariant { Name = "Left", Accent = "Tie" }, new HairVariant { Name = "Right", Mirrored = true, Accent = "Tie" }),
        Hair("Curly", Plain, Banded, Flowered),
        Hair("Afro", Plain, Banded, Flowered, Patched),
        Hair(Presentation.Masculine, "Mohawk", Plain, Patched),
        Hair(Presentation.Feminine, "Space buns", Tied, new HairVariant { Name = "Flower", Fit = Presentation.Feminine, Accessory = HairAccessory.Flower, Accent = "Flower" }),
        Hair("Curtains", Plain, Banded, Clipped),
        Hair(Presentation.Feminine, "Half-up", Tied, new HairVariant { Name = "Bow", Fit = Presentation.Feminine, Accessory = HairAccessory.Bow, Accent = "Ribbon" }),
    ];

    /// <summary>Gets the facial hair names; 0 is none.</summary>
    public static IReadOnlyList<string> Beards { get; } = ["None", "Mustache", "Goatee", "Short beard", "Full beard"];

    /// <summary>Gets the outfits, each dressing everything below the neck.</summary>
    public static IReadOnlyList<OutfitInfo> Outfits { get; } =
    [
        new()
        {
            Name = "Farmhand",
            Parts = ["Shirt", "Trousers", "Boots"],
            Colors = [5, 13, 20],
            Variants =
            [
                new() { Name = "Trousers", Top = 0 },
                new() { Name = "Rolled up", Top = 0, Bottom = 4 },
                new() { Name = "Shorts", Top = 0, Bottom = 1 },
            ],
        },
        new()
        {
            Name = "Overalls",
            Parts = ["Overalls", "Shirt", "Boots"],
            Colors = [13, 0, 20],
            Variants =
            [
                new() { Name = "Long", Top = 9, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.First },
                new() { Name = "Rolled up", Top = 9, Bottom = 4, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.First },
                new() { Name = "Short", Top = 9, Bottom = 1, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.First },
            ],
        },
        new()
        {
            Name = "Graphic tee",
            Parts = ["Shirt", "Trousers", "Print"],
            Colors = [0, 13, 5],
            Variants =
            [
                new() { Name = "Star", Top = 0, Shoes = 1, Graphic = ShirtGraphic.Star, ShoeCloth = ClothSource.Dark },
                new() { Name = "Heart", Top = 0, Shoes = 1, Graphic = ShirtGraphic.Heart, ShoeCloth = ClothSource.Dark },
                new() { Name = "Band", Top = 0, Shoes = 1, Graphic = ShirtGraphic.Band, ShoeCloth = ClothSource.Dark },
                new() { Name = "Stripes", Top = 0, Shoes = 1, Graphic = ShirtGraphic.Stripes, ShoeCloth = ClothSource.Dark },
                new() { Name = "Star, shorts", Top = 0, Bottom = 1, Shoes = 1, Graphic = ShirtGraphic.Star, ShoeCloth = ClothSource.Dark },
            ],
        },
        new()
        {
            Name = "Button-up",
            Parts = ["Shirt", "Trousers", "Shoes"],
            Colors = [23, 3, 20],
            Variants =
            [
                new() { Name = "Trousers", Top = 4, Shoes = 1 },
                new() { Name = "Rolled up", Top = 4, Bottom = 4, Shoes = 1 },
                new() { Fit = Presentation.Feminine, Name = "Kilt", Top = 4, Bottom = 7, Shoes = 3 },
                new() { Name = "Shorts", Top = 4, Bottom = 1, Shoes = 2 },
            ],
        },
        new()
        {
            Name = "Waistcoat",
            Parts = ["Waistcoat", "Shirt", "Trousers"],
            Colors = [17, 0, 3],
            Variants =
            [
                new() { Name = "Trousers", Top = 2, Shoes = 1, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
                new() { Name = "Wide trousers", Top = 2, Bottom = 6, Shoes = 0, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
            ],
        },
        new()
        {
            Name = "Hoodie",
            Parts = ["Hoodie", "Trousers", "Shoes"],
            Colors = [10, 13, 0],
            Variants =
            [
                new() { Name = "Trousers", Top = 3, Bottom = 6, Shoes = 1 },
                new() { Name = "Shorts", Top = 3, Bottom = 1, Shoes = 1 },
            ],
        },
        new()
        {
            Name = "Sweater",
            Parts = ["Sweater", "Trousers", "Boots"],
            Colors = [9, 20, 18],
            Variants =
            [
                new() { Name = "Trousers", Top = 6 },
                new() { Fit = Presentation.Feminine, Name = "Skirt", Top = 6, Bottom = 2, Shoes = 1 },
                new() { Fit = Presentation.Feminine, Name = "Long skirt", Top = 6, Bottom = 3, Shoes = 1 },
            ],
        },
        new()
        {
            Name = "Sundress",
            Fit = Presentation.Feminine,
            Parts = ["Dress", "Sash"],
            Colors = [22, 0],
            Variants =
            [
                new() { Name = "Sandals", Top = 11, Shoes = 2, UnderCloth = ClothSource.Second, ShoeCloth = ClothSource.Leather },
                new() { Name = "Shoes", Top = 11, Shoes = 1, UnderCloth = ClothSource.Second, ShoeCloth = ClothSource.Second },
                new() { Name = "Barefoot", Top = 11, Shoes = 4, UnderCloth = ClothSource.Second },
            ],
        },
        new()
        {
            Name = "Blouse and skirt",
            Fit = Presentation.Feminine,
            Parts = ["Blouse", "Skirt", "Shoes"],
            Colors = [0, 13, 3],
            Variants =
            [
                new() { Fit = Presentation.Feminine, Name = "Knee skirt", Top = 1, Bottom = 2, Shoes = 1 },
                new() { Fit = Presentation.Feminine, Name = "Long skirt", Top = 1, Bottom = 3, Shoes = 1 },
                new() { Name = "Trousers", Top = 1, Bottom = 0, Shoes = 1 },
            ],
        },
        new()
        {
            Name = "Apron",
            Parts = ["Apron", "Shirt", "Trousers"],
            Colors = [0, 23, 3],
            Variants =
            [
                new() { Name = "Trousers", Top = 7, Shoes = 1, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
                new() { Fit = Presentation.Feminine, Name = "Long skirt", Top = 7, Bottom = 3, Shoes = 1, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
            ],
        },
        new()
        {
            Name = "Jacket",
            Parts = ["Jacket", "Shirt", "Trousers"],
            Colors = [21, 0, 3],
            Variants =
            [
                new() { Name = "Trousers", Top = 10, Shoes = 3, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
                new() { Name = "Rolled up", Top = 10, Bottom = 4, Shoes = 0, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
            ],
        },
        new()
        {
            Name = "Tunic",
            Parts = ["Tunic", "Leggings", "Boots"],
            Colors = [10, 20, 18],
            Variants =
            [
                new() { Name = "Leggings", Top = 8, Bottom = 5, Shoes = 3 },
                new() { Name = "Trousers", Top = 8, Bottom = 0, Shoes = 0 },
            ],
        },
        new()
        {
            Name = "Summer",
            Parts = ["Top", "Shorts"],
            Colors = [11, 13],
            Variants =
            [
                new() { Name = "Sandals", Top = 5, Bottom = 1, Shoes = 2, ShoeCloth = ClothSource.Leather },
                new() { Name = "Barefoot", Top = 5, Bottom = 1, Shoes = 4 },
                new() { Fit = Presentation.Feminine, Name = "Long skirt", Top = 5, Bottom = 3, Shoes = 2, ShoeCloth = ClothSource.Leather },
            ],
        },
        new()
        {
            Name = "Winter",
            Parts = ["Sweater", "Muffler", "Trousers"],
            Colors = [13, 5, 3],
            Variants =
            [
                new() { Name = "Muffler", Top = 6, Shoes = 3, Neck = Neckwear.Muffler, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
                new() { Name = "Scarf", Top = 6, Shoes = 0, Neck = Neckwear.Scarf, BottomCloth = ClothSource.Third, ShoeCloth = ClothSource.Leather },
            ],
        },
        new()
        {
            Name = "Flannel",
            Parts = ["Shirt", "Trousers", "Check"],
            Colors = [5, 13, 17],
            Variants =
            [
                new() { Name = "Trousers", Top = 4, Graphic = ShirtGraphic.Check, ShoeCloth = ClothSource.Leather },
                new() { Name = "Rolled up", Top = 4, Bottom = 4, Graphic = ShirtGraphic.Check, ShoeCloth = ClothSource.Leather },
                new() { Fit = Presentation.Feminine, Name = "Skirt", Top = 4, Bottom = 2, Shoes = 3, Graphic = ShirtGraphic.Check, ShoeCloth = ClothSource.Leather },
            ],
        },
        new()
        {
            Name = "Sailor",
            Parts = ["Shirt", "Collar, legs", "Shoes"],
            Colors = [0, 13, 3],
            Variants =
            [
                new() { Name = "Wide trousers", Top = 12, Bottom = 6, Shoes = 1, UnderCloth = ClothSource.Second },
                new() { Fit = Presentation.Feminine, Name = "Skirt", Top = 12, Bottom = 2, Shoes = 1, UnderCloth = ClothSource.Second },
                new() { Name = "Shorts", Top = 12, Bottom = 1, Shoes = 2, UnderCloth = ClothSource.Second },
            ],
        },
        new()
        {
            Name = "Raincoat",
            Parts = ["Coat", "Trousers", "Boots"],
            Colors = [7, 3, 9],
            Variants =
            [
                new() { Name = "Wellingtons", Top = 13, Shoes = 3 },
                new() { Name = "Muffler", Top = 13, Shoes = 3, Neck = Neckwear.Muffler, NeckCloth = ClothSource.Third },
                new() { Name = "Bare legs", Top = 13, Bottom = 1, Shoes = 3 },
            ],
        },
        new()
        {
            Name = "Pinafore",
            Fit = Presentation.Feminine,
            Parts = ["Pinafore", "Blouse", "Shoes"],
            Colors = [17, 0, 20],
            Variants =
            [
                new() { Fit = Presentation.Feminine, Name = "Knee length", Top = 9, Bottom = 2, Shoes = 1, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.First },
                new() { Fit = Presentation.Feminine, Name = "Long", Top = 9, Bottom = 3, Shoes = 1, UnderCloth = ClothSource.Second, BottomCloth = ClothSource.First },
            ],
        },
    ];

    private static HairInfo Hair(string name, params HairVariant[] variants)
        => Hair(Presentation.Both, name, variants);

    private static HairInfo Hair(Presentation fit, string name, params HairVariant[] variants)
        => new() { Name = name, Fit = fit, Variants = variants.Length == 0 ? [Plain] : variants };
}
