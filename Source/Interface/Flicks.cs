namespace Markwardt.TownSim;

/// <summary>Reads a stick or trigger as something pressed: once each time it is pushed out, however long it stays there and however much it wavers.</summary>
internal interface IFlicks
{
    /// <summary>Takes a movement of a stick or trigger, every one of which has to be told here for the next push to be known.</summary>
    /// <param name="motion">The movement.</param>
    /// <returns>True when this movement is where a new push begins.</returns>
    bool Read(InputEventJoypadMotion motion);
}

/// <inheritdoc />
internal sealed class Flicks : IFlicks
{
    private readonly float pushed = 0.6f;
    private readonly float rested = 0.4f;
    private readonly Dictionary<(int Device, JoyAxis Axis), float> tilts = [];
    private readonly HashSet<(int Device, JoyAxis Axis, int Way)> held = [];

    /// <inheritdoc />
    public bool Read(InputEventJoypadMotion motion)
    {
        tilts[(motion.Device, motion.Axis)] = motion.AxisValue;
        float tilt = MathF.Abs(motion.AxisValue);
        int way = motion.AxisValue < 0 ? -1 : 1;

        if (tilt < rested)
        {
            held.Remove((motion.Device, motion.Axis, -1));
            held.Remove((motion.Device, motion.Axis, 1));
            return false;
        }

        held.Remove((motion.Device, motion.Axis, -way));

        // A stick pushed off the straight counts only the way it leans furthest, so that one push never does two things.
        return tilt >= pushed && tilt > Across(motion) && held.Add((motion.Device, motion.Axis, way));
    }

    private float Across(InputEventJoypadMotion motion)
    {
        JoyAxis? other = motion.Axis switch
        {
            JoyAxis.LeftX => JoyAxis.LeftY,
            JoyAxis.LeftY => JoyAxis.LeftX,
            JoyAxis.RightX => JoyAxis.RightY,
            JoyAxis.RightY => JoyAxis.RightX,
            _ => null,
        };

        return other is { } axis ? MathF.Abs(tilts.GetValueOrDefault((motion.Device, axis))) : 0;
    }
}
