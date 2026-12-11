namespace Markwardt.TownSim;

/// <summary>One end of a connection held in memory.</summary>
internal sealed class FakeTransport : ITransport
{
    /// <summary>Gets what waits to be polled.</summary>
    public List<TransportEvent> Pending { get; } = [];

    /// <summary>Gets the machines reached, each with the number this end has there.</summary>
    public Dictionary<int, (FakeTransport End, int Id)> Links { get; } = [];

    /// <summary>Gets every packet sent from this end.</summary>
    public List<(int Peer, byte[] Data, bool Reliable)> Sent { get; } = [];

    /// <summary>Gets a value indicating whether it was closed.</summary>
    public bool Closed { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<TransportEvent> Poll()
    {
        List<TransportEvent> happened = [.. Pending];
        Pending.Clear();
        return happened;
    }

    /// <inheritdoc />
    public void Send(int peer, byte[] data, bool reliable = true)
    {
        Sent.Add((peer, data, reliable));

        if (!Closed && Links.TryGetValue(peer, out (FakeTransport End, int Id) link))
        {
            link.End.Pending.Add(new TransportEvent(TransportEventKind.Data, link.Id, [.. data]));
        }
    }

    /// <inheritdoc />
    public void Disconnect(int peer)
    {
        if (!Links.Remove(peer, out (FakeTransport End, int Id) link))
        {
            return;
        }

        link.End.Links.Remove(link.Id);
        link.End.Pending.Add(new TransportEvent(TransportEventKind.Disconnected, link.Id, []));
        Pending.Add(new TransportEvent(TransportEventKind.Disconnected, peer, []));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Closed)
        {
            return;
        }

        Closed = true;

        foreach ((FakeTransport end, int id) in Links.Values)
        {
            end.Pending.Add(new TransportEvent(TransportEventKind.Disconnected, id, []));
        }

        Links.Clear();
    }
}
