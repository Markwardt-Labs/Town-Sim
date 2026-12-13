namespace Markwardt.TownSim;

/// <summary>How one named character animation plays.</summary>
internal sealed record AnimationInfo
{
    /// <summary>Gets the name, such as "walk" or "axe".</summary>
    public required string Name { get; init; }

    /// <summary>Gets the number of frames.</summary>
    public required int Frames { get; init; }

    /// <summary>Gets the frames per second; a one-shot animation is stretched to the time it is given.</summary>
    public required float Fps { get; init; }

    /// <summary>Gets a value indicating whether it repeats; otherwise it plays once.</summary>
    public required bool Loops { get; init; }

    /// <summary>Gets how long each frame lasts relative to the others, or null for equal frames; a stroke winds up slowly, strikes fast and holds its last frame, and a run lingers in its spring, as in Stardew Valley.</summary>
    public IReadOnlyList<float>? Beats { get; init; }

    /// <summary>Gets which frame a one-shot animation is on, with its fraction, once part of it has played.</summary>
    /// <param name="progress">How much of the animation's time has passed, 0 to 1.</param>
    /// <returns>The frame number plus how far through that frame it is, always below <see cref="Frames" />.</returns>
    public float FrameAt(float progress)
    {
        float played = Math.Clamp(progress, 0f, 1f);

        if (Beats is null || Beats.Count != Frames)
        {
            return MathF.Min(Frames - 0.001f, played * Frames);
        }

        float time = played * Beats.Sum();
        float start = 0f;

        for (int frame = 0; frame < Frames; frame++)
        {
            if (time <= start + Beats[frame] || frame == Frames - 1)
            {
                return frame + Math.Clamp((time - start) / Beats[frame], 0f, 0.999f);
            }

            start += Beats[frame];
        }

        return Frames - 0.001f;
    }
}
