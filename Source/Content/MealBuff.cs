namespace Markwardt.TownSim;

/// <summary>One lasting effect a meal gives, at a strength from one to three.</summary>
/// <param name="Kind">The effect.</param>
/// <param name="Potency">How strong it is, from 1 to 3.</param>
internal sealed record MealBuff(BuffKind Kind, int Potency)
{
    /// <summary>Gets its strength in Roman numerals, from I to III.</summary>
    public string Numeral => new('I', Potency);

    /// <summary>Gets what it does, as the pack and an item's description tell it, with its strength marked past the first.</summary>
    public string Telling => Potency > 1 ? $"{Kind.Telling} {Numeral}" : Kind.Telling;
}
