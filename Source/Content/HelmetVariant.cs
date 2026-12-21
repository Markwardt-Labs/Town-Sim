namespace Markwardt.TownSim;

/// <summary>How a helmet is worn, put together from the options chosen on its axes, as the helmet painter reads it.</summary>
internal sealed record HelmetVariant
{
    /// <summary>Gets the shape.</summary>
    public HelmetStyle Style { get; init; }

    /// <summary>Gets the metal it is made of, an index into <see cref="HelmetInfo.Metals" />.</summary>
    public int Metal { get; init; }

    /// <summary>Gets what stands up from the crown.</summary>
    public HelmetPlume Plume { get; init; }

    /// <summary>Gets what a crested helmet carries.</summary>
    public HelmetCrest Crest { get; init; }

    /// <summary>Gets how the front of a face covering helmet is made.</summary>
    public HelmetFace Face { get; init; }

    /// <summary>Gets a value indicating whether a band of gold runs round the rim.</summary>
    public bool Banded { get; init; }

    /// <summary>Gets a value indicating whether guards hang down over the cheeks.</summary>
    public bool Cheeks { get; init; }

    /// <summary>Gets a value indicating whether the brim is wide.</summary>
    public bool Wide { get; init; } = true;

    /// <summary>Gets a value indicating whether the skullcap of iron is worn over the mail.</summary>
    public bool Capped { get; init; }
}
