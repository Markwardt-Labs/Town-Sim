namespace Markwardt.TownSim;

/// <summary>What one attire changes about a look: the outfit with its options and colours, the hairstyle with its options and what is worn in it, and for the combat attire a helmet. Everything else about a character is shared by all three attires.</summary>
internal sealed record Attire
{
    /// <summary>Gets the outfit, an index into <see cref="Wardrobe.Outfits" />.</summary>
    public int Outfit { get; init; }

    /// <summary>Gets the option picked on each axis of the outfit.</summary>
    public Choices OutfitChoices { get; init; }

    /// <summary>Gets the outfit's first colour.</summary>
    public int OutfitColor { get; init; } = 5;

    /// <summary>Gets the outfit's second colour.</summary>
    public int OutfitColor2 { get; init; } = 13;

    /// <summary>Gets the outfit's third colour.</summary>
    public int OutfitColor3 { get; init; } = 20;

    /// <summary>Gets the hairstyle, an index into <see cref="Wardrobe.Hairs" />.</summary>
    public int Hair { get; init; } = 2;

    /// <summary>Gets the option picked on each axis of the hairstyle.</summary>
    public Choices HairChoices { get; init; }

    /// <summary>Gets the colour of what is worn in the hair, and of a helmet's plume.</summary>
    public int HairAccent { get; init; } = 5;

    /// <summary>Gets the helmet, an index into <see cref="Wardrobe.Helmets" />; 0 is none. Only the combat attire has one.</summary>
    public int Helmet { get; init; }

    /// <summary>Gets the option picked on each axis of the helmet.</summary>
    public Choices HelmetChoices { get; init; }
}
