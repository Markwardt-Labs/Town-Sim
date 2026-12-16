namespace Markwardt.TownSim;

/// <summary>The way a character faces, in the order of the rows of a walk sheet.</summary>
internal enum Direction
{
    /// <summary>Toward the camera.</summary>
    Down,

    /// <summary>To the left.</summary>
    Left,

    /// <summary>To the right.</summary>
    Right,

    /// <summary>Away from the camera.</summary>
    Up,
}

/// <summary>The way a heading is faced.</summary>
internal static class DirectionExtensions
{
    extension(Direction)
    {
        /// <summary>Gets the way a character moving along a heading faces: to the side whenever it goes sideways at all, even on a diagonal, and toward or away from the camera only when it goes mostly straight up or down.</summary>
        /// <param name="x">The horizontal part of the heading.</param>
        /// <param name="y">The vertical part of the heading.</param>
        /// <returns>The direction faced.</returns>
        public static Direction Heading(float x, float y)
            => x != 0 && MathF.Abs(x) * 2.5f >= MathF.Abs(y) ? x < 0 ? Direction.Left : Direction.Right : y < 0 ? Direction.Up : Direction.Down;
    }
}
