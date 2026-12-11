namespace Markwardt.TownSim;

/// <summary>What happened on a connection.</summary>
internal enum TransportEventKind
{
    /// <summary>A peer connected.</summary>
    Connected,

    /// <summary>A peer left or the connection was lost.</summary>
    Disconnected,

    /// <summary>A peer sent data.</summary>
    Data,
}
