namespace Markwardt.TownSim;

/// <summary>The three tones of one material, lit from the top left, and the line drawn around it.</summary>
/// <param name="Dark">The shaded tone.</param>
/// <param name="Mid">The base tone.</param>
/// <param name="Light">The lit tone.</param>
/// <param name="Line">The outline colour used around a part made of this material.</param>
internal readonly record struct Ramp(Rgba Dark, Rgba Mid, Rgba Light, Rgba Line)
{
    /// <summary>Gets the warm dark colour the figure is outlined in.</summary>
    public static Rgba Outline { get; } = Rgba.Parse("3a2434");

    /// <summary>Derives the three tones from a hex colour: shade moves toward blue and purple, light toward warm yellow, and a colour at either extreme becomes the end tone of its own ramp so all three stay apart.</summary>
    /// <param name="hex">The base colour as six hex digits.</param>
    /// <returns>The ramp.</returns>
    public static Ramp From(string hex)
        => From(Rgba.Parse(hex));

    /// <summary>Derives the three tones from a colour.</summary>
    /// <param name="color">The base colour.</param>
    /// <returns>The ramp.</returns>
    public static Ramp From(Rgba color)
    {
        (_, float s, float v) = color.ToHsv();
        Rgba dark;
        Rgba mid;
        Rgba light;

        if (v > 0.88f && s < 0.5f)
        {
            light = color;
            mid = Shade(color, 0.11f, 1.45f);
            dark = Shade(color, 0.24f, 1.45f);
        }
        else if (v < 0.24f)
        {
            dark = color;
            mid = Lift(color, 0.09f);
            light = Lift(color, 0.2f);
        }
        else
        {
            mid = color;
            dark = Shade(color, 0.22f);
            light = Lift(color, 0.17f);
        }

        return new Ramp(dark, mid, light, Edge(color, dark));
    }

    /// <summary>Makes the ramp of a skin tone: as in the reference art the shade of skin runs toward a saturated rose rather than toward grey or brown, the lit edge toward cream, and the outline is a deep reddish brown. Shade and outline are darker than the tone itself however deep it is.</summary>
    /// <param name="color">The skin tone.</param>
    /// <returns>The ramp.</returns>
    public static Ramp ForSkin(Rgba color)
    {
        (float h, float s, float v) = color.ToHsv();
        Rgba dark = Rgba.FromHsv(Toward(h, 350f, 8f), (s * 1.3f) + 0.06f, v * 0.84f);
        Rgba light = Rgba.Mix(color, Rgba.Parse("fff0dc"), 0.35f * v);
        Rgba line = Rgba.FromHsv(Toward(h, 350f, 14f), (s * 1.35f) + 0.12f, v * 0.5f);

        return new Ramp(dark, color, light, line);
    }

    /// <summary>Makes the darker ramp of a limb on the far side of the body.</summary>
    /// <returns>The ramp.</returns>
    public Ramp Dimmed()
        => new(Rgba.Mix(Dark, Line, 0.4f), Dark, Rgba.Mix(Dark, Mid, 0.5f), Line);

    /// <summary>Makes a ramp whose three tones are the same colour.</summary>
    /// <param name="color">The colour.</param>
    /// <returns>The ramp.</returns>
    public static Ramp Flat(Rgba color)
        => new(color, color, color, Outline);

    /// <summary>Gets the gentler outline of the lit side, the top and left of a part, so that the figure is not boxed in by one hard line.</summary>
    public Rgba Soft => Dark == Light ? Line : Rgba.Mix(Line, Dark, 0.5f);

    /// <summary>Gets a tone by its number.</summary>
    /// <param name="tone">The tone to get.</param>
    /// <returns>The colour.</returns>
    public Rgba Get(Tone tone)
        => tone switch
        {
            Tone.Dark => Dark,
            Tone.Light => Light,
            Tone.Line => Line,
            _ => Mid,
        };

    private static Rgba Edge(Rgba color, Rgba dark)
    {
        (float h, float s, float v) = dark.ToHsv();

        return Rgba.FromHsv(Toward(h, 330f, s < 0.08f ? 0f : 8f), s < 0.08f ? s : s + 0.1f, MathF.Min(color.ToHsv().V * 0.45f, v * 0.75f));
    }

    private static Rgba Shade(Rgba color, float amount, float drop = 1.75f)
    {
        (float h, float s, float v) = color.ToHsv();

        return Rgba.FromHsv(Toward(h, 272f, s < 0.08f ? 0f : amount * 70f), Math.Min(1f, (s * (1f + (amount * 0.95f))) + (s < 0.08f ? amount * 0.3f : 0f)), v * (1f - (amount * drop)));
    }

    private static Rgba Lift(Rgba color, float amount)
    {
        (float h, float s, float v) = color.ToHsv();

        return Rgba.FromHsv(Toward(h, 50f, s < 0.08f ? 0f : amount * 78f), s * (1f - (amount * 0.45f)), v + (amount * 0.9f));
    }

    private static float Toward(float hue, float target, float degrees)
    {
        float diff = ((target - hue + 540f) % 360f) - 180f;

        return hue + Math.Clamp(diff, -degrees, degrees);
    }
}
