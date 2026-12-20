namespace Markwardt.TownSim;

/// <summary>What a trouble on the farm does to the crops it reaches.</summary>
internal enum TroubleEffect
{
    /// <summary>Takes the plant away.</summary>
    Eat,

    /// <summary>Sets the plant back by days of growth.</summary>
    Stunt,

    /// <summary>Leaves the soil dry and the plant unwatered for the day.</summary>
    Parch,
}
