namespace Markwardt.TownSim;

/// <summary>A point or direction on the character's own body, which the painter turns into pixels for each view.</summary>
/// <param name="F">Forward, the way the character faces.</param>
/// <param name="U">Up.</param>
/// <param name="S">Outward from the body on the limb's own side.</param>
internal readonly record struct Vec3(float F, float U, float S = 0f);
