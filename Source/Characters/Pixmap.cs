namespace Markwardt.TownSim;

/// <summary>A small RGBA canvas the painter draws onto.</summary>
/// <param name="width">The width in pixels.</param>
/// <param name="height">The height in pixels.</param>
internal sealed class Pixmap(int width, int height)
{
    /// <summary>Gets the width in pixels.</summary>
    public int Width { get; } = width;

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; } = height;

    /// <summary>Gets the pixels, four bytes each (red, green, blue, alpha), row by row.</summary>
    public byte[] Pixels { get; } = new byte[width * height * 4];

    /// <summary>Reads a pixel; anything outside is clear.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The colour.</returns>
    public Rgba Get(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return Rgba.Clear;
        }

        int i = ((y * Width) + x) * 4;

        return new Rgba(Pixels[i], Pixels[i + 1], Pixels[i + 2], Pixels[i + 3]);
    }

    /// <summary>Writes a pixel; anything outside is ignored.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <param name="color">The colour.</param>
    public void Set(int x, int y, Rgba color)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return;
        }

        int i = ((y * Width) + x) * 4;
        Pixels[i] = color.R;
        Pixels[i + 1] = color.G;
        Pixels[i + 2] = color.B;
        Pixels[i + 3] = color.A;
    }

    /// <summary>Makes a copy turned around its vertical axis.</summary>
    /// <returns>The mirrored copy.</returns>
    public Pixmap Mirrored()
    {
        Pixmap result = new(Width, Height);

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                result.Set(Width - 1 - x, y, Get(x, y));
            }
        }

        return result;
    }

    /// <summary>Makes a copy of some columns of the canvas.</summary>
    /// <param name="left">The first column.</param>
    /// <param name="columns">How many columns.</param>
    /// <returns>The copy, as high as this canvas.</returns>
    public Pixmap Cropped(int left, int columns)
    {
        Pixmap result = new(columns, Height);

        for (int y = 0; y < Height; y++)
        {
            Buffer.BlockCopy(Pixels, ((y * Width) + left) * 4, result.Pixels, y * columns * 4, columns * 4);
        }

        return result;
    }

    /// <summary>Copies the whole canvas into a larger one.</summary>
    /// <param name="target">The canvas to copy into.</param>
    /// <param name="left">The column in the target of this canvas's left edge.</param>
    /// <param name="top">The row in the target of this canvas's top edge.</param>
    public void CopyTo(Pixmap target, int left, int top)
    {
        for (int y = 0; y < Height; y++)
        {
            Buffer.BlockCopy(Pixels, y * Width * 4, target.Pixels, (((top + y) * target.Width) + left) * 4, Width * 4);
        }
    }
}
