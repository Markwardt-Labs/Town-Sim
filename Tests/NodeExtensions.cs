namespace Markwardt.TownSim;

/// <summary>Looking through a screen as a player would.</summary>
internal static class NodeExtensions
{
    extension(Node node)
    {
        /// <summary>Gets every descendant of a type, skipping those being removed.</summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <returns>The nodes in order.</returns>
        public IEnumerable<T> All<T>()
            where T : Node
        {
            foreach (Node child in node.GetChildren(true).Where(child => !child.IsQueuedForDeletion()))
            {
                if (child is T found)
                {
                    yield return found;
                }

                foreach (T deeper in child.All<T>())
                {
                    yield return deeper;
                }
            }
        }

        /// <summary>Gets the words of every label, and of every speech balloon.</summary>
        /// <returns>The words, a line to a label or balloon.</returns>
        public string Words()
            => string.Join('\n', node.All<Label>().Select(label => label.Text).Concat(node.All<SpeechBalloon>().Select(balloon => balloon.Words)));

        /// <summary>Gets the buttons with some words.</summary>
        /// <param name="text">The words.</param>
        /// <returns>The buttons.</returns>
        public List<Button> Buttons(string text)
            => [.. node.All<Button>().Where(button => button.Text == text || (button.Text.Length == 0 && button.TooltipText == text))];

        /// <summary>Presses the first button with some words.</summary>
        /// <param name="text">The words.</param>
        public void Press(string text)
        {
            List<Button> found = node.Buttons(text);
            found.ShouldNotBeEmpty($"There is no button '{text}'.");
            found[0].EmitSignal(BaseButton.SignalName.Pressed);
        }

        /// <summary>Waits for some frames to be drawn.</summary>
        /// <param name="count">How many.</param>
        /// <returns>A task for the end of the wait.</returns>
        public async Task Frames(int count = 2)
        {
            for (int frame = 0; frame < count; frame++)
            {
                await node.ToSignal(node.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
    }
}
