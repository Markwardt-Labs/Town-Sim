namespace Markwardt.TownSim;

/// <summary>How a held item's picture is put in a character's hand, in pixels of the 16 by 32 cell.</summary>
/// <param name="Hand">Where the picture's grip pixel lies in the cell.</param>
/// <param name="Offset">Where the picture's top left corner lies from the grip pixel.</param>
/// <param name="Degrees">The degrees clockwise to turn the picture about the grip pixel.</param>
internal readonly record struct ToolPlacement(Vector2 Hand, Vector2 Offset, float Degrees);
