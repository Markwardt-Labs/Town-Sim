namespace Markwardt.TownSim;

/// <summary>The option picked on each axis of an outfit or hairstyle, written as one base 36 character per axis, in the order of the axes. An axis past the end of the text has its first option, so the usual way of wearing something is the empty text.</summary>
internal readonly struct Choices : IEquatable<Choices>
{
    private readonly string? digits;

    /// <summary>Makes choices from their text, which is cut of trailing first options so that equal choices are equal.</summary>
    /// <param name="text">The characters, 0 to 9 then a to z, one for each axis.</param>
    public Choices(string text)
        => digits = text.TrimEnd('0');

    /// <summary>Gets the most axes an outfit or hairstyle may have.</summary>
    public static int MaxAxes { get; } = 8;

    /// <summary>Gets the most options an axis may have.</summary>
    public static int MaxOptions { get; } = 36;

    /// <summary>Gets the choices that pick the first option everywhere.</summary>
    public static Choices Usual => default;

    /// <summary>Gets the text that stands for the choices in an appearance's code, which is never empty.</summary>
    public string Code => Text.Length == 0 ? "0" : Text;

    /// <summary>Gets the characters of the choices, with the trailing first options left out.</summary>
    public string Text => digits ?? "";

    /// <summary>Gets the option picked on an axis.</summary>
    /// <param name="axis">The axis, from 0.</param>
    /// <returns>The option, from 0.</returns>
    public int this[int axis] => axis >= 0 && axis < Text.Length ? Value(Text[axis]) : 0;

    /// <summary>Compares two choices.</summary>
    /// <param name="first">One.</param>
    /// <param name="second">The other.</param>
    /// <returns>True when they pick the same everywhere.</returns>
    public static bool operator ==(Choices first, Choices second)
        => first.Equals(second);

    /// <summary>Compares two choices.</summary>
    /// <param name="first">One.</param>
    /// <param name="second">The other.</param>
    /// <returns>True when they pick something different somewhere.</returns>
    public static bool operator !=(Choices first, Choices second)
        => !first.Equals(second);

    /// <summary>Reads choices from their text.</summary>
    /// <param name="text">The text, or null.</param>
    /// <param name="choices">The choices, when the text is some.</param>
    /// <returns>False when the text has anything but 0 to 9 and a to z, or has more characters than there can be axes.</returns>
    public static bool TryParse(string? text, out Choices choices)
    {
        choices = default;

        if (text is null || text.Length > MaxAxes || text.Any(letter => !char.IsAsciiDigit(letter) && !char.IsAsciiLetterLower(letter)))
        {
            return false;
        }

        choices = new Choices(text);
        return true;
    }

    /// <summary>Gives the choices with one axis picked differently.</summary>
    /// <param name="axis">The axis, from 0 to <see cref="MaxAxes" />.</param>
    /// <param name="option">The option, from 0 to <see cref="MaxOptions" />.</param>
    /// <returns>The changed choices.</returns>
    public Choices With(int axis, int option)
    {
        char[] letters = [.. Text.PadRight(Math.Max(Text.Length, axis + 1), '0')];
        letters[axis] = Letter(option);
        return new Choices(new string(letters));
    }

    /// <inheritdoc />
    public bool Equals(Choices other)
        => Text == other.Text;

    /// <inheritdoc />
    public override bool Equals(object? obj)
        => obj is Choices other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
        => Text.GetHashCode();

    /// <inheritdoc />
    public override string ToString()
        => Code;

    private int Value(char letter)
        => char.IsAsciiDigit(letter) ? letter - '0' : letter - 'a' + 10;

    private char Letter(int option)
        => option < 10 ? (char)('0' + option) : (char)('a' + option - 10);
}
