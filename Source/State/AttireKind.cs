namespace Markwardt.TownSim;

/// <summary>The three attires every character has, each worn in its own situation.</summary>
internal enum AttireKind
{
    /// <summary>Worn where it is warm: in the summer half of the year and in the warm south.</summary>
    Warm,

    /// <summary>Worn where it is cold: in winter, on the peak and wherever snow falls.</summary>
    Cold,

    /// <summary>Worn to fight in, by choice out of combat and always in it.</summary>
    Combat,
}

/// <summary>What an attire kind stands for.</summary>
internal static class AttireKindExtensions
{
    extension(AttireKind kind)
    {
        /// <summary>Gets the concept an attire of this kind offers options for.</summary>
        public AttireConcepts Concept
            => kind switch { AttireKind.Warm => AttireConcepts.Warm, AttireKind.Cold => AttireConcepts.Cold, _ => AttireConcepts.Combat };

        /// <summary>Gets the name shown on its tab.</summary>
        public string Title
            => kind.ToString();
    }
}
