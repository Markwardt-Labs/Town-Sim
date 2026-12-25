namespace Markwardt.TownSim;

/// <summary>No choice a player is offered in the wardrobe is hidden: every option of an outfit, helmet or hairstyle looks different from the others of its axis, and no two options that the rules offer together hide one another. Two looks are alike when they paint the same standing seen from the front, standing on guard seen from all four sides, and in every frame of a stride from all four sides. What is found is either ruled out in <see cref="Variants.Rules" /> or <see cref="Variants.HairRules" /> (refused, or said to be hidden) or drawn so that both show; the few cases left as they are stand in the lists here with the reason, for whoever draws the pieces next. The other way round, a rule that says an option is hidden must be true: hardly anything of the option may show under what the rule names. Setting HIDDEN_CHOICES to a file writes there everything found by painting every pair, on children and with the options a body is not usually offered too, which takes some minutes; setting HIDDEN_RULES to a file writes there how much every rule that hides leaves showing.</summary>
internal sealed class HiddenChoiceTests(Node testScene) : TestClass(testScene)
{
    private readonly string report = System.Environment.GetEnvironmentVariable("HIDDEN_CHOICES") ?? "";
    private readonly CharacterPainter painter = new();
    private readonly Dictionary<string, HiddenChoices> finders = [];
    private readonly ConcurrentDictionary<int, CharacterPainter> hairPainters = new();
    private List<(string Name, string Set, HiddenChoice Found)>? hairFound;

    private readonly (string? Set, string UnderAxis, string Under, string Axis, string[]? Alike, string Why)[] hiddenHair =
    [
        ("Undercut", "Accessory", "Headband", "Fringe", ["Brushed back", "Micro"], "a headband lies on the one row of the brow in which the undercut brushed back and cut to a micro fringe differ"),
        ("Undercut", "Accessory", "Bandana", "Fringe", ["Brushed back", "Micro"], "a bandana lies on the one row of the brow in which the undercut brushed back and cut to a micro fringe differ"),
    ];

    private readonly (string? Set, string Axis, string[] Alike, string Why)[] alike =
    [
    ];

    private readonly (string? Set, string UnderAxis, string Under, string Axis, string[]? Alike, string Why)[] hidden =
    [
        (null, "Layer", "Vest", "Design", ["Sun", "Leaf"], "an open vest shows the middle of a chest print, where a sun and a leaf are alike"),
        (null, "Layer", "Cardigan", "Design", ["Sun", "Leaf"], "an open cardigan shows the middle of a chest print, where a sun and a leaf are alike"),
        ("Battle robe", "Shoes", "Greaves", "Bottoms", ["Trousers", "Patched"], "the robe hangs down to the knee plates of the greaves on the shorter legs, so nothing of the trousers is left to show a patch"),
    ];

    /// <summary>No option of an outfit, helmet or hairstyle paints exactly like another of its axis.</summary>
    [Test]
    public void EveryOptionOfAnAxisCanBeToldApart()
        => Sets(BodyType.Masculine, BodyType.Feminine)
            .Concat(Helmets())
            .SelectMany(entry => entry.Finder.Twins().Where(twins => !alike.Any(known => Accepted(known, entry.Set, twins))).Select(twins => $"{entry.Name}: {twins}"))
            .Concat(HairFound().Where(entry => entry.Found.UnderAxis is null).Select(entry => $"{entry.Name}: {entry.Found}"))
            .ShouldBeEmpty();

    /// <summary>No option of an outfit hides what another axis chose on the masculine body.</summary>
    [Test]
    public void NoOptionHidesAnotherOnTheMasculineBody()
        => Hidden(Sets(BodyType.Masculine)).ShouldBeEmpty();

    /// <summary>No option of an outfit hides what another axis chose on the feminine body.</summary>
    [Test]
    public void NoOptionHidesAnotherOnTheFeminineBody()
        => Hidden(Sets(BodyType.Feminine)).ShouldBeEmpty();

    /// <summary>No option of a helmet hides what another of its axes chose.</summary>
    [Test]
    public void NoHelmetOptionHidesAnother()
        => Hidden(Helmets()).ShouldBeEmpty();

    /// <summary>No option of a hairstyle hides what another of its axes chose, whichever two options the rules offer together: with both chosen the hair differs from the hair with either left out.</summary>
    [Test]
    public void NoHairOptionHidesAnother()
        => HairFound()
            .Where(entry => entry.Found.UnderAxis is not null && !hiddenHair.Any(known => Accepted(known, entry.Set, entry.Found)))
            .Select(entry => $"{entry.Name}: {entry.Found}")
            .ShouldBeEmpty();

    /// <summary>Every rule that says an option is hidden under another is true wherever an outfit, helmet or hairstyle has both: seen from the front, no more than half of what the option shows on its own is left under what the rule names, so that nothing which would show is held back, and of hair, which is not drawn where a rule hides it, nothing at all. A rule whose pieces have since been drawn so that both show is taken out, as is one that no outfit meets.</summary>
    [Test]
    public void WhatARuleHidesHardlyShows()
    {
        List<(string Name, string Set, HiddenChoices Finder)> sets = [.. Sets(BodyType.Masculine, BodyType.Feminine), .. Helmets(), .. Hairs()];
        List<string> problems = [];
        List<string> lines = [];

        foreach (VariantConflict rule in Wardrobe.Outfits.SelectMany(outfit => outfit.Conflicts).Concat(Wardrobe.Helmets.SelectMany(helmet => helmet.Conflicts)).Concat(Wardrobe.Hairs.SelectMany(hair => hair.Conflicts)).Where(rule => rule.Hidden).Distinct())
        {
            List<(string Name, string Worn, int Left, int Shown)> cases = [.. sets.SelectMany(entry => entry.Finder.Showing(rule).Select(found => (entry.Name, found.Worn, found.Left, found.Shown)))];

            if (cases.Count == 0)
            {
                problems.Add($"{Said(rule)} is met nowhere");
            }

            problems.AddRange(cases.Where(found => found.Left * 2 > found.Shown || (found.Left > 0 && Variants.HairRules.Contains(rule))).Select(found => $"{found.Name}: {found.Worn} shows {found.Left} of {found.Shown}"));

            lines.AddRange(cases.Select(found => $"{found.Name}: {found.Worn} shows {found.Left} of {found.Shown}"));
        }

        if (System.Environment.GetEnvironmentVariable("HIDDEN_RULES") is { Length: > 0 } table)
        {
            File.WriteAllLines(table, lines);
        }

        problems.ShouldBeEmpty();
    }

    /// <summary>Every case accepted in the lists here still happens, so that they go on saying only what is true of the drawing: a case that was drawn right since is taken off its list.</summary>
    [Test]
    public void EveryAcceptedCaseStillHappens()
    {
        if (report.Length > 0)
        {
            return;
        }

        List<(string Set, HiddenChoice Found)> found = [.. Sets(BodyType.Masculine, BodyType.Feminine).Concat(Helmets()).SelectMany(entry => entry.Finder.Twins().Concat(entry.Finder.Pairs()).Select(choice => (entry.Set, choice)))];

        alike.Where(known => !found.Any(entry => entry.Found.UnderAxis is null && Accepted(known, entry.Set, entry.Found))).Select(known => $"{known.Set} {known.Axis}: {string.Join(" = ", known.Alike)}").ShouldBeEmpty();
        hidden.Where(known => !found.Any(entry => entry.Found.UnderAxis is not null && Accepted(known, entry.Set, entry.Found))).Select(known => $"{known.Set} {known.UnderAxis} {known.Under} hides {known.Axis}").ShouldBeEmpty();
        hiddenHair.Where(known => !HairFound().Any(entry => entry.Found.UnderAxis is not null && Accepted(known, entry.Set, entry.Found))).Select(known => $"{known.Set} {known.UnderAxis} {known.Under} hides {known.Axis}").ShouldBeEmpty();
    }

    /// <summary>Writes everything found by painting every pair of options, when asked to.</summary>
    [Test]
    public void TheWholeListIsWrittenWhenAskedFor()
    {
        if (report.Length == 0)
        {
            return;
        }

        List<string> lines = [];

        foreach ((string name, string _, HiddenChoices finder) in Sets(BodyType.Masculine, BodyType.Feminine).Concat(Helmets()))
        {
            lines.AddRange(finder.Twins().Select(twins => $"{name}: {twins}"));
            lines.AddRange(finder.Pairs().Select(pair => $"{name}: {pair}"));
        }

        lines.AddRange(HairFound().Select(entry => $"{entry.Name}: {entry.Found}"));

        File.WriteAllLines(report, lines);
    }

    private string Said(VariantConflict rule)
        => string.Join(" under ", rule.Picks.Select(pick => $"{pick.Axis} {(pick.Negated ? "not " : "")}{string.Join(", ", pick.Options)}"));

    private List<string> Hidden(IEnumerable<(string Name, string Set, HiddenChoices Finder)> sets)
        => [.. sets.SelectMany(entry => entry.Finder.Pairs().Where(pair => !hidden.Any(known => Accepted(known, entry.Set, pair))).Select(pair => $"{entry.Name}: {pair}"))];

    private bool Accepted((string? Set, string Axis, string[] Alike, string Why) known, string set, HiddenChoice twins)
        => (known.Set is null || known.Set == set) && known.Axis == twins.Axis && twins.Alike.All(known.Alike.Contains);

    private bool Accepted((string? Set, string UnderAxis, string Under, string Axis, string[]? Alike, string Why) known, string set, HiddenChoice pair)
        => (known.Set is null || known.Set == set) && known.UnderAxis == pair.UnderAxis && known.Under == pair.Under && known.Axis == pair.Axis && (known.Alike is null || pair.Alike.All(known.Alike.Contains));

    private IEnumerable<(string Name, string Set, HiddenChoices Finder)> Sets(params BodyType[] bodies)
    {
        bool everything = report.Length > 0;

        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            OutfitInfo info = Wardrobe.Outfits[outfit];

            foreach (BodyType body in bodies.Where(body => everything || (info.Fit & body.Shown) != Presentation.None))
            {
                foreach (bool child in everything ? [false, true] : new[] { false })
                {
                    Appearance look = new Appearance { Body = body, Child = child, Hair = 0, Skin = 2 }.Dressed(outfit);

                    yield return Finder($"{info.Name} ({(child ? "child, " : "")}{Wardrobe.Bodies[(int)body].ToLowerInvariant()})", info, everything ? Presentation.Both : body.Shown, choices => look with { OutfitChoices = choices });
                }
            }
        }
    }

    private IEnumerable<(string Name, string Set, HiddenChoices Finder)> Helmets()
    {
        int armour = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Chain mail");

        for (int helmet = 1; helmet < Wardrobe.Helmets.Count; helmet++)
        {
            Appearance look = new Appearance { Body = BodyType.Masculine, Hair = 2, Skin = 2, Helmet = helmet }.Dressed(armour);

            yield return Finder($"{Wardrobe.Helmets[helmet].Name} helmet", Wardrobe.Helmets[helmet], Presentation.Both, choices => look with { HelmetChoices = choices });
        }
    }

    private IEnumerable<(string Name, string Set, HiddenChoices Finder)> Hairs()
    {
        for (int hair = 1; hair < Wardrobe.Hairs.Count; hair++)
        {
            HairInfo info = Wardrobe.Hairs[hair];
            string name = $"{info.Name} hair";

            if (!finders.TryGetValue(name, out HiddenChoices? finder))
            {
                BodyType body = (info.Fit & Presentation.Feminine) != Presentation.None ? BodyType.Feminine : BodyType.Masculine;
                Appearance look = new() { Body = body, Hair = hair, Skin = 2, HairColor = 2 };

                finder = new HiddenChoices(info, Presentation.Both, choices => HairPainter().Front(look with { HairChoices = choices }), choices => HairPainter().Paint(look with { HairChoices = choices }, "guard").Wide, choices => HairPainter().Paint(look with { HairChoices = choices }, "walk").Wide) { Thorough = true };
                finders[name] = finder;
            }

            yield return (name, info.Name, finder);
        }
    }

    // Every pair of options of a hairstyle is painted rather than only those one can cover, since hair pieces take one another's place instead of lying on top. That takes seconds in a row, so the hairstyles are searched side by side, each worker with a painter of its own.
    private List<(string Name, string Set, HiddenChoice Found)> HairFound()
    {
        if (hairFound is null)
        {
            ConcurrentBag<(string Name, string Set, HiddenChoice Found)> found = [];

            Parallel.ForEach(
                Hairs().ToList(),
                entry =>
                {
                    foreach (HiddenChoice choice in entry.Finder.Twins().Concat(entry.Finder.Pairs()))
                    {
                        found.Add((entry.Name, entry.Set, choice));
                    }
                });

            hairFound = [.. found.OrderBy(entry => entry.Name).ThenBy(entry => entry.Found.ToString())];
        }

        return hairFound;
    }

    private CharacterPainter HairPainter()
        => hairPainters.GetOrAdd(System.Environment.CurrentManagedThreadId, _ => new CharacterPainter());

    private (string Name, string Set, HiddenChoices Finder) Finder(string name, IVariantSet set, Presentation shown, Func<Choices, Appearance> wear)
    {
        if (!finders.TryGetValue(name, out HiddenChoices? finder))
        {
            finder = new HiddenChoices(set, shown, choices => painter.Front(wear(choices)), choices => painter.Paint(wear(choices), "guard").Wide, choices => painter.Paint(wear(choices), "walk").Wide) { Thorough = report.Length > 0 };
            finders[name] = finder;
        }

        return (name, set.Name, finder);
    }
}
