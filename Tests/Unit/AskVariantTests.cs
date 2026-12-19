namespace Markwardt.TownSim;

/// <summary>Tests that every ask is worded three ways, that the wording follows the day, and that the lines a villager can fall back on are all reachable.</summary>
internal sealed class AskVariantTests(Node testScene) : TestClass(testScene)
{
    private readonly string dash = "\u2014";
    private TestGame game = null!;

    private ICatalog Catalog
        => game.Services.Catalog;

    /// <summary>Starts a world with Rowan in it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada");
        game.Arrive("rowan");
    }

    /// <summary>Every level of every villager has two other wordings, which name the count and the item once each, fit the panel and differ from everything else asked.</summary>
    [Test]
    public void EveryAskHasTwoOtherWordings()
    {
        List<string> all = [];

        foreach (VillagerInfo villager in Catalog.Villagers)
        {
            for (int level = 1; level <= 5; level++)
            {
                string id = $"{villager.Id}_ask{level}";
                IReadOnlyList<string> other = Catalog.AskVariants.GetValueOrDefault(id)!;
                other.ShouldNotBeNull(id);
                other.Count.ShouldBe(2, id);
                all.Add(Catalog.Play(id)!.Beats[0].Text);
                all.AddRange(other);

                foreach (string text in other)
                {
                    text.Split("{count}").Length.ShouldBe(2, id);
                    text.Split("{item}").Length.ShouldBe(2, id);
                    text.Length.ShouldBeInRange(60, 230, id);
                    text.ShouldNotContain(dash, customMessage: id);
                }
            }
        }

        all.ShouldBeUnique();
        Catalog.AskVariants.Count.ShouldBe(Catalog.Villagers.Count * 5);
    }

    /// <summary>The wording is the same all day, and over three days a level is asked in all of its three ways.</summary>
    [Test]
    public void TheWordingFollowsTheDay()
    {
        foreach (VillagerInfo villager in Catalog.Villagers)
        {
            for (int level = 1; level <= 5; level++)
            {
                HashSet<string> seen = [];

                for (int day = 10; day < 13; day++)
                {
                    string wording = game.Services.Errands.Wording(Catalog, villager.Id, level, day);
                    game.Services.Errands.Wording(Catalog, villager.Id, level, day).ShouldBe(wording);
                    seen.Add(wording);
                }

                seen.Count.ShouldBe(3, $"{villager.Id} {level}");
            }
        }
    }

    /// <summary>Asking on a day brings that day's wording with the count and the item filled in, and a task that can still be handed over.</summary>
    [Test]
    public void AskingUsesTheWordingOfTheDay()
    {
        PlayerState player = game.State.Players["ada"];
        Relationship bond = player.Relationship("rowan");
        bond.Points = Catalog.Bonds[1].Regard;
        player.Visiting = "rowan";
        player.Conversation = new Conversation { Villager = "rowan", Line = "Hello." };
        game.World.Day = 11;
        string expected = game.Services.Errands.Wording(Catalog, "rowan", 1, 11);

        game.Send(player, CommandKind.Personal, text: "rowan");

        PersonalTask task = bond.Task!;
        task.ShouldNotBeNull();
        player.Conversation!.Line.ShouldBe(expected.Replace("{count}", task.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal).Replace("{item}", Catalog.Items[task.Item].Name.ToLowerInvariant(), StringComparison.Ordinal));
        game.Services.Errands.Personal(Catalog, player, "rowan").ShouldBe(task);
    }

    /// <summary>Every kind of thing a villager remarks on in a farmer's hands is one that can be held, and every villager has words for each season, so none of the lines can be left unsaid.</summary>
    [Test]
    public void EveryRemarkCanBeDrawn()
    {
        string[] sorts = ["bloom", "fish", "bug", "gem", "food", "painting", "rod", "hat"];

        Catalog.HeldLines.Select(line => line.Sort).Distinct().ShouldBeSubsetOf(sorts);

        foreach (VillagerInfo villager in Catalog.Villagers)
        {
            foreach (Season season in Enum.GetValues<Season>())
            {
                villager.SeasonLines.ShouldContain(line => line.Season == season, $"{villager.Id} {season}");
            }
        }
    }
}
