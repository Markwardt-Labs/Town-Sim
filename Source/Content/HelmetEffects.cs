namespace Markwardt.TownSim;

/// <summary>What choosing an option of a helmet changes about how it is worn.</summary>
internal sealed record HelmetEffects : VariantEffects
{
    /// <summary>Gets the metal, or null to leave it.</summary>
    public int? Metal { get; init; }

    /// <summary>Gets the plume, or null to leave it.</summary>
    public HelmetPlume? Plume { get; init; }

    /// <summary>Gets the crest, or null to leave it.</summary>
    public HelmetCrest? Crest { get; init; }

    /// <summary>Gets the front, or null to leave it.</summary>
    public HelmetFace? Face { get; init; }

    /// <summary>Gets whether a band runs round the rim, or null to leave it.</summary>
    public bool? Banded { get; init; }

    /// <summary>Gets whether guards hang over the cheeks, or null to leave it.</summary>
    public bool? Cheeks { get; init; }

    /// <summary>Gets whether the brim is wide, or null to leave it.</summary>
    public bool? Wide { get; init; }

    /// <summary>Gets whether a cap of iron is worn over the mail, or null to leave it.</summary>
    public bool? Capped { get; init; }

    /// <summary>Puts what it changes onto a way of wearing.</summary>
    /// <param name="worn">The way of wearing before.</param>
    /// <returns>The way of wearing after.</returns>
    public HelmetVariant Apply(HelmetVariant worn)
        => worn with
        {
            Metal = Metal ?? worn.Metal,
            Plume = Plume ?? worn.Plume,
            Crest = Crest ?? worn.Crest,
            Face = Face ?? worn.Face,
            Banded = Banded ?? worn.Banded,
            Cheeks = Cheeks ?? worn.Cheeks,
            Wide = Wide ?? worn.Wide,
            Capped = Capped ?? worn.Capped,
        };
}
