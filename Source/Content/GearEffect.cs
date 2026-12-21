namespace Markwardt.TownSim;

/// <summary>What a piece of gear does for whoever wears it, besides what its kind does by itself.</summary>
internal enum GearEffect
{
    /// <summary>The hearty effect of a meal is greater, by the amount in strengths, to a most of three.</summary>
    HeartyBoost,

    /// <summary>The effects of meals against heat, cold and dark are greater, by the amount in strengths, to a most of three.</summary>
    WardBoost,

    /// <summary>The first effect of a meal is one strength greater, to a most of three; the amount is how many meals in a hundred it works for.</summary>
    MealPotency,

    /// <summary>When the stomach runs empty the first food in the pack is eaten; the amount is the most it fills, in percent of a full stomach, kept for the ones it picks.</summary>
    Pail,

    /// <summary>Meals fill and mend more, by the amount in percent.</summary>
    MealFill,

    /// <summary>Hurts are turned aside by the amount, in hundredths, as the plates of armor do.</summary>
    Guard,

    /// <summary>The wear of the dark on the stomach is lessened by the amount, in percent.</summary>
    DarkEase,

    /// <summary>Blows of heat, cold and dark that nothing guards against land lighter, by the amount in hundredths.</summary>
    Bane,

    /// <summary>Swords and arrows hit harder, by the amount in damage.</summary>
    Might,

    /// <summary>Breaking an ore now and then yields one more; the amount is the chance in a hundred.</summary>
    OreLuck,

    /// <summary>Walking is faster, by the amount in tenths of a tile a second.</summary>
    Stride,

    /// <summary>Beasts drop more of what they carry, by the amount in percent.</summary>
    Plunder,
}
