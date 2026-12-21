namespace Markwardt.TownSim;

/// <summary>Something a player can do about the ties between villagers while talking to one of them.</summary>
/// <param name="Label">What it is called on the button, in a few words.</param>
/// <param name="Text">What is sent to the host to do it.</param>
internal sealed record BondOffer(string Label, string Text);
