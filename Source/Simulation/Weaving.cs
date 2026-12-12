namespace Markwardt.TownSim;

/// <summary>Colour: dyeing woven decorations and choosing the colour of an outfit.</summary>
internal interface IWeaving
{
    /// <summary>Gets the dye a player holds.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="item">The held item, or null.</param>
    /// <returns>The dye, or null when the item is none.</returns>
    DyeInfo? DyeOf(ICatalog catalog, string? item);

    /// <summary>Colours a woven decoration with the dye in the player's hand, or says how it is done.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The decoration's tile.</param>
    /// <param name="found">The decoration.</param>
    void Colour(ISimContext context, PlayerState player, MapState map, Cell target, MapObject found);

    /// <summary>Changes the colour of a player's outfit to a colour the settlement has made.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="dye">The dye's identifier, or empty for the clothes as they came.</param>
    void Dress(ISimContext context, PlayerState player, string dye);
}

/// <inheritdoc />
internal sealed class Weaving : IWeaving
{
    /// <inheritdoc />
    public DyeInfo? DyeOf(ICatalog catalog, string? item)
        => item is null ? null : catalog.Dyes.FirstOrDefault(dye => dye.Item == item);

    /// <inheritdoc />
    public void Colour(ISimContext context, PlayerState player, MapState map, Cell target, MapObject found)
    {
        string name = context.Catalog.Items[found.Item].Name.ToLowerInvariant();

        if (DyeOf(context.Catalog, player.Held) is not { } dye)
        {
            context.Toast(player.Id, found.Dye is { } current ? $"The {name} is dyed {Called(context, current)}. Hold a dye to change it." : $"Hold a dye to color the {name}.");
            return;
        }

        if (found.Dye == dye.Id)
        {
            context.Toast(player.Id, $"The {name} is {dye.Name.ToLowerInvariant()} already.");
            return;
        }

        if (!player.Inventory.Remove(dye.Item))
        {
            return;
        }

        if (context.Catalog.Dyes.FirstOrDefault(known => known.Id == found.Dye) is { } old)
        {
            context.Give(player, old.Item);
        }

        found.Dye = dye.Id;
        context.State.World.Count("dyed");
        context.Touch(map, target);
        context.Sound("splash", map.Id, target.X, target.Y);
        context.Toast(player.Id, $"The {name} takes the {dye.Name.ToLowerInvariant()}.");
    }

    /// <inheritdoc />
    public void Dress(ISimContext context, PlayerState player, string dye)
    {
        if (dye.Length == 0)
        {
            player.Outfit = null;
            return;
        }

        // Only a colour the settlement has made is on the rail.
        if (context.Catalog.Dyes.Any(known => known.Id == dye) && context.State.World.Dyes.Contains(dye))
        {
            player.Outfit = dye;
        }
    }

    private string Called(ISimContext context, string dye)
        => context.Catalog.Dyes.FirstOrDefault(known => known.Id == dye)?.Name.ToLowerInvariant() ?? dye;
}
