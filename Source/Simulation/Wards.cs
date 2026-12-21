namespace Markwardt.TownSim;

/// <summary>What turns the heat, the cold and the dark of the far places away: a ring in full, or a meal's effect by its strength.</summary>
internal interface IWards
{
    /// <summary>Names what a map wears on those who stay in it.</summary>
    /// <param name="map">The map's identifier.</param>
    /// <returns>"heat", "cold" or "dark", or an empty string for a map with none of them.</returns>
    string HazardOf(string map);

    /// <summary>Tells which ring turns a hazard away.</summary>
    /// <param name="hazard">The hazard.</param>
    /// <returns>The ring's identifier.</returns>
    string RingOf(string hazard);

    /// <summary>Tells which meal effect eases a hazard.</summary>
    /// <param name="hazard">The hazard.</param>
    /// <returns>The effect.</returns>
    BuffKind BuffOf(string hazard);

    /// <summary>Lists the effects a map asks of those who stay in it, each at the strength under which the wear on them grows.</summary>
    /// <param name="map">The map's identifier.</param>
    /// <returns>Each effect with the strength it asks for; empty for a map with no hazard.</returns>
    IReadOnlyList<MealBuff> Needs(string map);

    /// <summary>Gets how many strengths short of what a map asks a farmer is, summed over its effects.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map's identifier.</param>
    /// <returns>Zero when the ring or the day's meal gives all of it.</returns>
    int Shortfall(PlayerState player, string map);

    /// <summary>Gets how fast a map empties the stomach of whoever stays in it.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map's identifier.</param>
    /// <returns>A multiple of the usual rate: nothing for a map with no hazard or one fully warded off.</returns>
    float Strain(PlayerState player, string map);

    /// <summary>Gets how fast a map wears down the health of whoever stays in it with an empty stomach.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map's identifier.</param>
    /// <returns>A multiple of the usual rate: nothing for a map with no hazard or one fully warded off.</returns>
    float Wear(PlayerState player, string map);

    /// <summary>Names the element of a foe's blow: what the map wears when it wears something, else the foe's own.</summary>
    /// <param name="map">The map's identifier.</param>
    /// <param name="foe">The foe's own element, or an empty string.</param>
    /// <returns>"heat", "cold", "dark" or an empty string.</returns>
    string ElementOf(string map, string foe);

    /// <summary>Gets what share of a blow of an element gets through to a farmer.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="element">The element, or an empty string for a plain blow.</param>
    /// <returns>Hundredths: more than a hundred for a blow nothing guards against, a hundred for a ring or a meal's first strength, less for its second and third.</returns>
    int Bane(PlayerState player, string element);
}

/// <inheritdoc />
internal sealed class Wards(ICatalog catalog) : IWards
{
    private readonly float[] strains = [1f, 0.6f, 0.25f, 0f];
    private readonly float[] wears = [1f, 0.5f, 0.25f, 0f];
    private readonly int[] banes = [135, 100, 85, 70];

    /// <inheritdoc />
    public string HazardOf(string map)
        => map == "cinder" || (map.IsMine && map.FloorNumber is >= 20 and < 30) ? "heat"
            : map == "glacier" || (map.IsMine && map.FloorNumber is >= 30 and < 40) ? "cold"
            : map.IsMine && map.FloorNumber >= 40 ? "dark"
            : "";

    /// <inheritdoc />
    public string RingOf(string hazard)
        => hazard switch { "heat" => "ember_ring", "cold" => "frost_ring", _ => "abyss_ring" };

    /// <inheritdoc />
    public BuffKind BuffOf(string hazard)
        => hazard switch { "heat" => BuffKind.Warmth, "cold" => BuffKind.Coolness, _ => BuffKind.Sight };

    /// <inheritdoc />
    public IReadOnlyList<MealBuff> Needs(string map)
    {
        int floor = map.IsMine ? map.FloorNumber : 0;
        return HazardOf(map).Length == 0 ? []
            : map == "cinder" ? [new(BuffKind.Warmth, 2)]
            : map == "glacier" ? [new(BuffKind.Coolness, 2)]
            : floor < 30 ? [new(BuffKind.Warmth, 1)]
            : floor < 40 ? [new(BuffKind.Coolness, 2)]
            : floor < 60 ? [new(BuffKind.Sight, 2)]
            : floor < 80 ? [new(BuffKind.Sight, 2), new(BuffKind.Guard, 2)]
            : [new(BuffKind.Sight, 3), new(BuffKind.Guard, 2), new(BuffKind.Hearty, 2)];
    }

    /// <inheritdoc />
    public int Shortfall(PlayerState player, string map)
    {
        string hazard = HazardOf(map);
        return Needs(map).Sum(need => need.Kind == BuffOf(hazard) && player.Ring == RingOf(hazard) ? 0 : Math.Max(0, need.Potency - player.Potency(need.Kind)));
    }

    /// <inheritdoc />
    public float Strain(PlayerState player, string map)
    {
        string hazard = HazardOf(map);

        if (hazard.Length == 0)
        {
            return 0;
        }

        float harshness = map.IsMine && map.FloorNumber >= 40 ? 2f : map is "cinder" or "glacier" ? 1.5f : 1f;
        float eased = hazard == "dark" ? (100 - catalog.Bonus(player, GearEffect.DarkEase)) / 100f : 1f;
        float warded = player.Ring == RingOf(hazard) ? 0 : strains[player.Potency(BuffOf(hazard))];
        return harshness * (warded + (0.5f * Shortfall(player, map))) * (player.Perks.Contains("deepwalker") ? 0.75f : 1f) * eased;
    }

    /// <inheritdoc />
    public float Wear(PlayerState player, string map)
    {
        string hazard = HazardOf(map);
        return hazard.Length == 0 ? 0 : (player.Ring == RingOf(hazard) ? 0 : wears[player.Potency(BuffOf(hazard))]) + (0.25f * Shortfall(player, map));
    }

    /// <inheritdoc />
    public string ElementOf(string map, string foe)
        => HazardOf(map) is { Length: > 0 } hazard ? hazard : foe;

    /// <inheritdoc />
    public int Bane(PlayerState player, string element)
        => element.Length == 0 ? 100
            : player.Ring == RingOf(element) ? 100
            : Math.Max(60, banes[player.Potency(BuffOf(element))] - catalog.Bonus(player, GearEffect.Bane));
}
