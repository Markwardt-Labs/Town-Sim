namespace Markwardt.TownSim;

/// <summary>Tests of the appearance model: its code, how it is saved and sent, and the looks the game makes for newcomers, children and travellers.</summary>
internal sealed class AppearanceTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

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
        Appearance.Parse(string.Join('.', Enumerable.Repeat("x", 15))).ShouldBeNull();
        Appearance.Parse(string.Join('.', Enumerable.Repeat("9999999999999", 15))).ShouldBeNull();

        Appearance huge = Appearance.Parse(string.Join('.', Enumerable.Repeat("999", 15)))!;
        Appearance negative = Appearance.Parse(string.Join('.', Enumerable.Repeat("-5", 15)))!;

        Appearances.Valid(huge).ShouldBeTrue();
        Appearances.Valid(negative).ShouldBeTrue();
        huge.Top.ShouldBe(Wardrobe.Tops.Count - 1);
        negative.Skin.ShouldBe(0);

        Appearance widest = Appearance.Parse(string.Join('.', Enumerable.Repeat("999", 17)))!;
        Appearance least = Appearance.Parse(string.Join('.', Enumerable.Repeat("-5", 17)))!;

        Appearances.Valid(widest).ShouldBeTrue();
        Appearances.Valid(least).ShouldBeTrue();
        widest.Body.ShouldBe(BodyType.Stout);
        widest.Brows.ShouldBe(BrowShape.Unibrow);
        least.Body.ShouldBe(BodyType.Average);
        least.Brows.ShouldBe(BrowShape.None);

        Appearance.Parse(string.Join('.', Enumerable.Repeat("999", 16)))!.Body.ShouldBe(BodyType.Elder);
        Appearance.Parse(string.Join('.', Enumerable.Repeat("-5", 16)))!.Body.ShouldBe(BodyType.Average);
    }

    /// <summary>A code of an older save, which gave a head and a build, becomes the nearest body type with everything else as it was.</summary>
    [Test]
    public void AHeadAndBuildBecomeABodyType()
    {
        (int Head, int Build, BodyType Body)[] expected =
        [
            (0, 0, BodyType.Average), (3, 0, BodyType.Petite), (4, 0, BodyType.Lanky), (2, 0, BodyType.Average),
            (0, 1, BodyType.Average), (1, 1, BodyType.Average), (2, 1, BodyType.Athletic), (4, 1, BodyType.Lanky), (5, 1, BodyType.Average),
            (0, 2, BodyType.Stout), (3, 2, BodyType.Stout), (5, 2, BodyType.Stout),
        ];

        foreach ((int head, int build, BodyType body) in expected)
        {
            Appearance read = Appearance.Parse($"{head}.{build}.1.4.5.6.3.1.2.3.4.5.1.7.2.3.9")!;

            read.ShouldBe(new Appearance { Body = body, Child = true, Skin = 4, Hair = 5, HairColor = 6, Eyes = 3, Beard = 1, Top = 2, TopColor = 3, Bottom = 4, BottomColor = 5, Shoes = 1, ShoeColor = 7, Accessory = 2, Brows = BrowShape.Unibrow, BrowColor = 9 });
            Appearance.Parse(read.Code).ShouldBe(read);
        }
    }

    /// <summary>A code of an older save, which begins with one of three genders and ends at the accessory, becomes a body type with plain brows the color of the hair.</summary>
    [Test]
    public void AnOlderCodeIsStillRead()
    {
        for (int gender = 0; gender < 3; gender++)
        {
            Appearance read = Appearance.Parse($"{gender}.2.0.4.5.6.3.1.2.3.4.5.1.7.2")!;

            read.ShouldBe(new Appearance { Body = BodyType.Stout, Skin = 4, Hair = 5, HairColor = 6, Eyes = 3, Beard = 1, Top = 2, TopColor = 3, Bottom = 4, BottomColor = 5, Shoes = 1, ShoeColor = 7, Accessory = 2, Brows = BrowShape.Normal, BrowColor = 6 });
        }
    }

    /// <summary>An appearance is a short string in a save and in every message.</summary>
    [Test]
    public void ItIsWrittenAsItsCode()
    {
        Appearance look = Appearances.Farmer(3);
        PlayerState player = new() { Id = "ada", Appearance = look };

        string written = services.Json.Write(player);
        PlayerState read = services.Json.Read<PlayerState>(written);

        written.ShouldContain($"\"Appearance\":\"{look.Code}\"");
        read.Appearance.ShouldBe(look);
        read.Dressed.ShouldBeTrue();
        services.Json.Read<PlayerState>("{\"Id\":\"ada\"}").Dressed.ShouldBeFalse();
        services.Json.Read<PlayerState>("{\"Id\":\"ada\",\"Appearance\":{\"Skin\":3}}").Appearance.ShouldBe(new Appearance());
        services.Json.Read<PlayerState>("{\"Id\":\"ada\",\"Appearance\":\"nonsense\"}").Appearance.ShouldBe(new Appearance());
    }

    /// <summary>A look travels with a traveller at the supper, in the greeting and in a player's update.</summary>
    [Test]
    public void ItSurvivesTheWire()
    {
        Appearance look = Appearances.Farmer(6);
        DinerState diner = new() { Id = 2, Sprite = "char_pilgrim", Appearance = look };
        NetMessage joining = new() { Version = "v", Name = "Bo", Key = "k", Look = look };
        NetMessage update = new() { Player = new PlayerState { Id = "bo", Appearance = look } };
        GameState table = new();
        table.Supper.Diners.Add(diner);
        NetMessage whole = new() { State = table };

        services.Wire.Unpack(services.Wire.Pack(joining), 16384)!.Look.ShouldBe(look);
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

    /// <summary>A newcomer is a random grown person of average build with normal eyebrows in the starting clothes, unlike the others.</summary>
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
            made.Body.ShouldBe(BodyType.Average);
            made.Brows.ShouldBe(BrowShape.Normal);
            Wardrobe.Tops[made.Top].ShouldBe("T-shirt");
            Wardrobe.ClothColors[made.TopColor].ShouldBe("3a4aa4");
            Wardrobe.Bottoms[made.Bottom].ShouldBe("Trousers");
            Wardrobe.ClothColors[made.BottomColor].ShouldBe("1e1a28");
            Wardrobe.Shoes[made.Shoes].ShouldBe("Boots");
            Wardrobe.ClothColors[made.ShoeColor].ShouldBe("5e381e");
            made.Accessory.ShouldBe(0);
            made.Beard.ShouldBe(0);
            made.BrowColor.ShouldBe(made.HairColor);
            worn.Any(other => other.Skin == made.Skin && other.Hair == made.Hair && other.HairColor == made.HairColor).ShouldBeFalse();
            worn.Add(made);
        }

        worn.Select(look => look.Skin).Distinct().Count().ShouldBe(Wardrobe.SkinTones.Count);
        worn.Select(look => look.Eyes).Distinct().Count().ShouldBe(Wardrobe.EyeColors.Count);
    }

    /// <summary>Drawing a look again keeps the parts locked and nothing else.</summary>
    [Test]
    public void RerollingKeepsWhatIsLocked()
    {
        Random random = new(8);
        Appearance outfit = new() { Top = 7, TopColor = 5, Bottom = 3, BottomColor = 9, Shoes = 2, ShoeColor = 1, Accessory = 4, Beard = 3 };
        AppearancePart clothes = AppearancePart.Top | AppearancePart.TopColor | AppearancePart.Bottom | AppearancePart.BottomColor | AppearancePart.Shoes | AppearancePart.ShoeColor | AppearancePart.Accessory | AppearancePart.Beard;

        for (int count = 0; count < 100; count++)
        {
            Appearance made = Appearances.Reroll(random, outfit, clothes);

            made.ShouldBe(outfit with { Body = made.Body, Skin = made.Skin, Hair = made.Hair, HairColor = made.HairColor, Eyes = made.Eyes, Brows = made.Brows, BrowColor = made.BrowColor });
        }

        Appearance all = Appearances.Starting with { Skin = 3, Hair = 4, HairColor = 2, Eyes = 1, BrowColor = 2 };
        AppearancePart everything = Enum.GetValues<AppearancePart>().Aggregate(AppearancePart.None, (sum, part) => sum | part);
        Appearances.Reroll(random, all, everything).ShouldBe(all);
    }

    /// <summary>Drawing a look again with nothing locked changes every part of it, but never leaves it without eyebrows or with one joined across.</summary>
    [Test]
    public void RerollingChangesEverything()
    {
        Random random = new(5);
        Appearance first = Appearances.Starting;
        List<Appearance> made = [.. Enumerable.Range(0, 400).Select(_ => Appearances.Reroll(random, first))];

        made.ShouldAllBe(look => Appearances.Valid(look) && (look.Brows == BrowShape.Normal || look.Brows == BrowShape.Long));
        made.ShouldAllBe(look => look.BottomColor != look.TopColor);
        made.Select(look => look.Body).Distinct().Count().ShouldBe(Wardrobe.Bodies.Count);
        made.Select(look => look.Top).Distinct().Count().ShouldBe(Wardrobe.Tops.Count);
        made.Select(look => look.Bottom).Distinct().Count().ShouldBe(Wardrobe.Bottoms.Count);
        made.Select(look => look.Shoes).Distinct().Count().ShouldBe(Wardrobe.Shoes.Count);
        made.Select(look => look.Accessory).Distinct().Count().ShouldBe(Wardrobe.Accessories.Count);
        made.Select(look => look.Beard).Distinct().Count().ShouldBe(Wardrobe.Beards.Count);
        made.Select(look => look.ShoeColor).Distinct().Count().ShouldBe(Wardrobe.ClothColors.Count);
        made.Count(look => look.Accessory == 0).ShouldBeGreaterThan(made.Count / 2, "most people wear no accessory");
        made.Count(look => look.Beard == 0).ShouldBeGreaterThan(made.Count / 2, "most people have no facial hair");
    }

    /// <summary>A newcomer's look is the same for the same chance, so a game can be played again.</summary>
    [Test]
    public void ALookIsDeterministicForAChance()
    {
        Appearances.Pleasant(new Random(3), []).ShouldBe(Appearances.Pleasant(new Random(3), []));
    }

    /// <summary>A child looks like the two they came from, small and in a child's clothes.</summary>
    [Test]
    public void AChildTakesAfterTheirParents()
    {
        Appearance mother = new() { Skin = 6, HairColor = 1, Eyes = 4, Body = BodyType.Lanky };
        Appearance father = new() { Skin = 2, HairColor = 9, Eyes = 3, Body = BodyType.Stout };

        foreach (int id in Enumerable.Range(0, 24))
        {
            Appearance child = Appearances.Child(id % 2 == 1, mother, father, id);

            Appearances.Valid(child).ShouldBeTrue();
            child.Child.ShouldBeTrue();
            child.Body.ShouldBe(id % 2 == 0 ? mother.Body : father.Body);
            child.BrowColor.ShouldBe(child.HairColor);
            child.Skin.ShouldBeInRange(2, 6);
            new[] { 1, 9 }.ShouldContain(child.HairColor);
            new[] { 4, 3 }.ShouldContain(child.Eyes);
            Appearances.Child(id % 2 == 1, mother, father, id).ShouldBe(child);
        }

        Appearances.Child(false, new Appearance { Body = BodyType.Elder }, null, 3).Body.ShouldBe(BodyType.Average);
        Appearances.Child(false, mother, null, 3).Skin.ShouldBeInRange(6, 7);
        Enumerable.Range(0, 24).Select(id => Appearances.Child(false, mother, father, id).Code).Distinct().Count().ShouldBeGreaterThan(6);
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
        Appearances.Valid(new Appearance { Top = 12 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Skin = -1 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Body = (BodyType)99 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Brows = (BrowShape)9 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { BrowColor = -1 }).ShouldBeFalse();
        Appearances.Valid(new Appearance { Accessory = Wardrobe.Accessories.Count - 1 }).ShouldBeTrue();
    }

    /// <summary>Whatever top or skin is locked, a random person's skin is never the color of the top, and their hair is never the color of the top or the skin.</summary>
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
                ? Appearances.Reroll(random, new Appearance { TopColor = count / 2 % Wardrobe.ClothColors.Count }, AppearancePart.TopColor)
                : Appearances.Reroll(random, new Appearance { Skin = count / 2 % Wardrobe.SkinTones.Count }, AppearancePart.Skin);

            Near(Wardrobe.SkinTones[made.Skin], Wardrobe.ClothColors[made.TopColor]).ShouldBeFalse();
            Near(Wardrobe.HairColors[made.HairColor], Wardrobe.ClothColors[made.TopColor]).ShouldBeFalse();
            Near(Wardrobe.HairColors[made.HairColor], Wardrobe.SkinTones[made.Skin]).ShouldBeFalse();
        }
    }
}
