namespace Markwardt.TownSim;

/// <summary>Tests of the wanderers and travellers: how they dress, the errands they set, the news they bring back and how a farmer deals with them.</summary>
internal sealed class TravellerTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every wanderer and every traveller at supper has three attires that are valid for their concept, and none looks like another in any of them.</summary>
    [Test]
    public void EveryTravellerWearsThreeValidAttires()
    {
        List<(string Who, Attires Attires)> everyone = [.. catalog.Visitors.Select(visitor => (visitor.Id, visitor.Attires)), .. catalog.SupperGuests.Select(guest => (guest.Name, guest.Attires))];
        List<string> problems = [];

        catalog.Visitors.Count.ShouldBeGreaterThanOrEqualTo(30);
        catalog.SupperGuests.Count.ShouldBeGreaterThanOrEqualTo(16);

        foreach ((string who, Attires attires) in everyone)
        {
            foreach (AttireKind kind in Enum.GetValues<AttireKind>())
            {
                Appearance look = attires.Of(kind);
                OutfitInfo outfit = Wardrobe.Outfits[look.Outfit];
                HairInfo hair = Wardrobe.Hairs[look.Hair];

                if (Appearance.Parse(look.Code) != look || !outfit.Valid(look.OutfitChoices, kind.Concept) || !hair.Valid(look.HairChoices, kind.Concept) || !outfit.Concepts.HasFlag(kind.Concept) || !hair.Concepts.HasFlag(kind.Concept))
                {
                    problems.Add($"{who} {kind}: {outfit.Name} / {hair.Name}");
                }
            }

            new[] { attires.Warm.Outfit, attires.Cold.Outfit, attires.Combat.Outfit }.Distinct().Count().ShouldBe(3, who);
            attires.Combat.Helmet.ShouldBeGreaterThan(0, who);
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));

        foreach (AttireKind kind in Enum.GetValues<AttireKind>())
        {
            List<(int, string, int, int, int, int, int)> seen = [.. everyone.Select(pair => pair.Attires.Of(kind)).Concat(catalog.Villagers.Select(info => info.Attires.Of(kind))).Select(look => (look.Outfit, look.OutfitChoices.Text, look.OutfitColor, look.OutfitColor2, look.Hair, look.Helmet, look.Skin))];
            seen.Distinct().Count().ShouldBe(seen.Count, $"{kind} is the same for two characters");
        }

        everyone.Select(pair => pair.Attires.Warm.Code).Distinct().Count().ShouldBe(everyone.Count);
    }

    /// <summary>Whoever is at the tavern in winter wears the cold attire and otherwise the warm one.</summary>
    [Test]
    public void ADinerDressesForTheSeason()
    {
        TestGame game = new(7, "Ada");

        game.World.Day = 85;
        game.State.IsCold("tavern_room", "settlement").ShouldBeTrue();
        game.World.Day = 57;
        game.State.IsCold("tavern_room", "settlement").ShouldBeFalse();
    }

    /// <summary>Twelve wanderers set an errand of three steps, each asking for something real and giving something real, and every wanderer has news to bring back.</summary>
    [Test]
    public void EveryWandererHasErrandsAndNews()
    {
        catalog.Visitors.Count(visitor => visitor.Chain.Count >= 3).ShouldBeGreaterThanOrEqualTo(12);
        catalog.Visitors.ShouldAllBe(visitor => visitor.News.Count >= 2, "every wanderer has news");
        TestGame game = new(7, "Ada");
        List<string> faults = [];

        foreach (VisitorInfo visitor in catalog.Visitors)
        {
            foreach (VisitorStep step in visitor.Chain)
            {
                if (!catalog.Items.ContainsKey(step.Wants) || !catalog.Items.ContainsKey(step.Gives) || step.Count < 1 || step.GivesCount < 1 || step.Ask.Length is 0 or > 200 || step.Words.Length is 0 or > 200 || step.Ask.Contains('\u2014') || step.Words.Contains('\u2014'))
                {
                    faults.Add($"{visitor.Id} {step.Wants}->{step.Gives}");
                }

                game.Context.Holds(game.Player, null, step.Needs);
            }

            foreach (VisitorNews news in visitor.News)
            {
                if (news.Text.Length is 0 or > 200 || news.Text.Contains('\u2014') || news.Needs.Count == 0)
                {
                    faults.Add($"{visitor.Id} news {news.Text}");
                }

                game.Context.Holds(game.Player, null, news.Needs);
            }

            if (visitor.Stock.Any(stock => !catalog.Items.ContainsKey(stock.Item)) || !catalog.Items.ContainsKey(visitor.Wants) || !catalog.Items.ContainsKey(visitor.Gives))
            {
                faults.Add($"{visitor.Id} stock or swap");
            }
        }

        faults.ShouldBeEmpty();
        catalog.Visitors.SelectMany(visitor => visitor.Chain.SelectMany(step => new[] { step.Ask, step.Words }).Concat(visitor.News.Select(news => news.Text)).Concat([visitor.Greeting, visitor.Thanks])).GroupBy(line => line).Where(group => group.Count() > 1).ShouldBeEmpty();
    }

    /// <summary>A farmer who hands over what a step wants is paid, the next step opens, the last sets a fact for the world, and the same news is never told twice.</summary>
    [Test]
    public void AnErrandIsWorkedStepByStep()
    {
        TestGame game = new(7, "Ada");
        PlayerState ada = game.Player;
        VisitorInfo pimm = catalog.Visitors.First(visitor => visitor.Id == "pimm");

        (string? ask, bool traded) = game.Context.Wayfare(ada, pimm);

        traded.ShouldBeFalse();
        ask.ShouldBe(pimm.Chain[0].Ask);

        foreach (VisitorStep step in pimm.Chain)
        {
            game.Hold(ada, step.Wants, step.Count);
            (string? said, bool handed) = game.Context.Wayfare(ada, pimm);

            handed.ShouldBeTrue();
            said.ShouldBe(step.Words);
            ada.Inventory.CountOf(step.Gives).ShouldBeGreaterThanOrEqualTo(step.GivesCount);
        }

        ada.Arcs["trav_pimm"].ShouldBe(3);
        game.World.Total("fact_trav_pimm").ShouldBe(1);
        game.World.Total("traveller_chains").ShouldBe(1);
        game.Context.Holds(ada, null, "fact:trav_pimm").ShouldBeTrue();

        game.World.Count("festivals");
        (string? news, _) = game.Context.Wayfare(ada, pimm);
        news.ShouldNotBeNull();
        pimm.News.Select(known => known.Text).ShouldContain(news);
        (string? again, _) = game.Context.Wayfare(ada, pimm);
        again.ShouldNotBe(news);
    }
}
