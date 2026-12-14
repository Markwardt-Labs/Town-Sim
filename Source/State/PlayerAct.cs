namespace Markwardt.TownSim;

/// <summary>A short gesture a player makes while carrying on as usual, which only changes how they are drawn.</summary>
internal enum PlayerAct
{
    /// <summary>Nothing in particular.</summary>
    None,

    /// <summary>Eating or drinking.</summary>
    Eating,

    /// <summary>Crouching to gather, harvest or pick something up.</summary>
    Gathering,

    /// <summary>Playing an instrument.</summary>
    Playing,

    /// <summary>Handing over a gift.</summary>
    Gifting,

    /// <summary>Lifting a landed fish.</summary>
    Catching,

    /// <summary>Planting, placing or otherwise putting something to use.</summary>
    Using,

    /// <summary>Playing an instrument that stands on the ground, or singing from a stand.</summary>
    Performing,

    /// <summary>Holding a treat on a stick over a fire.</summary>
    Roasting,

    /// <summary>Painting the view at an easel.</summary>
    Painting,
}
