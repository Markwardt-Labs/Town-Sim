namespace Markwardt.TownSim;

/// <summary>Writes contact sheets of the wardrobe and of every animation for looking at when the environment asks for them (ATTIRE_SHEETS names the folder); otherwise it only checks that painting each of them works.</summary>
internal sealed class AttireSheetTests(Node testScene) : TestClass(testScene)
{
    private readonly string folder = System.Environment.GetEnvironmentVariable("ATTIRE_SHEETS") ?? "";
    private readonly string only = System.Environment.GetEnvironmentVariable("ATTIRE_ONLY") ?? "";
    private readonly string looks = System.Environment.GetEnvironmentVariable("ATTIRE_LOOK") ?? "";
    private readonly string animation = System.Environment.GetEnvironmentVariable("ATTIRE_ANIMATION") ?? "idle";
    private readonly int frame = int.TryParse(System.Environment.GetEnvironmentVariable("ATTIRE_FRAME"), out int asked) ? asked : 0;

    private readonly Dictionary<string, string> held = new()
    {
        ["hoe"] = "hoe",
        ["water"] = "watering_can",
        ["axe"] = "axe",
        ["pickaxe"] = "pickaxe",
        ["slash"] = "sword",
        ["thrust"] = "spear",
        ["hammer"] = "war_hammer",
        ["guard"] = "sword",
        ["guard_walk"] = "sword",
        ["charge"] = "sword",
        ["charge_walk"] = "sword",
        ["charge_thrust"] = "spear",
        ["charge_thrust_walk"] = "spear",
        ["net"] = "net",
        ["cast"] = "rod",
        ["wait"] = "rod",
        ["reel"] = "rod",
        ["catch"] = "rod",
        ["roast"] = "skewer_marshmallow",
    };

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

    /// <summary>Every animation on both bodies and as a child is painted, each holding what it is done with, and written out as a strip of its frames when asked.</summary>
    [Test]
    public void AnimationsAreSheeted()
    {
        CharacterPainter painter = new();
        ContactSheet sheet = new();
        int painted = 0;

        List<(string Name, Appearance Look)> shown = [.. Asked().Select((look, at) => ($"look{at + 1}", look))];

        if (shown.Count == 0)
        {
            shown = [("Masculine", Base(BodyType.Masculine)), ("Feminine", Base(BodyType.Feminine)), ("Masculine-child", Base(BodyType.Masculine) with { Child = true })];
        }

        foreach ((string name, Appearance look) in shown)
        {
            foreach (AnimationInfo info in painter.Animations)
            {
                if (!Wanted(info.Name))
                {
                    continue;
                }

                string? tool = held.GetValueOrDefault(info.Name);
                painter.Paint(look, info.Name, null, tool).Frames.ShouldBe(info.Frames, info.Name);
                painted++;

                if (folder.Length > 0)
                {
                    sheet.SaveStrip(Path.Combine(folder, $"anim-{info.Name}-{name}"), look, info.Name, tool);
                }
            }
        }

        painted.ShouldBeGreaterThan(0);
    }

    /// <summary>The looks the environment names by their codes (ATTIRE_LOOK, separated by commas) are painted side by side, and written out when asked.</summary>
    [Test]
    public void LooksAreSheeted()
    {
        ContactSheet sheet = new();

        foreach (Appearance look in Asked())
        {
            sheet.Add(look.Code, look, animation, frame);
        }

        if (sheet.Count > 0)
        {
            Write(sheet, "looks", 3, 24);
        }
    }

    private IReadOnlyList<Appearance> Asked()
        => [.. looks.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(code => Appearance.Parse(code).ShouldNotBeNull(code))];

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
