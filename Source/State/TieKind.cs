namespace Markwardt.TownSim;

/// <summary>What two villagers are to one another.</summary>
internal enum TieKind
{
    /// <summary>They enjoy one another's company.</summary>
    Friends,

    /// <summary>They are of one family.</summary>
    Family,

    /// <summary>They work side by side.</summary>
    Coworkers,

    /// <summary>One teaches the other: the first of the pair is the mentor.</summary>
    Mentor,

    /// <summary>They are sweet on one another.</summary>
    Sweethearts,

    /// <summary>They have promised themselves to one another.</summary>
    Engaged,

    /// <summary>They compete and needle one another.</summary>
    Rivals,

    /// <summary>They are at odds and keep apart.</summary>
    Feuding,
}
