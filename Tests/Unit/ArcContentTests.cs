namespace Markwardt.TownSim;

/// <summary>Tests that every villager's personal story is complete, refers to real things, can be reached and plays through the scene player.</summary>
internal sealed class ArcContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private TestGame game = null!;
    private PlayerState ada = null!;

    /// <summary>Starts a world with one farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada");
        ada = game.State.Players["ada"];
    }

    /// <summary>Every villager has a story of at least three scenes, told at rising friendship, and nothing about the first asks much.</summary>
    [Test]
    public void EveryVillagerHasAStoryOfRisingScenes()
    {
        catalog.Arcs.Count.ShouldBe(catalog.Villagers.Count);
        catalog.Arcs.Select(arc => arc.Villager).ShouldBe(catalog.Villagers.Select(villager => villager.Id), true);
        catalog.Arcs.Sum(arc => arc.Scenes.Count).ShouldBeGreaterThanOrEqualTo(108);

        foreach (ArcInfo arc in catalog.Arcs)
        {
            arc.Scenes.Count.ShouldBeGreaterThanOrEqualTo(3, arc.Id);
            arc.Scenes.Select(scene => scene.Hearts).ShouldBeInOrder(SortDirection.Ascending, arc.Id);
            arc.Scenes[0].Hearts.ShouldBeLessThanOrEqualTo(4, arc.Id);
            arc.Scenes[^1].Hearts.ShouldBeLessThanOrEqualTo(10, arc.Id);
        }

        catalog.Arcs.Select(arc => arc.Title).ShouldBeUnique();
        catalog.Arcs.SelectMany(arc => arc.Scenes).Select(scene => scene.Id).ShouldBeUnique();
    }

    /// <summary>Every scene has a play of the same villager that asks something with at least two ways to answer, and speakers who exist.</summary>
    [Test]
    public void EveryScenePlaysAndAsks()
    {
        HashSet<string> emotes = ["wave", "heart", "laugh", "lookout", "dance"];

        foreach (ArcInfo arc in catalog.Arcs)
        {
            foreach (ArcScene scene in arc.Scenes)
            {
                PlayInfo play = catalog.Plays.Single(known => known.Id == scene.Id);
                play.Villager.ShouldBe(arc.Villager, scene.Id);
                play.Beats.ShouldContain(beat => beat.Kind == BeatKind.Say, scene.Id);

                List<BeatInfo> asks = [.. play.Beats.Where(beat => beat.Kind == BeatKind.Ask)];
                asks.Count.ShouldBeGreaterThanOrEqualTo(1, scene.Id);
                asks.ShouldAllBe(ask => ask.Options.Count >= 2 && ask.Options.All(option => emotes.Contains(option.Emote)), scene.Id);
                asks.SelectMany(ask => ask.Options).Select(option => option.Emote).Distinct().Count().ShouldBeGreaterThanOrEqualTo(2, scene.Id);

                foreach (BeatInfo beat in play.Beats.Concat(asks.SelectMany(ask => ask.Options).SelectMany(option => option.Then)).Where(beat => beat.Kind == BeatKind.Say))
                {
                    beat.Text.Length.ShouldBeGreaterThan(0, scene.Id);
                    beat.Text.ShouldNotContain('\u2014', scene.Id);
                    (beat.Who.Length == 0 || beat.Who == "you" || catalog.Villager(beat.Who) is not null).ShouldBeTrue($"{scene.Id}: {beat.Who}");
                }
            }
        }
    }

    /// <summary>Every consequence a choice can have names something that exists, and every ware a story stocks is on its shelf to be stocked.</summary>
    [Test]
    public void EveryOutcomeIsReal()
    {
        int kinds = 0;
        HashSet<string> seen = [];
        List<string> cheap = [];

        foreach (ArcInfo arc in catalog.Arcs)
        {
            HashSet<string> stocked = [];

            foreach (ArcScene scene in arc.Scenes)
            {
                foreach (string outcome in catalog.Plays.Single(known => known.Id == scene.Id).Beats.Where(beat => beat.Kind == BeatKind.Ask).SelectMany(beat => beat.Options).Select(option => option.Outcome).OfType<string>().SelectMany(text => text.Split(';')))
                {
                    string[] parts = outcome.Split(':');
                    seen.Add(parts[0]);
                    kinds++;

                    switch (parts[0])
                    {
                        case "item":
                            catalog.Items.ShouldContainKey(parts[1], outcome);
                            break;
                        case "points":
                            int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture).ShouldBeInRange(1, 250, outcome);
                            break;
                        case "skill":
                            Enum.TryParse(parts[1], true, out SkillKind _).ShouldBeTrue(outcome);
                            int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture).ShouldBeGreaterThan(0, outcome);
                            break;
                        case "lore":
                            catalog.Chronicle.ShouldContain(entry => entry.Id == parts[1], outcome);
                            break;
                        case "recipe":
                            catalog.Recipes.Any(recipe => recipe.Output == parts[1] && recipe.Teacher != null).ShouldBeTrue(outcome);
                            break;
                        case "stock":
                            stocked.Add(parts[1]);
                            arc.Wares.ShouldContain(ware => ware.Item == parts[1], outcome);
                            break;
                        case "fact":
                            parts[1].ShouldNotBeNullOrWhiteSpace(outcome);
                            break;
                        default:
                            throw new ShouldAssertException($"{scene.Id}: unknown outcome {outcome}");
                    }
                }
            }

            foreach (ShopItem ware in arc.Wares)
            {
                catalog.Items.ShouldContainKey(ware.Item, arc.Id);
                stocked.ShouldContain(ware.Item, arc.Id);

                if (ware.Price < catalog.Items[ware.Item].Price)
                {
                    cheap.Add($"{arc.Villager} {ware.Item} {ware.Price}<{catalog.Items[ware.Item].Price}");
                }
            }
        }

        cheap.ShouldBeEmpty();

        kinds.ShouldBeGreaterThan(100);
        seen.ShouldBe(["item", "points", "skill", "lore", "recipe", "stock", "fact"], true);
    }

    /// <summary>Every story's lore page is in the chronicle, and every recipe a story teaches has a teacher whose own lesson it also is.</summary>
    [Test]
    public void StoriesLeaveLoreAndRecipesWithTheirTellers()
    {
        foreach (ArcInfo arc in catalog.Arcs)
        {
            catalog.Chronicle.ShouldContain(entry => entry.Id == $"{arc.Villager}_lore", arc.Id);
        }

        foreach (string output in catalog.Arcs.SelectMany(arc => arc.Scenes.SelectMany(scene => catalog.Plays.Single(known => known.Id == scene.Id).Beats.Where(beat => beat.Kind == BeatKind.Ask).SelectMany(beat => beat.Options).Select(option => option.Outcome).OfType<string>().Where(outcome => outcome.StartsWith("recipe:", StringComparison.Ordinal)).Select(outcome => $"{arc.Villager}:{outcome[7..]}"))))
        {
            string[] parts = output.Split(':');
            catalog.Recipes.Single(recipe => recipe.Output == parts[1]).Teacher.ShouldBe(parts[0], output);
        }

        catalog.Chronicle.Select(entry => entry.Id).ShouldBeUnique();
        catalog.Chronicle.ShouldAllBe(entry => entry.Text.Length > 20 && !entry.Text.Contains('\u2014'));
    }

    /// <summary>A chapter is only told when the hearts are there, the hour is right and the place is the place, and each chapter follows the last.</summary>
    [Test]
    public void ChaptersOpenOnlyWhenTheirConditionsHold()
    {
        ArcInfo arc = catalog.Arcs.Single(known => known.Villager == "rowan");
        ArcScene first = arc.Scenes[0];
        float inside = first.Window!.Value.Begins + 5;
        float outside = first.Window!.Value.Ends + 300;

        game.Services.Errands.Chapter(game.Context, ada, "rowan", inside).ShouldBeNull("no friendship yet");

        ada.Relationship("rowan").Level = first.Hearts / 2;
        game.Services.Errands.Chapter(game.Context, ada, "rowan", outside).ShouldBeNull("wrong hour");
        game.Services.Errands.Chapter(game.Context, ada, "rowan", inside)!.Id.ShouldBe(first.Id);

        ada.Arcs["rowan"] = 1;
        ada.Relationship("rowan").Level = arc.Scenes[1].Hearts / 2;
        game.Services.Errands.Chapter(game.Context, ada, "rowan", arc.Scenes[1].Window!.Value.Begins + 5)!.Id.ShouldBe(arc.Scenes[1].Id, "the next one follows");
        ada.Arcs["rowan"] = arc.Scenes.Count;
        game.Services.Errands.Chapter(game.Context, ada, "rowan", inside).ShouldBeNull("the story is told");

        ArcScene housed = catalog.Arcs.Single(known => known.Villager == "bram").Scenes[1];
        ada.Relationship("bram").Level = 5;
        ada.Arcs["bram"] = 1;
        game.Services.Errands.Chapter(game.Context, ada, "bram", housed.Window!.Value.Begins + 5).ShouldBeNull("not in the house");
        ada.Map = housed.Map!;
        game.Services.Errands.Chapter(game.Context, ada, "bram", housed.Window!.Value.Begins + 5)!.Id.ShouldBe(housed.Id);

        foreach (ArcScene scene in catalog.Arcs.SelectMany(known => known.Scenes).Where(known => known.Map is not null))
        {
            scene.Map.ShouldStartWith("house_");
            catalog.Villager(scene.Map![6..]).ShouldNotBeNull(scene.Id);
            (scene.Window is null || scene.Window == HourWindow.Night).ShouldBeTrue(scene.Id);
        }
    }

    /// <summary>Told in the talk, a chapter plays out through the scene player, grants what its answers earned and marks itself seen, and the last one closes the story.</summary>
    [Test]
    public void AStoryPlaysToItsEnd()
    {
        game.State.Minutes = 600;
        int expected = 0;

        foreach (string villager in (ReadOnlySpan<string>)["rowan", "sable", "orrin", "halvard", "mags", "soot"])
        {
            ArcInfo arc = catalog.Arcs.Single(known => known.Villager == villager);
            game.Meet(ada, villager);
            ada.Relationship(villager).Level = 5;
            int pick = 0;
            int told = 0;

            while (ada.Arcs.GetValueOrDefault(villager) < arc.Scenes.Count)
            {
                ArcScene scene = arc.Scenes.Next(ada.Arcs.GetValueOrDefault(villager), _ => true)!;
                Satisfy(scene);
                game.State.Minutes = scene.Window?.Begins + 5 ?? 600;
                game.Meet(ada, villager);
                ada.Conversation = new Conversation { Villager = villager };
                game.Send(ada, CommandKind.Arc, text: villager);

                game.State.Scene.ShouldNotBeNull(scene.Id);
                game.State.Scene!.Kind.ShouldBe(SceneKind.Arc);
                string told1 = game.State.Scene.Task;

                for (int step = 0; step < 3000 && game.State.Scene is not null; step++)
                {
                    if (ada.Conversation is { Staged: true, Choices.Count: > 0 } talk)
                    {
                        game.Send(ada, CommandKind.Reply, text: talk.Choices[talk.Choices.Count > 1 ? pick++ % talk.Choices.Count : 0]);
                    }

                    game.Run(0.2f);
                }

                game.State.Scene.ShouldBeNull(scene.Id);
                told++;
                ada.Arcs[villager].ShouldBe(arc.Scenes.After(arc.Scenes.ToList().FindIndex(known => known.Id == told1)), scene.Id);
                ada.Conversation = null;
                ada.Map = "settlement";
            }

            told.ShouldBe(arc.Scenes.Count(scene => scene.Slot == 0) + arc.Scenes.Where(scene => scene.Slot != 0).Select(scene => scene.Slot).Distinct().Count(), villager);
            game.World.Told.ShouldContain(villager);
            expected += told;
        }

        game.World.Total("arcs_told").ShouldBe(6);
        game.World.Total("arc_scenes").ShouldBe(expected);
    }

    /// <summary>Whatever a scene's answers earned reaches the player: items, friendship, skill, lore, recipes and wares, for every story.</summary>
    [Test]
    public void EveryOutcomeIsGranted()
    {
        foreach (ArcInfo arc in catalog.Arcs)
        {
            game.Meet(ada, arc.Villager);

            foreach (ArcScene scene in arc.Scenes)
            {
                List<string> outcomes = [.. catalog.Plays.Single(known => known.Id == scene.Id).Beats.Where(beat => beat.Kind == BeatKind.Ask).SelectMany(beat => beat.Options).Select(option => option.Outcome).OfType<string>().SelectMany(text => text.Split(';')).Where(text => !text.StartsWith("fact:", StringComparison.Ordinal))];
                SceneRun run = new() { Play = scene.Id, Kind = SceneKind.Arc, Villager = arc.Villager, Task = scene.Id, Personal = true };
                game.Services.Cinema.Begin(game.Context, ada, run).ShouldBeTrue(scene.Id);
                run.Beats = [new BeatInfo { Kind = BeatKind.Say, Who = arc.Villager, Text = "Well." }];
                run.Outcomes = outcomes;
                game.Watch(ada);
                game.State.Scene.ShouldBeNull(scene.Id);
            }

            ada.Arcs[arc.Villager].ShouldBe(arc.Scenes.Count, arc.Id);
        }

        foreach (string outcome in catalog.Arcs.SelectMany(arc => arc.Scenes.SelectMany(scene => catalog.Plays.Single(known => known.Id == scene.Id).Beats.Where(beat => beat.Kind == BeatKind.Ask).SelectMany(beat => beat.Options).Select(option => option.Outcome).OfType<string>().SelectMany(text => text.Split(';')).Select(text => $"{arc.Villager}|{text}"))))
        {
            string[] parts = outcome.Split('|', ':');

            switch (parts[1])
            {
                case "lore":
                    game.World.Lore.ShouldContain(parts[2], outcome);
                    break;
                case "recipe":
                    game.World.Taught.ShouldContain(parts[2], outcome);
                    break;
                case "stock":
                    game.World.Stocked.ShouldContain($"{parts[0]}:{parts[2]}", outcome);
                    break;
                case "item":
                    (ada.Inventory.CountOf(parts[2]) > 0 || game.State.Drops.Any(drop => drop.Item == parts[2])).ShouldBeTrue(outcome);
                    break;
            }
        }

        game.World.Total("arcs_told").ShouldBe(catalog.Villagers.Count);
        game.World.Total("lore").ShouldBe(game.World.Lore.Count(id => catalog.Chronicle.Any(entry => entry.Id == id)));
        game.World.Achievements.Clear();
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("hearth_valley");
        game.World.Achievements.ShouldContain("every_chapter");
    }

    /// <summary>A learned recipe is taught from then on, wherever the teacher stands, and a stocked ware shows on the shelf.</summary>
    [Test]
    public void LearnedRecipesAndStockedWaresCount()
    {
        ArcInfo arc = catalog.Arcs.Single(known => known.Villager == "rowan");
        VillagerInfo rowan = catalog.Villager("rowan")!;
        catalog.Shelf(game.World, rowan).ShouldNotContain(offer => offer.Item == arc.Wares[0].Item && rowan.Stock.All(own => own.Item != offer.Item));

        game.World.Stocked.Add($"rowan:{arc.Wares[0].Item}");
        catalog.Shelf(game.World, rowan).ShouldContain(offer => offer.Item == arc.Wares[0].Item);

        RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == "plated_vest");
        recipe.Taught(game.State).ShouldBeFalse();
        game.World.Taught.Add("plated_vest");
        recipe.Taught(game.State).ShouldBeTrue();
        recipe.KnownBy(game.State).ShouldBeTrue();
    }

    /// <summary>The neighbors' chats that speak of the stories are all there and in order, and the dungeon and country carvings are written.</summary>
    [Test]
    public void TheWorldHasItsTexts()
    {
        List<ChatInfo> chats = Made<ChatInfo>("ArcChats");
        chats.Count.ShouldBeGreaterThanOrEqualTo(20);
        chats.ShouldAllBe(chat => catalog.Chats.Contains(chat) && catalog.Villager(chat.Villager) != null && chat.Opening.Length > 20 && chat.Closing.Length > 10);

        catalog.Chronicle.Count.ShouldBeGreaterThanOrEqualTo(30);
        catalog.Inscriptions.Count.ShouldBeGreaterThanOrEqualTo(24);
        catalog.Inscriptions.Select(inscription => inscription.Id).ShouldBeUnique();
        catalog.Inscriptions.ShouldAllBe(inscription => inscription.Text.Length > 10 && !inscription.Text.Contains('\u2014'));
    }

    /// <summary>Every villager has a second act of at least three more scenes, whose endings branch on what was chosen earlier, with a plain ending when none of those was.</summary>
    [Test]
    public void SecondActsBranchOnWhatWasChosen()
    {
        foreach (ArcInfo arc in catalog.Arcs)
        {
            arc.Scenes.Count.ShouldBeGreaterThanOrEqualTo(6, arc.Id);
            arc.Scenes.Where(scene => scene.Slot == 0).Count().ShouldBeGreaterThanOrEqualTo(5, arc.Id);

            List<ArcScene> ending = [.. arc.Scenes.Where(scene => scene.Slot != 0)];
            ending.Count.ShouldBeGreaterThanOrEqualTo(2, arc.Id);
            ending.Select(scene => scene.Slot).Distinct().Count().ShouldBe(1, arc.Id);
            ending[^1].Needs.ShouldBeEmpty(arc.Id);
            ending[0].Needs.ShouldNotBeEmpty(arc.Id);
            arc.Scenes[^1].ShouldBe(ending[^1]);

            HashSet<string> made = [.. arc.Scenes.SelectMany(scene => catalog.Plays.Single(known => known.Id == scene.Id).Beats.Where(beat => beat.Kind == BeatKind.Ask).SelectMany(beat => beat.Options).Select(option => option.Outcome).OfType<string>().SelectMany(text => text.Split(';')).Where(text => text.StartsWith("fact:", StringComparison.Ordinal)).Select(text => text[5..]))];
            List<string> asked = [.. arc.Scenes.SelectMany(scene => scene.Needs).Concat(arc.Scenes.SelectMany(scene => catalog.Plays.Single(known => known.Id == scene.Id).Beats.SelectMany(beat => beat.Needs))).Where(need => need.StartsWith("fact:", StringComparison.Ordinal)).Select(need => need[5..])];

            asked.Count.ShouldBeGreaterThanOrEqualTo(4, arc.Id);
            asked.Where(fact => !made.Contains(fact)).ShouldBeEmpty(arc.Id);

            foreach (string need in arc.Scenes.SelectMany(scene => scene.Needs))
            {
                game.Context.Holds(ada, null, need);
            }
        }
    }

    private void Satisfy(ArcScene scene)
    {
        foreach (string need in scene.Needs)
        {
            string[] parts = need.Split(':');

            switch (parts[0])
            {
                case "tier":
                    game.World.Tier = Math.Max(game.World.Tier, int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture));
                    break;
                case "season":
                    game.World.Day = 1 + (28 * (int)Enum.Parse<Season>(parts[1], true));
                    break;
                case "year":
                    game.World.Day = Math.Max(game.World.Day, 112 * (int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture) - 1) + 1);
                    break;
            }
        }
    }

    private List<T> Made<T>(string method)
        => [.. ((IEnumerable<T>)typeof(Catalog).GetMethod(method, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(catalog, null)!)];
}
