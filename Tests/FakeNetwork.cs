namespace Markwardt.TownSim;

/// <summary>A host and its clients joined in memory.</summary>
internal sealed class FakeNetwork
{
    private int next = 2;

    /// <summary>Gets the host's end.</summary>
    public FakeTransport Host { get; } = new();

    /// <summary>Connects another machine.</summary>
    /// <returns>Its end.</returns>
    public FakeTransport Connect()
    {
        int id = next++;
        FakeTransport client = new();
        client.Links[1] = (Host, id);
        Host.Links[id] = (client, 1);
        Host.Pending.Add(new TransportEvent(TransportEventKind.Connected, id, []));
        client.Pending.Add(new TransportEvent(TransportEventKind.Connected, 1, []));
        return client;
    }
}
