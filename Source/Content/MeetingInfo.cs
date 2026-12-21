namespace Markwardt.TownSim;

/// <summary>Where a pair of a kind of tie pass the time together when they are close enough to seek one another out.</summary>
/// <param name="Kind">The kind of tie.</param>
/// <param name="Phase">The part of the day.</param>
/// <param name="Min">The least warmth that brings them together.</param>
/// <param name="Place">The named place.</param>
/// <param name="Doing">What they are doing there, in a few words.</param>
internal sealed record MeetingInfo(TieKind Kind, DayPhase Phase, int Min, string Place, string Doing);
