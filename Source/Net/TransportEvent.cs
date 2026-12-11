namespace Markwardt.TownSim;

/// <summary>One thing that happened on a connection.</summary>
/// <param name="Kind">What happened.</param>
/// <param name="Peer">Which peer; the host is 1 to a client.</param>
/// <param name="Data">What was sent.</param>
internal readonly record struct TransportEvent(TransportEventKind Kind, int Peer, byte[] Data);
