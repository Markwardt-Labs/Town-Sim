namespace Markwardt.TownSim;

/// <summary>The kind of body a character has, which settles the outline of the head, how tall they stand and how wide each part is.</summary>
internal enum BodyType
{
    /// <summary>A round head and broad shoulders that taper to a trim waist.</summary>
    Masculine,

    /// <summary>A square jaw on a big, wide frame.</summary>
    Broad,

    /// <summary>A soft face, a bust and a narrow waist.</summary>
    Feminine,

    /// <summary>A soft face, a fuller bust and wide hips.</summary>
    Curvy,

    /// <summary>A lined face and a stoop, a little shorter for it.</summary>
    Elder,
}
