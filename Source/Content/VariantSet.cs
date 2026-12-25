namespace Markwardt.TownSim;

/// <summary>Something worn that is chosen axis by axis, with the combinations of options that do not go together: an outfit or a hairstyle.</summary>
internal interface IVariantSet
{
    /// <summary>Gets the name shown in the wardrobe.</summary>
    string Name { get; }

    /// <summary>Gets the things about it that are chosen on their own, in the order they are shown and applied.</summary>
    IReadOnlyList<VariantAxis> Axes { get; }

    /// <summary>Gets the combinations of options that cannot be worn together.</summary>
    IReadOnlyList<VariantConflict> Conflicts { get; }

    /// <summary>Gets which attires it suits.</summary>
    AttireConcepts Concepts { get; }

    /// <summary>Gets which body types it is for.</summary>
    Presentation Fit { get; }
}

/// <summary>What the choices made on the axes of an outfit or hairstyle mean: which option each stands for, which combinations are allowed, which options are offered, and how to repair or draw them.</summary>
internal static class VariantSetExtensions
{
    private static readonly int refusing = 0;
    private static readonly int hiding = 1;
    private static readonly int either = 2;

    // Looks are checked whenever they are read from a save or a message, so what the rules of a set say is worked out only once: for each rule, the options of each axis it names that it holds for.
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IVariantSet, (int Axis, bool[] Held)[][][]> compiled = [];

    extension(IVariantSet set)
    {
        /// <summary>Finds an axis by its name.</summary>
        /// <param name="name">The name.</param>
        /// <returns>The axis, from 0, or -1 when there is none of that name.</returns>
        public int AxisOf(string name)
        {
            for (int axis = 0; axis < set.Axes.Count; axis++)
            {
                if (set.Axes[axis].Name == name)
                {
                    return axis;
                }
            }

            return -1;
        }

        /// <summary>Tells whether an option of an axis suits an attire.</summary>
        /// <param name="axis">The axis, from 0.</param>
        /// <param name="option">The option, from 0.</param>
        /// <param name="concept">The attire's concept; all of them to take every option.</param>
        /// <returns>True when it is offered there.</returns>
        public bool Offers(int axis, int option, AttireConcepts concept)
            => (set.Axes[axis].Options[option].Concepts & concept) != AttireConcepts.None;

        /// <summary>Gets the option chosen on an axis, kept inside the axis's options.</summary>
        /// <param name="axis">The axis, from 0.</param>
        /// <param name="choices">The choices.</param>
        /// <returns>The option.</returns>
        public VariantOption Picked(int axis, Choices choices)
            => set.Axes[axis].Options[Math.Clamp(choices[axis], 0, set.Axes[axis].Options.Count - 1)];

        /// <summary>Tells whether no combination of options in the choices is one that cannot be worn. An option hidden by another can.</summary>
        /// <param name="choices">The choices.</param>
        /// <returns>True when they are allowed.</returns>
        public bool Compatible(Choices choices)
            => set.Broken(choices) is null;

        /// <summary>Tells whether the choices are exactly something the set has: every one an option of an axis it has, and all allowed together.</summary>
        /// <param name="choices">The choices.</param>
        /// <param name="concept">The attire it is for; every option is allowed when this is all of them.</param>
        /// <returns>True when nothing is out of range or out of place in the attire and nothing conflicts.</returns>
        public bool Valid(Choices choices, AttireConcepts concept = AttireConcepts.All)
            => choices.Text.Length <= set.Axes.Count && Enumerable.Range(0, set.Axes.Count).All(axis => choices[axis] < set.Axes[axis].Options.Count && set.Offers(axis, choices[axis], concept)) && set.Compatible(choices);

        /// <summary>Says why an option is not offered now.</summary>
        /// <param name="choices">What is chosen now.</param>
        /// <param name="axis">The axis of the option, from 0.</param>
        /// <param name="option">The option, from 0.</param>
        /// <returns>What it is incompatible with or hidden by, or null when nothing is in its way.</returns>
        public string? Refusal(Choices choices, int axis, int option)
        {
            Choices trial = choices.With(axis, option);

            return set.Against(refusing, trial, axis) is { } others
                ? others.Length == 0 ? "Incompatible" : "Incompatible with " + string.Join(" and ", others)
                : set.Against(hiding, trial, axis) is { } covers ? "Hidden by " + string.Join(" and ", covers) : null;
        }

        /// <summary>Lists the options an axis can be turned to now: those that suit a body type and an attire, go with what the other axes have and are not hidden by it, and always the one it is at.</summary>
        /// <param name="choices">What is chosen now.</param>
        /// <param name="axis">The axis, from 0.</param>
        /// <param name="shown">The body types whose options are offered.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>The options, from 0, in their order.</returns>
        public int[] Open(Choices choices, int axis, Presentation shown, AttireConcepts concept = AttireConcepts.All)
            => [.. Enumerable.Range(0, set.Axes[axis].Options.Count).Where(option => choices[axis] == option || (set.Suited(axis, option, shown, concept) && !set.Barred(either, choices.With(axis, option), axis)))];

        /// <summary>Says which options of an axis are not offered now because of what the other axes have, and what that is. The option the axis is at is among them when it is hidden. Each option is named once, under one thing that is in its way, even when more are: the thing that holds back most of them is said first, so that the reasons are few and short.</summary>
        /// <param name="choices">What is chosen now.</param>
        /// <param name="axis">The axis, from 0.</param>
        /// <param name="shown">The body types whose options are offered.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>A line for each thing in the way, with the options it holds back after it, in the order of the first option of each, or the empty text when nothing is held back.</returns>
        public string Withheld(Choices choices, int axis, Presentation shown, AttireConcepts concept = AttireConcepts.All)
        {
            List<(int Option, string[] Whys)> held = [];

            for (int option = 0; option < set.Axes[axis].Options.Count; option++)
            {
                if ((choices[axis] == option || set.Suited(axis, option, shown, concept)) && set.Reasons(choices.With(axis, option), axis) is { Length: > 0 } whys)
                {
                    held.Add((option, whys));
                }
            }

            List<(int First, string Line)> lines = [];

            while (held.Count > 0)
            {
                string why = held.SelectMany(entry => entry.Whys.Select(reason => (Reason: reason, entry.Option)))
                    .GroupBy(entry => entry.Reason)
                    .OrderByDescending(group => group.Count())
                    .ThenBy(group => group.Min(entry => entry.Option))
                    .ThenBy(group => group.Key, StringComparer.Ordinal)
                    .First().Key;
                int[] named = [.. held.Where(entry => entry.Whys.Contains(why)).Select(entry => entry.Option)];
                lines.Add((named[0], $"{why}: {string.Join(", ", named.Select(option => set.Axes[axis].Options[option].Name))}"));
                held.RemoveAll(entry => entry.Whys.Contains(why));
            }

            return string.Join('\n', lines.OrderBy(line => line.First).Select(line => line.Line));
        }

        /// <summary>Gives what is left to see of some choices: every axis whose option a rule says is hidden by what shows on the other axes is put back to its first option, and the rest are as chosen. A piece that is itself hidden hides nothing.</summary>
        /// <param name="choices">The choices.</param>
        /// <returns>The choices with what is hidden left out.</returns>
        public Choices Seen(Choices choices)
        {
            (int Axis, bool[] Held)[][] rules = set.Rules(hiding);
            Choices seen = choices;

            // What a hidden piece would hide shows after all and may hide something in turn, so the rules are gone over until nothing changes, which a chain of them does within as many rounds as there are axes.
            for (int round = 0; round < set.Axes.Count && rules.Length > 0; round++)
            {
                Choices next = choices;

                foreach ((int Axis, bool[] Held)[] rule in rules)
                {
                    if (choices[rule[0].Axis] != 0 && set.Covers(rule, choices, seen))
                    {
                        next = next.With(rule[0].Axis, 0);
                    }
                }

                if (next == seen)
                {
                    break;
                }

                seen = next;
            }

            return seen;
        }

        /// <summary>Makes choices that are something the set has: each one kept inside its axis and the attire's options, and, where a combination is not allowed, the latest axis of it that can be put back to its first option that goes with the others, so that every other choice is kept.</summary>
        /// <param name="choices">The choices, which may be anything.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>Choices for which <see cref="Valid" /> is true.</returns>
        public Choices Repaired(Choices choices, AttireConcepts concept = AttireConcepts.All)
        {
            Choices fixedUp = default;

            for (int axis = 0; axis < set.Axes.Count; axis++)
            {
                int option = Math.Clamp(choices[axis], 0, set.Axes[axis].Options.Count - 1);

                if (!set.Offers(axis, option, concept))
                {
                    option = Math.Max(0, Enumerable.Range(0, set.Axes[axis].Options.Count).FirstOrDefault(other => set.Offers(axis, other, concept), -1));
                }

                fixedUp = fixedUp.With(axis, option);
            }

            // Each turn leaves an axis in no rule that holds and makes none hold that did not, so fewer hold after it and this ends.
            while (set.Broken(fixedUp) is { } broken)
            {
                bool freed = false;

                foreach (int axis in broken.Select(pick => pick.Axis).Distinct().OrderDescending())
                {
                    Choices worn = fixedUp;
                    int option = Enumerable.Range(0, set.Axes[axis].Options.Count).FirstOrDefault(other => set.Offers(axis, other, concept) && !set.Barred(refusing, worn.With(axis, other), axis), -1);

                    if (option >= 0)
                    {
                        fixedUp = fixedUp.With(axis, option);
                        freed = true;
                        break;
                    }
                }

                if (!freed)
                {
                    return set.Cut(Presentation.Both, false, concept);
                }
            }

            return fixedUp;
        }

        /// <summary>Draws choices by chance that are allowed together, hide nothing of each other and suit a body type.</summary>
        /// <param name="random">The chance.</param>
        /// <param name="shown">The body types it is drawn for.</param>
        /// <param name="usual">How likely an axis is to keep its first option when that suits, from 0 to 1.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>The choices, or the usual ones when nothing suits.</returns>
        public Choices Drawn(Random random, Presentation shown, double usual, AttireConcepts concept = AttireConcepts.All)
            => set.Search(random, shown, usual, false, concept) ?? default;

        /// <summary>Tells whether it is for a body type and can be worn there in an attire.</summary>
        /// <param name="shown">The body types.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>True when it is.</returns>
        public bool Matches(Presentation shown, AttireConcepts concept = AttireConcepts.All)
            => (set.Fit & shown) != Presentation.None && set.Suits(shown, concept);

        /// <summary>Makes choices keep to a body type: those that suit it are left as they are, and otherwise each option that does not is changed for one that does.</summary>
        /// <param name="choices">The choices.</param>
        /// <param name="shown">The body types.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>Choices that are allowed together and, when any can, suit the body type.</returns>
        public Choices Fitted(Choices choices, Presentation shown, AttireConcepts concept = AttireConcepts.All)
        {
            bool All(Choices made)
                => Enumerable.Range(0, set.Axes.Count).All(axis => set.Suited(axis, Math.Clamp(made[axis], 0, set.Axes[axis].Options.Count - 1), shown, concept));

            Choices kept = set.Repaired(choices, concept);

            for (int axis = 0; axis < set.Axes.Count; axis++)
            {
                if (!set.Suited(axis, kept[axis], shown, concept))
                {
                    kept = kept.With(axis, Math.Max(0, Enumerable.Range(0, set.Axes[axis].Options.Count).FirstOrDefault(option => set.Suited(axis, option, shown, concept), -1)));
                }
            }

            kept = set.Repaired(kept, concept);

            return All(kept) ? kept : set.Cut(shown, false, concept);
        }

        /// <summary>Picks the first choices that are allowed together, hide nothing of each other and suit a body type, or the last when going from the end of every axis.</summary>
        /// <param name="shown">The body types.</param>
        /// <param name="last">Whether to go from the last option of each axis rather than the first.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>The choices, or the usual ones when nothing suits.</returns>
        public Choices Cut(Presentation shown, bool last = false, AttireConcepts concept = AttireConcepts.All)
            => set.Search(null, shown, 0, last, concept) ?? default;

        /// <summary>Tells whether some allowed choices suit a body type.</summary>
        /// <param name="shown">The body types.</param>
        /// <param name="concept">The attire it is for.</param>
        /// <returns>True when there are some.</returns>
        public bool Suits(Presentation shown, AttireConcepts concept = AttireConcepts.All)
            => (set.Concepts & concept) != AttireConcepts.None && set.Search(null, shown, 0, false, concept) is not null;

        private (int Axis, bool[] Held)[][] Rules(int kind)
            => compiled.GetValue(set, made =>
            {
                (int Axis, bool[] Held)[][] Of(bool hidden)
                    =>
                    [
                        .. made.Conflicts
                            .Where(conflict => conflict.Hidden == hidden && conflict.Picks.Count > 0 && conflict.Picks.All(pick => made.AxisOf(pick.Axis) >= 0))
                            .Select(conflict => conflict.Picks.Select(pick => (made.AxisOf(pick.Axis), made.Axes[made.AxisOf(pick.Axis)].Options.Select(option => pick.Options.Contains(option.Name) != pick.Negated).ToArray())).ToArray()),
                    ];

                return [Of(false), Of(true), [.. Of(false), .. Of(true)]];
            })[kind];

        private bool Suited(int axis, int option, Presentation shown, AttireConcepts concept)
            => (set.Axes[axis].Options[option].Fit & shown) != Presentation.None && set.Offers(axis, option, concept);

        // A rule that refuses is about every axis it names.
        private bool Applies((int Axis, bool[] Held)[] rule, Choices choices, int axis)
        {
            bool about = false;

            foreach ((int named, bool[] held) in rule)
            {
                about |= named == axis;

                if (!held[Math.Clamp(choices[named], 0, held.Length - 1)])
                {
                    return false;
                }
            }

            return about;
        }

        private bool Barred(int kind, Choices choices, int axis)
        {
            if (kind != hiding)
            {
                foreach ((int Axis, bool[] Held)[] rule in set.Rules(refusing))
                {
                    if (set.Applies(rule, choices, axis))
                    {
                        return true;
                    }
                }
            }

            if (kind != refusing && set.Rules(hiding).Length > 0)
            {
                Choices seen = set.Seen(choices);

                foreach ((int Axis, bool[] Held)[] rule in set.Rules(hiding))
                {
                    if (rule[0].Axis == axis && set.Covers(rule, choices, seen))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // A rule that hides is about the axis that is hidden alone, its first: it holds when that piece is chosen and the pieces over it show.
        private bool Covers((int Axis, bool[] Held)[] rule, Choices choices, Choices seen)
        {
            for (int pick = 0; pick < rule.Length; pick++)
            {
                (int named, bool[] held) = rule[pick];

                if (!held[Math.Clamp((pick == 0 ? choices : seen)[named], 0, held.Length - 1)])
                {
                    return false;
                }
            }

            return true;
        }

        // What is worn on the other axes of the rules that are in the way of an axis, or null when none is.
        private string[]? Against(int kind, Choices choices, int axis)
        {
            string[][] others = set.Others(kind, choices, axis);

            return others.Length == 0 ? null : [.. others.SelectMany(pieces => pieces).Distinct()];
        }

        // For each rule in the way of an axis, what is worn on the other axes it names; of a rule that hides, what shows there.
        private string[][] Others(int kind, Choices choices, int axis)
        {
            List<string[]> others = [];

            if (kind == refusing)
            {
                foreach ((int Axis, bool[] Held)[] rule in set.Rules(refusing))
                {
                    if (set.Applies(rule, choices, axis))
                    {
                        others.Add([.. rule.Where(pick => pick.Axis != axis).Select(pick => set.Spoken(pick.Axis, choices)).Distinct()]);
                    }
                }
            }
            else if (set.Rules(hiding).Length > 0)
            {
                Choices seen = set.Seen(choices);

                foreach ((int Axis, bool[] Held)[] rule in set.Rules(hiding))
                {
                    if (rule[0].Axis == axis && set.Covers(rule, choices, seen))
                    {
                        others.Add([.. rule.Skip(1).Select(pick => set.Spoken(pick.Axis, seen)).Distinct()]);
                    }
                }
            }

            return [.. others];
        }

        // Every reason an axis cannot be at its option, one for each rule in the way: what it cannot be worn with, or, when it can be worn, what hides it.
        private string[] Reasons(Choices choices, int axis)
        {
            string[][] refused = set.Others(refusing, choices, axis);

            return refused.Length > 0
                ? [.. refused.Select(others => others.Length == 0 ? "Incompatible" : "Incompatible with " + string.Join(" and ", others)).Distinct()]
                : [.. set.Others(hiding, choices, axis).Select(others => "Hidden by " + string.Join(" and ", others)).Distinct()];
        }

        // No piece at all is named by its axis, and one named only by what it is like has the axis after it.
        private string Spoken(int axis, Choices choices)
        {
            string name = set.Picked(axis, choices).Name;
            string kind = set.Axes[axis].Name.ToLowerInvariant();

            return name is "None" ? $"no {kind}" : set.Axes[axis].Describes ? $"{name} {kind}" : name;
        }

        private (int Axis, bool[] Held)[]? Broken(Choices choices)
        {
            foreach ((int Axis, bool[] Held)[] rule in set.Rules(refusing))
            {
                bool held = true;

                foreach ((int axis, bool[] options) in rule)
                {
                    if (!options[Math.Clamp(choices[axis], 0, options.Length - 1)])
                    {
                        held = false;
                        break;
                    }
                }

                if (held)
                {
                    return rule;
                }
            }

            return null;
        }

        // What is found hides nothing where that can be, so that nobody is dressed by chance in what does not show.
        private Choices? Search(Random? random, Presentation shown, double usual, bool last, AttireConcepts concept)
            => set.Search(random, shown, usual, last, concept, set.Rules(either)) ?? set.Search(random, shown, usual, last, concept, set.Rules(refusing));

        private Choices? Search(Random? random, Presentation shown, double usual, bool last, AttireConcepts concept, (int Axis, bool[] Held)[][] rules)
        {
            int count = set.Axes.Count;
            int[] picks = new int[count];

            bool Fill(int axis)
            {
                if (axis == count)
                {
                    return true;
                }

                int[] order = [.. Enumerable.Range(0, set.Axes[axis].Options.Count).Where(option => set.Suited(axis, option, shown, concept))];

                if (random is not null)
                {
                    random.Shuffle(order);

                    if (order.Contains(0) && random.NextDouble() < usual)
                    {
                        order = [0, .. order.Where(option => option != 0)];
                    }
                }
                else if (last)
                {
                    Array.Reverse(order);
                }

                foreach (int option in order)
                {
                    picks[axis] = option;

                    if (!rules.Any(rule => rule.All(pick => pick.Axis <= axis && pick.Held[picks[pick.Axis]])) && Fill(axis + 1))
                    {
                        return true;
                    }
                }

                return false;
            }

            return Fill(0) ? Enumerable.Range(0, count).Aggregate(default(Choices), (made, axis) => made.With(axis, picks[axis])) : null;
        }
    }
}
