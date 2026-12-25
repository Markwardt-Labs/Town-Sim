namespace Markwardt.TownSim;

/// <summary>Turns messages into packets and back.</summary>
internal interface IWire
{
    /// <summary>Packs a message, compressed when large.</summary>
    /// <param name="message">The message.</param>
    /// <returns>The packet.</returns>
    byte[] Pack(NetMessage message);

    /// <summary>Unpacks a packet from the network, which may be anything at all.</summary>
    /// <param name="packet">The packet.</param>
    /// <param name="limit">The most bytes it may unpack to.</param>
    /// <returns>The message, or null when the packet is not one.</returns>
    NetMessage? Unpack(byte[] packet, int limit);
}

/// <inheritdoc />
internal sealed class Wire(IGameJson json) : IWire
{
    /// <inheritdoc />
    public byte[] Pack(NetMessage message)
    {
        byte[] text = json.Bytes(message);

        if (text.Length < 1000)
        {
            return [0, .. text];
        }

        using MemoryStream packed = new();
        packed.WriteByte(1);

        using (DeflateStream deflate = new(packed, CompressionLevel.Fastest, true))
        {
            deflate.Write(text);
        }

        return packed.ToArray();
    }

    /// <inheritdoc />
    public NetMessage? Unpack(byte[] packet, int limit)
    {
        if (packet.Length < 2 || packet.Length > limit)
        {
            return null;
        }

        try
        {
            string text = packet[0] == 0 ? Encoding.UTF8.GetString(packet.AsSpan(1)) : Inflate(packet, limit);
            return json.Read<NetMessage>(text);
        }
        catch (Exception failure) when (failure is JsonException or InvalidDataException or NotSupportedException)
        {
            return null;
        }
    }

    private string Inflate(byte[] packet, int limit)
    {
        using DeflateStream deflate = new(new MemoryStream(packet, 1, packet.Length - 1), CompressionMode.Decompress);
        // Room for what a packet of this size usually unpacks to, but never much more on the word of a stranger.
        using MemoryStream plain = new(Math.Min(packet.Length * 10, 262_144));
        byte[] buffer = new byte[8192];
        int read;

        while ((read = deflate.Read(buffer)) > 0)
        {
            if (plain.Length + read > limit)
            {
                throw new InvalidDataException("The packet unpacks to too much.");
            }

            plain.Write(buffer, 0, read);
        }

        return Encoding.UTF8.GetString(plain.GetBuffer().AsSpan(0, (int)plain.Length));
    }
}
