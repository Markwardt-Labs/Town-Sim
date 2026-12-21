namespace Markwardt.TownSim;

/// <summary>Where each tool and weapon icon is held. The icons are 16 by 16 and mostly drawn on the diagonal with the handle at the bottom left; the grip is the pixel the hand holds and the angle is which way the business end points in the picture as drawn. Any other item is held upright by its middle, so it hangs at the hand rather than rising to the face.</summary>
internal sealed class GripTable
{
    private readonly Dictionary<string, ToolGrip> grips = new()
    {
        ["hoe"] = new(3, 12, 45f),
        ["axe"] = new(3, 12, 45f),
        ["pickaxe"] = new(3, 12, 45f),
        ["sword"] = new(3, 12, 45f),
        ["rod"] = new(3, 12, 40f),
        ["watering_can"] = new(12, 9, 315f),
        ["net"] = new(3, 13, 45f),
        ["bow"] = new(11, 9, 45f),
        ["spear"] = new(5, 10, 45f),
        ["war_hammer"] = new(3, 12, 45f),
        ["khopesh"] = new(3, 12, 45f),
        ["gladius"] = new(3, 12, 45f),
        ["obsidian_blade"] = new(3, 12, 45f),
    };

    private readonly ToolGrip held = new(8, 8, 0f);

    /// <summary>Gets how an item's icon is held.</summary>
    /// <param name="item">The item's identifier.</param>
    /// <returns>The grip.</returns>
    public ToolGrip Get(string item)
    {
        int tier = item.LastIndexOf('_');
        string family = tier > 0 && int.TryParse(item[(tier + 1)..], out _) ? item[..tier] : item;

        if (grips.TryGetValue(family, out ToolGrip grip))
        {
            return grip;
        }

        return item.Split('_')[^1] switch
        {
            "spear" or "pike" or "lance" or "halberd" or "trident" => grips["spear"],
            "staff" or "rod" or "wand" => new ToolGrip(4, 12, 45f),
            "bow" or "longbow" or "crossbow" => grips["bow"],
            "shield" or "buckler" => new ToolGrip(8, 9, 0f),
            "cutlass" or "saber" or "brand" or "cleaver" or "axe" or "mace" or "maul" or "hammer" or "daggers" or "knives" or "fangs" or "fans" or "whip" or "lash" => grips["sword"],
            _ => held,
        };
    }
}
