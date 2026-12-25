namespace Markwardt.TownSim;

/// <summary>Puts the names of things into sentences that read properly.</summary>
internal static class Wording
{
    private static readonly HashSet<string> uncounted = new(StringComparer.OrdinalIgnoreCase)
    {
        "ale", "alloy", "aloe", "amber", "ash", "asparagus", "bait", "balm", "barley", "barracuda", "basil", "bass", "beer", "beeswax", "birdseed", "bladderwrack", "blenny", "borscht", "brass", "bread", "bream", "brittle", "broccoli", "broth", "buckwheat", "burbot", "butter", "cacao", "carp", "caviar", "celeriac", "ceviche", "char", "cheese", "cheesecake", "chicory", "chili", "chitin", "chowder", "choy", "cider", "clay", "cloth", "coal", "cocoa", "cod", "coffee", "compote", "coral", "cordial", "coriander", "corn", "cornbread", "cornmeal", "cream", "cress", "cumin", "curry", "custard", "dace", "dal", "down", "driftwood", "dust", "dye", "edelweiss", "eel", "elderflower", "fennel", "fenugreek", "fertilizer", "fiber", "fleece", "flounder", "flour", "fool", "frostite", "fruit", "fur", "gar", "garlic", "gearfin", "gel", "gillwater", "gilt", "ginger", "glass", "glasswort", "gnocchi", "granite", "grayling", "grit", "grog", "grouper", "gumbo", "hardwood", "hash", "hay", "heartwood", "heather", "holly", "honey", "horseradish", "ice", "ink", "jam", "jelly", "juice", "kale", "kaolin", "kelp", "koi", "kvass", "lassi", "lavender", "leather", "lemonade", "lemongrass", "lettuce", "linen", "loach", "lovage", "mackerel", "mail", "marlin", "mash", "mayonnaise", "mead", "meal", "meuniere", "milk", "mint", "mix", "moonfin", "moss", "mozzarella", "mulch", "myrtle", "oakum", "obsidian", "oil", "okra", "ore", "paella", "parchment", "pasta", "perch", "pickerel", "pierogi", "pike", "pilaf", "pitch", "porridge", "posset", "powder", "pudding", "punch", "ratatouille", "rhubarb", "rice", "roe", "rope", "rye", "saffron", "sage", "sailcloth", "salad", "salmon", "salsa", "salsify", "salt", "salve", "samphire", "sand", "sap", "seaweed", "shad", "shortbread", "shrimp", "silk", "skystone", "slaw", "smelt", "smoothie", "sorbet", "sorghum", "sorrel", "soup", "spinach", "squid", "stew", "stone", "stout", "stuffing", "sturgeon", "sulfur", "sushi", "syrup", "taro", "tarpon", "tea", "tench", "thrift", "thyme", "toast", "tonic", "trout", "tuna", "turmeric", "vanilla", "venom", "walleye", "watercress", "wax", "wheat", "wine", "wood", "wool", "wrasse", "yarn", "zucchini",
    };

    private static readonly string[] singularInS = ["atlas", "lens", "lotus", "mantis", "trellis"];

    private static readonly string[] proper = ["Aurel", "Frostpeak", "Gull Isle", "Hoarfang", "Hollow Painting", "Maitre d'"];

    private static string Many(string head)
    {
        if (head.EndsWith("tooth", StringComparison.Ordinal))
        {
            return head[..^5] + "teeth";
        }

        if (head.EndsWith("snowman", StringComparison.Ordinal) || head.EndsWith("boatman", StringComparison.Ordinal))
        {
            return head[..^3] + "men";
        }

        if (head.EndsWith("leaf", StringComparison.Ordinal) || head.EndsWith("loaf", StringComparison.Ordinal) || head.EndsWith("shelf", StringComparison.Ordinal) || head.EndsWith("sheaf", StringComparison.Ordinal) || head.EndsWith("scarf", StringComparison.Ordinal))
        {
            return head[..^1] + "ves";
        }

        if (head.EndsWith('y') && head.Length > 1 && !"aeiou".Contains(head[^2]))
        {
            return head[..^1] + "ies";
        }

        if (head.EndsWith("fez", StringComparison.Ordinal))
        {
            return head + "zes";
        }

        bool hissed = (head.EndsWith("ch", StringComparison.Ordinal) && !head.EndsWith("monarch", StringComparison.Ordinal))
            || head.EndsWith("sh", StringComparison.Ordinal) || head.EndsWith('x') || head.EndsWith('z') || head.EndsWith('s')
            || head.EndsWith("potato", StringComparison.Ordinal) || head.EndsWith("tomato", StringComparison.Ordinal);
        return head + (hissed ? "es" : "s");
    }

    extension(string name)
    {
        /// <summary>Gets the name as it stands inside a sentence: in lower case, apart from the proper names it holds.</summary>
        public string InSentence
            => proper.Aggregate(" " + name.ToLowerInvariant(), (said, kept) => said.Replace(" " + kept.ToLowerInvariant(), " " + (kept == "Hollow Painting" ? "Hollow painting" : kept), StringComparison.Ordinal))[1..];

        /// <summary>Gets the name as it is said of a number of them: "parsnip" of one, "parsnips" of five, and what is not counted, such as milk, as it is.</summary>
        /// <param name="count">How many.</param>
        /// <returns>The name in the fitting number.</returns>
        public string Counted(int count)
        {
            if (count == 1 || name.EndsWith(" in pastry", StringComparison.Ordinal))
            {
                return name;
            }

            // What stands on or in something is counted along with what holds it: "ships in bottles".
            foreach (string held in (string[])[" in a ", " on a "])
            {
                int at = name.IndexOf(held, StringComparison.Ordinal);

                if (at >= 0)
                {
                    return $"{name[..at].Counted(count)}{held[..^2]}{name[(at + held.Length)..].Counted(count)}";
                }
            }

            // Of "bolt of linen" it is the bolts that are counted, and of "recipe card: honey toast" the cards.
            int of = name.IndexOf(" of ", StringComparison.Ordinal);
            int cut = of < 0 ? name.IndexOf(": ", StringComparison.Ordinal) : of;
            string head = cut < 0 ? name : name[..cut];
            string tail = cut < 0 ? "" : name[cut..];

            string last = head.Split(' ')[^1];

            if (uncounted.Contains(last) || last.EndsWith("fish", StringComparison.Ordinal)
                || (head.EndsWith('s') && !head.EndsWith("ss", StringComparison.Ordinal) && !singularInS.Contains(last, StringComparer.OrdinalIgnoreCase)))
            {
                return name;
            }

            return Many(head) + tail;
        }

        /// <summary>Gets the name after "a" or "an", as it goes in the middle of a sentence.</summary>
        public string WithArticle => (name.Length > 0 && "aeiouAEIOU".Contains(name[0]) ? "an " : "a ") + name;

        /// <summary>Gets the name after "A" or "An", as it opens a sentence.</summary>
        public string OpeningWithArticle => (name.Length > 0 && "aeiouAEIOU".Contains(name[0]) ? "An " : "A ") + name;

        /// <summary>Gets the name of an occasion after "the", which one named for its night goes without.</summary>
        public string AsOccasion => name.EndsWith(" Night", StringComparison.Ordinal) ? name : "the " + name;
    }
}
