namespace Markwardt.TownSim;

/// <summary>The three attires of one character, sharing every trait that is not an outfit, a hairstyle or a helmet. Each is held as a whole look, kept so that body, skin, hair colour, eyes and facial hair never differ between them.</summary>
[JsonConverter(typeof(AttiresConverter))]
internal sealed record Attires
{
    /// <summary>Gets the look in the warm attire.</summary>
    public Appearance Warm { get; init; } = new();

    /// <summary>Gets the look in the cold attire.</summary>
    public Appearance Cold { get; init; } = new();

    /// <summary>Gets the look in the combat attire, with the helmet chosen for it.</summary>
    public Appearance Combat { get; init; } = new();

    /// <summary>Gets when the helmet of the combat attire is worn.</summary>
    public HelmetMode Mode { get; init; }

    /// <summary>Gets a short text that stands for all three attires, which is how they are sent and kept.</summary>
    [JsonIgnore]
    public string Code
        => $"{Warm.Code}|{Cold.Code}|{Combat.Code}|{(int)Mode}";

    /// <summary>Dresses a look in the defaults for all three attires.</summary>
    /// <param name="look">The look.</param>
    /// <returns>The attires.</returns>
    public static implicit operator Attires(Appearance look)
        => Dressed(look);

    /// <summary>Makes the three attires of a character from the look they wear in the warm one, with the cold and combat attires dressed by the defaults.</summary>
    /// <param name="look">The look, whose shared traits all three take.</param>
    /// <returns>The attires.</returns>
    public static Attires Dressed(Appearance look)
        => new Attires { Warm = look }.Refit(AttireKind.Warm).WithDefaults(AttireKind.Cold).WithDefaults(AttireKind.Combat);

    /// <summary>Makes attires in which every attire is the same look, for what has no use for three.</summary>
    /// <param name="look">The look.</param>
    /// <returns>The attires.</returns>
    public static Attires Uniform(Appearance look)
        => new() { Warm = look, Cold = look, Combat = look };

    /// <summary>Reads attires from their code, keeping every part inside what the wardrobe has and every attire to its own concept.</summary>
    /// <param name="code">The text, from <see cref="Code" />.</param>
    /// <returns>The attires, or null when the text is not some.</returns>
    public static Attires? Parse(string? code)
    {
        string[] parts = (code ?? "").Split('|');

        if (parts.Length != 4 || !int.TryParse(parts[3], out int mode) || Appearance.Parse(parts[0]) is not { } warm || Appearance.Parse(parts[1]) is not { } cold || Appearance.Parse(parts[2]) is not { } combat)
        {
            return null;
        }

        return new Attires { Warm = warm, Cold = cold, Combat = combat, Mode = (HelmetMode)Math.Clamp(mode, 0, 1) }.Refit(AttireKind.Warm);
    }

    /// <summary>Gets the look in one attire.</summary>
    /// <param name="kind">The attire.</param>
    /// <returns>The look, as stored: the combat one with its helmet.</returns>
    public Appearance Of(AttireKind kind)
        => kind switch { AttireKind.Warm => Warm, AttireKind.Cold => Cold, _ => Combat };

    /// <summary>Gets what is shown of someone: the look in an attire, with the helmet of the combat attire only when it is on.</summary>
    /// <param name="kind">The attire worn.</param>
    /// <param name="helmetOn">Whether the helmet is on.</param>
    /// <returns>The look the painters draw.</returns>
    public Appearance Worn(AttireKind kind, bool helmetOn = false)
        => kind == AttireKind.Combat && helmetOn ? Combat : Of(kind) with { Helmet = 0, HelmetChoices = default };

    /// <summary>Puts a look that was edited in one attire in its place: its outfit, hairstyle and helmet go to that attire alone, and everything else goes to all three.</summary>
    /// <param name="kind">The attire edited.</param>
    /// <param name="look">The look as edited.</param>
    /// <returns>The attires.</returns>
    public Attires With(AttireKind kind, Appearance look)
    {
        Attires put = kind switch
        {
            AttireKind.Warm => this with { Warm = look },
            AttireKind.Cold => this with { Cold = look },
            _ => this with { Combat = look },
        };

        return put.Refit(kind);
    }

    /// <summary>Puts the hairstyle of the warm attire, with its options and the colour of what is worn in it, on another attire.</summary>
    /// <param name="kind">The attire.</param>
    /// <returns>The attires.</returns>
    public Attires Coiffed(AttireKind kind)
        => With(kind, Of(kind) with { Hair = Warm.Hair, HairChoices = Warm.HairChoices, HairAccent = Warm.HairAccent });

    /// <summary>Gives every attire the shared traits of one of them, and every attire only what its concept offers.</summary>
    /// <param name="source">The attire whose shared traits are kept.</param>
    /// <returns>The attires.</returns>
    public Attires Refit(AttireKind source)
    {
        Appearance from = Of(source);

        Appearance Shared(Appearance look, AttireKind kind)
        {
            Appearance made = from.Wearing(look.Attire) with { Child = from.Child };
            return AttireDefaults.Concept(made, kind);
        }

        return this with { Warm = Shared(Warm, AttireKind.Warm), Cold = Shared(Cold, AttireKind.Cold), Combat = Shared(Combat, AttireKind.Combat) };
    }

    /// <summary>Makes every attire keep to what suits the body.</summary>
    /// <returns>The attires.</returns>
    public Attires Matched()
        => this with { Warm = AttireDefaults.Matched(Warm, AttireKind.Warm), Cold = AttireDefaults.Matched(Cold, AttireKind.Cold), Combat = AttireDefaults.Matched(Combat, AttireKind.Combat) };

    /// <summary>Dresses one attire by the defaults for its concept, keeping the shared traits.</summary>
    /// <param name="kind">The attire.</param>
    /// <returns>The attires.</returns>
    public Attires WithDefaults(AttireKind kind)
        => With(kind, AttireDefaults.Default(Warm, kind));
}
