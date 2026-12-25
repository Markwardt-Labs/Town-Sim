namespace Markwardt.TownSim;

/// <summary>Tests of what the rules of outfits, hairstyles and helmets do to the choices offered one axis at a time, as the creator offers them, and to choices that a rule refuses: nothing refused or hidden is offered and everything else is, every combination can be stepped to, what is hidden can still be worn, and what is refused is repaired by changing as little as can be.</summary>
internal sealed class VariantRuleTests(Node testScene) : TestClass(testScene)
{
    private readonly AttireConcepts[] attires = [AttireConcepts.Warm, AttireConcepts.Cold, AttireConcepts.Combat];
    private readonly Presentation[] bodies = [Presentation.Masculine, Presentation.Feminine, Presentation.Both];
    private readonly string[] unworn =
    [
        "Pajamas, Masculine, Cold: Legwear Socks, Striped socks, Stockings",
        "Pajamas, Feminine, Cold: Legwear Socks, Striped socks, Stockings",
        "Pajamas, Both, Cold: Legwear Socks, Striped socks, Stockings",
    ];

    /// <summary>Wherever stepping leads, an axis offers exactly the options that suit the body and the attire, go with the other axes and are not hidden by them, besides the one it is at; no step leaves a combination that is refused; and every option held back is named with what is in its way, which is something worn on another axis.</summary>
    [Test]
    public void SteppingOffersWhatGoesAndShows()
    {
        Random random = new(7);

        foreach ((IVariantSet set, Presentation shown, AttireConcepts attire) in Wearers())
        {
            Choices worn = set.Fitted(Choices.Usual, shown, attire);

            for (int step = 0; step < 6; step++)
            {
                set.Valid(worn, attire).ShouldBeTrue($"{set.Name} {worn}");

                for (int axis = 0; axis < set.Axes.Count; axis++)
                {
                    int[] open = set.Open(worn, axis, shown, attire);

                    open.ShouldContain(worn[axis]);

                    for (int option = 0; option < set.Axes[axis].Options.Count; option++)
                    {
                        bool goes = (set.Axes[axis].Options[option].Fit & shown) != Presentation.None && set.Offers(axis, option, attire) && set.Refusal(worn, axis, option) is null;

                        open.Contains(option).ShouldBe(option == worn[axis] || goes, $"{set.Name} {worn} {set.Axes[axis].Name} {set.Axes[axis].Options[option].Name}");
                        (goes && !set.Valid(worn.With(axis, option), attire)).ShouldBeFalse($"{set.Name} {worn} {set.Axes[axis].Name} {set.Axes[axis].Options[option].Name}");
                    }
                }

                if (step == 5)
                {
                    Said(set, worn, shown, attire);
                }

                int turned = random.Next(set.Axes.Count);
                int[] offered = set.Open(worn, turned, shown, attire);
                worn = worn.With(turned, offered[random.Next(offered.Length)]);
            }
        }
    }

    /// <summary>Every combination that goes together and hides nothing can be stepped to from the way a thing is first worn, one axis at a time, through combinations that go together: those drawn by chance, every pair of options that are each held back at first, and each option held back at first in a combination that shows it. Only the options listed here can never be worn so that they show, since a body is offered nothing else that would let them.</summary>
    [Test]
    public void EveryCombinationCanBeSteppedTo()
    {
        Random random = new(11);
        List<string> never = [];

        foreach ((IVariantSet set, Presentation shown, AttireConcepts attire) in Wearers())
        {
            Choices first = set.Fitted(Choices.Usual, shown, attire);
            List<Choices> wanted = [.. Enumerable.Range(0, 4).Select(_ => set.Drawn(random, shown, 0, attire))];
            int[][] held = [.. Enumerable.Range(0, set.Axes.Count).Select(axis => Enumerable.Range(0, set.Axes[axis].Options.Count).Except(set.Open(first, axis, shown, attire)).Where(option => (set.Axes[axis].Options[option].Fit & shown) != Presentation.None && set.Offers(axis, option, attire)).ToArray())];

            for (int axis = 0; axis < set.Axes.Count; axis++)
            {
                for (int other = axis + 1; other < set.Axes.Count; other++)
                {
                    wanted.AddRange(held[axis].SelectMany(option => held[other].Select(second => first.With(axis, option).With(other, second))).Where(both => Shows(set, both, attire)));
                }

                Choices?[] shows = [.. held[axis].Select(option => Showing(set, first.With(axis, option), axis, shown, attire))];
                string[] hidden = [.. held[axis].Where((_, index) => shows[index] is null).Select(option => set.Axes[axis].Options[option].Name)];
                wanted.AddRange(shows.OfType<Choices>());

                if (hidden.Length > 0)
                {
                    never.Add($"{set.Name}, {shown}, {attire}: {set.Axes[axis].Name} {string.Join(", ", hidden)}");
                }
            }

            foreach (Choices goal in wanted)
            {
                Reached(set, first, goal, shown, attire).ShouldBe(true, $"{set.Name} {shown} {attire}: {goal} from {first}");
            }
        }

        never.ShouldBe(unworn, true);
    }

    /// <summary>Whatever a rule refuses is repaired into something that goes together by changing only the last axis of the rules it broke, so that every other choice is kept.</summary>
    [Test]
    public void ARefusedCombinationGivesWayOnItsLastAxis()
    {
        foreach (IVariantSet set in Sets())
        {
            VariantConflict[] rules = [.. set.Conflicts.Where(rule => !rule.Hidden && rule.Picks.All(pick => set.AxisOf(pick.Axis) >= 0))];

            foreach (Choices refused in rules.SelectMany(rule => Held(set, rule)).Distinct())
            {
                int[] giving = [.. rules.Where(rule => Holds(set, rule, refused)).Select(rule => rule.Picks.Max(pick => set.AxisOf(pick.Axis))).Distinct()];
                Choices repaired = set.Repaired(refused);

                set.Valid(refused).ShouldBeFalse($"{set.Name} {refused}");
                set.Valid(repaired).ShouldBeTrue($"{set.Name} {refused} to {repaired}");
                Enumerable.Range(0, set.Axes.Count).Where(axis => repaired[axis] != refused[axis]).ShouldBeSubsetOf(giving, $"{set.Name} {refused} to {repaired}");
            }
        }
    }

    /// <summary>Two refused pairs at once each give way on their own later axis, to its first option that goes; and where no option of the later axis goes, the earlier one gives way instead.</summary>
    [Test]
    public void SeveralRefusedCombinationsAreEachRepaired()
    {
        OutfitInfo worn = Wardrobe.Outfits[0];

        VariantPick Second(int axis)
            => Variants.Is(worn.Axes[axis].Name, worn.Axes[axis].Options[1].Name);

        OutfitInfo two = worn with { Conflicts = [Variants.Conflict(Second(0), Second(1)), Variants.Conflict(Second(2), Second(3))] };
        OutfitInfo needy = worn with { Conflicts = [Variants.Conflict(Second(0), Variants.Not(worn.Axes[1].Name))] };

        two.Repaired(new Choices("1111")).ShouldBe(new Choices("101"));
        two.Repaired(new Choices("1121")).ShouldBe(new Choices("1021"), "what is not refused is left alone");
        needy.Valid(new Choices("1")).ShouldBeFalse();
        needy.Repaired(new Choices("12")).ShouldBe(new Choices("02"));
    }

    /// <summary>An option that another hides can be worn with it and is kept when read back, but is not offered while the other is worn, says what hides it, and is never drawn by chance; the usual way of wearing anything hides nothing.</summary>
    [Test]
    public void AHiddenOptionIsKeptButNotOffered()
    {
        OutfitInfo tee = Wardrobe.Outfits.First(outfit => outfit.Name == "Graphic tee");
        int design = tee.AxisOf("Design");
        int layer = tee.AxisOf("Layer");
        int heart = tee.Axes[design].Options.ToList().FindIndex(option => option.Name == "Heart");
        int apron = tee.Axes[layer].Options.ToList().FindIndex(option => option.Name == "Apron");
        Choices aproned = Choices.Usual.With(layer, apron);

        tee.Axes[design].Options[0].Name.ShouldBe("Star");
        tee.Open(Choices.Usual, layer, Presentation.Both).ShouldContain(apron, "an apron goes over a print");
        tee.Valid(aproned).ShouldBeTrue();
        tee.Repaired(aproned).ShouldBe(aproned);
        tee.Open(aproned, design, Presentation.Both).ShouldContain(0, "what is worn stays");
        tee.Open(aproned, design, Presentation.Both).ShouldNotContain(heart);
        tee.Refusal(aproned, design, heart).ShouldBe("Hidden by Apron");
        tee.Refusal(aproned, design, 0).ShouldBe("Hidden by Apron");
        tee.Refusal(Choices.Usual.With(design, heart), layer, apron).ShouldBeNull();
        tee.Withheld(aproned, design, Presentation.Both).ShouldStartWith("Hidden by Apron: Star, Heart, ");
        tee.Withheld(Choices.Usual, design, Presentation.Both).ShouldBeEmpty();

        Random random = new(3);

        foreach (IVariantSet set in Sets())
        {
            VariantConflict[] hiding = [.. set.Conflicts.Where(rule => rule.Hidden)];

            hiding.ShouldAllBe(rule => !Holds(set, rule, Choices.Usual), set.Name);

            foreach (Presentation shown in bodies.Where(shown => set.Matches(shown)))
            {
                Choices[] drawn = [set.Cut(shown), set.Cut(shown, true), .. Enumerable.Range(0, 6).Select(_ => set.Drawn(random, shown, 0))];

                drawn.ShouldAllBe(choices => set.Valid(choices) && !hiding.Any(rule => Holds(set, rule, choices)), $"{set.Name} {shown}");
            }
        }
    }

    /// <summary>What is in the way of an option names the piece worn on the other axis, that axis when nothing is worn on it, and the axis after an option that only says what the piece is like.</summary>
    [Test]
    public void ARefusalNamesThePieceOrItsAbsence()
    {
        OutfitInfo made = Wardrobe.Outfits.First(outfit => outfit.Name == "Farmhand") with { Conflicts = [Variants.Conflict(Variants.Is("Design", "Stripes"), Variants.Is("Sleeves", "None")), Variants.Conflict(Variants.Is("Design", "Dots"), Variants.Is("Sleeves", "Rolled")), Variants.Conflict(Variants.Is("Design", "Plaid"), Variants.Is("Layer", "None"), Variants.Is("Shoes", "Sandals"))] };
        int design = made.AxisOf("Design");
        int sleeves = made.AxisOf("Sleeves");
        int shoes = made.AxisOf("Shoes");

        int Named(int axis, string name)
            => made.Axes[axis].Options.ToList().FindIndex(option => option.Name == name);

        made.Refusal(Choices.Usual.With(sleeves, Named(sleeves, "None")), design, Named(design, "Stripes")).ShouldBe("Incompatible with no sleeves");
        made.Refusal(Choices.Usual.With(design, Named(design, "Stripes")), sleeves, Named(sleeves, "None")).ShouldBe("Incompatible with Stripes");
        made.Refusal(Choices.Usual.With(sleeves, Named(sleeves, "Rolled")), design, Named(design, "Dots")).ShouldBe("Incompatible with Rolled sleeves");
        made.Refusal(Choices.Usual.With(shoes, Named(shoes, "Sandals")), design, Named(design, "Plaid")).ShouldBe("Incompatible with no layer and Sandals");
        made.Withheld(Choices.Usual.With(sleeves, Named(sleeves, "None")), design, Presentation.Both).ShouldBe("Incompatible with no sleeves: Stripes");
    }

    private bool Shows(IVariantSet set, Choices worn, AttireConcepts attire)
        => set.Valid(worn, attire) && Enumerable.Range(0, set.Axes.Count).All(axis => set.Refusal(worn, axis, worn[axis]) is null);

    // What an axis has is worn so that it shows by changing, where that is needed, the axes its rules name.
    private Choices? Showing(IVariantSet set, Choices worn, int axis, Presentation shown, AttireConcepts attire)
    {
        int[] named = [.. set.Conflicts.Where(rule => rule.Picks.All(pick => set.AxisOf(pick.Axis) >= 0) && (rule.Hidden ? set.AxisOf(rule.Picks[0].Axis) == axis : rule.Picks.Any(pick => set.AxisOf(pick.Axis) == axis))).SelectMany(rule => rule.Picks.Select(pick => set.AxisOf(pick.Axis))).Where(other => other != axis).Distinct()];

        Choices? Turned(Choices at, int index)
        {
            if (index == named.Length)
            {
                return Shows(set, at, attire) ? at : null;
            }

            int other = named[index];

            return Enumerable.Range(0, set.Axes[other].Options.Count)
                .Where(option => (set.Axes[other].Options[option].Fit & shown) != Presentation.None && set.Offers(other, option, attire))
                .Select(option => Turned(at.With(other, option), index + 1))
                .FirstOrDefault(found => found is not null);
        }

        return Turned(worn, 0);
    }

    private void Said(IVariantSet set, Choices worn, Presentation shown, AttireConcepts attire)
    {
        string[] pieces = [.. Enumerable.Range(0, set.Axes.Count).Select(axis => set.Picked(axis, worn).Name is "None" ? $"no {set.Axes[axis].Name.ToLowerInvariant()}" : set.Axes[axis].Describes ? $"{set.Picked(axis, worn).Name} {set.Axes[axis].Name.ToLowerInvariant()}" : set.Picked(axis, worn).Name)];

        for (int axis = 0; axis < set.Axes.Count; axis++)
        {
            string[] lines = set.Withheld(worn, axis, shown, attire).Split('\n', StringSplitOptions.RemoveEmptyEntries);
            string[] held = [.. Enumerable.Range(0, set.Axes[axis].Options.Count).Where(option => (option == worn[axis] || ((set.Axes[axis].Options[option].Fit & shown) != Presentation.None && set.Offers(axis, option, attire))) && set.Refusal(worn, axis, option) is not null).Select(option => set.Axes[axis].Options[option].Name)];

            lines.SelectMany(line => line[(line.IndexOf(": ", StringComparison.Ordinal) + 2)..].Split(", ")).ShouldBe(held, true, $"{set.Name} {worn} {set.Axes[axis].Name}");

            foreach (string why in lines.Select(line => line[..line.IndexOf(": ", StringComparison.Ordinal)]))
            {
                string[] words = why.StartsWith("Hidden by ", StringComparison.Ordinal) ? why["Hidden by ".Length..].Split(" and ") : why["Incompatible with ".Length..].Split(" and ");

                (why.StartsWith("Hidden by ", StringComparison.Ordinal) || why.StartsWith("Incompatible with ", StringComparison.Ordinal)).ShouldBeTrue(why);
                words.ShouldBeSubsetOf(pieces.Where((_, other) => other != axis), $"{set.Name} {worn} {set.Axes[axis].Name}: {why}");
            }
        }
    }

    // Going back from the goal: a step onto it is one the axis offers from where it was made, and that place has to be reached in turn.
    private bool Reached(IVariantSet set, Choices first, Choices goal, Presentation shown, AttireConcepts attire)
    {
        Dictionary<string, bool> known = [];

        bool From(Choices at)
        {
            if (at == first)
            {
                return true;
            }

            if (!known.TryGetValue(at.Text, out bool reached))
            {
                known[at.Text] = false;
                reached = Enumerable.Range(0, set.Axes.Count).Any(axis => at[axis] != first[axis] && set.Valid(at.With(axis, first[axis]), attire) && set.Open(at.With(axis, first[axis]), axis, shown, attire).Contains(at[axis]) && From(at.With(axis, first[axis])));
                known[at.Text] = reached;
            }

            return reached;
        }

        return From(goal) || Wandered(set, first, goal, shown, attire);
    }

    // Where no axis can go straight back to how it was first worn, the way may lead through other options of the axes that differ.
    private bool Wandered(IVariantSet set, Choices first, Choices goal, Presentation shown, AttireConcepts attire)
    {
        int[] turned = [.. Enumerable.Range(0, set.Axes.Count).Where(axis => goal[axis] != first[axis])];
        HashSet<string> seen = [first.Text];
        Queue<Choices> next = new([first]);

        while (next.Count > 0 && seen.Count < 4000)
        {
            Choices at = next.Dequeue();

            if (at == goal)
            {
                return true;
            }

            foreach (int axis in turned)
            {
                foreach (Choices stepped in set.Open(at, axis, shown, attire).Select(option => at.With(axis, option)).Where(stepped => seen.Add(stepped.Text)))
                {
                    next.Enqueue(stepped);
                }
            }
        }

        return false;
    }

    private IEnumerable<Choices> Held(IVariantSet set, VariantConflict rule)
    {
        IEnumerable<Choices> made = [Choices.Usual];

        foreach (VariantPick pick in rule.Picks)
        {
            int axis = set.AxisOf(pick.Axis);

            made = [.. made.SelectMany(choices => Enumerable.Range(0, set.Axes[axis].Options.Count).Where(option => pick.Options.Contains(set.Axes[axis].Options[option].Name) != pick.Negated).Select(option => choices.With(axis, option)))];
        }

        return made;
    }

    private bool Holds(IVariantSet set, VariantConflict rule, Choices choices)
        => rule.Picks.All(pick => set.AxisOf(pick.Axis) >= 0 && pick.Options.Contains(set.Picked(set.AxisOf(pick.Axis), choices).Name) != pick.Negated);

    private IEnumerable<(IVariantSet Set, Presentation Shown, AttireConcepts Attire)> Wearers()
        => Sets().SelectMany(set => bodies.SelectMany(shown => attires.Where(attire => set.Matches(shown, attire)).Select(attire => (set, shown, attire))));

    private IEnumerable<IVariantSet> Sets()
        => [.. Wardrobe.Outfits, .. Wardrobe.Hairs, .. Wardrobe.Helmets.Skip(1)];
}
