namespace Markwardt.TownSim;

/// <summary>Writes contact sheets of the wardrobe for looking at when the environment asks for them (ATTIRE_SHEETS names the folder); otherwise it only checks that painting each of them works.</summary>
internal sealed class AttireSheetTests(Node testScene) : TestClass(testScene)
{
    private readonly string folder = System.Environment.GetEnvironmentVariable("ATTIRE_SHEETS") ?? "";
    private readonly string only = System.Environment.GetEnvironmentVariable("ATTIRE_ONLY") ?? "";
    private readonly string animation = System.Environment.GetEnvironmentVariable("ATTIRE_ANIMATION") ?? "idle";
    private readonly int frame = int.TryParse(System.Environment.GetEnvironmentVariable("ATTIRE_FRAME"), out int asked) ? asked : 0;

    /// <summary>Every helmet in every option on both bodies and as a child is painted, and written out when asked.</summary>
    [Test]
    public void HelmetsAreSheeted()
    {
        foreach ((BodyType body, bool child) in new[] { (BodyType.Masculine, false), (BodyType.Feminine, false), (BodyType.Masculine, true) })
        {
            ContactSheet sheet = new();

            for (int helmet = 1; helmet < Wardrobe.Helmets.Count; helmet++)
            {
                foreach (Choices choices in ChoiceCases.Of(Wardrobe.Helmets[helmet]))
                {
                    Appearance look = Base(body) with { Child = child, Helmet = helmet, HelmetChoices = choices, Outfit = 40, OutfitChoices = Choices.Usual };
                    sheet.Add($"{Wardrobe.Helmets[helmet].Name} {Delta(Wardrobe.Helmets[helmet], choices)}", look, animation, frame);
                }
            }

            sheet.Count.ShouldBeGreaterThan(0);
            Write(sheet, $"helmets-{body}{(child ? "-child" : "")}", 4, 24);
        }
    }

    /// <summary>Every outfit with each option of each axis on its own, on both bodies, is painted, and written out when asked.</summary>
    [Test]
    public void OutfitsAreSheeted()
    {
        int painted = 0;

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
            {
                OutfitInfo info = Wardrobe.Outfits[outfit];

                if (!Wanted(info.Name) || (info.Fit & body.Shown) == Presentation.None)
                {
                    continue;
                }

                ContactSheet sheet = new();

                foreach (Choices choices in ChoiceCases.Of(info))
                {
                    sheet.Add(Delta(info, choices), Base(body) with { Outfit = outfit, OutfitChoices = choices }, animation, frame);
                    painted++;
                }

                Write(sheet, $"outfit-{outfit:00}-{info.Name.Replace(' ', '_')}-{body}", 4, 24);
            }
        }

        painted.ShouldBeGreaterThan(0);
    }

    /// <summary>Every hairstyle with each option of each axis on its own, on both bodies, is painted, and written out when asked.</summary>
    [Test]
    public void HairsAreSheeted()
    {
        int painted = 0;

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            for (int hair = 0; hair < Wardrobe.Hairs.Count; hair++)
            {
                HairInfo info = Wardrobe.Hairs[hair];

                if (!Wanted(info.Name) || (info.Fit & body.Shown) == Presentation.None)
                {
                    continue;
                }

                ContactSheet sheet = new();

                foreach (Choices choices in ChoiceCases.Of(info))
                {
                    sheet.Add(Delta(info, choices), Base(body) with { Hair = hair, HairChoices = choices }, animation, frame);
                    painted++;
                }

                Write(sheet, $"hair-{hair:00}-{info.Name.Replace(' ', '_')}-{body}", 4, 24);
            }
        }

        painted.ShouldBeGreaterThan(0);
    }

    /// <summary>The three default attires of a new character on both bodies, and of random ones, are painted, and written out when asked.</summary>
    [Test]
    public void AttiresAreSheeted()
    {
        Random random = new(3);

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            ContactSheet sheet = new();
            List<Attires> made = [Attires.Dressed(Appearances.Plain with { Body = body })];
            made.AddRange(Enumerable.Range(0, 7).Select(_ => Appearances.Reroll(random, Attires.Dressed(Appearances.Plain with { Body = body }), AppearancePart.Body)));

            for (int at = 0; at < made.Count; at++)
            {
                foreach (AttireKind kind in Enum.GetValues<AttireKind>())
                {
                    sheet.Add($"{at} {kind}", made[at].Worn(kind, kind == AttireKind.Combat), animation, frame);
                }
            }

            Write(sheet, $"attires-{body}", 3, 24);
        }
    }

    /// <summary>The three attires of every villager are painted, and written out when asked.</summary>
    [Test]
    public void VillagersAreSheeted()
    {
        TestServices services = new();
        ContactSheet sheet = new();

        foreach (VillagerInfo info in services.Catalog.Villagers)
        {
            foreach (AttireKind kind in Enum.GetValues<AttireKind>())
            {
                sheet.Add($"{info.Id} {kind}", info.Attires.Worn(kind, kind == AttireKind.Combat), animation, frame);
            }
        }

        sheet.Count.ShouldBe(services.Catalog.Villagers.Count * 3);
        Write(sheet, "villagers", 3, 18);
    }

    private bool Wanted(string name)
        => only.Length == 0 || only.Split(',').Any(part => part.Equals(name, StringComparison.OrdinalIgnoreCase));

    private void Write(ContactSheet sheet, string name, int columns, int perImage)
    {
        if (folder.Length > 0)
        {
            sheet.Save(Path.Combine(folder, name), columns, 3, perImage);
        }
    }

    private Appearance Base(BodyType body)
        => new() { Body = body, Skin = 2, Eyes = 3, Hair = body == BodyType.Masculine ? 2 : 10, HairColor = 3, Beard = 0, Outfit = 24, OutfitChoices = Choices.Usual };

    private string Delta(IVariantSet set, Choices choices)
    {
        string[] changed = [.. Enumerable.Range(0, set.Axes.Count).Where(axis => choices[axis] != 0).Select(axis => $"{set.Axes[axis].Name}={set.Picked(axis, choices).Name}")];
        return changed.Length == 0 ? "usual" : string.Join(" ", changed);
    }
}
