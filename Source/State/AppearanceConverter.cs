namespace Markwardt.TownSim;

/// <summary>Writes an appearance as its short code, so a save and every message carry it in one small string.</summary>
internal sealed class AppearanceConverter : JsonConverter<Appearance>
{
    /// <inheritdoc />
    public override Appearance Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return Appearance.Parse(reader.GetString()) ?? new Appearance();
        }

        reader.Skip();
        return new Appearance();
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Appearance value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.Code);
}
