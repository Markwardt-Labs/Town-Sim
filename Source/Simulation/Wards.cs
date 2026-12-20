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

    /// <summary>Gets how fast a map empties the stomach of whoever stays in it.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map's identifier.</param>
    /// <param name="minutes">The minute of the day.</param>
    /// <returns>A multiple of the usual rate: nothing for a map with no hazard or one fully warded off.</returns>
    float Strain(PlayerState player, string map, float minutes);

    /// <summary>Gets how fast a map wears down the health of whoever stays in it with an empty stomach.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map's identifier.</param>
    /// <param name="minutes">The minute of the day.</param>
    /// <returns>A multiple of the usual rate: nothing for a map with no hazard or one fully warded off.</returns>
    float Wear(PlayerState player, string map, float minutes);

    /// <summary>Names the element of a foe's blow: what the map wears when it wears something, else the foe's own.</summary>
    /// <param name="map">The map's identifier.</param>
    /// <param name="foe">The foe's own element, or an empty string.</param>
    /// <returns>"heat", "cold", "dark" or an empty string.</returns>
    string ElementOf(string map, string foe);

    /// <summary>Gets what share of a blow of an element gets through to a farmer.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="element">The element, or an empty string for a plain blow.</param>
    /// <param name="minutes">The minute of the day.</param>
    /// <returns>Hundredths: more than a hundred for a blow nothing guards against, a hundred for a ring or a meal's first strength, less for its second and third.</returns>
    int Bane(PlayerState player, string element, float minutes);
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
    public float Strain(PlayerState player, string map, float minutes)
    {
        string hazard = HazardOf(map);

        if (hazard.Length == 0 || player.Ring == RingOf(hazard))
        {
            return 0;
        }

        float harshness = map.IsMine && map.FloorNumber >= 40 ? 2f : map is "cinder" or "glacier" ? 1.5f : 1f;
        float eased = hazard == "dark" ? (100 - catalog.Worn(player, GearEffect.DarkEase)) / 100f : 1f;
        return harshness * strains[player.Potency(BuffOf(hazard), minutes)] * (player.Perks.Contains("deepwalker") ? 0.75f : 1f) * eased;
    }

    /// <inheritdoc />
    public float Wear(PlayerState player, string map, float minutes)
    {
        string hazard = HazardOf(map);
        return hazard.Length == 0 || player.Ring == RingOf(hazard) ? 0 : wears[player.Potency(BuffOf(hazard), minutes)];
    }

    /// <inheritdoc />
    public string ElementOf(string map, string foe)
        => HazardOf(map) is { Length: > 0 } hazard ? hazard : foe;

    /// <inheritdoc />
    public int Bane(PlayerState player, string element, float minutes)
        => element.Length == 0 ? 100
            : player.Ring == RingOf(element) ? 100
            : Math.Max(60, banes[player.Potency(BuffOf(element), minutes)] - catalog.Worn(player, GearEffect.Bane));
}
