namespace Markwardt.TownSim;

/// <summary>Tests of the three attires every villager of the catalog has.</summary>
internal sealed class VillagerAttireTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>Every villager has all three attires, each made of what its concept offers and wearable together.</summary>
    [Test]
    public void EveryVillagerHasThreeValidAttires()
    {
        List<string> problems = [];

        foreach (VillagerInfo info in services.Catalog.Villagers)
        {
            if (info.Cold is null || info.Combat is null || info.Combat.Helmet == 0)
            {
                problems.Add($"{info.Id} has no cold attire or no combat attire with a helmet");
                continue;
            }

            foreach (AttireKind kind in Enum.GetValues<AttireKind>())
            {
                Appearance look = info.Attires.Of(kind);

                Appearance? read = Appearance.Parse(look.Code);
                OutfitInfo outfit = Wardrobe.Outfits[look.Outfit];
                HairInfo hair = Wardrobe.Hairs[look.Hair];

                if (read != look || !outfit.Valid(look.OutfitChoices, kind.Concept) || !hair.Valid(look.HairChoices, kind.Concept) || !outfit.Concepts.HasFlag(kind.Concept) || !hair.Concepts.HasFlag(kind.Concept))
                {
                    problems.Add($"{info.Id} {kind}: {outfit.Name} {look.OutfitChoices.Text} {Why(outfit, look.OutfitChoices, kind)} / {hair.Name} {look.HairChoices.Text} {Why(hair, look.HairChoices, kind)}, read back {read == look}");
                }
            }
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
        Appearances.Valid(services.Catalog.Villagers.First().Attires).ShouldBeTrue();
    }

    /// <summary>No two villagers wear the same thing in any attire, and none has the same wardrobe as another.</summary>
    [Test]
    public void NoTwoVillagersLookAlike()
    {
        IReadOnlyList<VillagerInfo> villagers = services.Catalog.Villagers;

        foreach (AttireKind kind in Enum.GetValues<AttireKind>())
        {
            villagers.Select(info => info.Attires.Of(kind)).Select(look => (look.Outfit, look.OutfitChoices.Text, look.OutfitColor, look.Hair, look.HairChoices.Text, look.Helmet, look.HelmetChoices.Text)).Distinct().Count().ShouldBe(villagers.Count, $"{kind} is the same for two villagers");
        }

        villagers.Select(info => info.Attires.Code).Distinct().Count().ShouldBe(villagers.Count);
        villagers.Select(info => info.Look.Code).Distinct().Count().ShouldBe(villagers.Count);
    }

    /// <summary>A villager's three attires are three different outfits, and only the combat one has a helmet.</summary>
    [Test]
    public void TheAttiresOfOneVillagerDiffer()
    {
        foreach (VillagerInfo info in services.Catalog.Villagers)
        {
            Appearance warm = info.Attires.Warm;
            Appearance cold = info.Attires.Cold;
            Appearance combat = info.Attires.Combat;

            (warm.Outfit, warm.OutfitChoices.Text).ShouldNotBe((cold.Outfit, cold.OutfitChoices.Text), info.Id);
            (warm.Outfit, warm.OutfitChoices.Text).ShouldNotBe((combat.Outfit, combat.OutfitChoices.Text), info.Id);
            (cold.Outfit, cold.OutfitChoices.Text).ShouldNotBe((combat.Outfit, combat.OutfitChoices.Text), info.Id);
            warm.Helmet.ShouldBe(0, info.Id);
            cold.Helmet.ShouldBe(0, info.Id);
            combat.Body.ShouldBe(warm.Body, info.Id);
            combat.Skin.ShouldBe(warm.Skin, info.Id);
            combat.HairColor.ShouldBe(warm.HairColor, info.Id);
        }
    }

    /// <summary>Everyone of the catalog, villager, wanderer or guest at supper, is the same person in every attire: the hairstyle is one, and one colour, other than the dark ones that boots and trousers have anyway, is among the outfit's colours in all three.</summary>
    [Test]
    public void EveryoneIsKnownInEveryAttire()
    {
        int[] dark = [3, 4, 20];
        List<string> problems = [];

        foreach ((string who, Attires attires) in Everyone())
        {
            Appearance[] looks = [attires.Warm, attires.Cold, attires.Combat];
            IEnumerable<int> kept = looks.Select(look => (IEnumerable<int>)[look.OutfitColor, look.OutfitColor2, look.OutfitColor3]).Aggregate((all, colors) => all.Intersect(colors)).Except(dark);

            if (looks.Select(look => look.Hair).Distinct().Count() != 1)
            {
                problems.Add($"{who} changes hairstyle with the attire");
            }

            if (!kept.Any())
            {
                problems.Add($"{who} keeps no colour through the three attires");
            }
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>No two villagers have both the same hair colour and the same hairstyle, or one that is drawn much like it, since the hair is what tells them apart from behind.</summary>
    [Test]
    public void NoTwoVillagersHaveTheSameHair()
    {
        Dictionary<string, string> alike = new() { ["Short curls"] = "Curly", ["Afro puffs"] = "Space buns", ["Beehive"] = "Bouffant", ["Box braids"] = "Dreadlocks" };
        List<string> same = [.. services.Catalog.Villagers
            .GroupBy(info => (alike.GetValueOrDefault(Wardrobe.Hairs[info.Look.Hair].Name, Wardrobe.Hairs[info.Look.Hair].Name), info.Look.HairColor))
            .Where(group => group.Count() > 1)
            .Select(group => string.Join(" and ", group.Select(info => info.Id)))];

        alike.Keys.Concat(alike.Values).ShouldAllBe(name => Wardrobe.Hairs.Any(hair => hair.Name == name));
        same.ShouldBeEmpty(string.Join(", ", same));
    }

    /// <summary>Nobody of the catalog, villager, wanderer or guest at supper, wears an option that another of their choices hides: it would not show on them, and the customize page would not offer it.</summary>
    [Test]
    public void NobodyWearsWhatIsHidden()
    {
        List<(string Who, Attires Attires)> everyone = Everyone();
        List<string> problems = [];

        foreach ((string who, Attires attires) in everyone)
        {
            foreach (AttireKind kind in Enum.GetValues<AttireKind>())
            {
                Appearance look = attires.Of(kind);
                (IVariantSet Set, Choices Choices)[] worn = [(Wardrobe.Outfits[look.Outfit], look.OutfitChoices), (Wardrobe.Hairs[look.Hair], look.HairChoices), (Wardrobe.Helmets[look.Helmet], look.HelmetChoices)];

                foreach ((IVariantSet set, Choices choices) in worn)
                {
                    if (set.Seen(choices).Text != choices.Text)
                    {
                        problems.Add($"{who} {kind}: {set.Name} {Why(set, choices, kind)}");
                    }
                }
            }
        }

        everyone.Count.ShouldBeGreaterThan(80);
        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>The villagers use the whole wardrobe: three outfits in four, more than half of the hairstyles and the whole range of helmets show up among them.</summary>
    [Test]
    public void TheVillagersWearTheWholeWardrobe()
    {
        IEnumerable<Appearance> looks = services.Catalog.Villagers.SelectMany(info => new[] { info.Attires.Warm, info.Attires.Cold, info.Attires.Combat });

        looks.Select(look => look.Outfit).Distinct().Count().ShouldBeGreaterThan(Wardrobe.Outfits.Count * 3 / 4);
        looks.Select(look => look.Hair).Distinct().Count().ShouldBeGreaterThan(Wardrobe.Hairs.Count / 2);
        looks.Select(look => look.Helmet).Distinct().Count().ShouldBe(Wardrobe.Helmets.Count);
    }

    private List<(string Who, Attires Attires)> Everyone()
        =>
        [
            .. services.Catalog.Villagers.Select(info => (info.Id, info.Attires)),
            .. services.Catalog.Visitors.Select(visitor => (visitor.Id, visitor.Attires)),
            .. services.Catalog.SupperGuests.Select(guest => (guest.Name, guest.Attires)),
        ];

    private string Why(IVariantSet set, Choices choices, AttireKind kind)
    {
        List<string> reasons = [];

        for (int axis = 0; axis < set.Axes.Count; axis++)
        {
            int option = Math.Clamp(choices[axis], 0, set.Axes[axis].Options.Count - 1);

            if (!set.Offers(axis, option, kind.Concept))
            {
                reasons.Add($"{set.Axes[axis].Name}={set.Axes[axis].Options[option].Name} is not {kind}");
            }

            string? refusal = set.Refusal(choices, axis, option);

            if (refusal is not null)
            {
                reasons.Add($"{set.Axes[axis].Name}={set.Axes[axis].Options[option].Name}: {refusal}");
            }
        }

        return string.Join("; ", reasons);
    }
}
