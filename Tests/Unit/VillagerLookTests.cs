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
        cast.Select(look => look.Brows).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
        cast.Select(look => look.Beard).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
        cast.Select(look => look.HairColor).Distinct().Count().ShouldBeGreaterThanOrEqualTo(8);
    }

    /// <summary>Between them the villagers wear every outfit, several ways of wearing them and several things in their hair.</summary>
    [Test]
    public void TheWholeWardrobeIsWorn()
    {
        IEnumerable<Appearance> cast = catalog.Villagers.Select(villager => villager.Look);

        cast.Select(look => look.Outfit).Distinct().Order().ShouldBe(Enumerable.Range(0, Wardrobe.Outfits.Count));
        cast.Select(look => look.Hairdo.Accessory).Distinct().Count().ShouldBeGreaterThanOrEqualTo(4);
        cast.Count(look => look.OutfitVariant > 0).ShouldBeGreaterThanOrEqualTo(4);
    }

    /// <summary>The roles read in how people are dressed.</summary>
    [Test]
    public void RolesAreDressedForTheJob()
    {
        Appearance Look(string id)
            => catalog.Villager(id)!.Look;

        Look("hazel").Outfitting.Name.ShouldBe("Overalls");
        Look("bram").Outfitting.Name.ShouldBe("Apron");
        Look("sable").Outfitting.Name.ShouldBe("Hoodie");
        Look("elowen").Outfitting.Name.ShouldBe("Sundress");
        Look("bram").Hair.ShouldBe(0);
        Look("yarrow").Clothes.Shoes.ShouldBe(4);
        Look("tamsin").Hairdo.Accessory.ShouldBe(HairAccessory.Headband);
        Look("sable").Hairdo.Accessory.ShouldBe(HairAccessory.EyePatch);
    }

    /// <summary>Nobody wears a beard with a sundress, and everyone's eyebrows match their hair.</summary>
    [Test]
    public void LooksAreCoherent()
    {
        catalog.Villagers.Where(villager => villager.Look.Beard > 0).Select(villager => villager.Look.Outfitting.Name).ShouldNotContain("Sundress");
        catalog.Villagers.ShouldAllBe(villager => villager.Look.BrowColor == villager.Look.HairColor);
    }
}
