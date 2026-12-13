namespace Markwardt.TownSim;

/// <summary>What a character can be dressed in and coloured with. The indexes in an appearance point into these lists, so entries are only ever added at the end.</summary>
internal static class Wardrobe
{
    /// <summary>Gets the skin tones as hex colours, from palest to deepest.</summary>
    public static IReadOnlyList<string> SkinTones { get; } = ["fbe3d0", "f6d0b0", "f0be94", "e0a678", "c98a5e", "b07048", "8c5232", "6c3c26", "50291a", "3c1f15"];

    /// <summary>Gets the hair colours as hex colours.</summary>
    public static IReadOnlyList<string> HairColors { get; } =
    [
        "22141c", "3c2216", "5c361c", "7e4824", "a8642e", "cc9034", "ecc45e", "f6e49a",
        "ac3424", "de5c26", "8c8a98", "c8c8d6", "e8e8f4", "3858b0", "50ac64", "b454c0",
    ];

    /// <summary>Gets the names of the body types, in the order of <see cref="BodyType" />.</summary>
    public static IReadOnlyList<string> Bodies { get; } = ["Average", "Athletic", "Lanky", "Petite", "Curvy", "Stout", "Portly", "Elder"];

    /// <summary>Gets the names of the eyebrow shapes, in the order of <see cref="BrowShape" />.</summary>
    public static IReadOnlyList<string> BrowShapes { get; } = ["None", "Normal", "Long", "Unibrow"];

    /// <summary>Gets the eye colours as hex colours.</summary>
    public static IReadOnlyList<string> EyeColors { get; } = ["1c1418", "4a2c1a", "7a5028", "3c6c3c", "3c6ca8", "6c8cb8", "7a7a84", "8c3c6c"];

    /// <summary>Gets the colours clothes can have, as hex colours.</summary>
    public static IReadOnlyList<string> ClothColors { get; } =
    [
        "f6f0e2", "cfc6b6", "8c8796", "3c3648", "1e1a28", "d0423a", "ee7832", "f6c436",
        "9acc34", "40aa48", "34907a", "40bcd0", "3478d0", "3a4aa4", "6c44b0", "b850c0",
        "f070a4", "843838", "94582c", "d0a468", "5e381e", "4c6234", "e0aaa0", "98bce0",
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
    public static IReadOnlyList<string> Accessories { get; } = ["None", "Round glasses", "Square glasses", "Freckles", "Headband", "Scarf", "Eye patch", "Muffler"];
}
