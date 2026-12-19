namespace Markwardt.TownSim;

/// <summary>A child of a farmer and the villager they married, who lives in the players' home.</summary>
internal sealed class ChildState
{
    private Appearance? appearance;

    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the given name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Gets or sets the farmer who is their parent.</summary>
    public string Player { get; set; } = "";

    /// <summary>Gets or sets the villager who is their other parent.</summary>
    public string Villager { get; set; } = "";

    /// <summary>Gets or sets the day they joined the family.</summary>
    public int Born { get; set; }

    /// <summary>Gets or sets which of the two looks of earlier versions they had; only read to dress a child from an old save.</summary>
    public int Look { get; set; }

    /// <summary>Gets or sets how they look, which is drawn as a child.</summary>
    public Appearance Appearance
    {
        get => appearance ?? Appearances.Plain with { Child = true };
        set => appearance = value;
    }

    /// <summary>Gets a value indicating whether they have an appearance of their own, which a save from before them lacks.</summary>
    [JsonIgnore]
    public bool Dressed => appearance is not null;

    /// <summary>Gets or sets the column in the home, at the feet.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the row in the home, at the feet.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets how many mornings they have helped, which picks which of their villager parent's chores comes next.</summary>
    public int Helped { get; set; }

    /// <summary>Gets or sets who has played with them today.</summary>
    public HashSet<string> Played { get; set; } = [];

    /// <summary>Tells whether they are still in the cradle.</summary>
    /// <param name="day">Today.</param>
    /// <returns>True for the first two weeks.</returns>
    public bool IsBaby(int day)
        => day - Born < 14;

    /// <summary>Gets the age in days from which a child helps with chores.</summary>
    [JsonIgnore]
    public int HelpingAge => 28;

    /// <summary>Gets whether they are old enough to help with chores.</summary>
    /// <param name="day">The day today.</param>
    /// <returns>True from <see cref="HelpingAge"/> days on.</returns>
    public bool IsHelper(int day)
        => day - Born >= HelpingAge;
}
