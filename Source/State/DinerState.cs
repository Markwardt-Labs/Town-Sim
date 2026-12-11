namespace Markwardt.TownSim;

/// <summary>Someone at a table of the supper service.</summary>
internal sealed class DinerState
{
    private Appearance? appearance;

    /// <summary>Gets or sets the identifier, which tells one diner from another through the night.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the villager sitting there, or null for a traveller.</summary>
    public string? Villager { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Gets or sets what kind of traveller they are, which names the guest of the catalog; empty for a villager.</summary>
    public string Sprite { get; set; } = "";

    /// <summary>Gets or sets how a traveller looks; a villager is drawn from the catalog.</summary>
    public Appearance Appearance
    {
        get => appearance ?? Appearances.Plain;
        set => appearance = value;
    }

    /// <summary>Gets a value indicating whether a traveller has an appearance, which one sitting down in an older save lacks.</summary>
    [JsonIgnore]
    public bool Dressed => appearance is not null;

    /// <summary>Gets or sets which of the room's seats is taken, from 0.</summary>
    public int Seat { get; set; }

    /// <summary>Gets or sets the dish wanted.</summary>
    public string Dish { get; set; } = "";

    /// <summary>Gets or sets the seconds left of the meal once served; none while still waiting.</summary>
    public float Eating { get; set; }

    /// <summary>Gets a value indicating whether they still want their dish.</summary>
    [JsonIgnore]
    public bool Waiting => Eating <= 0;
}
