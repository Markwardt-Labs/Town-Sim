namespace Markwardt.TownSim;

/// <summary>How the wild country grown round a place is made: what its open ground is, what rises or sinks in it and what grows or lies about.</summary>
internal sealed record GrowthInfo
{
    /// <summary>Gets the ground the open country is.</summary>
    public required Ground Land { get; init; }

    /// <summary>Gets the ground of the knolls and ridges that stand in the open country, or null where the land is flat.</summary>
    public Ground? Hills { get; init; }

    /// <summary>Gets the ground of the pools that lie in it, or null where there are none.</summary>
    public Ground? Pond { get; init; }

    /// <summary>Gets the ground of the patches that lie among the rest, or null where it is all one.</summary>
    public Ground? Patch { get; init; }

    /// <summary>Gets a value indicating whether the rock along the edge of the place as authored is the face of a mountain, which rises behind it into the country round.</summary>
    public bool Massif { get; init; }

    /// <summary>Gets a value indicating whether the country round is open sea with islets in it, which is crossed by bridges.</summary>
    public bool Sea { get; init; }

    /// <summary>Gets what grows or lies about, as so many to every thousand tiles of country.</summary>
    public IReadOnlyList<GrowthScatter> Scatter { get; init; } = [];
}
