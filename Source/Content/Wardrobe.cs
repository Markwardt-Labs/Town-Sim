namespace Markwardt.TownSim;

/// <summary>What a character can be dressed in and coloured with. The indexes in an appearance point into these lists, so entries are only ever added at the end.</summary>
internal static class Wardrobe
{
    /// <summary>Gets the skin tones as hex colours, from palest to deepest.</summary>
    public static IReadOnlyList<string> SkinTones { get; } = ["fbe3d0", "f6d0b0", "f0be94", "e0a678", "c98a5e", "b07048", "8c5232", "6c3c26", "50291a", "3c1f15"];

    /// <summary>Gets the hair colours as hex colours.</summary>
    public static IReadOnlyList<string> HairColors { get; } =
    [
        "1c1418", "3a2418", "5a3820", "7a4c28", "a0683a", "c8923e", "e8c46a", "f4e2a0",
        "a83c28", "d8602c", "8a8a94", "c8c8d0", "e8e8f0", "3c5ca8", "5ca868", "b05cb8",
    ];

    /// <summary>Gets the eye colours as hex colours.</summary>
    public static IReadOnlyList<string> EyeColors { get; } = ["1c1418", "4a2c1a", "7a5028", "3c6c3c", "3c6ca8", "6c8cb8", "7a7a84", "8c3c6c"];

    /// <summary>Gets the colours clothes can have, as hex colours.</summary>
    public static IReadOnlyList<string> ClothColors { get; } =
    [
        "f4f0e4", "c8c4b8", "8a8a94", "3a3a44", "1c1c24", "c8403c", "e8783c", "f0c040",
        "a0c83c", "48a84c", "3c8c78", "48b8c8", "3c78c8", "3c4c9c", "6c48a8", "b058b8",
        "e878a8", "7c3c3c", "8c5c34", "c8a070", "5c3c24", "4c5c3c", "d8a8a0", "98b8d8",
    ];

    /// <summary>Gets the hairstyle names; 0 is bald.</summary>
    public static IReadOnlyList<string> HairStyles { get; } =
    [
        "Bald", "Buzz", "Short crop", "Side part", "Messy", "Spiky", "Slicked back", "Bowl", "Shaggy",
        "Bob", "Pixie", "Long straight", "Long wavy", "Ponytail", "Twin tails", "Bun", "Braid", "Curly",
    ];

    /// <summary>Gets the facial hair names; 0 is none.</summary>
    public static IReadOnlyList<string> Beards { get; } = ["None", "Stubble", "Mustache", "Goatee", "Short beard", "Full beard"];

    /// <summary>Gets the top names; the last, a dress, covers the legs as well.</summary>
    public static IReadOnlyList<string> Tops { get; } =
    [
        "T-shirt", "Long sleeves", "Vest", "Hoodie", "Buttoned shirt", "Tank top", "Sweater", "Apron", "Tunic", "Overalls", "Jacket", "Dress",
    ];

    /// <summary>Gets the bottom names.</summary>
    public static IReadOnlyList<string> Bottoms { get; } = ["Trousers", "Shorts", "Knee skirt", "Long skirt", "Cuffed trousers", "Leggings", "Baggy trousers", "Kilt"];

    /// <summary>Gets the footwear names.</summary>
    public static IReadOnlyList<string> Shoes { get; } = ["Boots", "Shoes", "Sandals", "Tall boots", "Barefoot"];

    /// <summary>Gets the accessory names; 0 is none.</summary>
    public static IReadOnlyList<string> Accessories { get; } = ["None", "Round glasses", "Square glasses", "Freckles", "Headband", "Scarf", "Eye patch"];
}
