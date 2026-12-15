namespace Markwardt.TownSim;

/// <summary>Packets over ENet, which Godot carries.</summary>
internal sealed class EnetTransport : ITransport
{
    private readonly ENetMultiplayerPeer peer;
    private readonly List<TransportEvent> pending = [];
    private readonly HashSet<int> connected = [];
    private MultiplayerPeer.ConnectionStatus status = MultiplayerPeer.ConnectionStatus.Connecting;
    private bool closed;

    /// <summary>Takes over an opened ENet peer.</summary>
    /// <param name="peer">The peer.</param>
    public EnetTransport(ENetMultiplayerPeer peer)
    {
        this.peer = peer;
        // Godot keeps reliable and unreliable packets on separate channels, so a quick update could overtake the map it moves someone to. On one channel of its own, ENet delivers everything in the order it was sent.
        peer.TransferChannel = 1;
        peer.PeerConnected += id => pending.Add(new TransportEvent(TransportEventKind.Connected, Joined((int)id), []));
        peer.PeerDisconnected += id =>
        {
            connected.Remove((int)id);
            pending.Add(new TransportEvent(TransportEventKind.Disconnected, (int)id, []));
        };
    }

    /// <inheritdoc />
    public IReadOnlyList<TransportEvent> Poll()
    {
        if (closed)
        {
            return [];
        }

        peer.Poll();

        while (peer.GetAvailablePacketCount() > 0)
        {
            int from = peer.GetPacketPeer();
            pending.Add(new TransportEvent(TransportEventKind.Data, from, peer.GetPacket()));
        }

        MultiplayerPeer.ConnectionStatus now = peer.GetConnectionStatus();

        // A client that never reached the host gets no disconnect signal of its own.
        if (now == MultiplayerPeer.ConnectionStatus.Disconnected && status != now && !pending.Any(happened => happened.Kind == TransportEventKind.Disconnected))
        {
            pending.Add(new TransportEvent(TransportEventKind.Disconnected, 1, []));
        }

        status = now;
        // A peer's goodbye can be signalled before its last packets are read, and one handled first would leave them to join a game nobody will ever take them out of again.
        List<TransportEvent> happened = [.. pending.OrderBy(happening => happening.Kind == TransportEventKind.Disconnected)];
        pending.Clear();
        return happened;
    }

    /// <inheritdoc />
    public void Send(int peer, byte[] data, bool reliable = true)
    {
        if (closed || !connected.Contains(peer))
        {
            return;
        }

        this.peer.SetTargetPeer(peer);
        this.peer.TransferMode = reliable ? MultiplayerPeer.TransferModeEnum.Reliable : MultiplayerPeer.TransferModeEnum.UnreliableOrdered;
        this.peer.PutPacket(data);
    }

    /// <inheritdoc />
    public void Disconnect(int peer)
    {
        // Nothing more is sent their way; the disconnection is reported once ENet has seen it through.
        if (!closed && connected.Remove(peer))
        {
            this.peer.GetPeer(peer).PeerDisconnectLater();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!closed)
        {
            closed = true;
            peer.Close();
            peer.Dispose();
        }
    }

    private int Joined(int id)
    {
        connected.Add(id);
        return id;
    }
}
