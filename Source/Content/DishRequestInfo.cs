namespace Markwardt.TownSim;

/// <summary>A dish a villager asks a friend for once, by the effect it gives: whoever hands over a dish with that effect at that strength or better is paid for it.</summary>
internal sealed record DishRequestInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the villager who asks.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what they say in asking.</summary>
    public required string Ask { get; init; }

    /// <summary>Gets what they say once it is handed over.</summary>
    public required string Thanks { get; init; }

    /// <summary>Gets the effect the dish has to give.</summary>
    public required BuffKind Buff { get; init; }

    /// <summary>Gets the strength of that effect it has to reach, from 1 to 3.</summary>
    public int Potency { get; init; } = 1;

    /// <summary>Gets the hearts the player needs with them before they ask.</summary>
    public int Hearts { get; init; } = 1;

    /// <summary>Gets the money added to the shared purse.</summary>
    public required int Reward { get; init; }

    /// <summary>Tells whether a dish answers the request.</summary>
    /// <param name="food">The dish.</param>
    /// <returns>True when it has the effect at the strength asked, or better.</returns>
    public bool Answers(ItemInfo food)
        => food.Kind == ItemKind.Food && food.Buffs.Any(buff => buff.Kind == Buff && buff.Potency >= Potency);
}
