namespace Markwardt.TownSim;

/// <summary>One player's character, which is kept with the save also while they are away.</summary>
internal sealed class PlayerState
{
    /// <summary>Gets or sets the identifier, which is the lower-case name.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the display name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Gets or sets which of the player looks is worn.</summary>
    public int Look { get; set; }

    /// <summary>Gets or sets a value indicating whether someone is playing the character now.</summary>
    public bool Connected { get; set; }

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the way they face.</summary>
    public Direction Facing { get; set; }

    /// <summary>Gets or sets a value indicating whether they walked in the last step.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets what they are doing.</summary>
    public PlayerActivity Activity { get; set; }

    /// <summary>Gets or sets the seconds left of the activity.</summary>
    public float ActivitySeconds { get; set; }

    /// <summary>Gets or sets the health.</summary>
    public int Health { get; set; } = 100;

    /// <summary>Gets or sets the most health.</summary>
    public int MaxHealth { get; set; } = 100;

    /// <summary>Gets or sets the energy.</summary>
    public int Energy { get; set; } = 220;

    /// <summary>Gets or sets the most energy.</summary>
    public int MaxEnergy { get; set; } = 220;

    /// <summary>Gets or sets the inventory; the first twelve slots are the hotbar.</summary>
    public List<ItemStack?> Inventory { get; set; } = [.. Enumerable.Repeat<ItemStack?>(null, 36)];

    /// <summary>Gets or sets the held slot.</summary>
    public int Selected { get; set; }

    /// <summary>Gets or sets what each villager thinks of them.</summary>
    public Dictionary<string, Relationship> Relationships { get; set; } = [];

    /// <summary>Gets or sets the talk in progress, or null.</summary>
    public Conversation? Conversation { get; set; }

    /// <summary>Gets or sets the water tile the line is in.</summary>
    public Cell Bobber { get; set; }

    /// <summary>Gets or sets the fish on the line.</summary>
    public string? Hooked { get; set; }

    /// <summary>Gets or sets the seconds they cannot be hurt again.</summary>
    public float Invulnerable { get; set; }

    /// <summary>Gets or sets a value indicating whether a menu is open, which stops the clock when everyone has one.</summary>
    public bool InMenu { get; set; }

    /// <summary>Gets the item held, or null.</summary>
    [JsonIgnore]
    public string? Held => Inventory[Selected]?.Item;

    /// <summary>Gets what a villager thinks of them, starting a new relationship at first sight.</summary>
    /// <param name="villager">The villager.</param>
    /// <returns>The relationship.</returns>
    public Relationship Relationship(string villager)
    {
        if (!Relationships.TryGetValue(villager, out Relationship? found))
        {
            Relationships[villager] = found = new Relationship();
        }

        return found;
    }
}
