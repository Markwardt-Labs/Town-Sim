namespace Markwardt.TownSim;

/// <summary>A lost book of the valley's library, turned up by a kind of work and good for everyone once found.</summary>
internal sealed record BookInfo
{
    /// <summary>Gets the identifier, which also names the work that turns it up.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the title.</summary>
    public required string Title { get; init; }

    /// <summary>Gets what having it does, as the journal tells it.</summary>
    public required string Effect { get; init; }

    /// <summary>Gets the rule it helps.</summary>
    public required BookEffect Kind { get; init; }

    /// <summary>Gets how much it helps, in the unit the rule uses.</summary>
    public required int Amount { get; init; }

    /// <summary>Gets the skill a practice book speeds, if it is one.</summary>
    public SkillKind? Skill { get; init; }

    /// <summary>Gets where it is said to lie, shown while it is lost.</summary>
    public required string Hint { get; init; }

    /// <summary>Gets about how many times the work is done before it turns up.</summary>
    public required int Pace { get; init; }

    /// <summary>Gets the recipes it teaches the settlement when it is found.</summary>
    public IReadOnlyList<string> Recipes { get; init; } = [];
}

/// <summary>Questions asked of the library.</summary>
internal static class BookInfoExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Adds up what the found books give of one effect.</summary>
        /// <param name="world">The settlement, which keeps the books found.</param>
        /// <param name="effect">The effect.</param>
        /// <param name="skill">The skill, for the one effect that depends on it.</param>
        /// <returns>The amount, or 0 when no book of it is found.</returns>
        public int Lore(WorldFacts world, BookEffect effect, SkillKind? skill = null)
            => catalog.Books.Where(book => book.Kind == effect && book.Skill == skill && world.Books.Contains(book.Id)).Sum(book => book.Amount);
    }

    extension(ISimContext context)
    {
        /// <summary>Takes the chance a found book gives, one time in its amount.</summary>
        /// <param name="effect">The effect.</param>
        /// <returns>True when luck was with them, never when no book of it is found.</returns>
        public bool Fortune(BookEffect effect)
            => context.Catalog.Lore(context.State.World, effect) is > 0 and int often && context.Random.Next(often) == 0;
    }
}
