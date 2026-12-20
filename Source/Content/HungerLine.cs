namespace Markwardt.TownSim;

/// <summary>Something a villager says to a farmer who is hungry, or running a meal's effect, or stands ready for the far places.</summary>
/// <param name="Villager">The villager who says it.</param>
/// <param name="State">What calls for it: <c>hungry</c>, <c>starving</c>, <c>bare</c> (no ring and no ward effect), <c>ring</c> (a ward ring worn), or the name of a meal effect that is running, such as <c>warmth</c> or <c>guard</c>.</param>
/// <param name="Text">The words.</param>
internal sealed record HungerLine(string Villager, string State, string Text)
{
    /// <summary>Tells whether a farmer stands as the line asks.</summary>
    /// <param name="player">The farmer.</param>
    /// <param name="minutes">The minute of the day, which meal effects are measured against.</param>
    /// <returns>True when the line fits.</returns>
    public bool Fits(PlayerState player, float minutes)
        => State switch
        {
            "hungry" => player.Hunger == Hunger.Hungry,
            "starving" => player.Hunger == Hunger.Starving,
            "bare" => !IsWarded(player, minutes),
            "ring" => player.Ring is "ember_ring" or "frost_ring" or "abyss_ring",
            _ => Enum.TryParse(State, true, out BuffKind kind) && player.Potency(kind, minutes) > 0,
        };

    private static bool IsWarded(PlayerState player, float minutes)
        => player.Ring is "ember_ring" or "frost_ring" or "abyss_ring" || player.Potency(BuffKind.Warmth, minutes) > 0 || player.Potency(BuffKind.Coolness, minutes) > 0 || player.Potency(BuffKind.Sight, minutes) > 0;
}
