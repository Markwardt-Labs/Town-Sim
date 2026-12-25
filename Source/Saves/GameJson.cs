namespace Markwardt.TownSim;

/// <summary>How the game is written as text, for saving and for sending to other players.</summary>
internal interface IGameJson
{
    /// <summary>Writes a value.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    string Write<T>(T value);

    /// <summary>Writes a value as the bytes of a packet, which are the same text in UTF-8 without making the text first.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The bytes.</returns>
    byte[] Bytes<T>(T value);

    /// <summary>Reads a value.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="text">The text.</param>
    /// <returns>The value.</returns>
    /// <exception cref="JsonException">The text is not such a value.</exception>
    T Read<T>(string text);

    /// <summary>Writes a value leaving out what changes with every step and is sent with what moves, to tell whether anything else changed.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    string Fingerprint<T>(T value);

    /// <summary>Tells whether the fingerprint of a value is no longer the one kept, and keeps the new one if so. Nothing is made while it stays the same, which is nearly always.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="kept">The fingerprint kept, in UTF-8, or null when there is none yet.</param>
    /// <returns>True when it differed.</returns>
    bool Changed<T>(T value, ref byte[]? kept);
}

/// <inheritdoc />
internal sealed class GameJson : IGameJson
{
    private readonly JsonSerializerOptions options = new() { Converters = { new JsonStringEnumConverter() } };
    private readonly JsonSerializerOptions reading;
    private readonly JsonSerializerOptions still;
    private readonly ArrayBufferWriter<byte> scratch = new();
    private readonly Utf8JsonWriter printer;

    /// <summary>Builds the ways of writing and reading.</summary>
    public GameJson()
    {
        string[] motion = ["X", "Y", "Facing", "Moving", "Sprinting", "ActivitySeconds", "Invulnerable", "BubbleSeconds", "DashSeconds", "Act", "ActSeconds", "ActItem", "Swings"];
        System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver resolver = new();
        resolver.Modifiers.Add(type =>
        {
            if (type.Type == typeof(PlayerState) || type.Type == typeof(VillagerState))
            {
                foreach (System.Text.Json.Serialization.Metadata.JsonPropertyInfo property in type.Properties.Where(property => motion.Contains(property.Name)))
                {
                    // Only those who are about are among what moves; where anyone else is put goes with the rest of them.
                    property.ShouldSerialize = (who, _) => who is PlayerState { Connected: false } or VillagerState { Arrived: false };
                }
            }
        });
        still = new JsonSerializerOptions(options) { TypeInfoResolver = resolver };
        printer = new Utf8JsonWriter(scratch);

        // A game or a message may come from another machine or an edited file, so a null where the game expects something is refused.
        System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver whole = new();
        whole.Modifiers.Add(type =>
        {
            // An empty slot of a pack or a chest is the one thing a collection holds nothing for.
            if (type.Kind is System.Text.Json.Serialization.Metadata.JsonTypeInfoKind.Enumerable or System.Text.Json.Serialization.Metadata.JsonTypeInfoKind.Dictionary && type.ElementType != typeof(ItemStack))
            {
                type.OnDeserialized = Fill;
            }
        });
        reading = new JsonSerializerOptions(options) { TypeInfoResolver = whole, RespectNullableAnnotations = true };
    }

    /// <inheritdoc />
    public string Write<T>(T value)
        => JsonSerializer.Serialize(value, options);

    /// <inheritdoc />
    public byte[] Bytes<T>(T value)
        => JsonSerializer.SerializeToUtf8Bytes(value, options);

    /// <inheritdoc />
    public T Read<T>(string text)
        => JsonSerializer.Deserialize<T>(text, typeof(T) == typeof(GameState) || typeof(T) == typeof(NetMessage) ? reading : options) ?? throw new JsonException("Nothing was there to read.");

    /// <inheritdoc />
    public string Fingerprint<T>(T value)
        => JsonSerializer.Serialize(value, still);

    /// <inheritdoc />
    public bool Changed<T>(T value, ref byte[]? kept)
    {
        lock (scratch)
        {
            scratch.ResetWrittenCount();
            printer.Reset();
            JsonSerializer.Serialize(printer, value, still);

            if (kept is not null && scratch.WrittenSpan.SequenceEqual(kept))
            {
                return false;
            }

            kept = scratch.WrittenSpan.ToArray();
            return true;
        }
    }

    private void Fill(object collection)
    {
        System.Collections.IEnumerable entries = collection is System.Collections.IDictionary map ? map.Values : (System.Collections.IEnumerable)collection;

        foreach (object? entry in entries)
        {
            if (entry is null)
            {
                throw new JsonException("Something is missing from a list.");
            }
        }
    }
}
