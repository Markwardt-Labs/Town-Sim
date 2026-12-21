namespace Markwardt.TownSim;

/// <summary>Writes attires as their short code, so a save and every message carry them in one small string.</summary>
internal sealed class AttiresConverter : JsonConverter<Attires>
{
    /// <inheritdoc />
    public override Attires Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return Attires.Parse(reader.GetString()) ?? Attires.Dressed(new Appearance());
        }

        reader.Skip();
        return Attires.Dressed(new Appearance());
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Attires value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.Code);
}
