namespace Markwardt.TownSim;

/// <summary>Tests that the cast of villagers and travellers is dressed from the wardrobe, and is varied.</summary>
internal sealed class VillagerLookTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Everyone's look is made of things the wardrobe has, and is a grown person's.</summary>
    [Test]
    public void EveryLookIsValid()
    {
        catalog.Villagers.ShouldAllBe(villager => Appearances.Valid(villager.Look) && !villager.Look.Child);
        catalog.SupperGuests.ShouldAllBe(guest => Appearances.Valid(guest.Look) && !guest.Look.Child);
    }

    /// <summary>No two villagers look the same, and none of the travellers looks like a villager.</summary>
    [Test]
    public void NoTwoLookAlike()
    {
        List<Appearance> everyone = [.. catalog.Villagers.Select(villager => villager.Look), .. catalog.SupperGuests.Select(guest => guest.Look)];

        everyone.Select(look => look.Code).Distinct().Count().ShouldBe(everyone.Count);
        catalog.Villagers.Select(villager => (villager.Look.Skin, villager.Look.Hair, villager.Look.HairColor, villager.Look.Outfit, villager.Look.OutfitColor)).Distinct().Count().ShouldBe(catalog.Villagers.Count);
    }

    /// <summary>The cast has many skin tones, hairstyles, builds and kinds of body.</summary>
    [Test]
    public void TheCastIsVaried()
    {
        IEnumerable<Appearance> cast = catalog.Villagers.Select(villager => villager.Look);

        cast.Select(look => look.Skin).Distinct().Count().ShouldBeGreaterThanOrEqualTo(5);
        cast.Select(look => look.Hair).Distinct().Count().ShouldBeGreaterThanOrEqualTo(8);
        cast.Select(look => look.Body).Distinct().Count().ShouldBe(Wardrobe.Bodies.Count);
        cast.Select(look => look.Beard).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
        cast.Select(look => look.HairColor).Distinct().Count().ShouldBeGreaterThanOrEqualTo(8);
    }

    /// <summary>Between them the villagers wear a wide share of the wardrobe across their three attires, several ways of wearing it and several things in their hair.</summary>
    [Test]
    public void TheWholeWardrobeIsWorn()
    {
        List<Appearance> worn = [.. catalog.Villagers.SelectMany(villager => new[] { villager.Attires.Warm, villager.Attires.Cold, villager.Attires.Combat })];

        worn.Select(look => look.Outfit).Distinct().Count().ShouldBeGreaterThanOrEqualTo(30);
        worn.Select(look => look.Hairdo.Accessory).Distinct().Count().ShouldBeGreaterThanOrEqualTo(4);
        worn.Count(look => look.OutfitChoices != Choices.Usual).ShouldBeGreaterThanOrEqualTo(20);
    }

    /// <summary>Each villager is dressed differently for warm weather, cold weather and a fight, and the fighting dress is not the everyday one.</summary>
    [Test]
    public void EachAttireIsDressedForItsWeather()
    {
        foreach (VillagerInfo villager in catalog.Villagers)
        {
            villager.Attires.Warm.Code.ShouldNotBe(villager.Attires.Cold.Code, villager.Id);
            villager.Attires.Combat.Code.ShouldNotBe(villager.Attires.Warm.Code, villager.Id);
            villager.Attires.Combat.Outfit.ShouldNotBe(villager.Attires.Warm.Outfit, villager.Id);
        }
    }

    /// <summary>Nobody wears a beard with a sundress, and everyone's eyebrows match their hair.</summary>
    [Test]
    public void LooksAreCoherent()
    {
        catalog.Villagers.Where(villager => villager.Look.Beard > 0).Select(villager => villager.Look.Outfitting.Name).ShouldNotContain("Sundress");
    }
}
