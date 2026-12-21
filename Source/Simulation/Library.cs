namespace Markwardt.TownSim;

/// <summary>The lost books, each turned up by one kind of work and kept for the whole settlement.</summary>
internal interface ILibrary
{
    /// <summary>Counts one more turn of a kind of work towards its book, and finds the book when enough are done.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who did the work, or nobody, which finds nothing.</param>
    /// <param name="book">The book the work leads to.</param>
    void Seek(ISimContext context, PlayerState? player, string book);
}

/// <inheritdoc />
internal sealed class Library(ISkills skills) : ILibrary
{
    /// <inheritdoc />
    public void Seek(ISimContext context, PlayerState? player, string book)
    {
        WorldFacts world = context.State.World;

        if (player is null || world.Books.Contains(book))
        {
            return;
        }

        int index = context.Catalog.Books.Select(known => known.Id).ToList().IndexOf(book);
        BookInfo info = context.Catalog.Books[index];

        // The count differs from world to world but is settled by the seed, so that no streak of bad luck can lose a book.
        int wanted = (info.Pace / 2) + (int)(((uint)(world.Seed * 31) + (uint)(index * 17)) % (uint)info.Pace) + 1;
        world.Count("seek_" + book);

        if (world.Total("seek_" + book) < wanted)
        {
            return;
        }

        world.Books.Add(book);
        world.Count("books");

        foreach (string recipe in info.Recipes)
        {
            if (world.Taught.Add(recipe))
            {
                world.Count("recipes_found");
            }
        }

        context.Announce($"{player.Name} turned up a lost book, \"{info.Title}\". {info.Effect}");
        context.Sound("fanfare", player.Map, player.X, player.Y);

        foreach (PlayerState reader in context.State.Players.Values)
        {
            skills.Refit(context, reader);
        }
    }
}
