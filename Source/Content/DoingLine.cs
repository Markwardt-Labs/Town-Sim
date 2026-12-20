namespace Markwardt.TownSim;

/// <summary>Something a villager says about what they are doing right now, with "{doing}" for their own words for it, "{place}" for where, and "{companion}" for those with them.</summary>
/// <param name="Match">What it suits: "*" for anything, an activity identifier, an identifier ending in "*" for every activity that begins so, or "tag:" and an interest.</param>
/// <param name="Text">The words.</param>
internal sealed record DoingLine(string Match, string Text)
{
    /// <summary>Tells whether the line suits an activity.</summary>
    /// <param name="activity">The activity's identifier.</param>
    /// <param name="tags">The interests of the activity, or none when it is not one of the catalog's.</param>
    /// <returns>True when it does.</returns>
    public bool Suits(string activity, IReadOnlyList<string> tags)
        => Match == "*"
            || (Match.StartsWith("tag:", StringComparison.Ordinal) ? tags.Contains(Match[4..])
            : Match.EndsWith('*') ? activity.StartsWith(Match[..^1], StringComparison.Ordinal)
            : Match == activity);
}
