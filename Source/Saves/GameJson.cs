namespace Markwardt.TownSim;

/// <summary>How the game is written as text, for saving and for sending to other players.</summary>
internal interface IGameJson
{
    /// <summary>Writes a value.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    string Write<T>(T value);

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
}

/// <inheritdoc />
internal sealed class GameJson : IGameJson
{
    private readonly JsonSerializerOptions options = new() { Converters = { new JsonStringEnumConverter() } };
    private readonly JsonSerializerOptions still;

    /// <summary>Builds the two ways of writing.</summary>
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
    }

    /// <inheritdoc />
    public string Write<T>(T value)
        => JsonSerializer.Serialize(value, options);

    /// <inheritdoc />
    public T Read<T>(string text)
        => JsonSerializer.Deserialize<T>(text, options) ?? throw new JsonException("Nothing was there to read.");

    /// <inheritdoc />
    public string Fingerprint<T>(T value)
        => JsonSerializer.Serialize(value, still);
}
