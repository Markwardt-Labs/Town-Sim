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
        byte[] text = Encoding.UTF8.GetBytes(json.Write(message));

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
            byte[] text = packet[0] == 0 ? packet[1..] : Inflate(packet, limit);
            return json.Read<NetMessage>(Encoding.UTF8.GetString(text));
        }
        catch (Exception failure) when (failure is JsonException or InvalidDataException or NotSupportedException)
        {
            return null;
        }
    }

    private byte[] Inflate(byte[] packet, int limit)
    {
        using DeflateStream deflate = new(new MemoryStream(packet, 1, packet.Length - 1), CompressionMode.Decompress);
        using MemoryStream plain = new();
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

        return plain.ToArray();
    }
}
