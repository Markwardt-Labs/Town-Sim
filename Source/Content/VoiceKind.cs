namespace Markwardt.TownSim;

/// <summary>What a line of a villager's own voice is for.</summary>
internal enum VoiceKind
{
    /// <summary>Said when the farmer speaks to them, among other things they say.</summary>
    Talk,

    /// <summary>Said first when the farmer speaks to them.</summary>
    Greeting,

    /// <summary>Said when the farmer takes their leave.</summary>
    Farewell,

    /// <summary>Said to nobody in particular as the farmer passes.</summary>
    Idle,

    /// <summary>Said on being given something they love.</summary>
    Love,

    /// <summary>Said on being given something they like.</summary>
    Like,

    /// <summary>Said on being given something they have no feeling about.</summary>
    Neutral,

    /// <summary>Said on being given something they dislike.</summary>
    Dislike,

    /// <summary>Said while out with a farmer for the day.</summary>
    Companion,
}
