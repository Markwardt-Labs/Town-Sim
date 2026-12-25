namespace Markwardt.TownSim;

/// <summary>Tests of the appearance model: its code, how it is saved and sent, and the looks the game makes for newcomers, children and travellers.</summary>
internal sealed class AppearanceTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>A look from another machine that the wardrobe does not have is replaced by a made one, never stored.</summary>
    [Test]
    public void AnImpossibleLookIsNotKept()
    {
        TestGame game = new();
        Appearance odd = Appearances.Starting with { Skin = 999 };

        PlayerState joined = game.Simulation.Join("Odd", look: odd);
        Appearances.Valid(joined.Appearance).ShouldBeTrue();

        PlayerState fine = game.Simulation.Join("Fine", look: Appearances.Starting with { Child = true });
        fine.Appearance.Child.ShouldBeFalse();
    }

    /// <summary>A model server that is not a web address falls back to the usual one.</summary>
    [Test]
    public void ABadModelServerIsReplaced()
    {
        new AiSettings { LocalServer = "" }.LocalServer.ShouldBe("http://localhost:11434/v1");
        new AiSettings { LocalModel = "  " }.LocalModel.ShouldBe("qwen3:14b");
        new AiSettings { LocalServer = "not an address" }.LocalServer.ShouldBe("http://localhost:11434/v1");
        new AiSettings { LocalServer = "file:///etc" }.LocalServer.ShouldBe("http://localhost:11434/v1");
        new AiSettings { LocalServer = "http://models:1/v1" }.LocalServer.ShouldBe("http://models:1/v1");
    }

    /// <summary>An appearance is read back from its code, whatever it is.</summary>
    [Test]
    public void TheCodeRoundTrips()
    {
        Random random = new(5);
        List<Appearance> looks = [.. Appearances.Farmers, .. Enumerable.Range(0, 60).Select(_ => Appearances.Pleasant(random, [])), new Appearance { Child = true }];

        foreach (Appearance look in looks)
        {
            Appearance.Parse(look.Code).ShouldBe(look);
        }
    }

    /// <summary>A code that is not one is refused, and one that is out of range is brought inside the wardrobe.</summary>
    [Test]
    public void ACodeIsClamped()
    {
        Appearance.Parse(null).ShouldBeNull();
        Appearance.Parse("").ShouldBeNull();
        Appearance.Parse("hello").ShouldBeNull();
        Appearance.Parse("1.2.3").ShouldBeNull();
        Appearance.Parse(string.Join('.', Enumerable.Repeat("x", 16))).ShouldBeNull();
        Appearance.Parse(string.Join('.', Enumerable.Repeat("9999999999999", 16))).ShouldBeNull();
        Appearance.Parse(string.Join('.', Enumerable.Repeat("1", 15))).ShouldBeNull();

        Appearance.Parse(string.Join('.', Enumerable.Repeat("-5", 16))).ShouldBeNull("a choice is never negative");

        string[] big = [.. Enumerable.Repeat("999", 16)];
        string[] low = [.. Enumerable.Repeat("-5", 16)];
        big[4] = big[10] = big[15] = "zzzzzzzz";
        low[4] = low[10] = low[15] = "0";
        Appearance huge = Appearance.Parse(string.Join('.', big))!;
        Appearance negative = Appearance.Parse(string.Join('.', low))!;

        Appearances.Valid(huge).ShouldBeTrue();
        Appearances.Valid(negative).ShouldBeTrue();
        huge.Outfit.ShouldBe(Wardrobe.Outfits.Count - 1);
        OutfitInfo lastOutfit = Wardrobe.Outfits[^1];
        HairInfo lastHair = Wardrobe.Hairs[^1];
        huge.OutfitChoices.Text.Length.ShouldBeLessThanOrEqualTo(lastOutfit.Axes.Count, "axes there are not are dropped");
        huge.HairChoices.Text.Length.ShouldBeLessThanOrEqualTo(lastHair.Axes.Count);
        Enumerable.Range(0, lastOutfit.Axes.Count).ShouldAllBe(axis => huge.OutfitChoices[axis] == lastOutfit.Axes[axis].Options.Count - 1 || huge.OutfitChoices[axis] == 0, "each axis is brought to its last option, or back to its first by a conflict");
        Enumerable.Range(0, lastHair.Axes.Count).ShouldAllBe(axis => huge.HairChoices[axis] == lastHair.Axes[axis].Options.Count - 1 || huge.HairChoices[axis] == 0);
        huge.Body.ShouldBe(BodyType.Feminine);
        negative.Skin.ShouldBe(0);
        negative.Body.ShouldBe(BodyType.Masculine);
    }

    /// <summary>Every part of the code lands in its own place.</summary>
    [Test]
    public void EveryPartIsRead()
    {
        Appearance read = Appearance.Parse("1.1.4.9.2.6.7.3.1.11.1.8.9.10.0.0")!;

        read.ShouldBe(new Appearance { Body = BodyType.Feminine, Child = true, Skin = 4, Hair = 9, HairChoices = new("2"), HairColor = 6, HairAccent = 7, Eyes = 3, Beard = 1, Outfit = 11, OutfitChoices = new("1"), OutfitColor = 8, OutfitColor2 = 9, OutfitColor3 = 10 });
        read.Code.ShouldBe("1.1.4.9.2.6.7.3.1.11.1.8.9.10.0.0");
        Appearance.Parse("0.0.2.9.0.6.7.3.1.11.0.8.9.10.0.0")!.Code.ShouldBe("0.0.2.9.0.6.7.3.1.11.0.8.9.10.0.0", "the usual choices are written as a 0");
    }

    /// <summary>An appearance is a short string in a save and in every message.</summary>
    [Test]
    public void ItIsWrittenAsItsCode()
    {
        Attires look = Attires.Dressed(Appearances.Farmer(3));
        PlayerState player = new() { Id = "ada", Attires = look };

        string written = services.Json.Write(player);
        PlayerState read = services.Json.Read<PlayerState>(written);

        written.ShouldContain($"\"Attires\":\"{look.Code}\"");
        read.Attires.ShouldBe(look);
        read.Dressed.ShouldBeTrue();
        services.Json.Read<PlayerState>("{\"Id\":\"ada\"}").Dressed.ShouldBeFalse();
        services.Json.Read<PlayerState>("{\"Id\":\"ada\",\"Attires\":\"nonsense\"}").Attires.ShouldBe(Attires.Dressed(Appearances.Plain));
    }

    /// <summary>A look travels with a traveller at the supper, in the greeting and in a player's update.</summary>
    [Test]
    public void ItSurvivesTheWire()
    {
        Appearance look = Appearances.Farmer(6);
        Attires dressed = Attires.Dressed(look);
        DinerState diner = new() { Id = 2, Sprite = "char_pilgrim", Appearance = look };
        NetMessage joining = new() { Version = "v", Name = "Bo", Key = "k", Look = dressed };
        NetMessage update = new() { Player = new PlayerState { Id = "bo", Attires = dressed } };
        GameState table = new();
        table.Supper.Diners.Add(diner);
        NetMessage whole = new() { State = table };

        services.Wire.Unpack(services.Wire.Pack(joining), 16384)!.Look.ShouldBe(dressed);
        services.Wire.Unpack(services.Wire.Pack(update), 16384)!.Player!.Appearance.ShouldBe(look);
        services.Wire.Unpack(services.Wire.Pack(whole), 1_000_000)!.State!.Supper.Diners.Single().Appearance.ShouldBe(look);
    }

    /// <summary>The eight looks of old are eight different valid appearances.</summary>
    [Test]
    public void TheOldLooksAreKept()
    {
        Appearances.Farmers.Count.ShouldBe(8);
        Appearances.Farmers.ShouldAllBe(look => Appearances.Valid(look) && !look.Child);
        Appearances.Farmers.Select(look => look.Code).Distinct().Count().ShouldBe(8);
        Appearances.Farmer(-4).ShouldBe(Appearances.Farmers[0]);
        Appearances.Farmer(99).ShouldBe(Appearances.Farmers[7]);
    }

    /// <summary>A newcomer is a random grown person of masculine or feminine build in the starting outfit, unlike the others.</summary>
    [Test]
    public void ANewcomerIsARandomPersonInTheStartingClothes()
    {
        Random random = new(11);
        List<Appearance> worn = [];

        for (int number = 0; number < 120; number++)
        {
            Appearance made = Appearances.Pleasant(random, worn);

            Appearances.Valid(made).ShouldBeTrue();
            made.Child.ShouldBeFalse();
            new[] { BodyType.Masculine, BodyType.Feminine }.ShouldContain(made.Body);
            made.Outfitting.Name.ShouldBe("Farmhand");
            made.OutfitChoices.ShouldBe(Choices.Usual);
            Wardrobe.ClothColors[made.OutfitColor].ShouldBe("3a4aa4");
            Wardrobe.ClothColors[made.OutfitColor2].ShouldBe("1e1a28");
            Wardrobe.ClothColors[made.OutfitColor3].ShouldBe("5e381e");
            made.Beard.ShouldBe(0);
            worn.Any(other => other.Skin == made.Skin && other.Hair == made.Hair && other.HairColor == made.HairColor).ShouldBeFalse();
            worn.Add(made);
        }

        worn.Select(look => look.Body).Distinct().Count().ShouldBe(2);
        worn.Select(look => look.Skin).Distinct().Count().ShouldBe(Wardrobe.SkinTones.Count);
        worn.Select(look => look.Eyes).Distinct().Count().ShouldBe(Wardrobe.EyeColors.Count);
    }

    /// <summary>Drawing a look again keeps the parts locked and nothing else.</summary>
    [Test]
    public void RerollingKeepsWhatIsLocked()
    {
        Random random = new(8);
        Appearance outfit = new() { Outfit = 9, OutfitChoices = new("1"), OutfitColor = 5, OutfitColor2 = 9, OutfitColor3 = 1, Beard = 3 };
        AppearancePart clothes = AppearancePart.Outfit | AppearancePart.OutfitColor | AppearancePart.OutfitColor2 | AppearancePart.OutfitColor3 | AppearancePart.Beard;

        for (int count = 0; count < 100; count++)
        {
            Appearance made = Appearances.Reroll(random, outfit, clothes);

            made.ShouldBe(outfit with { Body = made.Body, Skin = made.Skin, Hair = made.Hair, HairChoices = made.HairChoices, HairColor = made.HairColor, HairAccent = made.HairAccent, Eyes = made.Eyes });
        }

        Appearance all = Appearances.Starting with { Skin = 3, Hair = 9, HairChoices = new("2"), HairColor = 2, HairAccent = 4, Eyes = 1 };
        AppearancePart everything = Enum.GetValues<AppearancePart>().Aggregate(AppearancePart.None, (sum, part) => sum | part);
        Appearances.Reroll(random, all, everything).ShouldBe(all);
    }

    /// <summary>With the body free, drawing a look again picks either body type.</summary>
    [Test]
    public void RerollingDrawsEitherBodyUnlessItIsLocked()
    {
        Random random = new(3);
        Appearance first = Appearances.Starting;

        Enumerable.Range(0, 100).Select(_ => Appearances.Reroll(random, first).Body).Distinct().Count().ShouldBe(2);
        Enumerable.Range(0, 100).Select(_ => Appearances.Reroll(random, first, AppearancePart.Body).Body).ShouldAllBe(body => body == first.Body);
    }

    /// <summary>A locked feminine body is drawn no facial hair and only feminine hairstyles, hair options, outfits and outfit options.</summary>
    [Test]
    public void ALockedFeminineBodyIsDrawnFeminine()
    {
        Random random = new(11);
        Appearance first = Appearances.Starting with { Body = BodyType.Feminine };
        List<Appearance> made = [.. Enumerable.Range(0, 800).Select(_ => Appearances.Reroll(random, first, AppearancePart.Body))];

        made.ShouldAllBe(look => look.Body == BodyType.Feminine && look.Beard == 0 && Appearances.Valid(look));
        made.All(look => look.Hairstyle.Fit.HasFlag(Presentation.Feminine) && look.Hairdo.Fit.HasFlag(Presentation.Feminine)).ShouldBeTrue();
        made.All(look => look.Outfitting.Fit.HasFlag(Presentation.Feminine) && look.Clothes.Fit.HasFlag(Presentation.Feminine)).ShouldBeTrue();
        made.Select(look => look.Hair).Distinct().Count().ShouldBeGreaterThan(8);
        made.Select(look => look.Hairdo.Accessory).Distinct().Count().ShouldBeGreaterThan(3);
    }

    /// <summary>A locked masculine body is drawn no bows, clips, flowers or other hair accessories but the neutral ones (bandana, goggles, headphones, cat ears, a leaf, feather or hair stick), skirts or pinks, purples and cyans in its hair or clothes.</summary>
    [Test]
    public void ALockedMasculineBodyIsDrawnMasculine()
    {
        Random random = new(12);
        Appearance first = Appearances.Starting;
        List<Appearance> made = [.. Enumerable.Range(0, 800).Select(_ => Appearances.Reroll(random, first, AppearancePart.Body))];

        made.ShouldAllBe(look => look.Body == BodyType.Masculine && Appearances.Valid(look));
        made.Where(look => !(look.Hairstyle.Fit.HasFlag(Presentation.Masculine) && look.Hairdo.Fit.HasFlag(Presentation.Masculine) && look.Hairdo.Accessory is HairAccessory.None or HairAccessory.Bandana or HairAccessory.Goggles or HairAccessory.Headphones or HairAccessory.CatEars or HairAccessory.Glasses && look.Hairdo.Ornament is HairAccessory.None or HairAccessory.Leaf or HairAccessory.Feather or HairAccessory.HairStick)).Select(look => look.Code).ShouldBeEmpty();
        made.All(look => look.Outfitting.Fit.HasFlag(Presentation.Masculine) && look.Clothes.Fit.HasFlag(Presentation.Masculine) && look.Clothes.Bottom is not (2 or 3 or 7)).ShouldBeTrue();
        made.ShouldAllBe(look => !Wardrobe.FeminineHairColors.Contains(look.HairColor));
        made.ShouldAllBe(look => !Wardrobe.FeminineClothColors.Contains(look.HairAccent) && !Wardrobe.FeminineClothColors.Contains(look.OutfitColor) && !Wardrobe.FeminineClothColors.Contains(look.OutfitColor2) && !Wardrobe.FeminineClothColors.Contains(look.OutfitColor3));
        made.Select(look => look.Beard).Distinct().Count().ShouldBeGreaterThan(2);
    }

    /// <summary>However the look is drawn, with the body drawn too or taken from a child's parents, nothing outside what suits the body shows: no facial hair, hair, outfits or colors of the other body type.</summary>
    [Test]
    public void EveryLookDrawnSuitsItsBody()
    {
        Random random = new(14);
        List<Appearance> made = [.. Enumerable.Range(0, 1500).Select(_ => Appearances.Reroll(random, Appearances.Starting)), .. Enumerable.Range(0, 600).Select(_ => Appearances.Pleasant(random, [])), .. Enumerable.Range(0, 600).Select(_ => Appearances.Reroll(random, Appearances.Starting with { Body = BodyType.Feminine }, AppearancePart.Body))];
        Appearance[] parents = [.. Appearances.Farmers, Appearances.Starting with { HairColor = 15 }, Appearances.Starting with { Body = BodyType.Feminine, HairColor = 15 }];

        foreach (bool girl in (bool[])[false, true])
        {
            for (int id = 0; id < 60; id++)
            {
                made.Add(Appearances.Child(girl, parents[id % parents.Length], parents[(id / 2) % parents.Length], id));
            }
        }

        made.Count.ShouldBeGreaterThan(2000);

        foreach (Appearance look in made)
        {
            Presentation shown = look.Body.Shown;
            string text = look.Code;

            Appearances.Valid(look).ShouldBeTrue(text);
            (look.Hairstyle.Fit & shown).ShouldNotBe(Presentation.None, text);
            (look.Hairdo.Fit & shown).ShouldNotBe(Presentation.None, text);
            (look.Outfitting.Fit & shown).ShouldNotBe(Presentation.None, text);
            (look.Clothes.Fit & shown).ShouldNotBe(Presentation.None, text);

            if (look.Body == BodyType.Feminine)
            {
                look.Beard.ShouldBe(0, text);
            }
            else
            {
                look.Hairdo.Accessory.ShouldBeOneOf([HairAccessory.None, HairAccessory.Bandana, HairAccessory.Goggles, HairAccessory.Headphones, HairAccessory.CatEars, HairAccessory.Glasses], text);
                look.Hairdo.Ornament.ShouldBeOneOf([HairAccessory.None, HairAccessory.Leaf, HairAccessory.Feather, HairAccessory.HairStick], text);
                Wardrobe.FeminineHairColors.ShouldNotContain(look.HairColor, text);
                Wardrobe.FeminineClothColors.ShouldNotContain(look.OutfitColor, text);
                Wardrobe.FeminineClothColors.ShouldNotContain(look.OutfitColor2, text);
                Wardrobe.FeminineClothColors.ShouldNotContain(look.OutfitColor3, text);
                Wardrobe.FeminineClothColors.ShouldNotContain(look.HairAccent, text);
            }
        }
    }

    /// <summary>With any body allowed, things for the other body are drawn too, and matching such attires leaves only what suits the body, after which matching again changes nothing.</summary>
    [Test]
    public void MatchingMakesAnyLookSuitItsBody()
    {
        Random random = new(15);
        Attires first = Attires.Dressed(Appearances.Starting);
        List<Attires> drawn = [.. Enumerable.Range(0, 300).Select(_ => Appearances.Reroll(random, first, anyBody: true))];

        drawn.Any(attires => attires.Warm.Body == BodyType.Feminine && attires.Warm.Beard > 0).ShouldBeTrue();
        drawn.Any(attires => attires.Warm.Body == BodyType.Masculine && !attires.Warm.Outfitting.Fit.HasFlag(Presentation.Masculine)).ShouldBeTrue();

        foreach (Attires attires in drawn)
        {
            Attires matched = attires.Matched();
            string text = attires.Code;

            Appearances.Valid(attires).ShouldBeTrue(text);
            Appearances.Valid(matched).ShouldBeTrue(text);
            matched.Matched().ShouldBe(matched, text);

            foreach (Appearance look in (Appearance[])[matched.Warm, matched.Cold, matched.Combat])
            {
                Presentation shown = look.Body.Shown;
                (look.Hairstyle.Fit & shown).ShouldNotBe(Presentation.None, text);
                (look.Hairdo.Fit & shown).ShouldNotBe(Presentation.None, text);
                (look.Outfitting.Fit & shown).ShouldNotBe(Presentation.None, text);
                (look.Clothes.Fit & shown).ShouldNotBe(Presentation.None, text);
                (look.Body == BodyType.Feminine ? look.Beard == 0 : !Wardrobe.FeminineClothColors.Contains(look.OutfitColor) && !Wardrobe.FeminineHairColors.Contains(look.HairColor)).ShouldBeTrue(text);
            }
        }
    }

    /// <summary>The rules of a locked body never touch a part that is locked itself.</summary>
    [Test]
    public void TheRulesOfALockedBodyLeaveLockedPartsAlone()
    {
        Random random = new(13);
        Appearance first = Appearances.Starting with { Body = BodyType.Feminine, Hair = 9, HairChoices = new("2"), Beard = 3, Outfit = 7, OutfitChoices = new("1"), HairColor = 15, OutfitColor = 16 };
        AppearancePart keeps = AppearancePart.Body | AppearancePart.Hair | AppearancePart.Outfit | AppearancePart.Beard | AppearancePart.HairColor | AppearancePart.OutfitColor;
        Appearance masculine = first with { Body = BodyType.Masculine };

        Enumerable.Range(0, 100).Select(_ => Appearances.Reroll(random, masculine, keeps)).ShouldAllBe(look => look.Hair == 9 && look.HairChoices == new Choices("2") && look.Beard == 3 && look.Outfit == 7 && look.OutfitChoices == new Choices("1") && look.HairColor == 15 && look.OutfitColor == 16);
    }

    /// <summary>Drawing a look again with nothing locked changes every part of it, but never with two of the outfit's colours alike.</summary>
    [Test]
    public void RerollingChangesEverything()
    {
        Random random = new(5);
        Appearance first = Appearances.Starting;
        List<Appearance> made = [.. Enumerable.Range(0, 7000).Select(_ => Appearances.Reroll(random, first))];

        made.ShouldAllBe(look => Appearances.Valid(look));
        made.ShouldAllBe(look => look.OutfitColor2 != look.OutfitColor && look.OutfitColor3 != look.OutfitColor && look.OutfitColor3 != look.OutfitColor2);
        made.Select(look => look.Body).Distinct().Count().ShouldBe(Wardrobe.Bodies.Count);
        made.Select(look => look.Outfit).Distinct().Count().ShouldBe(Wardrobe.Outfits.Count);
        made.Select(look => look.Hair).Distinct().Count().ShouldBe(Wardrobe.Hairs.Count);
        made.Select(look => (look.Outfit, look.OutfitChoices)).Distinct().Count().ShouldBeGreaterThan(3500);
        // An option that goes with only one or two options of other axes (gladiators and bloomers) is rare in a draw of this size, so what the looks lack is drawn for on its own outfit.
        bool Reached(int outfit, int axis, int option)
            => new[] { Presentation.Feminine, Presentation.Masculine }.Any(shown => Wardrobe.Outfits[outfit].Matches(shown) && Enumerable.Range(0, 400).Any(_ => Wardrobe.Outfits[outfit].Drawn(random, shown, 0)[axis] == option));

        List<string> unseen = [.. Enumerable.Range(0, Wardrobe.Outfits.Count).SelectMany(outfit => Enumerable.Range(0, Wardrobe.Outfits[outfit].Axes.Count).SelectMany(axis => Enumerable.Range(0, Wardrobe.Outfits[outfit].Axes[axis].Options.Count).Where(option => !made.Any(look => look.Outfit == outfit && look.OutfitChoices[axis] == option) && !Reached(outfit, axis, option)).Select(option => $"{Wardrobe.Outfits[outfit].Name} {Wardrobe.Outfits[outfit].Axes[axis].Name} {Wardrobe.Outfits[outfit].Axes[axis].Options[option].Name}")))];
        unseen.ShouldBeEmpty(string.Join(", ", unseen));
        made.Select(look => look.Beard).Distinct().Count().ShouldBe(Wardrobe.Beards.Count);
        made.Select(look => look.OutfitColor3).Distinct().Count().ShouldBe(Wardrobe.ClothColors.Count);
        made.Select(look => look.HairAccent).Distinct().Count().ShouldBe(Wardrobe.ClothColors.Count);
        made.Where(look => look.Hairstyle.Axes.Count > 0).Count(look => look.HairChoices == Choices.Usual).ShouldBeGreaterThan(made.Count(look => look.Hairstyle.Axes.Count > 0) / 2, "most wear their hair the usual way");
        made.Count(look => look.Beard == 0).ShouldBeGreaterThan(made.Count / 2, "most people have no facial hair");
    }

    /// <summary>A newcomer's look is the same for the same chance, so a game can be played again.</summary>
    [Test]
    public void ALookIsDeterministicForAChance()
    {
        Appearances.Pleasant(new Random(3), []).ShouldBe(Appearances.Pleasant(new Random(3), []));
    }

    /// <summary>A child looks like the two they came from, small and in a child's outfit, with a girl's or boy's build.</summary>
    [Test]
    public void AChildTakesAfterTheirParents()
    {
        Appearance mother = new() { Skin = 6, HairColor = 1, Eyes = 4, Body = BodyType.Feminine };
        Appearance father = new() { Skin = 2, HairColor = 9, Eyes = 3, Body = BodyType.Masculine };

        foreach (int id in Enumerable.Range(0, 24))
        {
            bool girl = id % 2 == 1;
            Appearance child = Appearances.Child(girl, mother, father, id);

            Appearances.Valid(child).ShouldBeTrue();
            child.Child.ShouldBeTrue();
            child.Body.ShouldBe(girl ? BodyType.Feminine : BodyType.Masculine);
            child.Skin.ShouldBeInRange(2, 6);
            new[] { 1, 9 }.ShouldContain(child.HairColor);
            new[] { 4, 3 }.ShouldContain(child.Eyes);
            Appearances.Child(girl, mother, father, id).ShouldBe(child);
        }

        Appearances.Child(true, new Appearance { Body = BodyType.Masculine }, null, 3).Body.ShouldBe(BodyType.Feminine);
        Appearances.Child(false, new Appearance { Body = BodyType.Feminine }, null, 3).Body.ShouldBe(BodyType.Masculine);
        Appearances.Child(false, mother, null, 3).Skin.ShouldBeInRange(6, 7);
        Enumerable.Range(0, 24).Select(id => Appearances.Child(false, mother, father, id).Code).Distinct().Count().ShouldBeGreaterThan(6);
    }

    /// <summary>A child wears one of the outfits and hairstyles drawn for children, the way they were drawn: a warm outfit in options the warm attire offers and none of them hidden, twelve outfits and seven hairstyles for a boy and for a girl, so that eighty-four children in a row all differ. Neither of an outfit's first two colours is a brown, the maroon or the dusty pink: a child has the skin of their parents, and trousers of its colour look like none.</summary>
    [Test]
    public void AChildIsDressedAsAChild()
    {
        Appearance parent = Appearances.Starting;
        int[] flesh = [17, 18, 19, 20, 22];

        foreach (bool girl in (bool[])[false, true])
        {
            List<Appearance> made = [.. Enumerable.Range(0, 84).Select(id => Appearances.Child(girl, parent, null, id))];

            foreach (Appearance child in made)
            {
                OutfitInfo outfit = child.Outfitting;
                HairInfo hair = child.Hairstyle;
                string text = child.Code;

                outfit.Concepts.HasFlag(AttireConcepts.Warm).ShouldBeTrue(text);
                outfit.Valid(child.OutfitChoices, AttireConcepts.Warm).ShouldBeTrue(text);
                hair.Valid(child.HairChoices, AttireConcepts.Warm).ShouldBeTrue(text);
                outfit.Seen(child.OutfitChoices).Text.ShouldBe(child.OutfitChoices.Text, text);
                hair.Seen(child.HairChoices).Text.ShouldBe(child.HairChoices.Text, text);
                child.OutfitColor2.ShouldNotBe(child.OutfitColor, text);
                flesh.ShouldNotContain(child.OutfitColor, text);
                flesh.ShouldNotContain(child.OutfitColor2, text);
            }

            made.Select(child => (child.Outfit, child.OutfitChoices.Text)).Distinct().Count().ShouldBe(12);
            made.Select(child => (child.Hair, child.HairChoices.Text)).Distinct().Count().ShouldBe(7);
            made.Select(child => (child.Outfit, child.OutfitChoices.Text, child.Hair)).Distinct().Count().ShouldBe(84);
        }
    }

    /// <summary>A random person's clothes go together and show: no two of an outfit's colours are alike, one of them at most is a loud one, none of them is the skin's (a brown or a dusty pink keeps further from it than other colours do), what is worn in the hair is not the hair's colour, and most of an outfit is worn the usual way rather than with every option changed at once.</summary>
    [Test]
    public void ARandomPersonIsDressedToGoTogether()
    {
        static bool Near(string first, string second, int within)
        {
            Rgba one = Rgba.Parse(first);
            Rgba two = Rgba.Parse(second);

            return ((one.R - two.R) * (one.R - two.R)) + ((one.G - two.G) * (one.G - two.G)) + ((one.B - two.B) * (one.B - two.B)) < within * within;
        }

        int[] loud = [5, 6, 7, 8, 9, 11, 12, 14, 15, 16];
        int[] flesh = [17, 18, 19, 20, 22];
        Random random = new(17);
        List<Appearance> made = [.. Enumerable.Range(0, 1500).Select(_ => Appearances.Reroll(random, Appearances.Starting))];

        foreach (Appearance look in made)
        {
            int[] colors = [look.OutfitColor, look.OutfitColor2, look.OutfitColor3];
            string text = look.Code;

            Near(Wardrobe.ClothColors[colors[0]], Wardrobe.ClothColors[colors[1]], 66).ShouldBeFalse(text);
            Near(Wardrobe.ClothColors[colors[0]], Wardrobe.ClothColors[colors[2]], 66).ShouldBeFalse(text);
            Near(Wardrobe.ClothColors[colors[1]], Wardrobe.ClothColors[colors[2]], 66).ShouldBeFalse(text);
            colors.Count(color => loud.Contains(color)).ShouldBeLessThanOrEqualTo(1, text);
            colors.Any(color => Near(Wardrobe.ClothColors[color], Wardrobe.SkinTones[look.Skin], flesh.Contains(color) ? 70 : 45)).ShouldBeFalse(text);
            Near(Wardrobe.ClothColors[look.HairAccent], Wardrobe.HairColors[look.HairColor], 60).ShouldBeFalse(text);
        }

        made.Average(look => Enumerable.Range(0, look.Outfitting.Axes.Count).Count(axis => look.OutfitChoices[axis] != 0)).ShouldBeLessThan(3);
        made.Count(look => look.OutfitChoices != Choices.Usual).ShouldBeGreaterThan(made.Count * 3 / 4, "most still wear something their own way");
    }

    /// <summary>A random person is the same person in all three attires: the hairstyle, what is worn in it and the first colour of the outfit go through them, while each attire has an outfit of its own; a part that is locked stays as each attire had it.</summary>
    [Test]
    public void ARandomPersonIsKnownInEveryAttire()
    {
        Random random = new(19);
        Attires first = Attires.Dressed(Appearances.Starting);
        List<Attires> made = [.. Enumerable.Range(0, 200).Select(_ => Appearances.Reroll(random, first))];

        foreach (Attires attires in made)
        {
            foreach (Appearance look in (Appearance[])[attires.Cold, attires.Combat])
            {
                (look.Hair, look.HairChoices, look.HairAccent, look.OutfitColor).ShouldBe((attires.Warm.Hair, attires.Warm.HairChoices, attires.Warm.HairAccent, attires.Warm.OutfitColor), attires.Code);
            }

            Appearances.Valid(attires).ShouldBeTrue(attires.Code);
        }

        made.Select(attires => attires.Warm.Hair).Distinct().Count().ShouldBeGreaterThan(20);
        made.Count(attires => attires.Cold.OutfitColor2 != attires.Warm.OutfitColor2).ShouldBeGreaterThan(made.Count / 2, "the rest of each outfit is its own");

        Attires own = first with { Cold = first.Cold with { Hair = 9, OutfitColor = 7 }, Combat = first.Combat with { Hair = 3, OutfitColor = 9 } };
        Attires kept = Appearances.Reroll(random, own, AppearancePart.Hair | AppearancePart.OutfitColor);
        (kept.Warm.Hair, kept.Cold.Hair, kept.Combat.Hair).ShouldBe((own.Warm.Hair, 9, 3));
        (kept.Warm.OutfitColor, kept.Cold.OutfitColor, kept.Combat.OutfitColor).ShouldBe((own.Warm.OutfitColor, 7, 9));
    }

    /// <summary>Two travellers of a kind are not dressed alike, and the same one always is.</summary>
    [Test]
    public void TravellersVary()
    {
        Appearance pedlar = services.Catalog.SupperGuests[0].Look;

        Appearances.Diner(pedlar, 4).ShouldBe(Appearances.Diner(pedlar, 4));
        Enumerable.Range(0, 12).Select(id => Appearances.Diner(pedlar, id).Code).Distinct().Count().ShouldBeGreaterThan(3);
        Enumerable.Range(0, 12).ShouldAllBe(id => Appearances.Valid(Appearances.Diner(pedlar, id)) && Appearances.Diner(pedlar, id).Skin == pedlar.Skin && Appearances.Diner(pedlar, id).Hair == pedlar.Hair);
    }

    /// <summary>A child asked to be a grown-up is one, and a look that is out of range is not valid.</summary>
    [Test]
    public void ValidMeansInsideTheWardrobe()
    {
        Appearances.Grown(new Appearance { Child = true }).Child.ShouldBeFalse();
        Appearances.Valid(new Appearance { Outfit = Wardrobe.Outfits.Count }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Outfit = 0, OutfitChoices = new Choices("0").With(0, Wardrobe.Outfits[0].Axes[0].Options.Count) }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Outfit = 0, OutfitChoices = Choices.Usual.With(Wardrobe.Outfits[0].Axes.Count, 1) }).ShouldBeFalse("there is no such axis");
        Appearances.Valid(new Appearance { Hair = 0, HairChoices = Choices.Usual.With(0, Wardrobe.Hairs[0].Axes[0].Options.Count) }).ShouldBeFalse();
        Appearances.Valid(new Appearance { HairAccent = Wardrobe.ClothColors.Count }).ShouldBeFalse();
        Appearances.Valid(new Appearance { OutfitColor3 = -1 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Skin = -1 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Body = (BodyType)99 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Hair = 9, HairChoices = new("3") }).ShouldBeTrue();
    }

    /// <summary>Whatever first colour or skin is locked, a random person's skin is never the outfit's first colour, and their hair is never that colour or the skin's.</summary>
    [Test]
    public void ARandomPersonIsReadable()
    {
        static bool Near(string first, string second)
        {
            Rgba one = Rgba.Parse(first);
            Rgba two = Rgba.Parse(second);

            return ((one.R - two.R) * (one.R - two.R)) + ((one.G - two.G) * (one.G - two.G)) + ((one.B - two.B) * (one.B - two.B)) < 45 * 45;
        }

        Random random = new(11);

        for (int count = 0; count < 1200; count++)
        {
            Appearance made = count % 2 == 0
                ? Appearances.Reroll(random, new Appearance { OutfitColor = count / 2 % Wardrobe.ClothColors.Count }, AppearancePart.OutfitColor)
                : Appearances.Reroll(random, new Appearance { Skin = count / 2 % Wardrobe.SkinTones.Count }, AppearancePart.Skin);

            Near(Wardrobe.SkinTones[made.Skin], Wardrobe.ClothColors[made.OutfitColor]).ShouldBeFalse();
            Near(Wardrobe.HairColors[made.HairColor], Wardrobe.ClothColors[made.OutfitColor]).ShouldBeFalse();
            Near(Wardrobe.HairColors[made.HairColor], Wardrobe.SkinTones[made.Skin]).ShouldBeFalse();
        }
    }
}
