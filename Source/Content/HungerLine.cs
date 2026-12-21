namespace Markwardt.TownSim;

/// <summary>Something a villager says to a farmer who is hungry, or at work from the day's meal, or stands ready for the far places.</summary>
/// <param name="Villager">The villager who says it.</param>
/// <param name="State">What calls for it: <c>hungry</c>, <c>starving</c>, <c>bare</c> (no ring and no ward effect), <c>ring</c> (a ward ring worn), or the name of a meal effect that is running, such as <c>warmth</c> or <c>guard</c>.</param>
/// <param name="Text">The words.</param>
internal sealed record HungerLine(string Villager, string State, string Text)
{
    /// <summary>Tells whether a farmer stands as the line asks.</summary>
    /// <param name="player">The farmer.</param>
    /// <returns>True when the line fits.</returns>
    public bool Fits(PlayerState player)
        => State switch
        {
            "hungry" => player.Hunger == Hunger.Hungry,
            "starving" => player.Hunger == Hunger.Starving,
            "bare" => !IsWarded(player),
            "ring" => player.Ring is "ember_ring" or "frost_ring" or "abyss_ring",
            _ => Enum.TryParse(State, true, out BuffKind kind) && player.Potency(kind) > 0,
        };

    private static bool IsWarded(PlayerState player)
        => player.Ring is "ember_ring" or "frost_ring" or "abyss_ring" || player.Potency(BuffKind.Warmth) > 0 || player.Potency(BuffKind.Coolness) > 0 || player.Potency(BuffKind.Sight) > 0;
}
