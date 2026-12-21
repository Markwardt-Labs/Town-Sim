namespace Markwardt.TownSim;

/// <summary>The drawings that change a hairstyle, by name: fringes, lengths, tails, braids and streaks, each of which an option of the hairstyle's axes puts over the hairstyle's own drawing.</summary>
internal sealed class HairPieces
{
    private readonly Dictionary<string, HairPatch> all;

    /// <summary>Gathers every family of drawings.</summary>
    public HairPieces()
    {
        all = [];

        foreach (IReadOnlyDictionary<string, HairPatch> family in (IReadOnlyDictionary<string, HairPatch>[])[new FringePieces().All, new LengthPieces().All, new TiePieces().All, new BraidPieces().All, new SidePieces().All, new StreakPieces().All, new VolumePieces().All, new CutPieces().All])
        {
            foreach ((string name, HairPatch patch) in family)
            {
                all[name] = patch;

                if (name.EndsWith(" left", StringComparison.Ordinal))
                {
                    all[name[..^5] + " right"] = patch.Flipped();
                }
                else if (name.EndsWith(" right", StringComparison.Ordinal))
                {
                    all[name[..^6] + " left"] = patch.Flipped();
                }
            }
        }
    }

    /// <summary>Gets the names of every drawing.</summary>
    public IEnumerable<string> Names => all.Keys;

    /// <summary>Finds a drawing, preferring the one made for a hairstyle of its own to the one every hairstyle shares.</summary>
    /// <param name="name">The drawing's name.</param>
    /// <param name="style">The hairstyle's name.</param>
    /// <returns>The drawing.</returns>
    /// <exception cref="KeyNotFoundException">There is no drawing of that name.</exception>
    public HairPatch Find(string name, string style)
        => all.TryGetValue($"{name}@{style}", out HairPatch? own) ? own : all[name];
}
