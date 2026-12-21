namespace Markwardt.TownSim;

/// <summary>Tests of the axes of outfits and hairstyles: how their options are put together, which combinations are refused, and that every look drawn, read or kept is one that goes together.</summary>
internal sealed class VariantTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();

    /// <summary>Every outfit and hairstyle names its axes once each, has a few of them, and every axis has named options with the right kind of effects.</summary>
    [Test]
    public void EveryAxisIsNamedAndFilled()
    {
        foreach (IVariantSet set in AllSets())
        {
            set.Axes.Count.ShouldBeLessThanOrEqualTo(Choices.MaxAxes);
            set.Axes.Select(axis => axis.Name).Distinct().Count().ShouldBe(set.Axes.Count, Name(set));

            foreach (VariantAxis axis in set.Axes)
            {
                axis.Options.Count.ShouldBeInRange(2, Choices.MaxOptions);
                axis.Options.Select(option => option.Name).Distinct().Count().ShouldBe(axis.Options.Count, $"{Name(set)} {axis.Name}");
                axis.Options.ShouldAllBe(option => option.Name.Length > 0 && option.Fit != Presentation.None);
                axis.Options.ShouldAllBe(option => set is OutfitInfo ? option.Effects is OutfitEffects : option.Effects is HairEffects);
            }
        }
    }

    /// <summary>Every rule names two or more different axes and options that exist somewhere, and none forbids the usual way of wearing anything. A rule that names an axis a set lacks cannot hold there.</summary>
    [Test]
    public void EveryConflictNamesRealOptions()
    {
        foreach (IVariantSet set in AllSets())
        {
            foreach (VariantConflict conflict in set.Conflicts)
            {
                conflict.Picks.Count.ShouldBeGreaterThan(1);
                conflict.Picks.Select(pick => pick.Axis).Distinct().Count().ShouldBe(conflict.Picks.Count);

                foreach (VariantPick pick in conflict.Picks)
                {
                    pick.Options.ShouldNotBeEmpty();
                    pick.Options.ShouldAllBe(option => Exists(pick.Axis, option), $"{Name(set)} {pick.Axis}");
                }
            }

            set.Compatible(Choices.Usual).ShouldBeTrue(Name(set));
            set.Valid(Choices.Usual).ShouldBeTrue(Name(set));
            set.Suits(Presentation.Both).ShouldBeTrue(Name(set));
        }
    }

    /// <summary>The options chosen are applied over the outfit's base in the order of the axes, and choices that stop short take the first option of the rest.</summary>
    [Test]
    public void OptionsAreComposedInOrder()
    {
        OutfitInfo farmhand = Wardrobe.Outfits.First(outfit => outfit.Name == "Farmhand");
        OutfitVariant usual = farmhand.Wear(Choices.Usual);

        (usual.Top, usual.Bottom, usual.Shoes, usual.Neck).ShouldBe((0, 0, 0, Neckwear.None));

        OutfitVariant changed = farmhand.Wear(new Choices("121"));

        (changed.Top, changed.Bottom, changed.Shoes, changed.Neck).ShouldBe((0, 4, 1, Neckwear.Scarf));
        farmhand.Wear(new Choices("1")).ShouldBe(usual with { Bottom = 4 });
        farmhand.Wear(new Choices("zzz")).ShouldBe(farmhand.Wear(new Choices(string.Concat(farmhand.Axes.Take(3).Select(axis => "0123456789abcdefghijklmnopqrstuvwxyz"[axis.Options.Count - 1])))), "an option past the last is the last");

        OutfitInfo tee = Wardrobe.Outfits.First(outfit => outfit.Name == "Graphic tee");

        tee.Wear(new Choices("1")).Graphic.ShouldBe(ShirtGraphic.Heart);
        tee.Wear(new Choices("01")).Bottom.ShouldBe(1);
        tee.Wear(Choices.Usual).ShouldBe(tee.Wear(new Choices("000")));

        HairInfo sidePart = Wardrobe.Hairs.First(hair => hair.Name == "Side part");

        sidePart.Wear(new Choices("1")).Mirrored.ShouldBeTrue();
        sidePart.Wear(new Choices("01")).Accessory.ShouldBe(HairAccessory.Headband);
        sidePart.Wear(new Choices("11")).ShouldBe(new HairVariant { Mirrored = true, Accessory = HairAccessory.Headband, Accent = "Headband", Fit = Presentation.Feminine });
        Wardrobe.Hairs.First(hair => hair.Name == "Twin tails").Wear(new Choices("1")).Accent.ShouldBe("Ties", "a clip there keeps the ties as the accent");
    }

    /// <summary>The way choices are written reads back the same, with trailing first options left out, and refuses anything that is not a choice.</summary>
    [Test]
    public void ChoicesAreWrittenAsCharacters()
    {
        new Choices("1200").Text.ShouldBe("12");
        new Choices("1200").ShouldBe(new Choices("12"));
        Choices.Usual.Code.ShouldBe("0");
        new Choices("0").ShouldBe(Choices.Usual);
        new Choices("1a")[1].ShouldBe(10);
        new Choices("1a")[5].ShouldBe(0);
        Choices.Usual.With(2, 35).Text.ShouldBe("00z");
        Choices.Usual.With(2, 35).With(2, 0).ShouldBe(Choices.Usual);
        Choices.TryParse("1z", out Choices read).ShouldBeTrue();
        read.ShouldBe(new Choices("1z"));
        Choices.TryParse("1Z", out _).ShouldBeFalse();
        Choices.TryParse("1-", out _).ShouldBeFalse();
        Choices.TryParse(new string('1', Choices.MaxAxes + 1), out _).ShouldBeFalse();
        Choices.TryParse(null, out _).ShouldBeFalse();
    }

    /// <summary>An option that would not go with what is worn says what it does not go with, and any other does not.</summary>
    [Test]
    public void ARefusalNamesWhatItGoesAgainst()
    {
        OutfitInfo hoodie = Wardrobe.Outfits.First(outfit => outfit.Name == "Hoodie");
        int shoes = hoodie.AxisOf("Shoes");
        int tall = hoodie.Axes[shoes].Options.ToList().FindIndex(option => option.Name == "Tall boots");

        hoodie.Refusal(Choices.Usual, shoes, tall).ShouldBe("Incompatible with Wide trousers");
        hoodie.Refusal(Choices.Usual, shoes, 1).ShouldBeNull();
        hoodie.Refusal(Choices.Usual.With(shoes, tall), 0, 0).ShouldBe("Incompatible with Tall boots", "the axes are refused from either side");
        hoodie.Refusal(Choices.Usual.With(shoes, tall), 0, 1).ShouldBeNull();
        hoodie.Compatible(Choices.Usual.With(shoes, tall).With(0, 1)).ShouldBeTrue();
    }

    /// <summary>A rule can be a pair, a set of options on one side, or a need: an option that goes only with some others.</summary>
    [Test]
    public void RulesCanExcludeAndRequire()
    {
        OutfitInfo made = Wardrobe.Outfits[0] with
        {
            Conflicts =
            [
                Variants.Conflict(Variants.Is("Bottoms", "Shorts", "Rolled up"), Variants.Is("Shoes", "Tall boots", "Sandals")),
                Variants.Conflict(Variants.Is("Neck", "Muffler"), Variants.Not("Shoes", "Boots", "Tall boots")),
            ],
        };
        int shoes = made.AxisOf("Shoes");
        int neck = made.AxisOf("Neck");

        made.Compatible(new Choices("11")).ShouldBeFalse("rolled up trousers with tall boots");
        made.Compatible(new Choices("13")).ShouldBeFalse("rolled up trousers with sandals");
        made.Compatible(new Choices("20")).ShouldBeTrue();
        made.Compatible(Choices.Usual.With(neck, 2).With(shoes, 2)).ShouldBeFalse("a muffler needs boots");
        made.Compatible(Choices.Usual.With(neck, 2)).ShouldBeTrue();
        made.Refusal(Choices.Usual.With(neck, 2), shoes, 4).ShouldBe("Incompatible with Muffler");
        made.Repaired(new Choices("11")).ShouldBe(new Choices("10"), "the later axis goes back to its first option that goes");
        made.Repaired(new Choices("13")).ShouldBe(new Choices("1"));
        made.Valid(made.Repaired(new Choices("1311"))).ShouldBeTrue();
    }

    /// <summary>A code carrying choices that do not go together, or garbage in place of them, is repaired into a look that does, and never into one that cannot be painted.</summary>
    [Test]
    public void ACodeIsRepairedIntoSomethingThatGoesTogether()
    {
        int hoodie = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Hoodie");
        int tall = Wardrobe.Outfits[hoodie].Axes[1].Options.ToList().FindIndex(option => option.Name == "Tall boots");
        Appearance read = Appearance.Parse($"0.0.2.2.0.2.5.1.0.{hoodie}.{new Choices("0").With(1, tall).Code}.5.13.20.0.0")!;

        Appearances.Valid(read).ShouldBeTrue();
        read.OutfitChoices.ShouldBe(Choices.Usual, "the tall boots give way to the first shoes that go with the trousers");

        Random random = new(21);
        string alphabet = "0123456789abcdefghijklmnopqrstuvwxyz";

        for (int attempt = 0; attempt < 400; attempt++)
        {
            string Noise()
                => new([.. Enumerable.Range(0, random.Next(0, Choices.MaxAxes + 1)).Select(_ => alphabet[random.Next(alphabet.Length)])]);

            Appearance? wild = Appearance.Parse($"1.0.2.{random.Next(-3, 40)}.{Noise()}.2.5.1.0.{random.Next(-3, 40)}.{Noise()}.5.13.20.0.0");

            wild.ShouldNotBeNull();
            Appearances.Valid(wild).ShouldBeTrue(wild.Code);
            painter.Paint(wild, "idle").Pixels.Length.ShouldBeGreaterThan(0);
        }

        Appearance.Parse("1.0.2.2.-.2.5.1.0.0.0.5.13.20.0.0").ShouldBeNull();
        Appearance.Parse("1.0.2.2.A.2.5.1.0.0.0.5.13.20.0.0").ShouldBeNull();
        Appearance.Parse("1.0.2.2.000000000.2.5.1.0.0.0.5.13.20.0.0").ShouldBeNull();
        Appearance.Parse("1.0.2.2..2.5.1.0.0..5.13.20.0.0").ShouldNotBeNull();
    }

    /// <summary>Drawing looks by chance, whoever is drawn and whatever is kept, never gives choices that do not go together.</summary>
    [Test]
    public void RandomLooksAlwaysGoTogether()
    {
        for (int seed = 0; seed < 40; seed++)
        {
            Random random = new(seed);
            Appearance look = Appearances.Pleasant(random, []);

            for (int round = 0; round < 25; round++)
            {
                look = Appearances.Reroll(random, look, round % 3 == 0 ? AppearancePart.Body : AppearancePart.None);

                Appearances.Valid(look).ShouldBeTrue(look.Code);
                look.Outfitting.Valid(look.OutfitChoices).ShouldBeTrue(look.Code);
                look.Hairstyle.Valid(look.HairChoices).ShouldBeTrue(look.Code);
                (look.Clothes.Fit & look.Body.Shown).ShouldNotBe(Presentation.None, look.Code);
                (look.Hairdo.Fit & look.Body.Shown).ShouldNotBe(Presentation.None, look.Code);
            }
        }

        foreach (IVariantSet set in AllSets())
        {
            set.Cut(Presentation.Both).ShouldBe(Choices.Usual);
            set.Valid(set.Cut(Presentation.Both, true)).ShouldBeTrue(Name(set));
        }
    }

    /// <summary>Every outfit and hairstyle in its usual way, and with each option on its own, is read back from its code exactly, and paints.</summary>
    [Test]
    public void EveryOptionRoundTripsAndPaints()
    {
        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            foreach (Choices choices in ChoiceCases.Of(Wardrobe.Outfits[outfit]))
            {
                Appearance look = new Appearance { Body = Wardrobe.Outfits[outfit].Fit == Presentation.Feminine ? BodyType.Feminine : BodyType.Masculine, Hair = 0 }.Dressed(outfit) with { OutfitChoices = choices };

                Appearance.Parse(look.Code).ShouldBe(look, look.Code);
                Appearances.Valid(look).ShouldBeTrue(look.Code);
                painter.Paint(look, "idle").Pixels.Any(value => value != 0).ShouldBeTrue(look.Code);
            }
        }

        for (int hair = 0; hair < Wardrobe.Hairs.Count; hair++)
        {
            foreach (Choices choices in ChoiceCases.Of(Wardrobe.Hairs[hair]))
            {
                Appearance look = new Appearance { Hair = hair, HairChoices = choices };

                Appearance.Parse(look.Code).ShouldBe(look, look.Code);
                Appearances.Valid(look).ShouldBeTrue(look.Code);
            }
        }

        string[] words = [.. Wardrobe.Outfits.SelectMany(outfit => outfit.Axes.Select(axis => axis.Name)), .. Wardrobe.Hairs.SelectMany(hair => hair.Axes.Select(axis => axis.Name))];

        words.Distinct().Order().ShouldBe(["Accessory", "Belt", "Bottoms", "Braids", "Design", "Fringe", "Layer", "Legwear", "Length", "Neck", "Ornament", "Parting", "Shoes", "Side", "Sleeves", "Streaks", "Temples", "Ties", "Trim", "Volume", "Wrists"]);
    }

    private bool Exists(string axis, string option)
        => AllSets().Any(other => other.AxisOf(axis) >= 0 && other.Axes[other.AxisOf(axis)].Options.Any(candidate => candidate.Name == option));

    private IEnumerable<IVariantSet> AllSets()
        => [.. Wardrobe.Outfits, .. Wardrobe.Hairs];

    private string Name(IVariantSet set)
        => set is OutfitInfo outfit ? outfit.Name : ((HairInfo)set).Name;
}
