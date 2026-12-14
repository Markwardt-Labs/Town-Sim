namespace Markwardt.TownSim;

/// <summary>The longest of a kind of fish anyone in the valley has landed.</summary>
internal sealed record FishRecord
{
    /// <summary>Gets how long it was, in centimeters.</summary>
    public required int Length { get; init; }

    /// <summary>Gets the name of the farmer who landed it.</summary>
    public required string Angler { get; init; }
}
