namespace Markwardt.TownSim;

/// <summary>One effect a perk, a great work, a shared project or a set of gear gives, and how much of it.</summary>
/// <param name="Effect">The effect.</param>
/// <param name="Amount">How much of it, in the unit the effect names.</param>
internal sealed record BonusInfo(GearEffect Effect, int Amount);
