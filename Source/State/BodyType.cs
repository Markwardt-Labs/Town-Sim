namespace Markwardt.TownSim;

/// <summary>The kind of body a character has, which settles the outline of the head, how tall they stand and how wide each part is. The order is kept in saves, so entries are only ever added at the end.</summary>
internal enum BodyType
{
    /// <summary>A round head on an even build of middling height.</summary>
    Average,

    /// <summary>A square jaw and shoulders that taper to a trim waist.</summary>
    Athletic,

    /// <summary>A long face and long legs, so a little taller than the rest.</summary>
    Lanky,

    /// <summary>A low head and a short, slight frame.</summary>
    Petite,

    /// <summary>Full cheeks and hips wider than the shoulders.</summary>
    Curvy,

    /// <summary>A broad head on broad shoulders and thick legs, short for the width.</summary>
    Stout,

    /// <summary>A heavy jaw and a round belly.</summary>
    Portly,

    /// <summary>A small, hollow-cheeked head carried forward over a rounded back and short legs.</summary>
    Elder,
}
