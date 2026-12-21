namespace Markwardt.TownSim;

/// <summary>What a notice on the board asks to be done.</summary>
internal enum NoticeKind
{
    /// <summary>Bring something that can be found or made.</summary>
    Fetch,

    /// <summary>Take something to another neighbor.</summary>
    Deliver,

    /// <summary>See a neighbor safely to a place.</summary>
    Escort,

    /// <summary>Fell a number of one kind of monster.</summary>
    Hunt,

    /// <summary>Cook a dish with a given effect for someone.</summary>
    Cook,

    /// <summary>Find something that was lost, by what is known of where.</summary>
    Find,

    /// <summary>Settle a quarrel between two neighbors.</summary>
    Settle,

    /// <summary>Teach a neighbor something by a number of lessons.</summary>
    Teach,

    /// <summary>Bring together a set of different things.</summary>
    Collect,

    /// <summary>Make something for a festival.</summary>
    Craft,
}
