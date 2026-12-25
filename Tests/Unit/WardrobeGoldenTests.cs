namespace Markwardt.TownSim;

/// <summary>Tests that everything the wardrobe could once be worn as, an outfit or hairstyle in one combined variant, is still one of its choices and looks exactly as it did, and that every villager and guest at supper is dressed as recorded.</summary>
internal sealed class WardrobeGoldenTests(Node testScene) : TestClass(testScene)
{
    // Outfit, old variant, the choices that reproduce it, then the pieces it was made of: top, bottom, shoes, neck, graphic, the colour source of the top, under, bottom, shoes, neck and print, and the body types.
    private readonly string[] outfits =
    [
        "Farmhand|Trousers||0|0|0|None|None|First|Pale|Second|Third|-|Third|Both",
        "Farmhand|Rolled up|1|0|4|0|None|None|First|Pale|Second|Third|-|Third|Both",
        "Farmhand|Shorts|2|0|1|0|None|None|First|Pale|Second|Third|-|Third|Both",
        "Overalls|Long||9|0|0|None|None|First|Second|First|Third|-|Third|Both",
        "Overalls|Rolled up|1|9|4|0|None|None|First|Second|First|Third|-|Third|Both",
        "Overalls|Short|2|9|1|0|None|None|First|Second|First|Third|-|Third|Both",
        "Graphic tee|Star||0|0|1|None|Star|First|Pale|Second|Dark|-|Third|Both",
        "Graphic tee|Heart|1|0|0|1|None|Heart|First|Pale|Second|Dark|-|Third|Both",
        "Graphic tee|Band|2|0|0|1|None|Band|First|Pale|Second|Dark|-|Third|Both",
        "Graphic tee|Stripes|3|0|0|1|None|Stripes|First|Pale|Second|Dark|-|Third|Both",
        "Graphic tee|Star, shorts|01|0|1|1|None|Star|First|Pale|Second|Dark|-|Third|Both",
        "Button-up|Trousers||4|0|1|None|None|First|Pale|Second|Third|-|Third|Both",
        "Button-up|Rolled up|1|4|4|1|None|None|First|Pale|Second|Third|-|Third|Both",
        "Button-up|Kilt|21|4|7|3|None|None|First|Pale|Second|Third|-|Third|Feminine",
        "Button-up|Shorts|32|4|1|2|None|None|First|Pale|Second|Third|-|Third|Both",
        "Waistcoat|Trousers||2|0|1|None|None|First|Second|Third|Leather|-|Third|Both",
        "Waistcoat|Wide trousers|11|2|6|0|None|None|First|Second|Third|Leather|-|Third|Both",
        "Hoodie|Trousers||3|6|1|None|None|First|Pale|Second|Third|-|Third|Both",
        "Hoodie|Shorts|1|3|1|1|None|None|First|Pale|Second|Third|-|Third|Both",
        "Sweater|Trousers||6|0|0|None|None|First|Pale|Second|Third|-|Third|Both",
        "Sweater|Skirt|11|6|2|1|None|None|First|Pale|Second|Third|-|Third|Feminine",
        "Sweater|Long skirt|21|6|3|1|None|None|First|Pale|Second|Third|-|Third|Feminine",
        "Sundress|Sandals||11|0|2|None|None|First|Second|Second|Leather|-|Third|Both",
        "Sundress|Shoes|1|11|0|1|None|None|First|Second|Second|Second|-|Third|Both",
        "Sundress|Barefoot|2|11|0|4|None|None|First|Second|Second|-|-|Third|Both",
        "Blouse and skirt|Knee skirt||1|2|1|None|None|First|Pale|Second|Third|-|Third|Feminine",
        "Blouse and skirt|Long skirt|1|1|3|1|None|None|First|Pale|Second|Third|-|Third|Feminine",
        "Blouse and skirt|Trousers|2|1|0|1|None|None|First|Pale|Second|Third|-|Third|Both",
        "Apron|Trousers||7|0|1|None|None|First|Second|Third|Leather|-|Third|Both",
        "Apron|Long skirt|1|7|3|1|None|None|First|Second|Third|Leather|-|Third|Feminine",
        "Jacket|Trousers||10|0|3|None|None|First|Second|Third|Leather|-|Third|Both",
        "Jacket|Rolled up|11|10|4|0|None|None|First|Second|Third|Leather|-|Third|Both",
        "Tunic|Leggings||8|5|3|None|None|First|Pale|Second|Third|-|Third|Both",
        "Tunic|Trousers|11|8|0|0|None|None|First|Pale|Second|Third|-|Third|Both",
        "Summer|Sandals||5|1|2|None|None|First|Pale|Second|Leather|-|Third|Both",
        "Summer|Barefoot|01|5|1|4|None|None|First|Pale|Second|-|-|Third|Both",
        "Summer|Long skirt|2|5|3|2|None|None|First|Pale|Second|Leather|-|Third|Feminine",
        "Winter|Muffler||6|0|3|Muffler|None|First|Pale|Third|Leather|Second|Third|Both",
        "Winter|Scarf|011|6|0|0|Scarf|None|First|Pale|Third|Leather|Second|Third|Both",
        "Flannel|Trousers||4|0|0|None|Check|First|Pale|Second|Leather|-|Third|Both",
        "Flannel|Rolled up|1|4|4|0|None|Check|First|Pale|Second|Leather|-|Third|Both",
        "Flannel|Skirt|21|4|2|3|None|Check|First|Pale|Second|Leather|-|Third|Feminine",
        "Sailor|Wide trousers||12|6|1|None|None|First|Second|Second|Third|-|Third|Both",
        "Sailor|Skirt|1|12|2|1|None|None|First|Second|Second|Third|-|Third|Feminine",
        "Sailor|Shorts|21|12|1|2|None|None|First|Second|Second|Third|-|Third|Both",
        "Raincoat|Wellingtons||13|0|3|None|None|First|Pale|Second|Third|-|Third|Both",
        "Raincoat|Muffler|001|13|0|3|Muffler|None|First|Pale|Second|Third|Third|Third|Both",
        "Raincoat|Bare legs|1|13|1|3|None|None|First|Pale|Second|Third|-|Third|Both",
        "Pinafore|Knee length||9|2|1|None|None|First|Second|First|Third|-|Third|Feminine",
        "Pinafore|Long|1|9|3|1|None|None|First|Second|First|Third|-|Third|Feminine",
    ];

    // Hairstyle, old variant, the choices that reproduce it, then mirrored, accessory, accent and the body types.
    private readonly string[] hairs =
    [
        "Bald|Plain||False|None||Both",
        "Buzz|Plain||False|None||Both",
        "Buzz|Eye patch|1|False|EyePatch||Feminine",
        "Short crop|Plain||False|None||Both",
        "Short crop|Headband|1|False|Headband|Headband|Feminine",
        "Side part|Left||False|None||Both",
        "Side part|Right|1|True|None||Both",
        "Side part|Left, headband|01|False|Headband|Headband|Feminine",
        "Side part|Right, headband|11|True|Headband|Headband|Feminine",
        "Messy|Plain||False|None||Both",
        "Messy|Headband|1|False|Headband|Headband|Feminine",
        "Messy|Eye patch|2|False|EyePatch||Feminine",
        "Spiky|Plain||False|None||Both",
        "Spiky|Headband|1|False|Headband|Headband|Feminine",
        "Slicked back|Plain||False|None||Both",
        "Bowl|Plain||False|None||Both",
        "Bowl|Clip|1|False|Clip|Clip|Feminine",
        "Shaggy|Plain||False|None||Both",
        "Shaggy|Eye patch|1|False|EyePatch||Feminine",
        "Bob|Plain||False|None||Both",
        "Bob|Headband|1|False|Headband|Headband|Feminine",
        "Bob|Bow|2|False|Bow|Ribbon|Feminine",
        "Bob|Clip|3|False|Clip|Clip|Feminine",
        "Pixie|Plain||False|None||Both",
        "Pixie|Clip|1|False|Clip|Clip|Feminine",
        "Pixie|Flower|2|False|Flower|Flower|Feminine",
        "Pixie|Eye patch|3|False|EyePatch||Feminine",
        "Long straight|Plain||False|None||Both",
        "Long straight|Headband|1|False|Headband|Headband|Feminine",
        "Long straight|Flower|2|False|Flower|Flower|Feminine",
        "Long straight|Bow|3|False|Bow|Ribbon|Feminine",
        "Long wavy|Plain||False|None||Both",
        "Long wavy|Flower|1|False|Flower|Flower|Feminine",
        "Long wavy|Headband|2|False|Headband|Headband|Feminine",
        "Ponytail|Ties||False|None|Ties|Both",
        "Ponytail|Bow|1|False|Bow|Ribbon|Feminine",
        "Twin tails|Ties||False|None|Ties|Both",
        "Twin tails|Ties and clip|1|False|Clip|Ties|Feminine",
        "Bun|Ties||False|None|Ties|Both",
        "Bun|Flower|1|False|Flower|Flower|Feminine",
        "Braid|Left||False|None|Tie|Both",
        "Braid|Right|1|True|None|Tie|Both",
        "Curly|Plain||False|None||Both",
        "Curly|Headband|1|False|Headband|Headband|Feminine",
        "Curly|Flower|2|False|Flower|Flower|Feminine",
        "Afro|Plain||False|None||Both",
        "Afro|Headband|1|False|Headband|Headband|Feminine",
        "Afro|Flower|2|False|Flower|Flower|Feminine",
        "Afro|Eye patch|3|False|EyePatch||Feminine",
        "Mohawk|Plain||False|None||Both",
        "Mohawk|Eye patch|1|False|EyePatch||Feminine",
        "Space buns|Ties||False|None|Ties|Both",
        "Space buns|Flower|1|False|Flower|Flower|Feminine",
        "Curtains|Plain||False|None||Both",
        "Curtains|Headband|1|False|Headband|Headband|Feminine",
        "Curtains|Clip|2|False|Clip|Clip|Feminine",
        "Half-up|Ties||False|None|Ties|Both",
        "Half-up|Bow|1|False|Bow|Ribbon|Feminine",
    ];

    // Villager or guest at supper, then the pieces of the warm outfit as above, a slash, and mirrored, accessory, accent and the body types of the hair.
    private readonly string[] villagers =
    [
        "rowan|4|0|16|None|None|First|Pale|Third|Leather|-|Pale|Both/False|None|Sticks|Both",
        "marigold|9|8|6|Kerchief|Flower|First|Second|First|Third|Second|Second|Both/False|Flower|Flower|Feminine",
        "bram|0|0|0|Bandana|None|First|Pale|Second|Third|Leather|Third|Both/False|Goggles|Goggles|Both",
        "sable|4|9|9|Bandana|Emblem|First|Pale|Second|Leather|Third|Second|Both/False|Headband|Headband|Feminine",
        "finn|4|8|4|Kerchief|None|First|Pale|Third|-|Second|Third|Both/False|None||Both",
        "elowen|11|0|4|Beads|Flower|First|Second|Second|-|Second|Second|Feminine/False|FlowerCrown|Blossoms|Feminine",
        "juniper|17|3|6|Kerchief|None|First|Third|Second|Leather|Third|Third|Feminine/False|Headband|Headband|Feminine",
        "cassius|13|0|9|Cravat|Letters|First|Second|Third|Leather|Second|Second|Both/False|None||Both",
        "hazel|9|0|0|Bandana|Patches|First|Second|First|Third|Second|Third|Both/True|None|Tie|Both",
        "tamsin|5|1|11|None|Letters|First|Pale|Second|Leather|-|Second|Both/False|Goggles|Goggles|Both",
        "wren|4|4|0|None|Check|First|Pale|Second|Leather|-|Third|Both/False|None|Ribbon|Feminine",
        "orrin|9|0|16|Bandana|Patches|First|Second|First|Third|Second|Third|Both/False|Headband|Headband|Feminine",
        "samira|8|8|2|Beads|Chevrons|First|Second|Third|Leather|Second|Second|Feminine/False|Headband|Headband|Feminine",
        "ione|13|0|5|Pendant|Star|First|Second|Third|Leather|Second|Second|Both/False|Circlet|Gem|Feminine",
        "lark|18|5|1|Ruff|SleeveBands|First|Second|Third|Leather|Cream|Second|Both/False|Headband|Headband|Feminine",
        "odile|4|0|11|Bowtie|None|Second|Second|Third|Dark|Third|Third|Both/False|Goggles|Goggles|Both",
        "teasel|2|6|1|Bowtie|None|First|Second|Third|Leather|Cream|Third|Both/False|Headband|Headband|Feminine",
        "halvard|12|6|0|Kerchief|Anchor|First|Second|Second|Third|Second|Third|Both/False|None||Both",
        "yarrow|20|8|20|None|None|First|Second|Third|Second|-|Second|Both/False|None||Both",
        "pell|4|1|11|None|None|First|Pale|Second|Third|-|Third|Both/False|None||Both",
        "mags|0|0|0|Kerchief|Stripes|First|Pale|Second|Dark|Second|Third|Both/False|Bandana|Bandana|Both",
        "tobias|21|0|0|None|None|First|Second|Third|Leather|-|Second|Both/False|None||Both",
        "isolde|18|22|0|Cravat|None|First|Second|Third|Leather|Cream|Second|Both/False|Bandana|Bandana|Both",
        "brindle|9|0|2|Kerchief|Leaf|First|Second|First|Third|Second|Second|Both/False|None|Beads|Both",
        "fenna|21|3|6|None|None|First|Second|Third|Leather|-|Second|Feminine/False|Headscarf|Ties|Feminine",
        "ottoline|2|22|0|Pendant|None|First|Second|Third|Leather|Cream|Third|Both/False|None||Both",
        "soot|4|9|0|Bandana|None|First|Pale|Second|Leather|Third|Second|Both/False|Bandana|Bandana|Both",
        "varga|0|9|16|None|None|First|Pale|Second|Third|-|Third|Both/False|None||Both",
        "pyra|7|3|6|Kerchief|None|First|Second|Third|Leather|Second|Third|Feminine/False|None||Both",
        "brisa|8|5|0|Pendant|HemBand|First|Pale|Second|Third|Second|Third|Both/False|None|Ties|Both",
        "ivar|4|0|0|None|None|First|Pale|Third|Dark|-|Third|Both/False|None||Both",
        "hilde|9|3|6|None|None|First|Second|First|Third|-|Third|Feminine/False|None||Both",
        "ansel|4|0|9|Cravat|None|First|Pale|Second|Third|Second|Third|Both/True|None||Both",
        "linden|7|3|0|Kerchief|Stripes|First|Second|Third|Leather|Second|Third|Feminine/False|Flower|Flower|Feminine",
        "dace|4|4|4|None|None|First|Pale|Third|-|-|Third|Both/False|None|Tie|Both",
        "rue|7|3|6|Kerchief|None|First|Second|Third|Leather|Second|Third|Feminine/False|Bandana|Bandana|Both",
        "pilar|1|3|1|Cravat|None|First|Pale|Second|Third|Second|Third|Feminine/False|Glasses|Frames|Both",
        "thessaly|1|3|1|Bowtie|None|First|Pale|Second|Third|Second|Third|Feminine/False|None|Ties|Both",
        "mercy|4|0|1|Necktie|None|Second|Second|Third|Dark|Third|Third|Both/False|Glasses|Frames|Both",
        "garrick|16|0|1|Bowtie|VStripes|First|Second|First|Dark|Third|Second|Both/False|Glasses|Frames|Both",
        "nerys|16|6|0|Cravat|None|First|Second|First|Dark|Third|Second|Both/False|None|Tie|Both",
        "osric|4|0|0|None|None|Second|Second|Third|Leather|-|Third|Both/False|None||Both",
        "wynn|13|0|6|Kerchief|None|First|Pale|Third|Dark|Third|Third|Both/False|None||Both",
        "calla|5|19|18|Choker|Star|First|Third|Second|Leather|Third|Third|Feminine/False|Flower|Flower|Feminine",
        "A peddler|2|22|0|Cravat|Check|First|Second|Third|Leather|Cream|Third|Both/False|None||Both",
        "A pilgrim|8|0|2|Beads|None|First|Second|Third|Leather|Second|Third|Feminine/False|Headscarf|Headscarf|Feminine",
        "A bargee|4|4|0|None|None|First|Pale|Third|Dark|-|Third|Both/False|None||Both",
        "A courier|22|1|11|None|SleeveBands|First|Second|First|Third|-|Second|Both/False|Headband|Headband|Feminine",
        "A drover|4|0|16|Bandana|Check|First|Pale|Second|Leather|Second|Third|Both/False|None||Both",
        "A tinsmith|7|9|0|None|None|First|Second|Third|Leather|-|Third|Both/False|Goggles|Goggles|Both",
        "A shepherd|21|22|0|Kerchief|None|First|Second|Third|Leather|Second|Second|Both/False|None||Both",
        "A surveyor|4|22|9|Necktie|None|First|Pale|Second|Third|Second|Third|Both/False|Glasses|Frames|Both",
        "A ferryman|4|4|4|None|None|First|Pale|Third|-|-|Third|Both/False|None||Both",
        "A midwife|7|3|1|Kerchief|None|First|Second|Third|Leather|Second|Third|Feminine/False|None|Ties|Both",
        "A bell-ringer|8|0|6|None|None|First|Second|Third|Leather|-|Third|Both/False|None||Both",
        "A glassblower|0|0|0|Bandana|None|First|Pale|Second|Third|Leather|Third|Both/False|Bandana|Bandana|Both",
        "A ropewalker|0|23|4|None|Diamonds|First|Pale|Second|-|-|Third|Both/False|None||Both",
        "A cheesemonger|7|3|6|Kerchief|Check|First|Second|Third|Leather|Second|Third|Feminine/False|None||Both",
        "A lamplighter|2|23|9|Necktie|None|First|Second|Third|Leather|Second|Third|Both/False|None||Both",
        "A storyteller|20|15|2|Beads|Moon|First|Second|First|Leather|Third|Second|Feminine/False|Headscarf|Headscarf|Feminine",
    ];

    private readonly Catalog catalog = new();

    /// <summary>Every old way of wearing an outfit is a combination of options that goes together, and puts together the same pieces as before.</summary>
    [Test]
    public void EveryOldOutfitVariantIsAChoice()
    {
        foreach (string row in outfits)
        {
            string[] part = row.Split('|', 4);
            OutfitInfo info = Wardrobe.Outfits.First(outfit => outfit.Name == part[0]);
            Choices choices = new(part[2]);

            info.Valid(choices).ShouldBeTrue($"{part[0]} {part[1]}");
            Pieces(info.Wear(choices)).ShouldBe(part[3], $"{part[0]} {part[1]}");
        }
    }

    /// <summary>Every old way of wearing a hairstyle is a combination of options that goes together, and puts together the same parts as before.</summary>
    [Test]
    public void EveryOldHairVariantIsAChoice()
    {
        foreach (string row in hairs)
        {
            string[] part = row.Split('|', 4);
            HairInfo info = Wardrobe.Hairs.First(hair => hair.Name == part[0]);
            Choices choices = new(part[2]);

            info.Valid(choices).ShouldBeTrue($"{part[0]} {part[1]}");
            Parts(info.Wear(choices)).ShouldBe(part[3], $"{part[0]} {part[1]}");
        }
    }

    /// <summary>Every villager and guest at supper wears what is recorded for them, whatever their look is made of now, so that a change to the wardrobe cannot redress anyone unnoticed.</summary>
    [Test]
    public void EveryoneIsDressedAsBefore()
    {
        foreach (string row in villagers)
        {
            string[] part = row.Split('|', 2);
            Appearance look = catalog.Villagers.Where(villager => villager.Id == part[0]).Select(villager => villager.Look).Concat(catalog.SupperGuests.Where(guest => guest.Name == part[0]).Select(guest => guest.Look)).First();
            string[] worn = part[1].Split('/');

            Pieces(look.Clothes).ShouldBe(worn[0], part[0]);
            Parts(look.Hairdo).ShouldBe(worn[1], part[0]);
        }

        villagers.Length.ShouldBe(catalog.Villagers.Count + catalog.SupperGuests.Count);
    }

    private string Pieces(OutfitVariant worn)
        => string.Join('|', worn.Top, worn.Bottom, worn.Shoes, worn.Neck, worn.Graphic, worn.TopCloth, worn.UnderCloth, worn.BottomCloth, worn.Shoes == 4 ? "-" : worn.ShoeCloth, worn.Neck == Neckwear.None ? "-" : worn.NeckCloth, worn.PrintCloth, worn.Fit);

    private string Parts(HairVariant worn)
        => string.Join('|', worn.Mirrored ? "True" : "False", worn.Accessory, worn.Accent, worn.Fit);
}
