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

/// <summary>What the choices made on the axes of an outfit or hairstyle mean: which option each stands for, which combinations are allowed, and how to repair or draw them.</summary>
internal static class VariantSetExtensions
{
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

        /// <summary>Tells whether no combination of options in the choices is one that cannot be worn.</summary>
        /// <param name="choices">The choices.</param>
        /// <returns>True when they are allowed.</returns>
        public bool Compatible(Choices choices)
            => !set.Conflicts.Any(conflict => set.Holds(conflict, choices, set.Axes.Count));

        /// <summary>Tells whether the choices are exactly something the set has: every one an option of an axis it has, and all allowed together.</summary>
        /// <param name="choices">The choices.</param>
        /// <param name="concept">The attire it is for; every option is allowed when this is all of them.</param>
        /// <returns>True when nothing is out of range or out of place in the attire and nothing conflicts.</returns>
        public bool Valid(Choices choices, AttireConcepts concept = AttireConcepts.All)
            => choices.Text.Length <= set.Axes.Count && Enumerable.Range(0, set.Axes.Count).All(axis => choices[axis] < set.Axes[axis].Options.Count && set.Offers(axis, choices[axis], concept)) && set.Compatible(choices);

        /// <summary>Says why an option cannot be chosen now.</summary>
        /// <param name="choices">What is chosen now.</param>
        /// <param name="axis">The axis of the option, from 0.</param>
        /// <param name="option">The option, from 0.</param>
        /// <returns>What it is incompatible with, or null when it can be chosen.</returns>
        public string? Refusal(Choices choices, int axis, int option)
        {
            Choices trial = choices.With(axis, option);
            string name = set.Axes[axis].Name;
            List<VariantConflict> held = [.. set.Conflicts.Where(conflict => conflict.Picks.Any(pick => pick.Axis == name) && set.Holds(conflict, trial, set.Axes.Count))];

            if (held.Count == 0)
            {
                return null;
            }

            string[] others = [.. held.SelectMany(conflict => conflict.Picks).Where(pick => pick.Axis != name).Select(pick => set.Picked(set.AxisOf(pick.Axis), trial).Name).Distinct()];

            return others.Length == 0 ? "Incompatible" : "Incompatible with " + string.Join(", ", others);
        }

        /// <summary>Makes choices that are something the set has: each one kept inside its axis and the attire's options, and, where a combination is not allowed, the later axis of it put back to its first option that is.</summary>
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

            for (int guard = 0; guard <= set.Conflicts.Count * Choices.MaxAxes; guard++)
            {
                VariantConflict? broken = set.Conflicts.FirstOrDefault(conflict => set.Holds(conflict, fixedUp, set.Axes.Count));

                if (broken is null)
                {
                    return fixedUp;
                }

                int later = broken.Picks.Max(pick => set.AxisOf(pick.Axis));

                if (later < 0)
                {
                    break;
                }

                int option = 0;

                while (option < set.Axes[later].Options.Count - 1 && (!set.Offers(later, option, concept) || !set.Compatible(fixedUp.With(later, option))))
                {
                    option++;
                }

                fixedUp = fixedUp.With(later, option);
            }

            return default;
        }

        /// <summary>Draws choices by chance that are allowed together and that suit a body type.</summary>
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
            bool Suited(int axis, int option)
                => (set.Axes[axis].Options[option].Fit & shown) != Presentation.None && set.Offers(axis, option, concept);

            bool All(Choices made)
                => Enumerable.Range(0, set.Axes.Count).All(axis => Suited(axis, Math.Clamp(made[axis], 0, set.Axes[axis].Options.Count - 1)));

            Choices kept = set.Repaired(choices, concept);

            for (int axis = 0; axis < set.Axes.Count; axis++)
            {
                if (!Suited(axis, kept[axis]))
                {
                    kept = kept.With(axis, Math.Max(0, Enumerable.Range(0, set.Axes[axis].Options.Count).FirstOrDefault(option => Suited(axis, option), -1)));
                }
            }

            kept = set.Repaired(kept, concept);

            return All(kept) ? kept : set.Cut(shown, false, concept);
        }

        /// <summary>Picks the first choices that are allowed together and suit a body type, or the last when going from the end of every axis.</summary>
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

        private bool Holds(VariantConflict conflict, Choices choices, int known)
        {
            foreach (VariantPick pick in conflict.Picks)
            {
                int axis = set.AxisOf(pick.Axis);

                if (axis < 0 || axis >= known || pick.Options.Contains(set.Picked(axis, choices).Name) == pick.Negated)
                {
                    return false;
                }
            }

            return conflict.Picks.Count > 0;
        }

        private Choices? Search(Random? random, Presentation shown, double usual, bool last, AttireConcepts concept)
        {
            int count = set.Axes.Count;
            int[] picks = new int[count];

            Choices Built(int axes)
                => Enumerable.Range(0, axes).Aggregate(default(Choices), (made, axis) => made.With(axis, picks[axis]));

            bool Fill(int axis)
            {
                if (axis == count)
                {
                    return true;
                }

                int[] order = [.. Enumerable.Range(0, set.Axes[axis].Options.Count).Where(option => (set.Axes[axis].Options[option].Fit & shown) != Presentation.None && set.Offers(axis, option, concept))];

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

                    if (!set.Conflicts.Any(conflict => set.Holds(conflict, Built(axis + 1), axis + 1)) && Fill(axis + 1))
                    {
                        return true;
                    }
                }

                return false;
            }

            return Fill(0) ? Built(count) : null;
        }
    }
}
