namespace Markwardt.TownSim;

/// <summary>Whether a villager's shop or service can be used now.</summary>
internal enum ShopStanding
{
    /// <summary>The keeper is at their post in their hours.</summary>
    Open,

    /// <summary>The keeper is out and about and sells only what they carry.</summary>
    Road,

    /// <summary>The keeper is away from their post or it is not their hours.</summary>
    Closed,
}
