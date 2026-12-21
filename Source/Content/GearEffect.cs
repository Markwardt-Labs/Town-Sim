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

    /// <summary>Harvests come up double more often, by the amount in hundredths of a chance.</summary>
    HarvestLuck,

    /// <summary>A harvest gives a seed back more often, by the amount in hundredths of a chance.</summary>
    SeedLuck,

    /// <summary>A tree's picking gives one fruit more, by the amount in hundredths of a chance.</summary>
    OrchardLuck,

    /// <summary>Wild finds come up double more often, by the amount in hundredths of a chance.</summary>
    ForageLuck,

    /// <summary>Every felled tree gives more wood, by the amount.</summary>
    WoodLuck,

    /// <summary>Bombs reach further, by the amount in tiles.</summary>
    BombReach,

    /// <summary>Fish bite sooner, by the amount in percent of the wait.</summary>
    BiteSpeed,

    /// <summary>A landed fish comes with another, by the amount in hundredths of a chance.</summary>
    TwinCatch,

    /// <summary>Fish put up less of a fight, by the amount in points of difficulty.</summary>
    CatchEase,

    /// <summary>The most health is greater, by the amount.</summary>
    Vitality,

    /// <summary>Each foe felled with one's own hand gives back health, by the amount.</summary>
    Lifesteal,

    /// <summary>Cooking now and then uses nothing up, by the amount in hundredths of a chance.</summary>
    FreeCook,

    /// <summary>A dish now and then comes out a serving more, by the amount in hundredths of a chance.</summary>
    ExtraServing,

    /// <summary>Crops sell for more, by the amount in percent.</summary>
    CropPrice,

    /// <summary>Fish sell for more, by the amount in percent.</summary>
    FishPrice,

    /// <summary>Wild finds sell for more, by the amount in percent.</summary>
    ForagePrice,

    /// <summary>Gems and relics sell for more, by the amount in percent.</summary>
    GemPrice,

    /// <summary>Cooked food sells for more, by the amount in percent.</summary>
    FoodPrice,

    /// <summary>Goods of machines and animals sell for more, by the amount in percent.</summary>
    ArtisanPrice,

    /// <summary>A machine's batch now and then comes out one more, by the amount in hundredths of a chance.</summary>
    ArtisanLuck,

    /// <summary>Waking leaves the stomach emptier by that much less, by the amount in percent of the morning's hunger.</summary>
    Comfort,

    /// <summary>Practice in a skill counts for more, by the amount in percent.</summary>
    Studious,

    /// <summary>The catch bar of the reeling contest is larger, by the amount in percent.</summary>
    CatchBar,

    /// <summary>A bait now and then stays on the hook, by the amount in hundredths of a chance.</summary>
    BaitSave,
}
