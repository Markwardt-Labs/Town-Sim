namespace Markwardt.TownSim;

/// <summary>An opaque or clear 8 bit colour, the unit the painter works in.</summary>
/// <param name="R">The red channel.</param>
/// <param name="G">The green channel.</param>
/// <param name="B">The blue channel.</param>
/// <param name="A">The alpha channel, 0 for clear and 255 for solid.</param>
internal readonly record struct Rgba(byte R, byte G, byte B, byte A = 255)
{
    /// <summary>Gets the clear colour.</summary>
    public static Rgba Clear => default;

    /// <summary>Gets a value indicating whether nothing is drawn.</summary>
    public bool IsClear => A == 0;

    /// <summary>Gets how bright the colour looks, from 0 to 255.</summary>
    public float Luma => (0.299f * R) + (0.587f * G) + (0.114f * B);

    /// <summary>Reads a colour from six hex digits.</summary>
    /// <param name="hex">The digits, without a hash.</param>
    /// <returns>The colour.</returns>
    public static Rgba Parse(string hex)
        => new(Convert.ToByte(hex[0..2], 16), Convert.ToByte(hex[2..4], 16), Convert.ToByte(hex[4..6], 16));

    /// <summary>Blends two colours.</summary>
    /// <param name="a">The colour at 0.</param>
    /// <param name="b">The colour at 1.</param>
    /// <param name="t">How far toward <paramref name="b" />.</param>
    /// <returns>The blend, solid.</returns>
    public static Rgba Mix(Rgba a, Rgba b, float t)
        => new(Lerp(a.R, b.R, t), Lerp(a.G, b.G, t), Lerp(a.B, b.B, t));

    /// <summary>Builds a colour from hue, saturation and value.</summary>
    /// <param name="h">The hue in degrees.</param>
    /// <param name="s">The saturation from 0 to 1.</param>
    /// <param name="v">The value from 0 to 1.</param>
    /// <returns>The colour.</returns>
    public static Rgba FromHsv(float h, float s, float v)
    {
        h = ((h % 360f) + 360f) % 360f;
        s = Math.Clamp(s, 0f, 1f);
        v = Math.Clamp(v, 0f, 1f);
        float c = v * s;
        float x = c * (1f - MathF.Abs((h / 60f % 2f) - 1f));
        float m = v - c;
        (float r, float g, float b) = (int)(h / 60f) switch
        {
            0 => (c, x, 0f),
            1 => (x, c, 0f),
            2 => (0f, c, x),
            3 => (0f, x, c),
            4 => (x, 0f, c),
            _ => (c, 0f, x),
        };

        return new Rgba(ToByte(r + m), ToByte(g + m), ToByte(b + m));
    }

    /// <summary>Splits the colour into hue, saturation and value.</summary>
    /// <returns>The hue in degrees, then saturation and value from 0 to 1.</returns>
    public (float H, float S, float V) ToHsv()
    {
        float r = R / 255f;
        float g = G / 255f;
        float b = B / 255f;
        float max = Math.Max(r, Math.Max(g, b));
        float min = Math.Min(r, Math.Min(g, b));
        float d = max - min;
        float h = d < 0.0001f ? 0f : max == r ? 60f * (((g - b) / d % 6f + 6f) % 6f) : max == g ? 60f * (((b - r) / d) + 2f) : 60f * (((r - g) / d) + 4f);

        return (h, max < 0.0001f ? 0f : d / max, max);
    }

    private static byte Lerp(byte a, byte b, float t)
        => ToByte(((a * (1f - t)) + (b * t)) / 255f);

    private static byte ToByte(float v)
        => (byte)Math.Clamp((int)MathF.Round(v * 255f), 0, 255);
}
