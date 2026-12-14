namespace Markwardt.TownSim;

/// <summary>What screens ask of a text box.</summary>
internal static class LineEditExtensions
{
    extension(LineEdit box)
    {
        /// <summary>
        /// Lets gamepad B shut the box's right-click menu, a window of its own that takes every press while it is up and
        /// otherwise answers only the mouse and the keyboard.
        /// </summary>
        /// <returns>The box.</returns>
        public LineEdit ShutMenuOnBack()
        {
            bool heeded = false;

            // The menu is left to be made when first opened: it holds a text box of its own, which would otherwise sit inside every one.
            box.GuiInput += input =>
            {
                if (heeded || !(input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right } || input.IsActionPressed("ui_menu")))
                {
                    return;
                }

                heeded = true;
                PopupMenu menu = box.GetMenu();
                menu.WindowInput += press =>
                {
                    if (press is InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.B })
                    {
                        menu.Hide();
                    }
                };
            };

            return box;
        }
    }
}
