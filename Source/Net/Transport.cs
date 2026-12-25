namespace Markwardt.TownSim;

/// <summary>Carries packets between the host and the other players.</summary>
internal interface ITransport : IDisposable
{
    /// <summary>Gets what happened since the last call.</summary>
    /// <returns>The events in order.</returns>
    IReadOnlyList<TransportEvent> Poll();

    /// <summary>Sends a packet.</summary>
    /// <param name="peer">To whom.</param>
    /// <param name="data">The packet.</param>
    /// <param name="reliable">Whether it must arrive, in order.</param>
    void Send(int peer, byte[] data, bool reliable = true);

    /// <summary>Lets someone go once everything already sent to them has arrived.</summary>
    /// <param name="peer">Whom.</param>
    void Disconnect(int peer);

    /// <summary>Opens connections.</summary>
    internal interface IFactory
    {
        /// <summary>Waits for players on a port.</summary>
        /// <param name="port">The port.</param>
        /// <returns>The connection, or null when the port cannot be used.</returns>
        ITransport? Host(int port);

        /// <summary>Connects to a host.</summary>
        /// <param name="address">The host's address.</param>
        /// <param name="port">The port.</param>
        /// <returns>The connection, or null when the address is not usable.</returns>
        ITransport? Join(string address, int port);
    }

    /// <inheritdoc />
    internal sealed class Factory : IFactory
    {
        /// <inheritdoc />
        public ITransport? Host(int port)
        {
            ENetMultiplayerPeer peer = new();
            // Room for more than may join, so that whoever comes to a full town is told so rather than left unanswered.
            return peer.CreateServer(port, HostSession.Places * 2) == Error.Ok ? new EnetTransport(peer) : null;
        }

        /// <inheritdoc />
        public ITransport? Join(string address, int port)
        {
            ENetMultiplayerPeer peer = new();
            return peer.CreateClient(address, port) == Error.Ok ? new EnetTransport(peer) : null;
        }
    }
}
