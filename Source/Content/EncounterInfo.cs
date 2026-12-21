namespace Markwardt.TownSim;

/// <summary>Someone or something met in the open country on a given day, with the choices it offers and what comes of each.</summary>
internal sealed record EncounterInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the area it is met in.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the kind, which gives its look.</summary>
    public required EncounterKind Kind { get; init; }

    /// <summary>Gets who or what it is, as the talk names it.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the ways it may open, one drawn each day.</summary>
    public required IReadOnlyList<string> Lines { get; init; }

    /// <summary>Gets the choices it offers.</summary>
    public required IReadOnlyList<EncounterOption> Options { get; init; }

    /// <summary>Gets the line it leaves in the journal once it has been through.</summary>
    public required string Note { get; init; }

    /// <summary>Gets the seasons it comes in, or none for any.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets the weather it comes in, or none for any.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets the stretches of the day it is there for, or none for the whole of it.</summary>
    public IReadOnlyList<HourWindow> Hours { get; init; } = [];

    /// <summary>Gets what the settlement must have done before it comes, as "cleared:obstacle", "day:n", "lore:page" or "total:name:n"; empty for nothing.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets how likely it is next to the others of its area.</summary>
    public int Weight { get; init; } = 2;

    /// <summary>Gets how many days must pass before it comes again.</summary>
    public int Rest { get; init; } = 9;
}
