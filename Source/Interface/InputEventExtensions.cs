namespace Markwardt.TownSim;

/// <summary>What screens ask of an input event.</summary>
internal static class InputEventExtensions
{
    extension(InputEvent input)
    {
        /// <summary>Gets a value indicating whether an arrow key was pressed, or is being held, to walk a screen's buttons.</summary>
        public bool IsArrow
            => input is InputEventKey && (input.IsActionPressed("ui_up", true) || input.IsActionPressed("ui_down", true) || input.IsActionPressed("ui_left", true) || input.IsActionPressed("ui_right", true));
    }
}
