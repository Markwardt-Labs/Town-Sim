namespace Markwardt.TownSim;

/// <summary>Puts the names of things into sentences that read properly.</summary>
internal static class Wording
{
    extension(string name)
    {
        /// <summary>Gets the name after "a" or "an", as it goes in the middle of a sentence.</summary>
        public string WithArticle => (name.Length > 0 && "aeiouAEIOU".Contains(name[0]) ? "an " : "a ") + name;

        /// <summary>Gets the name after "A" or "An", as it opens a sentence.</summary>
        public string OpeningWithArticle => (name.Length > 0 && "aeiouAEIOU".Contains(name[0]) ? "An " : "A ") + name;

        /// <summary>Gets the name of an occasion after "the", which one named for its night goes without.</summary>
        public string AsOccasion => name.EndsWith(" Night", StringComparison.Ordinal) ? name : "the " + name;
    }
}
