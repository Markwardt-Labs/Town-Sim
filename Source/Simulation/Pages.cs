namespace Markwardt.TownSim;

/// <summary>The pages the valley's founders left behind, found one by one and in order by anyone.</summary>
internal interface IPages
{
    /// <summary>Turns up the next page, if luck has it and one is still missing.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who was digging or searching.</param>
    /// <param name="chance">The chance, out of 100.</param>
    void Find(ISimContext context, PlayerState player, int chance);
}

/// <inheritdoc />
internal sealed class Pages : IPages
{
    /// <inheritdoc />
    public void Find(ISimContext context, PlayerState player, int chance)
    {
        WorldFacts world = context.State.World;

        if (world.Pages >= context.Catalog.Pages.Count || context.Random.Next(100) >= chance)
        {
            return;
        }

        world.Pages++;
        world.Count("pages");
        context.Toast(null, $"{player.Name} found a page of the founders' journal ({world.Pages}/{context.Catalog.Pages.Count}).");
    }
}
