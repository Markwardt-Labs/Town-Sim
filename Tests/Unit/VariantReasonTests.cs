namespace Markwardt.TownSim;

/// <summary>Tests of what is said of the options an axis holds back, and of what shows when a piece that hides another is hidden itself.</summary>
internal sealed class VariantReasonTests(Node testScene) : TestClass(testScene)
{
    private readonly OutfitInfo farmhand = Wardrobe.Outfits.First(outfit => outfit.Name == "Farmhand");

    /// <summary>An option in the way of two things is named once, under the one that holds back the most, so that two rules give two lines however their options overlap, in the order of the options.</summary>
    [Test]
    public void AnOptionIsNamedUnderOneReason()
    {
        OutfitInfo made = farmhand with
        {
            Conflicts =
            [
                Variants.Conflict(Variants.Is("Design", "Stripes", "Plaid", "Dots"), Variants.Is("Sleeves", "None")),
                Variants.Conflict(Variants.Is("Design", "Plaid", "Patches"), Variants.Is("Layer", "Vest")),
            ],
        };
        int design = made.AxisOf("Design");
        Choices worn = Choices.Usual.With(made.AxisOf("Sleeves"), Named(made, "Sleeves", "None")).With(made.AxisOf("Layer"), Named(made, "Layer", "Vest"));

        made.Withheld(worn, design, Presentation.Both).ShouldBe("Incompatible with no sleeves: Stripes, Plaid, Dots\nIncompatible with Vest: Patches");
        made.Refusal(worn, design, Named(made, "Design", "Plaid")).ShouldBe("Incompatible with no sleeves and Vest", "asked of one option, everything in its way is still said");
        made.Open(worn, design, Presentation.Both).Select(option => made.Axes[design].Options[option].Name).Intersect(["Stripes", "Plaid", "Patches", "Dots"]).ShouldBeEmpty();
    }

    /// <summary>What cannot be worn at all is said rather than what would only hide it, and the options a piece hides have a line of their own.</summary>
    [Test]
    public void WhatIsRefusedIsNotAlsoSaidToBeHidden()
    {
        OutfitInfo made = farmhand with
        {
            Conflicts =
            [
                Variants.Conflict(Variants.Is("Design", "Stripes"), Variants.Is("Sleeves", "None")),
                Variants.Hides(Variants.Is("Design", "Stripes", "Dots"), Variants.Is("Layer", "Poncho")),
            ],
        };
        Choices worn = Choices.Usual.With(made.AxisOf("Sleeves"), Named(made, "Sleeves", "None")).With(made.AxisOf("Layer"), Named(made, "Layer", "Poncho"));

        made.Withheld(worn, made.AxisOf("Design"), Presentation.Both).ShouldBe("Incompatible with no sleeves: Stripes\nHidden by Poncho: Dots");
    }

    /// <summary>A piece that is itself hidden hides nothing: what it would hide shows, is offered and has nothing said against it, until what hides the piece is taken off.</summary>
    [Test]
    public void AHiddenPieceHidesNothing()
    {
        OutfitInfo made = farmhand with
        {
            Conflicts =
            [
                Variants.Hides(Variants.Is("Wrists", "Bracelet"), Variants.Is("Sleeves", "Long")),
                Variants.Hides(Variants.Is("Sleeves", "Long"), Variants.Is("Layer", "Poncho")),
            ],
        };
        int wrists = made.AxisOf("Wrists");
        int sleeves = made.AxisOf("Sleeves");
        int layer = made.AxisOf("Layer");
        int bracelet = Named(made, "Wrists", "Bracelet");
        Choices sleeved = Choices.Usual.With(sleeves, Named(made, "Sleeves", "Long")).With(wrists, bracelet);
        Choices covered = sleeved.With(layer, Named(made, "Layer", "Poncho"));

        made.Seen(sleeved).ShouldBe(sleeved.With(wrists, 0), "long sleeves that show hide the bracelet");
        made.Refusal(sleeved, wrists, bracelet).ShouldBe("Hidden by Long sleeves");
        made.Open(sleeved.With(wrists, 0), wrists, Presentation.Both).ShouldNotContain(bracelet);

        made.Seen(covered).ShouldBe(covered.With(sleeves, 0), "under the poncho the sleeves are the usual ones, which hide nothing");
        made.Refusal(covered, wrists, bracelet).ShouldBeNull();
        made.Refusal(covered, sleeves, covered[sleeves]).ShouldBe("Hidden by Poncho");
        made.Withheld(covered, wrists, Presentation.Both).ShouldBeEmpty();
        made.Open(covered.With(wrists, 0), wrists, Presentation.Both).ShouldContain(bracelet);
    }

    /// <summary>On the hairstyles as they are, tips are offered and drawn on a tail tied from hair cut short, whose length the tail hides.</summary>
    [Test]
    public void TipsShowOnATailOfShortHair()
    {
        HairInfo hair = Wardrobe.Hairs.First(info => info.Name == "Long straight");
        int length = hair.AxisOf("Length");
        int ties = hair.AxisOf("Ties");
        int streaks = hair.AxisOf("Streaks");
        int tips = Named(hair, "Streaks", "Accent tips");
        Choices cut = Choices.Usual.With(length, Named(hair, "Length", "Short")).With(streaks, tips);
        Choices tied = cut.With(ties, Named(hair, "Ties", "High ponytail"));

        hair.Seen(cut).ShouldBe(cut.With(streaks, 0));
        hair.Seen(tied).ShouldBe(tied.With(length, 0));
        hair.Open(tied.With(streaks, 0), streaks, Presentation.Both).ShouldContain(tips);
        hair.Withheld(tied, streaks, Presentation.Both).ShouldBeEmpty();
    }

    private int Named(IVariantSet set, string axis, string option)
        => set.Axes[set.AxisOf(axis)].Options.ToList().FindIndex(found => found.Name == option);
}
