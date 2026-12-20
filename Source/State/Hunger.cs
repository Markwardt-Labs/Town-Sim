namespace Markwardt.TownSim;

/// <summary>How empty a farmer's stomach is, which weighs on what they can do.</summary>
internal enum Hunger
{
    /// <summary>Well enough fed to carry on as usual.</summary>
    Fed,

    /// <summary>Below a quarter full, which slows the walk.</summary>
    Hungry,

    /// <summary>Nothing left in the stomach, which slows the walk, the swing and the blow and spoils fishing and mining.</summary>
    Starving,
}

/// <summary>Words and numbers for hunger.</summary>
internal static class HungerExtensions
{
    extension(Hunger hunger)
    {
        /// <summary>Gets the word the screen uses, empty when fed.</summary>
        public string Word => hunger switch { Hunger.Hungry => "Hungry", Hunger.Starving => "Starving", _ => "" };

        /// <summary>Gets how much slower the walk is, in tiles a second.</summary>
        public float Drag => hunger switch { Hunger.Hungry => 0.4f, Hunger.Starving => 1.2f, _ => 0f };
    }
}
