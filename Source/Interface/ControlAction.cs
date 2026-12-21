namespace Markwardt.TownSim;

/// <summary>One thing the player can do with a key or button.</summary>
/// <param name="Id">The input action's name.</param>
/// <param name="Name">What it is called on the controls page.</param>
/// <param name="Group">The heading it is listed under.</param>
internal sealed record ControlAction(string Id, string Name, string Group);
