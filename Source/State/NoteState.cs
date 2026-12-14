namespace Markwardt.TownSim;

/// <summary>An instrument that is sounding.</summary>
internal sealed record NoteState
{
    /// <summary>Gets the map the instrument stands on.</summary>
    public required string Map { get; init; }

    /// <summary>Gets its tile.</summary>
    public required Cell Cell { get; init; }

    /// <summary>Gets the instrument.</summary>
    public required string Instrument { get; init; }

    /// <summary>Gets who set it sounding.</summary>
    public required string Player { get; init; }

    /// <summary>Gets the seconds it has left to sound.</summary>
    public required float Left { get; init; }
}
