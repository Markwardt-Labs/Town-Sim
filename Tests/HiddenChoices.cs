namespace Markwardt.TownSim;

/// <summary>Finds the choices of an outfit, helmet or hairstyle that cannot be seen: options of an axis that paint exactly alike, and pairs of options of two axes that the rules offer together although one hides what the other axis chose. It needs only the set and ways to paint its choices, from a cheap one that shows most (the front view) to one that shows everything that counts (every view, in motion): two pictures are alike when every way paints them the same, and a costlier way is only asked when the cheaper ones cannot tell them apart. Unless it is thorough, two options are painted under an option of another axis only when that option covers, in the cheapest way that tells the two apart, every pixel that does so.</summary>
/// <param name="set">The outfit, helmet or hairstyle.</param>
/// <param name="shown">The body types it is painted on, whose options alone are looked at.</param>
/// <param name="ways">The ways to paint choices, as pixels of four bytes each, from the cheapest to the one that shows everything.</param>
internal sealed class HiddenChoices(IVariantSet set, Presentation shown, params Func<Choices, ReadOnlyMemory<byte>>[] ways)
{
    private readonly Dictionary<string, (ReadOnlyMemory<byte> Pixels, ulong Hash)>[] pictures = [.. ways.Select(_ => new Dictionary<string, (ReadOnlyMemory<byte> Pixels, ulong Hash)>())];
    private readonly Dictionary<(string Context, int Axis, int One, int Other), (int Way, ulong[] Apart)> differences = [];
    private readonly Dictionary<(string Context, int Axis, int Option, int Way), ulong[]> covers = [];
    private readonly (bool Hidden, (int Axis, bool[] Holds)[] Picks)[] rules =
    [
        .. set.Conflicts
            .Where(conflict => conflict.Picks.Count > 0 && conflict.Picks.All(pick => set.AxisOf(pick.Axis) >= 0))
            .Select(conflict => (conflict.Hidden, conflict.Picks.Select(pick => (set.AxisOf(pick.Axis), set.Axes[set.AxisOf(pick.Axis)].Options.Select(option => pick.Options.Contains(option.Name) != pick.Negated).ToArray())).ToArray())),
    ];

    /// <summary>Gets a value indicating whether every allowed pair of options is painted, rather than only those that an option of another axis can cover. It takes many times as long.</summary>
    public bool Thorough { get; init; }

    /// <summary>Gets how many pictures were painted so far, in each way.</summary>
    public IReadOnlyList<int> Painted => [.. pictures.Select(kept => kept.Count)];

    /// <summary>Finds the options that paint exactly like another option of their axis, with the other axes as usual or, where the usual choices refuse options of the axis, as the first choices that allow the most of them.</summary>
    /// <returns>The groups of options that are alike.</returns>
    public IReadOnlyList<HiddenChoice> Twins()
    {
        List<HiddenChoice> found = [];

        for (int axis = 0; axis < set.Axes.Count; axis++)
        {
            int[] context = Context(axis, -1);
            int at = axis;
            List<int> options = [.. Options(axis).Where(option => Allowed(With(context, at, option), at))];

            foreach (List<int> group in Alike(options, option => With(context, at, option)))
            {
                found.Add(new HiddenChoice { Axis = set.Axes[axis].Name, Alike = [.. group.Select(option => set.Axes[at].Options[option].Name)] });
            }
        }

        return found;
    }

    /// <summary>Finds the pairs of options of two axes that are allowed together although, under the one, the other paints exactly like another option of its axis that it is told apart from elsewhere.</summary>
    /// <returns>For each hiding option, the groups of options of another axis that it makes alike.</returns>
    public IReadOnlyList<HiddenChoice> Pairs()
    {
        List<HiddenChoice> found = [];

        for (int first = 0; first < set.Axes.Count; first++)
        {
            for (int second = first + 1; second < set.Axes.Count; second++)
            {
                int[] context = Context(first, second);
                Hidden(first, second, context, found);
                Hidden(second, first, context, found);
            }
        }

        return found;
    }

    /// <summary>Measures how much of what a rule says is hidden still shows in the cheapest way of painting. For each option the rule hides, under each thing the rule names with the other axes as usual, the option it is nearest to among those offered with the cover is found, and the pixels that tell the two apart are counted: what is left of it. They are counted again with one of the covering pieces changed for each option the rule does not name, of which the most is kept: what it shows on its own.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>For each hidden option under each cover, what was painted, how many pixels of it are left under the cover, and how many show without it. Nothing when the rule is not one of the set's or names an axis it lacks, and no entry for an option that cannot be worn without the cover.</returns>
    public IReadOnlyList<(string Worn, int Left, int Shown)> Showing(VariantConflict rule)
    {
        List<(string Worn, int Left, int Shown)> found = [];

        if (!rule.Hidden || !set.Conflicts.Contains(rule) || rule.Picks.Any(pick => set.AxisOf(pick.Axis) < 0))
        {
            return found;
        }

        int axis = set.AxisOf(rule.Picks[0].Axis);
        int[] unders = [.. rule.Picks.Skip(1).Select(pick => set.AxisOf(pick.Axis))];
        IEnumerable<int[]> covers = [new int[set.Axes.Count]];

        for (int pick = 0; pick < unders.Length; pick++)
        {
            int at = pick;

            covers = [.. covers.SelectMany(worn => Options(unders[at]).Where(option => Named(rule.Picks[at + 1], unders[at], option)).Select(option => With(worn, unders[at], option)))];
        }

        foreach (int[] worn in covers)
        {
            List<int[]> bared = [.. Enumerable.Range(0, unders.Length).SelectMany(pick => Options(unders[pick]).Where(option => !Named(rule.Picks[pick + 1], unders[pick], option)).Select(option => With(worn, unders[pick], option)))];

            foreach (int option in Options(axis).Where(option => Named(rule.Picks[0], axis, option) && Allowed(With(worn, axis, option))))
            {
                int[] others = [.. Options(axis).Where(other => other != option && Allowed(With(worn, axis, other), axis))];

                if (others.Length == 0)
                {
                    others = [.. Options(axis).Where(other => other != option && Allowed(With(worn, axis, other)))];
                }

                if (others.Length == 0)
                {
                    continue;
                }

                (int left, int nearest) = others.Select(other => (Apart(worn, axis, option, other), other)).Min();
                int[] shown = [.. bared.Where(bare => Allowed(With(bare, axis, option), axis) && Allowed(With(bare, axis, nearest), axis)).Select(bare => Apart(bare, axis, option, nearest))];

                if (shown.Length > 0)
                {
                    found.Add(($"{set.Axes[axis].Options[option].Name} under {string.Join(", ", unders.Select(under => set.Axes[under].Options[worn[under]].Name))} (beside {set.Axes[axis].Options[nearest].Name})", left, shown.Max()));
                }
            }
        }

        return found;
    }

    private int Apart(int[] worn, int axis, int one, int other)
        => Count(Difference(Picture(0, With(worn, axis, one)).Pixels, Picture(0, With(worn, axis, other)).Pixels));

    private void Hidden(int under, int axis, int[] context, List<HiddenChoice> found)
    {
        List<int> alone = [.. Options(axis).Where(option => Allowed(With(context, axis, option), axis))];
        string place = Chosen(context).Text;

        foreach (int hiding in Options(under).Where(option => option != 0))
        {
            int[] worn = With(context, under, hiding);

            if (!Allowed(worn, under))
            {
                continue;
            }

            List<int> allowed = [.. Options(axis).Where(option => Allowed(With(worn, axis, option), axis))];

            // An option that the usual choices refuse has nothing to tell it by on its own, so then every option is painted.
            List<int> suspects = Thorough || allowed.Except(alone).Any()
                ? allowed
                : [.. allowed.Where(one => allowed.Any(other => other != one && Coverable(place, context, under, hiding, axis, one, other)))];

            foreach (List<int> group in Alike(suspects, option => With(worn, axis, option)))
            {
                if (group.Any(one => group.Any(other => one < other && Told(under, hiding, axis, one, other, context))))
                {
                    found.Add(new HiddenChoice { Axis = set.Axes[axis].Name, Alike = [.. group.Select(option => set.Axes[axis].Options[option].Name)], UnderAxis = set.Axes[under].Name, Under = set.Axes[under].Options[hiding].Name });
                }
            }
        }
    }

    private bool Coverable(string place, int[] context, int under, int hiding, int axis, int one, int other)
    {
        (int low, int high) = (Math.Min(one, other), Math.Max(one, other));

        if (!differences.TryGetValue((place, axis, low, high), out (int Way, ulong[] Apart) known))
        {
            known = (-1, []);

            for (int way = 0; way < ways.Length && known.Way < 0; way++)
            {
                (ReadOnlyMemory<byte> Pixels, ulong Hash) first = Picture(way, With(context, axis, low));
                (ReadOnlyMemory<byte> Pixels, ulong Hash) second = Picture(way, With(context, axis, high));

                if (first.Hash != second.Hash)
                {
                    known = (way, Difference(first.Pixels, second.Pixels));
                }
            }

            differences[(place, axis, low, high)] = known;
        }

        if (known.Way < 0)
        {
            return false;
        }

        if (!covers.TryGetValue((place, under, hiding, known.Way), out ulong[]? cover))
        {
            cover = Difference(Picture(known.Way, With(context, under, hiding)).Pixels, Picture(known.Way, context).Pixels);
            covers[(place, under, hiding, known.Way)] = cover;
        }

        return Within(known.Apart, cover);
    }

    private bool Told(int under, int hiding, int axis, int one, int other, int[] context)
    {
        foreach (int reference in Options(under).Where(option => option != hiding))
        {
            int[] first = With(With(context, under, reference), axis, one);
            int[] second = With(With(context, under, reference), axis, other);

            if (Allowed(first, axis) && Allowed(second, axis) && Enumerable.Range(0, ways.Length).Any(way => Picture(way, first).Hash != Picture(way, second).Hash))
            {
                return true;
            }
        }

        return false;
    }

    private List<List<int>> Alike(IReadOnlyList<int> options, Func<int, int[]> worn)
    {
        List<List<int>> groups = [[.. options]];

        for (int way = 0; way < ways.Length; way++)
        {
            int at = way;

            groups = [.. groups.Where(group => group.Count > 1).SelectMany(group => group.GroupBy(option => Picture(at, worn(option)).Hash).Select(same => same.ToList()))];
        }

        return [.. groups.Where(group => group.Count > 1)];
    }

    private IEnumerable<int> Options(int axis)
        => Enumerable.Range(0, set.Axes[axis].Options.Count).Where(option => option == 0 || (set.Axes[axis].Options[option].Fit & shown) != Presentation.None);

    private int[] Context(int first, int second)
    {
        int[] context = new int[set.Axes.Count];
        int most = Count(context, first, second);

        for (int other = 0; other < set.Axes.Count; other++)
        {
            if (other == first || other == second || !rules.Any(rule => rule.Picks.Any(pick => pick.Axis == other) && rule.Picks.Any(pick => pick.Axis == first || pick.Axis == second)))
            {
                continue;
            }

            foreach (int option in Options(other).Where(option => option != 0))
            {
                int[] tried = With(context, other, option);

                if (Allowed(tried, other) && Count(tried, first, second) > most)
                {
                    most = Count(tried, first, second);
                    context = tried;
                }
            }
        }

        return context;
    }

    private int Count(int[] context, int first, int second)
        => second < 0
            ? Options(first).Count(option => Allowed(With(context, first, option), first))
            : Options(first).Sum(option => Options(second).Count(other => Allowed(With(With(context, first, option), second, other), first, second)));

    // What is offered: a combination that is refused is not, and neither is one in which an option of one of the axes asked about is known to be hidden. What is hidden on another axis is nothing against the rest of a look.
    private bool Allowed(int[] picks, params int[] about)
    {
        foreach ((bool hidden, (int Axis, bool[] Holds)[] rule) in rules)
        {
            bool held = !hidden || about.Contains(rule[0].Axis);

            foreach ((int axis, bool[] holds) in rule)
            {
                if (!holds[picks[axis]])
                {
                    held = false;
                    break;
                }
            }

            if (held)
            {
                return false;
            }
        }

        return true;
    }

    private int[] With(int[] picks, int axis, int option)
    {
        int[] changed = [.. picks];
        changed[axis] = option;
        return changed;
    }

    private Choices Chosen(int[] picks)
        => picks.Select((option, axis) => (option, axis)).Aggregate(Choices.Usual, (made, pick) => pick.option == 0 ? made : made.With(pick.axis, pick.option));

    private (ReadOnlyMemory<byte> Pixels, ulong Hash) Picture(int way, int[] picks)
    {
        Choices choices = Chosen(picks);

        if (!pictures[way].TryGetValue(choices.Text, out (ReadOnlyMemory<byte> Pixels, ulong Hash) made))
        {
            ReadOnlyMemory<byte> pixels = ways[way](choices);
            ulong hash = 14695981039346656037UL;

            foreach (uint pixel in System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(pixels.Span))
            {
                hash = (hash ^ pixel) * 1099511628211UL;
            }

            made = (pixels, hash);
            pictures[way][choices.Text] = made;
        }

        return made;
    }

    private ulong[] Difference(ReadOnlyMemory<byte> one, ReadOnlyMemory<byte> other)
    {
        ReadOnlySpan<uint> first = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(one.Span);
        ReadOnlySpan<uint> second = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(other.Span);
        int pixels = Math.Min(first.Length, second.Length);
        ulong[] bits = new ulong[(pixels + 63) / 64];

        for (int pixel = 0; pixel < pixels; pixel++)
        {
            if (first[pixel] != second[pixel])
            {
                bits[pixel / 64] |= 1UL << (pixel % 64);
            }
        }

        return bits;
    }

    private bool Named(VariantPick pick, int axis, int option)
        => pick.Options.Contains(set.Axes[axis].Options[option].Name) != pick.Negated;

    private int Count(ulong[] bits)
        => bits.Sum(System.Numerics.BitOperations.PopCount);

    private bool Within(ulong[] one, ulong[] other)
    {
        for (int word = 0; word < one.Length; word++)
        {
            if ((one[word] & ~other[word]) != 0)
            {
                return false;
            }
        }

        return true;
    }
}
