namespace Markwardt.TownSim;

/// <summary>Something anyone might say to a farmer who has a certain sort of thing with them.</summary>
/// <param name="Sort">What calls for it: <c>bloom</c>, <c>fish</c>, <c>bug</c>, <c>gem</c>, <c>food</c>, <c>rod</c> or <c>hat</c>.</param>
/// <param name="Text">The words.</param>
internal sealed record HeldLine(string Sort, string Text);
