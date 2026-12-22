namespace Markwardt.TownSim;

/// <summary>Puts the names of things into sentences that read properly.</summary>
internal static class Wording
{
    private static readonly HashSet<string> uncounted =
    [
        "ale", "aloe", "amber", "asparagus", "bass", "blenny", "borscht", "bread", "broccoli", "broth", "burbot", "butter", "carp", "catfish", "ceviche", "char", "cheese", "cheesecake", "chowder", "chili", "cloth", "clownfish", "coal", "cod", "coffee", "compote", "coral", "cordial", "cornbread", "cress", "curry", "down", "driftwood", "dust", "edelweiss", "eel", "elderflower", "fleece", "flour", "fool", "fur", "garlic", "gel", "gearfin", "ginger", "glass", "granite", "grog", "gumbo", "honey", "icefish", "jam", "jelly", "kale", "kaolin", "kelp", "koi", "kvass", "lassi", "lavender", "lemonade", "lettuce", "loach", "mackerel", "marlin", "mayonnaise", "milk", "mint", "moonfin", "mudfish", "myrtle", "obsidian", "oil", "paella", "parchment", "parrotfish", "pasta", "porridge", "posset", "pudding", "rice", "rope", "sailcloth", "salad", "salmon", "salt", "samphire", "sap", "skystone", "smelt", "smoothie", "sorbet", "soup", "stew", "stone", "sulfur", "syrup", "tea", "tonic", "trout", "tuna", "watercress", "wheat", "wood", "wool",
    ];

    extension(string name)
    {
        /// <summary>Gets the name as it is said of a number of them: "parsnip" of one, "parsnips" of five, and what is not counted, such as milk, as it is.</summary>
        /// <param name="count">How many.</param>
        /// <returns>The name in the fitting number.</returns>
        public string Counted(int count)
        {
            // Of "bolt of linen" it is the bolts that are counted.
            int of = name.IndexOf(" of ", StringComparison.Ordinal);
            string head = of < 0 ? name : name[..of];
            string tail = of < 0 ? "" : name[of..];

            if (count == 1 || head.EndsWith('s') || uncounted.Contains(head.Split(' ')[^1]))
            {
                return name;
            }

            string many = head.EndsWith('y') && head.Length > 1 && !"aeiou".Contains(head[^2]) ? head[..^1] + "ies"
                : head.EndsWith("ch", StringComparison.Ordinal) || head.EndsWith("sh", StringComparison.Ordinal) || head.EndsWith('x') || head.EndsWith("potato", StringComparison.Ordinal) || head.EndsWith("tomato", StringComparison.Ordinal) ? head + "es"
                : head + "s";
            return many + tail;
        }

        /// <summary>Gets the name after "a" or "an", as it goes in the middle of a sentence.</summary>
        public string WithArticle => (name.Length > 0 && "aeiouAEIOU".Contains(name[0]) ? "an " : "a ") + name;

        /// <summary>Gets the name after "A" or "An", as it opens a sentence.</summary>
        public string OpeningWithArticle => (name.Length > 0 && "aeiouAEIOU".Contains(name[0]) ? "An " : "A ") + name;

        /// <summary>Gets the name of an occasion after "the", which one named for its night goes without.</summary>
        public string AsOccasion => name.EndsWith(" Night", StringComparison.Ordinal) ? name : "the " + name;
    }
}
