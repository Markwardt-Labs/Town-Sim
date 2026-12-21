namespace Markwardt.TownSim;

/// <summary>Tests that the stories among several villagers are complete, refer to real things, remember what was chosen and play through the scene player.</summary>
internal sealed class SagaContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>There are twelve sagas of two to four villagers and at least three scenes each, told by their own cast, and their themes differ.</summary>
    [Test]
    public void TwelveSagasAmongTwoToFourNeighbors()
    {
        IReadOnlyList<SagaInfo> sagas = catalog.Tales.Sagas;

        sagas.Count.ShouldBeGreaterThanOrEqualTo(12);
        sagas.Select(saga => saga.Id).ShouldBeUnique();
        sagas.Select(saga => saga.Title).ShouldBeUnique();
        sagas.SelectMany(saga => saga.Scenes).Select(scene => scene.Id).ShouldBeUnique();

        foreach (SagaInfo saga in sagas)
        {
            saga.Cast.Count.ShouldBeInRange(2, 4, saga.Id);
            saga.Cast.ShouldAllBe(who => catalog.Villager(who) != null, saga.Id);
            saga.Cast.Distinct().Count().ShouldBe(saga.Cast.Count, saga.Id);
            saga.Scenes.Count.ShouldBeGreaterThanOrEqualTo(3, saga.Id);

            foreach (ArcScene scene in saga.Scenes)
            {
                scene.Saga.ShouldBe(saga.Id);
                saga.Cast.ShouldContain(scene.Teller!, scene.Id);
                scene.Hearts.ShouldBeInRange(0, 10, scene.Id);
            }

            saga.Scenes.Select(scene => scene.Hearts).Max().ShouldBeLessThanOrEqualTo(8, saga.Id);
        }
    }

    /// <summary>Every scene is a play of its teller whose speakers are of the cast, which asks something with two ways to answer, and whose lines are short and clean.</summary>
    [Test]
    public void EverySceneIsWrittenWell()
    {
        HashSet<string> emotes = ["wave", "heart", "laugh", "lookout", "dance"];
        List<string> faults = [];

        foreach (SagaInfo saga in catalog.Tales.Sagas)
        {
            foreach (ArcScene scene in saga.Scenes)
            {
                PlayInfo play = catalog.Plays.Single(known => known.Id == scene.Id);
                play.Villager.ShouldBe(scene.Teller, scene.Id);
                List<BeatInfo> all = [.. play.Beats.Concat(play.Beats.SelectMany(beat => beat.Options).SelectMany(option => option.Then))];

                foreach (BeatInfo beat in all.Where(beat => beat.Kind == BeatKind.Say))
                {
                    if (!saga.Cast.Contains(beat.Who) || beat.Text.Length is 0 or > 230 || beat.Text.Contains('\u2014') || beat.Text.Contains('"') || beat.Text != beat.Text.Trim())
                    {
                        faults.Add($"{scene.Id}: {beat.Who} {beat.Text}");
                    }
                }

                List<BeatInfo> asks = [.. play.Beats.Where(beat => beat.Kind == BeatKind.Ask)];
                asks.Count.ShouldBeGreaterThanOrEqualTo(1, scene.Id);
                asks.ShouldAllBe(ask => ask.Options.Count >= 2 && ask.Options.All(option => emotes.Contains(option.Emote)), scene.Id);
                asks.SelectMany(ask => ask.Options).Select(option => option.Emote).Distinct().Count().ShouldBeGreaterThanOrEqualTo(2, scene.Id);
            }
        }

        faults.ShouldBeEmpty(string.Join("\n", faults));
        catalog.Tales.Sagas.SelectMany(saga => saga.Scenes).SelectMany(scene => catalog.Plays.Single(known => known.Id == scene.Id).Beats.Where(beat => beat.Kind == BeatKind.Say).Select(beat => beat.Text)).GroupBy(text => text).Where(group => group.Count() > 1).ShouldBeEmpty();
    }

    /// <summary>Every consequence is real, and every choice a later line depends on is made by some answer of the same saga.</summary>
    [Test]
    public void ChoicesAreRememberedAndRewardsExist()
    {
        TestGame game = new(7, "Ada");

        foreach (SagaInfo saga in catalog.Tales.Sagas)
        {
            List<string> outcomes = [.. saga.Scenes.SelectMany(scene => catalog.Plays.Single(known => known.Id == scene.Id).Beats.Where(beat => beat.Kind == BeatKind.Ask).SelectMany(beat => beat.Options).Select(option => option.Outcome).OfType<string>().SelectMany(text => text.Split(';')))];
            HashSet<string> made = [.. outcomes.Where(text => text.StartsWith("fact:", StringComparison.Ordinal)).Select(text => text[5..])];
            List<string> asked = [.. saga.Scenes.SelectMany(scene => scene.Needs).Concat(saga.Scenes.SelectMany(scene => catalog.Plays.Single(known => known.Id == scene.Id).Beats.SelectMany(beat => beat.Needs))).Where(need => need.StartsWith("fact:", StringComparison.Ordinal)).Select(need => need[5..])];

            asked.Count.ShouldBeGreaterThanOrEqualTo(2, saga.Id);
            asked.Where(fact => !made.Contains(fact)).ShouldBeEmpty(saga.Id);

            foreach (string outcome in outcomes)
            {
                string[] parts = outcome.Split(':');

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
                        break;
                    case "fact":
                        break;
                    default:
                        throw new ShouldAssertException($"{saga.Id}: unknown outcome {outcome}");
                }
            }

            foreach (string need in saga.Scenes.SelectMany(scene => scene.Needs))
            {
                game.Context.Holds(game.Player, null, need);
            }
        }
    }

    /// <summary>The mystery of the spoons has suspects and three clues a farmer can pick up, and the one who took them is named at the end.</summary>
    [Test]
    public void TheTheftHasCluesAndSuspects()
    {
        SagaInfo spoons = catalog.Tales.Sagas.Single(saga => saga.Id == "spoons");
        List<string> clues = [.. catalog.Plays.Single(play => play.Id == spoons.Scenes[0].Id).Beats.Where(beat => beat.Kind == BeatKind.Ask).SelectMany(beat => beat.Options).Select(option => option.Outcome).OfType<string>().SelectMany(text => text.Split(';')).Where(text => text.StartsWith("item:", StringComparison.Ordinal))];

        spoons.Cast.Count.ShouldBeGreaterThanOrEqualTo(4);
        clues.Count.ShouldBe(3);
        catalog.Plays.Single(play => play.Id == spoons.Scenes[^1].Id).Beats.Any(beat => beat.Text.Contains("Gilbert", StringComparison.Ordinal)).ShouldBeTrue();
    }

    /// <summary>A saga is only offered when its whole cast lives here, scene after scene and each by its own teller, and the last one closes it.</summary>
    [Test]
    public void ASagaPlaysToItsEnd()
    {
        TestGame game = new(7, "Ada");
        PlayerState ada = game.Player;
        SagaInfo saga = catalog.Tales.Sagas.Single(known => known.Id == "boundary");
        game.State.Minutes = 600;

        foreach (ArcScene scene in saga.Scenes)
        {
            game.Services.Errands.Chapter(game.Context, ada, scene.Teller!, scene.Window?.Begins + 5 ?? 600).ShouldBeNull("the cast does not live here yet");
        }

        game.Arrive([.. saga.Cast]);

        foreach (string who in saga.Cast)
        {
            ada.Arcs[who] = catalog.Arcs.Single(arc => arc.Villager == who).Scenes.Count;
        }

        int pick = 0;

        foreach (ArcScene scene in saga.Scenes)
        {
            game.State.Minutes = scene.Window?.Begins + 5 ?? 600;
            game.World.Day = 1 + (28 * (scene.Needs.FirstOrDefault(need => need.StartsWith("season:", StringComparison.Ordinal)) is { } season ? (int)Enum.Parse<Season>(season[7..], true) : 0));
            ada.Relationship(scene.Teller!).Level = 5;

            foreach (string other in saga.Cast.Where(who => who != scene.Teller))
            {
                ada.Arcs.GetValueOrDefault(saga.Key).ShouldBe(saga.Scenes.ToList().IndexOf(scene));
                game.Services.Errands.Chapter(game.Context, ada, other, game.State.Minutes).ShouldBeNull($"{other} has no part in {scene.Id}");
            }

            game.Services.Errands.Chapter(game.Context, ada, scene.Teller!, game.State.Minutes)!.Id.ShouldBe(scene.Id);
            game.Meet(ada, scene.Teller!);
            ada.Conversation = new Conversation { Villager = scene.Teller! };
            game.Send(ada, CommandKind.Arc, text: scene.Teller!);
            game.State.Scene.ShouldNotBeNull(scene.Id);

            for (int step = 0; step < 3000 && game.State.Scene is not null; step++)
            {
                if (ada.Conversation is { Staged: true, Choices.Count: > 0 } talk)
                {
                    game.Send(ada, CommandKind.Reply, text: talk.Choices[pick++ % talk.Choices.Count]);
                }

                game.Run(0.2f);
            }

            game.State.Scene.ShouldBeNull(scene.Id);
            ada.Conversation = null;
            ada.Map = "settlement";
        }

        ada.Arcs[saga.Key].ShouldBe(saga.Scenes.Count);
        game.World.Total("saga_scenes").ShouldBe(saga.Scenes.Count);
        game.World.Total("sagas_told").ShouldBe(1);
        game.World.Total($"fact_{saga.Key}_told").ShouldBe(1);
        game.World.Totals.Keys.ShouldContain(key => key.StartsWith("fact_boundary_", StringComparison.Ordinal));
    }
}
