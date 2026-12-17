namespace Markwardt.TownSim;

/// <summary>The kind of body a character has, which settles the outline of the head, how tall they stand and how wide each part is.</summary>
internal enum BodyType
{
    /// <summary>A round head and broad shoulders that taper to a trim waist.</summary>
    Masculine,

    /// <summary>A soft face, a bust, a narrow waist and legs a row shorter.</summary>
    Feminine,
}

/// <summary>What a body type is drawn with.</summary>
internal static class BodyTypeExtensions
{
    extension(BodyType body)
    {
        /// <summary>Gets which presentation randomizing draws for a body that is kept.</summary>
        public Presentation Shown => body == BodyType.Feminine ? Presentation.Feminine : Presentation.Masculine;
    }
}
