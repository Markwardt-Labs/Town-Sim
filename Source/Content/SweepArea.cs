namespace Markwardt.TownSim;

/// <summary>The ground one blow of a weapon covers, packed into the one number an effect carries to whoever draws it.</summary>
internal readonly record struct SweepArea(Direction Facing, float Reach, float Spread)
{
    /// <summary>Gets the area as one number: the way faced, the reach to a tenth of a tile and the narrowness to a hundredth.</summary>
    public int Packed => (int)Facing + (4 * ((int)MathF.Round(Reach * 10) + (1024 * (int)MathF.Round((Spread + 1) * 100))));

    /// <summary>Gets half the angle the blow covers, in radians: a half turn when it lands all around.</summary>
    public float HalfAngle => MathF.Acos(Math.Clamp(Spread, -1, 1));

    /// <summary>Reads an area back from its one number.</summary>
    /// <param name="packed">The number.</param>
    /// <returns>The area.</returns>
    public static SweepArea Unpack(int packed)
        => new((Direction)(packed % 4), packed / 4 % 1024 / 10f, (packed / 4 / 1024 / 100f) - 1);
}
