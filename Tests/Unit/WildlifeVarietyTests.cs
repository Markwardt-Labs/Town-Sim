namespace Markwardt.TownSim;

/// <summary>Tests of the later birds, tide pool creatures and insects.</summary>
internal sealed class WildlifeVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly string[] birds = ["dipper", "snowy_owl", "sandpiper", "nightjar", "pelican", "cloud_lark", "cove_skua", "spoonbill", "ember_finch", "ptarmigan"];
    private readonly string[] tides = ["rock_barnacle", "goby", "urchin", "chiton", "pipefish", "sunstar", "feather_duster", "cleaner_shrimp", "lantern_anemone", "ghost_shrimp"];
    private readonly string[] insects = ["crane_fly", "pill_bug", "glow_worm", "sand_hopper", "mayfly", "mountain_ringlet"];
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Every list holds the new kinds, each named once.</summary>
    [Test]
    public void TheListsHoldEveryKindOnce()
    {
        catalog.Birds.Count.ShouldBeGreaterThanOrEqualTo(35);
        catalog.Tidelings.Count.ShouldBe(20);
        catalog.Critters.Count.ShouldBeGreaterThanOrEqualTo(50);
        catalog.Birds.Select(bird => bird.Id).ShouldBeUnique();
        catalog.Tidelings.Select(creature => creature.Id).ShouldBeUnique();
        catalog.Critters.Select(critter => critter.Id).ShouldBeUnique();
        catalog.Birds.Select(bird => bird.Name).ShouldBeUnique();
        catalog.Tidelings.Select(creature => creature.Name).ShouldBeUnique();
        birds.ShouldBeSubsetOf(catalog.Birds.Select(bird => bird.Id));
        tides.ShouldBeSubsetOf(catalog.Tidelings.Select(creature => creature.Id));
        insects.ShouldBeSubsetOf(catalog.Critters.Select(critter => critter.Id));
    }

    /// <summary>Every new kind has all of its pictures.</summary>
    [Test]
    public void EachHasItsArt()
    {
        foreach (string bird in birds)
        {
            art.Has("bird_" + bird).ShouldBeTrue(bird);
            art.Has($"bird_{bird}_peck").ShouldBeTrue(bird);
        }

        foreach (string tide in tides)
        {
            art.Has("tidepool_" + tide).ShouldBeTrue(tide);
            art.Has($"tidepool_{tide}_1").ShouldBeTrue(tide);
        }

        foreach (string insect in insects)
        {
            art.Has("critter_" + insect).ShouldBeTrue(insect);
            art.Has("item_" + insect).ShouldBeTrue(insect);
            art.Has("tank_" + insect).ShouldBeTrue(insect);
            catalog.Items[insect].Kind.ShouldBe(ItemKind.Bug);
            catalog.Items[insect].Price.ShouldBeGreaterThan(0);
        }
    }

    /// <summary>Each comes where and when something can be done about it: its season, hour and place exist (one the older ones already use), and a bird's food is a real item.</summary>
    [Test]
    public void EachCanTurnUp()
    {
        HashSet<string> places = [.. catalog.Birds.Where(old => !birds.Contains(old.Id)).SelectMany(old => old.Maps), .. catalog.Critters.Where(old => !insects.Contains(old.Id)).SelectMany(old => old.Maps), .. catalog.Islands.Select(island => island.Id)];

        foreach (BirdInfo bird in catalog.Birds.Where(known => birds.Contains(known.Id)))
        {
            bird.Seasons.ShouldNotBeEmpty();
            bird.Phases.ShouldNotBeEmpty();
            bird.Diet.ShouldNotBeEmpty();
            bird.Diet.ShouldAllBe(food => catalog.Items.ContainsKey(food));
            bird.Maps.ShouldAllBe(place => places.Contains(place), bird.Id);
            bird.Weight.ShouldBeGreaterThan(0);
            bird.Hint.ShouldNotBeEmpty();
        }

        foreach (CritterInfo critter in catalog.Critters.Where(known => insects.Contains(known.Id)))
        {
            critter.Seasons.ShouldNotBeEmpty();
            critter.Phases.ShouldNotBeEmpty();
            critter.Maps.ShouldAllBe(place => places.Contains(place), critter.Id);
        }

        foreach (TideInfo creature in catalog.Tidelings.Where(known => tides.Contains(known.Id)))
        {
            creature.Seasons.ShouldNotBeEmpty();
            creature.Weight.ShouldBeGreaterThan(0);
            creature.Sight.ShouldNotBeEmpty();
        }

        foreach (Season season in Enum.GetValues<Season>())
        {
            catalog.Tidelings.Count(creature => creature.Seasons.Contains(season)).ShouldBeGreaterThanOrEqualTo(8);
        }
    }

    /// <summary>A pelican comes for a big fish at the coast, and a nightjar for a netted insect at dusk.</summary>
    [Test]
    public void FeedersDrawTheNewBirds()
    {
        BirdInfo pelican = catalog.Birds.Single(bird => bird.Id == "pelican");
        pelican.Diet.ShouldContain("tuna");
        pelican.Maps.ShouldContain("coast");
        BirdInfo nightjar = catalog.Birds.Single(bird => bird.Id == "nightjar");
        nightjar.Phases.ShouldBe([DayPhase.Evening]);
        nightjar.Diet.ShouldAllBe(food => catalog.Items[food].Kind == ItemKind.Bug);
    }

    /// <summary>Each far island has a bird of its own, whose food and trinkets exist, and the corsair's skua leaves coins.</summary>
    [Test]
    public void EveryIslandHasABird()
    {
        foreach (IslandInfo island in catalog.Islands)
        {
            catalog.Birds.Count(bird => birds.Contains(bird.Id) && bird.Maps.SequenceEqual([island.Id])).ShouldBeGreaterThan(0, island.Id);
        }

        BirdInfo skua = catalog.Birds.Single(bird => bird.Id == "cove_skua");
        skua.Trinkets.ShouldAllBe(trinket => catalog.Items.ContainsKey(trinket));
        skua.Trinkets.ShouldContain("doubloon");
    }

    /// <summary>The reef and the sea cave have creatures of their own, and every pool place has one for each season.</summary>
    [Test]
    public void ReefAndCavePoolsHaveTheirOwn()
    {
        catalog.Tidelings.Single(creature => creature.Id == "feather_duster").Maps.ShouldBe(["reef"]);
        catalog.Tidelings.Single(creature => creature.Id == "lantern_anemone").Maps.ShouldBe(["seacave"]);
        catalog.Tidelings.Where(creature => creature.Maps.Contains("reef") || creature.Maps.Contains("seacave")).Count().ShouldBe(4);

        foreach (string place in (string[])["coast", "isle", "headland", "reef", "seacave", "corsair", "mangrove", "cinder", "glacier"])
        {
            foreach (Season season in Enum.GetValues<Season>())
            {
                catalog.Tidelings.Count(creature => creature.Maps.Contains(place) && creature.Seasons.Contains(season)).ShouldBeGreaterThan(0, place);
            }
        }
    }

    /// <summary>The tide leaves pools on the reef, in the sea cave and on every island, each beside the water and with its own creature.</summary>
    [Test]
    public void PoolsAppearOnTheNewShores()
    {
        TestGame game = new();

        foreach (IslandInfo island in catalog.Islands)
        {
            game.State.Maps[island.Id] = game.Services.Generator.Island(island, 7);
        }

        game.Services.TidePools.NewDay(game.Context);

        foreach (string area in (string[])["reef", "seacave", "corsair", "mangrove", "cinder", "glacier"])
        {
            MapState map = game.State.MapOf(area).ShouldNotBeNull(area);
            List<string> kinds = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.TidePool).Select(pair => pair.Value.Item)];
            kinds.ShouldNotBeEmpty(area);
            kinds.ShouldBeUnique();
            kinds.ShouldAllBe(kind => catalog.Tidelings.Single(creature => creature.Id == kind).Maps.Contains(area), area);
        }
    }

    /// <summary>A feeder set down on a far island is filled, and draws that island's own bird.</summary>
    [Test]
    public void FeedersOnAnIslandDrawItsBird()
    {
        TestGame game = new();
        game.State.Phase = DayPhase.Morning;

        foreach ((string island, string food, string kind) in (ReadOnlySpan<(string, string, string)>)[("corsair", "sardine", "cove_skua"), ("mangrove", "crayfish", "spoonbill"), ("cinder", "cinder_chili", "ember_finch"), ("glacier", "frostberry", "ptarmigan")])
        {
            MapState map = game.State.Maps[island] = game.Services.Generator.Island(catalog.Islands.Single(known => known.Id == island), 7);
            Cell spot = map.Places["spawn"];
            game.Stand(game.Player, spot, island);
            Cell feeder = new(spot.X + 1, spot.Y - 1);
            game.Clear(map, feeder, 1);
            map.Objects[map.Index(feeder)] = new MapObject { Kind = ObjectKind.Placed, Item = "bird_feeder", Health = 1, Text = food, Yield = 10 };
            game.State.Birds.Clear();

            for (int step = 0; step < 4000 && game.State.Birds.Count == 0; step++)
            {
                game.Services.Birds.Update(game.Context, 0.1f);
            }

            game.State.Birds.ShouldHaveSingleItem().Kind.ShouldBe(kind);
        }
    }
}
